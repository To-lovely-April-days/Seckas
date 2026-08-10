using System.Collections.ObjectModel;
using Avalonia.Media;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Batch;

/// <summary>批次下拉里的一项。</summary>
public sealed class BatchPickViewModel
{
    public BatchPickViewModel(Guid id, string name)
    {
        Id = id;
        DisplayName = name;
    }

    public Guid Id { get; }

    public string DisplayName { get; }
}

/// <summary>
/// 每组位子的色标。
/// </summary>
/// <remarks>
/// 原型里反应块 A 是棕的、加热搅拌块 B 是红的：<b>颜色是用来认设备的</b>，
/// 位号只有两个字符（A-01 / B-B1），一屏十几行时靠字认设备很费劲，
/// 靠颜色一眼就分开。
///
/// 按台面上的摆放顺序取色，不按设备型号——同型号的两台反应块摆在一起时，
/// 按型号取色会让它们同色，而那正是最需要分开的两台。
/// </remarks>
public static class ZoneAccents
{
    private static readonly IBrush[] Palette =
    [
        new SolidColorBrush(Color.FromRgb(0x8a, 0x5a, 0x3b)),
        new SolidColorBrush(Color.FromRgb(0xc0, 0x39, 0x2b)),
        new SolidColorBrush(Color.FromRgb(0x2f, 0x8f, 0x49)),
        new SolidColorBrush(Color.FromRgb(0x1a, 0x91, 0xd6)),
        new SolidColorBrush(Color.FromRgb(0x8e, 0x44, 0xad)),
        new SolidColorBrush(Color.FromRgb(0xd9, 0xa4, 0x41))
    ];

    public static IBrush For(int index) => Palette[Math.Abs(index) % Palette.Length];
}

/// <summary>目标位树里的一组——通常是一台设备上的一组位。</summary>
public sealed class ZoneGroupViewModel
{
    public ZoneGroupViewModel(string title, int count, int order)
    {
        Title = title;
        Count = count;
        Accent = ZoneAccents.For(order);
    }

    public string Title { get; }

    public int Count { get; }

    /// <summary>这一组的色标。位子和矩阵行上的小方块用它。</summary>
    public IBrush Accent { get; }

    public ObservableCollection<ZoneItemViewModel> Zones { get; } = new();
}

/// <summary>
/// 目标位树里的一个位子。
/// </summary>
/// <remarks>
/// 勾选直接写回批次的目标位表，不另存一份"界面上勾了哪些"。
/// 两份状态就有两处可能不一致，而不一致的那一刻界面显示的是勾上的，
/// 真正跑的是另一份——这种错跑起来才看得出来。
/// </remarks>
public sealed class ZoneItemViewModel : ObservableObject
{
    private readonly Action<bool> _toggle;

    private bool _chosen;

    public ZoneItemViewModel(
        Guid instrumentId,
        string groupId,
        string address,
        string label,
        IBrush accent,
        bool chosen,
        Action<bool> toggle)
    {
        InstrumentId = instrumentId;
        GroupId = groupId;
        Address = address;
        Label = label;
        Accent = accent;

        _chosen = chosen;
        _toggle = toggle;
    }

    public IBrush Accent { get; }

    public Guid InstrumentId { get; }

    public string GroupId { get; }

    public string Address { get; }

    /// <summary>位子自己的说法。多数时候就是位号。</summary>
    public string Label { get; }

    /// <summary>
    /// 行尾那一小行灰字。没勾的写「未启用」——
    /// 只靠勾选框的明暗区分，扫一眼十几行时分不出来。
    /// </summary>
    public string Tag => IsChosen ? Label : "未启用";

    public bool IsChosen
    {
        get => _chosen;
        set
        {
            if (Set(ref _chosen, value))
            {
                RaisePropertyChanged(nameof(Tag));
                _toggle(value);
            }
        }
    }
}

/// <summary>
/// 「共享设备占用」卡里的一行。
/// </summary>
/// <remarks>
/// <b>名字从用到它的动词反推，不做 id → 中文的对照表。</b>
/// 能力是开放字符串——驱动可以声明我们从没听说过的能力，
/// 而一张写死的对照表等于把白名单从后门放回来。反推不出来就显示 id 本身，
/// 那正是插件声明的能力该有的样子。
/// </remarks>
public sealed class CapabilityLoadViewModel
{
    public CapabilityLoadViewModel(
        string capabilityId, string label, int steps, int capacity, double utilisation)
    {
        CapabilityId = capabilityId;
        Label = label;
        Steps = steps;
        Capacity = capacity;
        Percent = Math.Round(utilisation * 100);
    }

    public string CapabilityId { get; }

    public string Label { get; }

    public int Steps { get; }

    /// <summary>台面上这项能力能同时干几件。</summary>
    public int Capacity { get; }

    /// <summary>0~100。进度条和右边那个数都用它。</summary>
    public double Percent { get; }

    public string PercentText => $"{Percent:F0}%";

    /// <summary>吃紧。八成以上就该提醒——再往上，任何一点意外都会顶到天花板。</summary>
    public bool IsHot => Percent >= 80;

    public string Hint => $"{Steps} 步压在这一项上，台面上能同时干 {Capacity} 件";
}

/// <summary>「物料总需求」卡里的一行。</summary>
public sealed class MaterialDemandViewModel
{
    public MaterialDemandViewModel(string material, string amount, string unit, int steps)
    {
        Material = material;
        Amount = amount;
        Unit = unit;
        Steps = steps;
    }

    public string Material { get; }

    public string Amount { get; }

    public string Unit { get; }

    public int Steps { get; }

    public string Hint => $"来自 {Steps} 步";
}

/// <summary>
/// 矩阵的一列 = 配方里一个「批次可覆盖」的变量。
/// </summary>
/// <remarks>
/// 列宽按有没有候选值分两档：选项类要放得下下拉的箭头，
/// 纯数值窄一点，一屏能多看几列。判据那种长文本不会出现在这里——
/// 变量是值，不是判据。
/// </remarks>
public sealed class BatchColumnViewModel
{
    public BatchColumnViewModel(string key, string title, string? unit, IReadOnlyList<string> choices)
    {
        Key = key;
        Title = title;
        Unit = unit;
        Choices = choices;
    }

    public string Key { get; }

    public string Title { get; }

    public string? Unit { get; }

    public bool HasUnit => !string.IsNullOrWhiteSpace(Unit);

    public IReadOnlyList<string> Choices { get; }

    public bool IsChoice => Choices.Count > 0;

    public double Width => IsChoice ? 150 : 104;
}

/// <summary>矩阵的一行 = 一个目标反应位。</summary>
public sealed class BatchRowViewModel : ObservableObject
{
    private bool _selected;

    public BatchRowViewModel(int index, Guid targetId, string address, string label, IBrush accent)
    {
        Index = index;
        TargetId = targetId;
        Address = address;
        Label = label;
        Accent = accent;
    }

    /// <summary>和左边那棵树上同一个位子同色。两边靠颜色对得上。</summary>
    public IBrush Accent { get; }

    public int Index { get; }

    /// <summary>对应的目标位。每行单独填的值按它索引，不按行号。</summary>
    public Guid TargetId { get; }

    public string Address { get; }

    /// <summary>设备实例名。同一个位号在两台设备上都有，只显示位号会指错地方。</summary>
    public string Label { get; }

    public string Position => string.IsNullOrWhiteSpace(Label) ? Address : $"{Label} {Address}";

    public bool IsSelected
    {
        get => _selected;
        set => Set(ref _selected, value);
    }

    public ObservableCollection<BatchCellViewModel> Cells { get; } = new();
}

/// <summary>
/// 矩阵里的一格。
/// </summary>
/// <remarks>
/// <b>空着不等于没有值，等于"跟着全批走"。</b>所以空格上显示的是全批统一的
/// 那个值（作为水印），而不是一片空白：一片空白会让人以为这一位漏填了，
/// 于是照着旁边的值挨个补一遍——补完之后这些位就再也不跟着全批变了，
/// 而他并不知道自己做了这件事。
///
/// 清空则是"退回跟着全批走"，模型那边会把这一项删掉而不是存一个空串。
/// </remarks>
public sealed class BatchCellViewModel : ObservableObject
{
    private readonly Func<string> _read;
    private readonly Action<string> _write;
    private readonly Func<bool> _canEdit;

    public BatchCellViewModel(
        BatchColumnViewModel column,
        string sharedValue,
        Func<string> read,
        Action<string> write,
        Func<bool> canEdit)
    {
        Column = column;
        SharedValue = sharedValue;

        _read = read;
        _write = write;
        _canEdit = canEdit;
    }

    public BatchColumnViewModel Column { get; }

    /// <summary>全批统一的那个值。空格子上当水印显示。</summary>
    public string SharedValue { get; }

    public bool IsChoice => Column.IsChoice;

    public bool IsFreeText => !Column.IsChoice;

    public IReadOnlyList<string> Choices => Column.Choices;

    public bool IsEditable => _canEdit();

    /// <summary>这一位单独填过。界面上标一下——否则看不出哪些是跟着全批走的。</summary>
    public bool IsOverridden => !string.IsNullOrEmpty(_read());

    public string Value
    {
        get => _read();
        set
        {
            if (string.Equals(_read(), value, StringComparison.Ordinal))
            {
                return;
            }

            _write(value ?? string.Empty);

            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsOverridden));
        }
    }

    /// <summary>模型那边被别的路径改了，重新读一遍。</summary>
    public void Reload()
    {
        RaisePropertyChanged(nameof(Value));
        RaisePropertyChanged(nameof(IsOverridden));
        RaisePropertyChanged(nameof(IsEditable));
    }
}
