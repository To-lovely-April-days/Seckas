
// Type: Sagian.Controls.AutoDragEventArgs




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class AutoDragEventArgs : ControlEventArgs
  {
    private Point position;
    private object _Data;
    private DragDropEffects _AllowedEffects;
    private Image _DragImage = (Image) null;
    private int _DragImageIndex = -1;
    private Point _HotSpot = Point.Empty;
    internal DragDropEffects _ResultingEffect = DragDropEffects.None;

    public int X => this.position.X;

    public int Y => this.position.Y;

    public Image DragImage
    {
      get => this._DragImage;
      set => this._DragImage = value;
    }

    public int DragImageIndex
    {
      get => this._DragImageIndex;
      set => this._DragImageIndex = value;
    }

    public Point HotSpot
    {
      get => this._HotSpot;
      set => this._HotSpot = value;
    }

    [Description("The data to drag.")]
    public object Data
    {
      get => this._Data;
      set => this._Data = value;
    }

    [Description("The allowed drag effects.")]
    public DragDropEffects AllowedEffects
    {
      get => this._AllowedEffects;
      set => this._AllowedEffects = value;
    }

    public DragDropEffects ResultingEffect => this._ResultingEffect;

    public AutoDragEventArgs(Control control, Point startPoint)
      : base(control)
    {
      this.position = startPoint;
      this._Data = (object) null;
      this._AllowedEffects = DragDropEffects.Move;
    }
  }
}
