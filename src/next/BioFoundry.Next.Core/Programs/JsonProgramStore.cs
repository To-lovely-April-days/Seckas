using System.Text.Json;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Processes;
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
                RotationInDegrees = item.RotationInDegrees
            });
        }

        foreach (var item in document.Processes)
        {
            var process = new WorkcellProcess(
                item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
                item.Name);

            ReadSteps(item.Startup, process.Startup);
            ReadSteps(item.Shutdown, process.Shutdown);

            foreach (var lane in item.Sequences)
            {
                var sequence = new ProcessSequence(
                    lane.Id == Guid.Empty ? Guid.NewGuid() : lane.Id,
                    lane.Name)
                {
                    VesselSpec = lane.VesselSpec
                };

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
            Enum.TryParse<LabRole>(e.ActorRole, out var role) ? role : LabRole.Operator,
            new ModelChange(e.TargetKind, e.TargetId, e.TargetName, e.Property, e.OldValue, e.NewValue),
            e.Reason)));

        program.AttachJournal(journal);
        return program;
    }

    /// <summary>把文档里的步骤读进一条工序序列。启动/收尾的名字由运行时模型固定，不从文件读。</summary>
    private static void ReadSteps(ProcessSequenceDocument source, ProcessSequence target)
    {
        target.VesselSpec = source.VesselSpec;

        foreach (var step in source.Steps)
        {
            target.Steps.Add(new ProcessStep(
                step.Id == Guid.Empty ? Guid.NewGuid() : step.Id,
                step.OperationId)
            {
                InstrumentId = step.InstrumentId,
                DisplayName = step.DisplayName
            });
        }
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
                RotationInDegrees = i.RotationInDegrees
            }).ToList()
        },
        Journal = (program.Journal?.Entries ?? []).Select(e => new ChangeEntryDocument
        {
            Sequence = e.Sequence,
            At = e.At,
            ActorId = e.ActorId,
            ActorName = e.ActorName,
            ActorRole = e.ActorRole.ToString(),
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
            Startup = ToDocument(p.Startup),
            Shutdown = ToDocument(p.Shutdown),
            Sequences = p.Sequences.Select(ToDocument).ToList()
        }).ToList()
    };

    private static ProcessSequenceDocument ToDocument(ProcessSequence process) => new()
    {
        Id = process.Id,
        Name = process.Name,
        VesselSpec = process.VesselSpec,
        Steps = process.Steps.Select(s => new ProcessStepDocument
        {
            Id = s.Id,
            OperationId = s.OperationId,
            InstrumentId = s.InstrumentId,
            DisplayName = s.DisplayName
        }).ToList()
    };
}
