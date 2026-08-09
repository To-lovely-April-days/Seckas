using System.Collections.ObjectModel;
using System.Collections.Specialized;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Batches;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Programs;

/// <summary>
/// 一个方法（工作站程序）。
/// </summary>
/// <remarks>
/// 目前只承载台面。流程、过程、变量会在各自的界面做起来时加进来。
/// 这是运行时模型，**不是**磁盘格式——磁盘格式见 ProgramDocument，两者刻意分开。
/// </remarks>
public sealed class WorkcellProgram
{
    private string _name = "新建方法";

    public WorkcellProgram()
    {
        // 标脏与记账都由模型自己冒出来，不靠调用点记得调。
        Deck.Changed += OnModelChanged;
        Processes.CollectionChanged += OnProcessesChanged;
        Recipes.CollectionChanged += OnRecipesChanged;
        Batches.CollectionChanged += OnBatchesChanged;
    }

    /// <summary>
    /// 这个方法的变更流水。
    /// </summary>
    /// <remarks>
    /// 随方法一起存盘。<b>没有它，黑灯运行就没有目击者</b>——
    /// 没人在现场看着，事后能回答"这段时间发生了什么"的只有这份记录。
    ///
    /// 挂在方法上而不是全局：审计要跟着被审计的东西走。
    /// 方法拷到另一台机器，它的历史应该跟着过去。
    /// </remarks>
    public IChangeJournal? Journal { get; private set; }

    /// <summary>
    /// 接上流水账。
    /// </summary>
    /// <remarks>
    /// 分开一步而不是构造时传入：读盘时是先把模型建好再接账本，
    /// 否则加载过程本身会被记成几百条"用户新增了设备"。
    /// </remarks>
    public void AttachJournal(IChangeJournal journal) => Journal = journal;

    private void OnModelChanged(object? sender, ModelChangedEventArgs e)
    {
        Journal?.Record(e.Change);
        MarkDirty();
    }

    /// <summary>方法名。默认取文件名，可以单独改。</summary>
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value)
            {
                return;
            }

            var old = _name;
            _name = value;

            Journal?.Record(new ModelChange("方法", Guid.Empty, value, nameof(Name), old, value));
            MarkDirty();
        }
    }

    public Deck Deck { get; } = new();

    /// <summary>
    /// 工作站流程。一个方法可以有多个，流程页顶部的下拉在它们之间切换。
    /// </summary>
    /// <remarks>
    /// 手册第 7 页：Workcell Process「no limit on the number that can be defined in a program」。
    /// </remarks>
    public ObservableCollection<WorkcellProcess> Processes { get; } = new();

    /// <summary>
    /// 配方库。
    /// </summary>
    /// <remarks>
    /// 暂时挂在方法里。真正的配方库应该是跨方法共享的资产
    /// （一份「格氏反应通法」不该只属于某一个方法文件），
    /// 但共享库要先解决版本分发和引用完整性——
    /// 方法拷到另一台机器时，它引用的配方版本必须跟着过去。
    /// 在那之前放在方法里，至少保证自洽。
    /// </remarks>
    public ObservableCollection<Recipe> Recipes { get; } = new();

    /// <summary>批次。每个批次钉一个配方版本。</summary>
    public ObservableCollection<Batch> Batches { get; } = new();

    /// <summary>按 Id 找一个配方版本。批次靠它找到自己引用的那一版。</summary>
    public Recipe? FindRecipe(Guid id) => Recipes.FirstOrDefault(r => r.Id == id);

    /// <summary>同一族的全部版本，从新到旧。</summary>
    public IEnumerable<Recipe> RecipeFamily(Guid familyId)
        => Recipes.Where(r => r.FamilyId == familyId).OrderByDescending(r => r.Version);

    /// <summary>同一族里最新的那一版。配方页默认显示它。</summary>
    public Recipe? LatestInFamily(Guid familyId) => RecipeFamily(familyId).FirstOrDefault();

    private void OnRecipesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var recipe in Recipes)
            {
                recipe.Changed -= OnModelChanged;
                recipe.Changed += OnModelChanged;
            }

            Journal?.Record(new ModelChange("方法", Guid.Empty, Name, "配方列表", null, "整体替换"));
            MarkDirty();
            return;
        }

        foreach (Recipe recipe in e.OldItems ?? Array.Empty<object>())
        {
            recipe.Changed -= OnModelChanged;
            Journal?.Record(ModelChange.Remove(Recipe.AuditKind, recipe.Id, RecipeLabel(recipe)));
        }

        foreach (Recipe recipe in e.NewItems ?? Array.Empty<object>())
        {
            recipe.Changed += OnModelChanged;
            Journal?.Record(ModelChange.Add(Recipe.AuditKind, recipe.Id, RecipeLabel(recipe)));
        }

        MarkDirty();
    }

    private void OnBatchesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var batch in Batches)
            {
                batch.Changed -= OnModelChanged;
                batch.Changed += OnModelChanged;
            }

            Journal?.Record(new ModelChange("方法", Guid.Empty, Name, "批次列表", null, "整体替换"));
            MarkDirty();
            return;
        }

        foreach (Batch batch in e.OldItems ?? Array.Empty<object>())
        {
            batch.Changed -= OnModelChanged;
            Journal?.Record(ModelChange.Remove(Batch.AuditKind, batch.Id, batch.Name));
        }

        foreach (Batch batch in e.NewItems ?? Array.Empty<object>())
        {
            batch.Changed += OnModelChanged;
            Journal?.Record(ModelChange.Add(Batch.AuditKind, batch.Id, batch.Name));
        }

        MarkDirty();
    }

    /// <summary>审计里带上版本号。只写名字的话，同一族的几个版本在流水里分不出来。</summary>
    private static string RecipeLabel(Recipe recipe) => $"{recipe.Name} v{recipe.Version}";

    private void OnProcessesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var process in Processes)
            {
                process.Changed -= OnModelChanged;
                process.Changed += OnModelChanged;
            }

            Journal?.Record(new ModelChange(
                "方法", Guid.Empty, Name, "流程列表", null, "整体替换"));
            MarkDirty();
            return;
        }

        foreach (WorkcellProcess process in e.OldItems ?? Array.Empty<object>())
        {
            process.Changed -= OnModelChanged;
            Journal?.Record(ModelChange.Remove(WorkcellProcess.AuditKind, process.Id, process.Name));
        }

        foreach (WorkcellProcess process in e.NewItems ?? Array.Empty<object>())
        {
            process.Changed += OnModelChanged;
            Journal?.Record(ModelChange.Add(WorkcellProcess.AuditKind, process.Id, process.Name));
        }

        MarkDirty();
    }

    /// <summary>有未保存的修改。</summary>
    public bool IsDirty { get; private set; }

    /// <summary>内容变化时触发，界面据此更新标题栏的未保存标记。</summary>
    public event EventHandler? DirtyChanged;

    /// <summary>标记为已修改。</summary>
    /// <remarks>
    /// 正常路径不需要手动调——台面的改动会自己冒上来。
    /// 留成 public 是给还没接上事件的子模型用的过渡手段。
    /// </remarks>
    public void MarkDirty()
    {
        if (IsDirty)
        {
            return;
        }

        IsDirty = true;
        DirtyChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>保存成功后调用。</summary>
    public void MarkClean()
    {
        if (!IsDirty)
        {
            return;
        }

        IsDirty = false;
        DirtyChanged?.Invoke(this, EventArgs.Empty);
    }
}
