using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace BioFoundry.Next.Core.Processes;

/// <summary>板流程的种类。</summary>
/// <remarks>
/// 手册第 7 页：Startup 和 Shutdown 是「special type of Plate Process」——
/// 它们是板流程，只是执行时机特殊（一次性，分别在运行开始和结束时跑）。
/// 做成同一个类加一个种类字段，而不是三个类：它们的内容结构完全一样，
/// 分成三个类会让"往里加一步"这件事写三遍。
/// </remarks>
public enum PlateProcessKind
{
    /// <summary>普通板流程。手册：「This is where most of the 'Work' is performed」。</summary>
    Plate,

    /// <summary>启动流程。初始化、QC 板、库存配置这类一次性任务。</summary>
    Startup,

    /// <summary>收尾流程。</summary>
    Shutdown
}

/// <summary>
/// 一条板流程——流程页里的一列。
/// </summary>
/// <remarks>
/// 手册的定义：「Defines the broad set of actions taken on each plate.
/// If two stacks of plates experience a different set of actions,
/// they should go through two different plate processes.」
/// 也就是说列数由"板子经历的动作是否相同"决定，不是由板子数量决定。
/// </remarks>
public sealed class PlateProcess
{
    private string _name;
    private string _labware = "Default";

    public PlateProcess(Guid id, string name, PlateProcessKind kind = PlateProcessKind.Plate)
    {
        Id = id;
        _name = name;
        Kind = kind;

        Steps.CollectionChanged += OnStepsChanged;
    }

    public Guid Id { get; }

    public PlateProcessKind Kind { get; }

    /// <summary>列头显示的名字，例如「384 MTP」「Drug Plate」。</summary>
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value)
            {
                return;
            }

            _name = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// 耗材类型。
    /// </summary>
    /// <remarks>
    /// 目前只是一个字符串。真正的耗材库（孔数、高度、盖子）要等驱动层还原后才有，
    /// 在那之前不要编一个假的下拉列表——用户会以为选了就生效。
    /// </remarks>
    public string Labware
    {
        get => _labware;
        set
        {
            if (_labware == value)
            {
                return;
            }

            _labware = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public ObservableCollection<ProcessStep> Steps { get; } = new();

    /// <summary>这条流程里任何东西变了都会触发。往上一路冒到方法的标脏。</summary>
    public event EventHandler? Changed;

    /// <summary>启动/收尾流程不能删，也不该显示删除入口。</summary>
    public bool IsRemovable => Kind == PlateProcessKind.Plate;

    private void OnStepsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Reset 拿不到被移走的项，只能整表重挂。重复 -= 是安全的，不会累积订阅。
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var step in Steps)
            {
                step.PropertyChanged -= OnStepChanged;
                step.PropertyChanged += OnStepChanged;
            }
        }
        else
        {
            foreach (ProcessStep step in e.OldItems ?? Array.Empty<object>())
            {
                step.PropertyChanged -= OnStepChanged;
            }

            foreach (ProcessStep step in e.NewItems ?? Array.Empty<object>())
            {
                step.PropertyChanged += OnStepChanged;
            }
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void OnStepChanged(object? sender, PropertyChangedEventArgs e)
        => Changed?.Invoke(this, EventArgs.Empty);
}
