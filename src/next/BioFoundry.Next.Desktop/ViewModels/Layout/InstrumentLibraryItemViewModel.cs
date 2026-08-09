using System.Windows.Input;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>仪器库里的一个型号条目。</summary>
public sealed class InstrumentLibraryItemViewModel
{
    public InstrumentLibraryItemViewModel(InstrumentDefinition definition, ICommand placeCommand)
    {
        Definition = definition;
        PlaceCommand = placeCommand;
    }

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
