using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>仪器库里的一组。可折叠。</summary>
/// <remarks>
/// 原型的 <c>.gbar</c> + <c>.libg</c>：一条分组栏，下面三列网格。
///
/// <b>不平铺成一长列。</b>十几台设备平铺就是十几屏滚动，
/// 而人找设备时脑子里想的是"我要一个加料的"，不是"它在第几个"。
/// 分组让"我要的那类在哪"这个问题一眼有答案。
/// </remarks>
public sealed class InstrumentLibraryGroupViewModel : ObservableObject
{
    private bool _isExpanded = true;

    public InstrumentLibraryGroupViewModel(string displayName, string categoryKey)
    {
        DisplayName = displayName;
        CategoryKey = categoryKey;

        ToggleCommand = new RelayCommand(() => IsExpanded = !IsExpanded);
    }

    public string DisplayName { get; }

    /// <summary>取色用的类别键，界面拼成 <c>Category.{0}</c>。取组里第一类。</summary>
    public string CategoryKey { get; }

    public ObservableCollection<InstrumentLibraryItemViewModel> Items { get; } = new();

    public int Count => Items.Count;

    public RelayCommand ToggleCommand { get; }

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (Set(ref _isExpanded, value))
            {
                RaisePropertyChanged(nameof(CaretGlyph));
            }
        }
    }

    /// <summary>
    /// 折叠三角。
    /// </summary>
    /// <remarks>
    /// 直接换字形，不用 <c>RotateTransform</c>。旋转变换在 Avalonia 里要占一层
    /// <c>LayoutTransformControl</c> 才不会影响布局，为一个三角搭那一层不值当。
    /// </remarks>
    public string CaretGlyph => _isExpanded ? "▾" : "▸";
}

/// <summary>
/// 仪器库的分组方式。
/// </summary>
/// <remarks>
/// <b>按功能分组，不按 <see cref="InstrumentCategory"/> 一对一分。</b>
/// 类别有十五个值，而内置目录只有十六台设备——一对一分出来是十五个只有一台的组，
/// 分组就失去了意义。
///
/// 分组是<b>纯显示</b>的事，所以放在界面层。类别本身从第三刀起也已经只用于显示，
/// 这里再聚合一层不会把任何判断逻辑带进来。
/// </remarks>
public static class InstrumentLibraryGroups
{
    private static readonly (string Name, InstrumentCategory[] Categories)[] GroupPlan =
    [
        ("反应与温控", [InstrumentCategory.Reactor, InstrumentCategory.Thermal]),
        ("加料与转移", [InstrumentCategory.Dosing, InstrumentCategory.LiquidTransfer]),
        ("计量与分析", [InstrumentCategory.Balance, InstrumentCategory.Analytical]),
        ("分离与纯化", [InstrumentCategory.Filtration, InstrumentCategory.Evaporation]),
        ("流动化学", [InstrumentCategory.FlowPump, InstrumentCategory.FlowReactor,
                      InstrumentCategory.BackPressure, InstrumentCategory.Valve]),
        ("存储与搬运", [InstrumentCategory.Storage, InstrumentCategory.Robot]),
        ("其他", [InstrumentCategory.Misc])
    ];

    /// <summary>
    /// 把条目分进组。
    /// </summary>
    /// <remarks>
    /// 空组不返回——一个永远空着的分组栏只会让人以为那类设备加载失败了。
    /// 驱动带来的陌生类别会落进「其他」，不会凭空消失。
    /// </remarks>
    public static IReadOnlyList<InstrumentLibraryGroupViewModel> Build(
        IEnumerable<InstrumentLibraryItemViewModel> items)
    {
        var groups = new List<InstrumentLibraryGroupViewModel>();
        var placed = new HashSet<string>(StringComparer.Ordinal);
        var all = items.ToList();

        foreach (var (name, categories) in GroupPlan)
        {
            var group = new InstrumentLibraryGroupViewModel(name, categories[0].ToString());

            foreach (var item in all.Where(i => categories.Contains(i.Definition.Category)))
            {
                group.Items.Add(item);
                placed.Add(item.Definition.Id);
            }

            if (group.Items.Count > 0)
            {
                groups.Add(group);
            }
        }

        // 没被上面任何一组认领的（新驱动带来的类别）统一收进「其他」。
        // 悄悄丢掉的话，用户会看到仪器库里缺了刚装好的设备，而且没有任何线索。
        var rest = all.Where(i => !placed.Contains(i.Definition.Id)).ToList();
        if (rest.Count > 0)
        {
            var misc = groups.FirstOrDefault(g => g.DisplayName == "其他")
                       ?? new InstrumentLibraryGroupViewModel("其他", InstrumentCategory.Misc.ToString());

            if (!groups.Contains(misc))
            {
                groups.Add(misc);
            }

            foreach (var item in rest)
            {
                misc.Items.Add(item);
            }
        }

        return groups;
    }
}
