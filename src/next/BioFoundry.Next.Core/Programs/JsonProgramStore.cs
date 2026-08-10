using System.Text.Json;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Batches;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Programs;

/// <summary>
/// 以 JSON 存方法文件。
/// </summary>
/// <remarks>
/// 沿用 <c>.pro</c> 扩展名（团队和目录扫描都已经习惯了），但内容是 JSON，
/// 与老版本 XmlSerializer 产物完全不同。老文件打开时会给出明确提示而不是崩溃。
///
/// 选 JSON 而不是继续用 XML 序列化：现在还没有客户，是唯一能自由定格式的窗口。
/// </remarks>
public sealed class JsonProgramStore : IProgramStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly Func<IChangeJournal> _journalFactory;

    /// <param name="journalFactory">
    /// 造一本新账本。每个方法一本，所以是工厂不是实例。
    /// </param>
    /// <remarks>
    /// 由 store 负责"读盘之后把账本接上"，而不是让每个调用点自己记得接——
    /// 忘了接的后果是这个方法从此不再留痕，而且不会报错，只会安静地什么都不记。
    /// 这类静默失效正是审计最不能有的。
    /// </remarks>
    public JsonProgramStore(Func<IChangeJournal> journalFactory)
        => _journalFactory = journalFactory;

    public async Task<WorkcellProgram> LoadAsync(string path, CancellationToken ct = default)
    {
        string json;
        try
        {
            json = await File.ReadAllTextAsync(path, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ProgramFormatException($"读取失败：{Path.GetFileName(path)}", ex);
        }

        ProgramDocument? document;
        try
        {
            document = JsonSerializer.Deserialize<ProgramDocument>(json, Options);
        }
        catch (JsonException ex)
        {
            // 大概率是老版本的 XML 方法文件。说清楚，不要让人以为文件坏了。
            throw new ProgramFormatException(
                $"{Path.GetFileName(path)} 不是本版本的方法文件。" +
                "老版本的 .pro 是 XML 格式，本版本用 JSON，两者不通用。", ex);
        }

        if (document is null || document.Kind != ProgramDocument.DocumentKind)
        {
            throw new ProgramFormatException(
                $"{Path.GetFileName(path)} 不是本版本的方法文件。");
        }

        if (document.SchemaVersion > ProgramDocument.CurrentSchemaVersion)
        {
            throw new ProgramFormatException(
                $"{Path.GetFileName(path)} 由更新版本的软件保存（格式版本 {document.SchemaVersion}），" +
                $"当前版本最高支持 {ProgramDocument.CurrentSchemaVersion}。");
        }

        return ToRuntime(document, path, _journalFactory());
    }

    public async Task SaveAsync(WorkcellProgram program, string path, CancellationToken ct = default)
    {
        var document = ToDocument(program);
        var json = JsonSerializer.Serialize(document, Options);

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            AppPaths.EnsureDirectory(directory);
        }

        // 先写临时文件再替换：写到一半断电不会毁掉原来那份。
        var temp = path + ".tmp";
        await File.WriteAllTextAsync(temp, json, ct).ConfigureAwait(false);
        File.Move(temp, path, overwrite: true);

        program.MarkClean();
    }

    private static WorkcellProgram ToRuntime(ProgramDocument document, string path, IChangeJournal journal)
    {
        var program = new WorkcellProgram
        {
            Name = string.IsNullOrWhiteSpace(document.Name)
                ? Path.GetFileNameWithoutExtension(path)
                : document.Name
        };

        program.Deck.WidthInMillimeters = document.Deck.WidthInMillimeters;
        program.Deck.DepthInMillimeters = document.Deck.DepthInMillimeters;

        foreach (var item in document.Deck.Instruments)
        {
            // Id 为空的老数据补一个，但正常情况下不该发生——补了就意味着
            // 这台仪器和它原有的示教点、库存表失去了关联。
            var id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;

            program.Deck.Instruments.Add(new PlacedInstrument(id, item.DefinitionId)
            {
                InstanceName = item.InstanceName,
                LeftInMillimeters = item.LeftInMillimeters,
                TopInMillimeters = item.TopInMillimeters,
                RotationInDegrees = item.RotationInDegrees,
                Connection = item.Connection,
                IsSimulated = item.IsSimulated
            });
        }

        // 配方在批次之前读：批次要按 RecipeId 去核对自己引用的那一版还在不在。
        foreach (var item in document.Recipes)
        {
            program.Recipes.Add(ReadRecipe(item));
        }

        foreach (var item in document.Batches)
        {
            program.Batches.Add(ReadBatch(item));
        }

        foreach (var item in document.Processes)
        {
            var process = new WorkcellProcess(
                item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
                item.Name)
            {
                SourceBatchId = item.SourceBatchId
            };

            ReadSteps(item.Startup, process.Startup);
            ReadSteps(item.Shutdown, process.Shutdown);

            foreach (var lane in item.Sequences)
            {
                var sequence = new ProcessSequence(
                    lane.Id == Guid.Empty ? Guid.NewGuid() : lane.Id,
                    lane.Name);

                ReadSteps(lane, sequence);
                process.Sequences.Add(sequence);
            }

            program.Processes.Add(process);
        }

        // 顺序要紧：先把模型建完、标干净，**再**恢复历史并接账本。
        // 反过来的话，加载过程本身会被记成几百条"用户新增了设备"。
        program.MarkClean();

        journal.Restore(document.Journal.Select(e => new ChangeEntry(
            e.Sequence,
            e.At,
            e.ActorId,
            e.ActorName,
            DocumentText.ToRole(e.ActorRole),
            new ModelChange(e.TargetKind, e.TargetId, e.TargetName, e.Property, e.OldValue, e.NewValue),
            e.Reason)));

        program.AttachJournal(journal);
        return program;
    }

    /// <summary>把文档里的步骤读进一条工序序列。启动/收尾的名字由运行时模型固定，不从文件读。</summary>
    private static void ReadSteps(ProcessSequenceDocument source, ProcessSequence target)
    {
        target.VesselSpec = source.VesselSpec;
        target.Subject = DocumentText.ToSubject(source.Subject);
        target.TargetInstrumentId = source.TargetInstrumentId;
        target.TargetZoneGroupId = source.TargetZoneGroupId;

        foreach (var step in source.Steps)
        {
            target.Steps.Add(new ProcessStep(
                step.Id == Guid.Empty ? Guid.NewGuid() : step.Id,
                step.OperationId)
            {
                InstrumentId = step.InstrumentId,
                DisplayName = step.DisplayName,
                Arguments = step.Arguments,
                Timing = new StepTiming(
                    Seconds(step.TargetSeconds),
                    Seconds(step.MinimumSeconds),
                    Seconds(step.MaximumSeconds),
                    DocumentText.ToTolerance(step.Tolerance))
            });
        }
    }

    private static TimeSpan? Seconds(double? value)
        => value is { } seconds ? TimeSpan.FromSeconds(seconds) : null;

    private static Recipe ReadRecipe(RecipeDocument document)
    {
        var recipe = new Recipe(
            document.Id == Guid.Empty ? Guid.NewGuid() : document.Id,
            document.FamilyId == Guid.Empty ? Guid.NewGuid() : document.FamilyId,
            document.Name,
            document.Version <= 0 ? 1 : document.Version)
        {
            Description = document.Description,
            Subject = DocumentText.ToSubject(document.Subject)
        };

        foreach (var v in document.Variables)
        {
            recipe.Variables.Add(new RecipeVariable(
                v.Id == Guid.Empty ? Guid.NewGuid() : v.Id,
                v.Key,
                v.DisplayName,
                DocumentText.ToValueKind(v.Kind))
            {
                Unit = v.Unit,
                DefaultValue = v.DefaultValue,
                Minimum = v.Minimum,
                Maximum = v.Maximum,
                Choices = v.Choices,
                IsBatchEditable = v.IsBatchEditable,
                IsRequired = v.IsRequired,
                Note = v.Note
            });
        }

        foreach (var s in document.Steps)
        {
            recipe.Steps.Add(ReadStep(s));
        }

        // 状态与签名最后恢复，而且走的是专门的恢复入口，不是 Approve()。
        // 走 Approve() 会当场重新签一次名——署上今天的人和今天的时间，
        // 把历史抹掉。审计里最不能有的就是这种"读一次文件就改一次历史"。
        recipe.RestoreApproval(
            DocumentText.ToRecipeStatus(document.Status),
            document.Signatures.Select(s => new ApprovalSignature(
                s.ActorId,
                s.ActorName,
                DocumentText.ToRole(s.ActorRole),
                s.At,
                DocumentText.ToMeaning(s.Meaning),
                s.ContentHash,
                s.Reason)).ToList());

        return recipe;
    }

    private static Batch ReadBatch(BatchDocument document)
    {
        var batch = new Batch(
            document.Id == Guid.Empty ? Guid.NewGuid() : document.Id,
            document.Name,
            document.RecipeId,
            document.RecipeName,
            document.RecipeVersion)
        {
            Note = document.Note,
            Expansion = DocumentText.ToExpansion(document.Expansion),
            Execution = DocumentText.ToExecution(document.Execution),
            Overrides = document.Overrides,
            Worklist = document.Worklist.Select(r => (IReadOnlyDictionary<string, string>)r).ToList()
        };

        foreach (var t in document.Targets)
        {
            batch.Targets.Add(new BatchTarget(
                t.Id == Guid.Empty ? Guid.NewGuid() : t.Id,
                t.InstrumentId,
                t.GroupId,
                t.Address,
                t.Label));
        }

        foreach (var t in document.RetiredTargets)
        {
            // Id 为空的取消记录直接丢：它存在的全部意义就是把那个 Id 保住，
            // 补一个新的等于把它对应的那一行取值判了死刑，还看不出来。
            if (t.Id == Guid.Empty)
            {
                continue;
            }

            batch.RetiredTargets.Add(new BatchTarget(
                t.Id, t.InstrumentId, t.GroupId, t.Address, t.Label));
        }

        foreach (var f in document.Factors)
        {
            batch.Factors.Add(new BatchFactor(f.VariableKey, f.Levels));
        }

        // 每行取值要在目标位读完之后再挂，而且只认真实存在的目标位。
        // 认不出的键是它对应的位子已经不在了——留着不但没有归属，
        // 还会在展开时以"某个位单独填了值"的名义参与校验。
        //
        // <b>取消勾选的那些也算数。</b>它们的取值正是那张单子要保住的东西；
        // 不算进来的话，存一次盘就把它们清光了，那张单子也就白存了。
        var known = batch.Targets.Concat(batch.RetiredTargets).Select(t => t.Id).ToHashSet();
        var rows = new Dictionary<Guid, IReadOnlyDictionary<string, string>>();

        foreach (var pair in document.RowOverrides)
        {
            if (Guid.TryParse(pair.Key, out var id) && known.Contains(id))
            {
                rows[id] = pair.Value;
            }
        }

        batch.RowOverrides = rows;

        batch.RestoreStatus(DocumentText.ToBatchStatus(document.Status));
        return batch;
    }

    private static ProgramDocument ToDocument(WorkcellProgram program) => new()
    {
        SchemaVersion = ProgramDocument.CurrentSchemaVersion,
        Kind = ProgramDocument.DocumentKind,
        Name = program.Name,
        Deck = new DeckDocument
        {
            WidthInMillimeters = program.Deck.WidthInMillimeters,
            DepthInMillimeters = program.Deck.DepthInMillimeters,
            Instruments = program.Deck.Instruments.Select(i => new PlacedInstrumentDocument
            {
                Id = i.Id,
                DefinitionId = i.DefinitionId,
                InstanceName = i.InstanceName,
                LeftInMillimeters = i.LeftInMillimeters,
                TopInMillimeters = i.TopInMillimeters,
                RotationInDegrees = i.RotationInDegrees,
                Connection = i.Connection.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal),
                IsSimulated = i.IsSimulated
            }).ToList()
        },
        Journal = (program.Journal?.Entries ?? []).Select(e => new ChangeEntryDocument
        {
            Sequence = e.Sequence,
            At = e.At,
            ActorId = e.ActorId,
            ActorName = e.ActorName,
            ActorRole = DocumentText.From(e.ActorRole),
            TargetKind = e.Change.TargetKind,
            TargetId = e.Change.TargetId,
            TargetName = e.Change.TargetName,
            Property = e.Change.Property,
            OldValue = e.Change.OldValue,
            NewValue = e.Change.NewValue,
            Reason = e.Reason
        }).ToList(),
        Processes = program.Processes.Select(p => new WorkcellProcessDocument
        {
            Id = p.Id,
            Name = p.Name,
            SourceBatchId = p.SourceBatchId,
            Startup = ToDocument(p.Startup),
            Shutdown = ToDocument(p.Shutdown),
            Sequences = p.Sequences.Select(lane => ToDocument(lane)).ToList()
        }).ToList(),
        Recipes = program.Recipes.Select(r => ToDocument(r)).ToList(),
        Batches = program.Batches.Select(b => ToDocument(b)).ToList()
    };

    private static ProcessSequenceDocument ToDocument(ProcessSequence process) => new()
    {
        Id = process.Id,
        Name = process.Name,
        VesselSpec = process.VesselSpec,
        Subject = DocumentText.From(process.Subject),
        TargetInstrumentId = process.TargetInstrumentId,
        TargetZoneGroupId = process.TargetZoneGroupId,
        Steps = process.Steps.Select(s => new ProcessStepDocument
        {
            Id = s.Id,
            OperationId = s.OperationId,
            InstrumentId = s.InstrumentId,
            DisplayName = s.DisplayName,
            Arguments = Map(s.Arguments),
            TargetSeconds = s.Timing.Target?.TotalSeconds,
            MinimumSeconds = s.Timing.Minimum?.TotalSeconds,
            MaximumSeconds = s.Timing.Maximum?.TotalSeconds,
            Tolerance = DocumentText.From(s.Timing.Tolerance)
        }).ToList()
    };

    private static RecipeDocument ToDocument(Recipe recipe) => new()
    {
        Id = recipe.Id,
        FamilyId = recipe.FamilyId,
        Version = recipe.Version,
        Name = recipe.Name,
        Description = recipe.Description,
        Subject = DocumentText.From(recipe.Subject),
        Status = DocumentText.From(recipe.Status),
        Variables = recipe.Variables.Select(v => new RecipeVariableDocument
        {
            Id = v.Id,
            Key = v.Key,
            DisplayName = v.DisplayName,
            Kind = DocumentText.From(v.Kind),
            Unit = v.Unit,
            DefaultValue = v.DefaultValue,
            Minimum = v.Minimum,
            Maximum = v.Maximum,
            Choices = v.Choices.ToList(),
            IsBatchEditable = v.IsBatchEditable,
            IsRequired = v.IsRequired,
            Note = v.Note
        }).ToList(),
        Steps = recipe.Steps.Select(WriteStep).ToList(),
        Signatures = recipe.Signatures.Select(s => new SignatureDocument
        {
            ActorId = s.ActorId,
            ActorName = s.ActorName,
            ActorRole = DocumentText.From(s.ActorRole),
            At = s.At,
            Meaning = DocumentText.From(s.Meaning),
            ContentHash = s.ContentHash,
            Reason = s.Reason
        }).ToList()
    };

    private static BatchDocument ToDocument(Batch batch) => new()
    {
        Id = batch.Id,
        Name = batch.Name,
        RecipeId = batch.RecipeId,
        RecipeName = batch.RecipeName,
        RecipeVersion = batch.RecipeVersion,
        Expansion = DocumentText.From(batch.Expansion),
        Execution = DocumentText.From(batch.Execution),
        Status = DocumentText.From(batch.Status),
        Note = batch.Note,
        Targets = batch.Targets.Select(TargetDocument).ToList(),
        RetiredTargets = batch.RetiredTargets.Select(TargetDocument).ToList(),
        Factors = batch.Factors.Select(f => new BatchFactorDocument
        {
            VariableKey = f.VariableKey,
            Levels = f.Levels.ToList()
        }).ToList(),
        Overrides = Map(batch.Overrides),
        Worklist = batch.Worklist.Select(row => Map(row)).ToList(),
        RowOverrides = batch.RowOverrides
            .OrderBy(p => p.Key)
            .ToDictionary(p => p.Key.ToString(), p => Map(p.Value))
    };

    /// <summary>
    /// 一个目标位落成文档。
    /// </summary>
    /// <remarks>
    /// 在用的和取消勾选的走同一个口子：两张单子的形状必须一模一样，
    /// 因为位子会在两者之间来回走。各写一份的话，哪天给 <c>BatchTarget</c>
    /// 加一个字段，多半只会想起改其中一处——而漏掉的那一处是取消勾选的那张，
    /// 恰恰最不容易被发现。
    /// </remarks>
    private static BatchTargetDocument TargetDocument(BatchTarget target) => new()
    {
        Id = target.Id,
        InstrumentId = target.InstrumentId,
        GroupId = target.GroupId,
        Address = target.Address,
        Label = target.Label
    };

    /// <summary>只读表转成可序列化的字典。键的顺序按名字排——不排的话每次存盘 diff 都是乱的。</summary>
    /// <summary>
    /// 读一步，连同块里的子步骤。
    /// </summary>
    /// <remarks>
    /// 读写两边都必须递归，而且必须成对改。只改一边的后果是单向丢数据——
    /// 存得进读不出，或者读得出存不回，两种都要等到用户重开一次文件才发现。
    /// </remarks>
    private static RecipeStep ReadStep(RecipeStepDocument s)
    {
        var step = new RecipeStep(
            s.Id == Guid.Empty ? Guid.NewGuid() : s.Id,
            s.OperationId)
        {
            DisplayName = s.DisplayName,
            Arguments = s.Arguments,
            Duration = s.Duration,
            MinimumDuration = s.MinimumDuration,
            MaximumDuration = s.MaximumDuration,
            Tolerance = DocumentText.ToTolerance(s.Tolerance),
            InstrumentId = s.InstrumentId,
            Note = s.Note
        };

        foreach (var child in s.Children)
        {
            step.Children.Add(ReadStep(child));
        }

        return step;
    }

    private static RecipeStepDocument WriteStep(RecipeStep s) => new()
    {
        Id = s.Id,
        OperationId = s.OperationId,
        DisplayName = s.DisplayName,
        Arguments = Map(s.Arguments),
        Duration = s.Duration,
        MinimumDuration = s.MinimumDuration,
        MaximumDuration = s.MaximumDuration,
        Tolerance = DocumentText.From(s.Tolerance),
        InstrumentId = s.InstrumentId,
        Note = s.Note,
        Children = s.Children.Select(WriteStep).ToList()
    };

    private static Dictionary<string, string> Map(IReadOnlyDictionary<string, string> map)
        => map.OrderBy(p => p.Key, StringComparer.Ordinal)
            .ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
}
