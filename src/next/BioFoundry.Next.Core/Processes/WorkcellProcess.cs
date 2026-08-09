using System.Collections.ObjectModel;
using System.Collections.Specialized;
using BioFoundry.Next.Core.Audit;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 一个工作站流程——手册里最高层的过程。
/// </summary>
/// <remarks>
/// 手册第 7 页：「The broadest process. Will contain a startup and shutdown process
/// as well as any number of plate processes.」一个方法可以有多个工作站流程
/// （「no limit on the number that can be defined in a program」），
/// 流程页顶部的下拉就是在它们之间切换。
/// </remarks>
public sealed class WorkcellProcess
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "工作站流程";

    private string _name;
    private Guid? _sourceBatchId;

    public WorkcellProcess(Guid id, string name)
    {
        Id = id;
        _name = name;

        Startup = new ProcessSequence(Guid.NewGuid(), "启动流程", ProcessSequenceKind.Startup);
        Shutdown = new ProcessSequence(Guid.NewGuid(), "收尾流程", ProcessSequenceKind.Shutdown);

        Startup.Changed += OnChildChanged;
        Shutdown.Changed += OnChildChanged;

        Sequences.CollectionChanged += OnSequencesChanged;
    }

    public Guid Id { get; }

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

            Raise(new ModelChange(AuditKind, Id, value, nameof(Name), old, value));
        }
    }

    /// <summary>
    /// 由哪个批次展开出来的。手写的流程为 null。
    /// </summary>
    /// <remarks>
    /// 展开出来的流程<b>只能重新展开，不能手改</b>。
    /// 允许手改的话，跑完之后就说不清这批到底按什么跑的：
    /// 配方说 A，实际跑了被人改过的 A′，而配方文件上看不出任何痕迹。
    ///
    /// 单向：配方 → 批次 → 流程。反过来把手改的内容合并回配方，
    /// 听起来方便，实际上是让配方失去"唯一真相"的地位。
    /// </remarks>
    public Guid? SourceBatchId
    {
        get => _sourceBatchId;
        set
        {
            if (_sourceBatchId == value)
            {
                return;
            }

            var old = _sourceBatchId;
            _sourceBatchId = value;

            Raise(new ModelChange(AuditKind, Id, _name, nameof(SourceBatchId),
                old?.ToString(), value?.ToString()));
        }
    }

    /// <summary>展开出来的，不是手写的。界面据此把编辑入口收起来。</summary>
    public bool IsGenerated => _sourceBatchId is not null;

    /// <summary>启动工序。惰化、预热、装料这类一次性准备。</summary>
    public ProcessSequence Startup { get; }

    /// <summary>收尾工序。降温、泄压、清洗这类一次性收尾。</summary>
    public ProcessSequence Shutdown { get; }

    /// <summary>主工序序列。流程页中间那些列。</summary>
    public ObservableCollection<ProcessSequence> Sequences { get; } = new();

    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>按 Id 找一条工序序列。启动/收尾也能找到。</summary>
    public ProcessSequence? Find(Guid id)
    {
        if (Startup.Id == id)
        {
            return Startup;
        }

        if (Shutdown.Id == id)
        {
            return Shutdown;
        }

        return Sequences.FirstOrDefault(p => p.Id == id);
    }

    /// <summary>
    /// 生成一个不重复的列名。
    /// </summary>
    /// <remarks>
    /// 和台面上的实例名一样：重名不破坏任何引用（引用一律走 Id），
    /// 但会让人分不清哪列是哪列。
    /// </remarks>
    public string SuggestSequenceName(string baseName)
    {
        if (Sequences.All(p => p.Name != baseName))
        {
            return baseName;
        }

        for (var n = 2; ; n++)
        {
            var candidate = $"{baseName} {n}";
            if (Sequences.All(p => p.Name != candidate))
            {
                return candidate;
            }
        }
    }

    private void OnSequencesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var sequence in Sequences)
            {
                sequence.Changed -= OnChildChanged;
                sequence.Changed += OnChildChanged;
            }

            Raise(new ModelChange(AuditKind, Id, _name, "序列列表", null, "整体替换"));
            return;
        }

        foreach (ProcessSequence sequence in e.OldItems ?? Array.Empty<object>())
        {
            sequence.Changed -= OnChildChanged;
            Raise(ModelChange.Remove(ProcessSequence.AuditKind, sequence.Id, sequence.Name));
        }

        foreach (ProcessSequence sequence in e.NewItems ?? Array.Empty<object>())
        {
            sequence.Changed += OnChildChanged;
            Raise(ModelChange.Add(ProcessSequence.AuditKind, sequence.Id, sequence.Name));
        }
    }

    private void OnChildChanged(object? sender, ModelChangedEventArgs e)
        => Changed?.Invoke(this, e);

    private void Raise(ModelChange change)
        => Changed?.Invoke(this, new ModelChangedEventArgs(change));
}
