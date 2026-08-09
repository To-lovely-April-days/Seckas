namespace BioFoundry.Next.Desktop.Mvvm;

/// <summary>
/// 撤销 / 重做。
/// </summary>
/// <remarks>
/// <b>这不是锦上添花的功能。</b>整个产品要解决的是"客户的工程师不敢自己改"，
/// 而人敢不敢动手，很大程度上取决于改错了能不能退回来。
/// 没有撤销的编辑器，用户会先复制一份再动手——那正是我们想消掉的那种谨慎。
///
/// 每一步编辑登记一对互逆的动作。<b>不做基于反射的通用撤销</b>：
/// 那套东西看起来省事，代价是任何一个新加的字段都可能撤不干净，
/// 而"撤了一半"比不能撤糟得多。
///
/// 连续改同一个格子会合并成一条：不合并的话，打一个「80」要按三次撤销。
/// 合并的边界是<b>选中项变了</b>（<see cref="Break"/>）——
/// 换一步去编，就是一次新的编辑。
/// </remarks>
public sealed class EditStack
{
    private sealed record Entry(string Label, Action Undo, Action Redo, string? CoalesceKey);

    private readonly List<Entry> _done = new();
    private readonly List<Entry> _undone = new();

    private bool _suspended;

    public bool CanUndo => _done.Count > 0;

    public bool CanRedo => _undone.Count > 0;

    /// <summary>下一次撤销会撤掉什么。界面放进提示里，让人按之前就知道会退回什么。</summary>
    public string? UndoLabel => _done.Count > 0 ? _done[^1].Label : null;

    public string? RedoLabel => _undone.Count > 0 ? _undone[^1].Label : null;

    public event EventHandler? Changed;

    /// <summary>
    /// 登记一步编辑。<b>调用方负责已经把改动做完了</b>，这里只记怎么退回去。
    /// </summary>
    /// <param name="coalesceKey">
    /// 同一个键且紧挨着上一条时合并。连续敲字用得上；结构性改动传 null。
    /// </param>
    public void Push(string label, Action undo, Action redo, string? coalesceKey = null)
    {
        if (_suspended)
        {
            return;
        }

        // 新的编辑一旦发生，原来那条重做的分支就不存在了。
        // 留着它会让"撤销三步、改一处、再重做"重放出一段和现状无关的历史。
        _undone.Clear();

        if (coalesceKey is not null
            && _done.Count > 0
            && _done[^1].CoalesceKey == coalesceKey)
        {
            // 合并：撤销退回**最早**那一次的状态，重做走到最新一次。
            var first = _done[^1];
            _done[^1] = new Entry(label, first.Undo, redo, coalesceKey);
            Changed?.Invoke(this, EventArgs.Empty);
            return;
        }

        _done.Add(new Entry(label, undo, redo, coalesceKey));
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>断开合并。选中项一变就调——换一步去编，就是一次新的编辑。</summary>
    public void Break()
    {
        if (_done.Count > 0 && _done[^1].CoalesceKey is not null)
        {
            _done[^1] = _done[^1] with { CoalesceKey = null };
        }
    }

    public void Undo()
    {
        if (_done.Count == 0)
        {
            return;
        }

        var entry = _done[^1];
        _done.RemoveAt(_done.Count - 1);

        Run(entry.Undo);

        _undone.Add(entry);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Redo()
    {
        if (_undone.Count == 0)
        {
            return;
        }

        var entry = _undone[^1];
        _undone.RemoveAt(_undone.Count - 1);

        Run(entry.Redo);

        _done.Add(entry with { CoalesceKey = null });
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>换了配方就清空。跨配方撤销退回去的是另一份配方的状态，那是错的。</summary>
    public void Clear()
    {
        _done.Clear();
        _undone.Clear();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 执行撤销/重做期间不再登记新条目。
    /// </summary>
    /// <remarks>
    /// 撤销动作本身会触发模型变更，而模型变更的处理器又会调 <see cref="Push"/>——
    /// 不挡住的话，撤一次就往栈里压一条新的，永远撤不完。
    /// </remarks>
    private void Run(Action action)
    {
        _suspended = true;
        try
        {
            action();
        }
        finally
        {
            _suspended = false;
        }
    }
}
