using System.Collections.ObjectModel;
using System.Collections.Specialized;
using BioFoundry.Next.Core.Processes;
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
        // 标脏由模型自己冒出来，不靠调用点记得调。
        Deck.Changed += (_, _) => MarkDirty();
        Processes.CollectionChanged += OnProcessesChanged;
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

            _name = value;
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

    private void OnProcessesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var process in Processes)
            {
                process.Changed -= OnProcessChanged;
                process.Changed += OnProcessChanged;
            }
        }
        else
        {
            foreach (WorkcellProcess process in e.OldItems ?? Array.Empty<object>())
            {
                process.Changed -= OnProcessChanged;
            }

            foreach (WorkcellProcess process in e.NewItems ?? Array.Empty<object>())
            {
                process.Changed += OnProcessChanged;
            }
        }

        MarkDirty();
    }

    private void OnProcessChanged(object? sender, EventArgs e) => MarkDirty();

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
