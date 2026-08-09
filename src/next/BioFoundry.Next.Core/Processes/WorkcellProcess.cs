using System.Collections.ObjectModel;
using System.Collections.Specialized;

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
    private string _name;

    public WorkcellProcess(Guid id, string name)
    {
        Id = id;
        _name = name;

        Startup = new PlateProcess(Guid.NewGuid(), "启动流程", PlateProcessKind.Startup);
        Shutdown = new PlateProcess(Guid.NewGuid(), "收尾流程", PlateProcessKind.Shutdown);

        Startup.Changed += OnChildChanged;
        Shutdown.Changed += OnChildChanged;

        PlateProcesses.CollectionChanged += OnPlateProcessesChanged;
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

            _name = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>启动流程。运行开始时跑一次。</summary>
    public PlateProcess Startup { get; }

    /// <summary>收尾流程。运行结束时跑一次。</summary>
    public PlateProcess Shutdown { get; }

    /// <summary>普通板流程。流程页中间那些列。</summary>
    public ObservableCollection<PlateProcess> PlateProcesses { get; } = new();

    public event EventHandler? Changed;

    /// <summary>按 Id 找一条板流程。启动/收尾也能找到。</summary>
    public PlateProcess? Find(Guid id)
    {
        if (Startup.Id == id)
        {
            return Startup;
        }

        if (Shutdown.Id == id)
        {
            return Shutdown;
        }

        return PlateProcesses.FirstOrDefault(p => p.Id == id);
    }

    /// <summary>
    /// 生成一个不重复的列名。
    /// </summary>
    /// <remarks>
    /// 和台面上的实例名一样：重名不破坏任何引用（引用一律走 Id），
    /// 但会让人分不清哪列是哪列。
    /// </remarks>
    public string SuggestPlateProcessName(string baseName)
    {
        if (PlateProcesses.All(p => p.Name != baseName))
        {
            return baseName;
        }

        for (var n = 2; ; n++)
        {
            var candidate = $"{baseName} {n}";
            if (PlateProcesses.All(p => p.Name != candidate))
            {
                return candidate;
            }
        }
    }

    private void OnPlateProcessesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var process in PlateProcesses)
            {
                process.Changed -= OnChildChanged;
                process.Changed += OnChildChanged;
            }
        }
        else
        {
            foreach (PlateProcess process in e.OldItems ?? Array.Empty<object>())
            {
                process.Changed -= OnChildChanged;
            }

            foreach (PlateProcess process in e.NewItems ?? Array.Empty<object>())
            {
                process.Changed += OnChildChanged;
            }
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void OnChildChanged(object? sender, EventArgs e) => Changed?.Invoke(this, EventArgs.Empty);
}
