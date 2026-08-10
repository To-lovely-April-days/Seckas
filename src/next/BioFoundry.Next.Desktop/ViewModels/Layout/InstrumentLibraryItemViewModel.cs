using System.Windows.Input;
using Avalonia.Media.Imaging;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Services;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>仪器库里的一个型号条目。</summary>
public sealed class InstrumentLibraryItemViewModel
{
    public InstrumentLibraryItemViewModel(
        InstrumentDefinition definition, ICommand placeCommand, DeviceImageStore images)
    {
        Definition = definition;
        PlaceCommand = placeCommand;
        Photo = images.Thumbnail(definition.Id);
    }

    /// <summary>
    /// 设备照片。<c>null</c> 表示还没放图，界面回落到矢量图标。
    /// </summary>
    /// <remarks>
    /// 在构造时取一次，不做成每次求值的属性：这个列表会随分组折叠反复重建，
    /// 每次都去问一遍文件系统的话，滚动会卡。
    /// </remarks>
    public Bitmap? Photo { get; }

    /// <summary>有照片就不画矢量图标——两个叠着显示，透明处会透出下面那个。</summary>
    public bool HasPhoto => Photo is not null;

    public InstrumentDefinition Definition { get; }

    public string Vendor => Definition.Vendor;

    public string Model => Definition.Model;

    public string ShapeKey => Definition.ShapeKey;

    public string CategoryKey => Definition.Category.ToString();

    public string FootprintText =>
        $"{Definition.WidthInMillimeters:0} × {Definition.DepthInMillimeters:0} mm";

    /// <summary>尺寸未核实时，提示里要说清楚。</summary>
    public string ToolTipText => Definition.DimensionsVerified
        ? $"{Definition.DisplayName}\n占地 {FootprintText}"
        : $"{Definition.DisplayName}\n占地 {FootprintText}（估算值，未按厂商规格核实）";

    /// <summary>点击放置到台面。拖拽放置留到下一步。</summary>
    public ICommand PlaceCommand { get; }
}
