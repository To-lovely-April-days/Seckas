
// Type: Sagian.Controls.LegendControl




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class LegendControl : ControlBase
  {
    private IContainer components;
    private LegendItemCollection _Items;
    private LegendItemTextAlign _ItemTextAlign = LegendItemTextAlign.Right;
    private LegendItemLayout _LayoutType = LegendItemLayout.Vertical;
    private bool _ShowItemText = true;
    private ToolTipManager toolTipManager1;
    private Size _ItemMargin = new Size(4, 4);
    private int _InternalMargin = 8;
    private Size _IconSize = new Size(32, 32);
    private ImageList _ImageList = (ImageList) null;
    private AlphaImageList _AlphaImageList = (AlphaImageList) null;
    private LegendItem lastTooltipItem = (LegendItem) null;

    public LegendControl()
    {
      this.InitializeComponent();
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.UserMouse | ControlStyles.AllPaintingInWmPaint, true);
      this._Items = new LegendItemCollection(this);
      this.toolTipManager1.SetToolTip((Control) this, "No information available.");
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      this.toolTipManager1 = new ToolTipManager(this.components);
      this.toolTipManager1.DropShadows = true;
      this.toolTipManager1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.toolTipManager1.InitialDelay = 250;
      this.toolTipManager1.Style = ToolTipStyle.Standard;
      this.toolTipManager1.ToolTip += new ToolTipEventHandler(this.toolTipManager1_ToolTip);
      this.Size = new Size(216, 184);
    }

    public event PaintLegendItemEventHandler PaintLegendItem;

    public event PaintLegendItemEventHandler PaintIcon;

    public event PaintLegendItemEventHandler PaintText;

    public event LegendItemBrushEventHandler LegendItemBrush;

    protected internal virtual void OnPaintLegendItem(PaintLegendItemEventArgs args)
    {
      if (this.PaintLegendItem == null)
        return;
      this.PaintLegendItem((object) this, args);
    }

    protected internal virtual void OnPaintIcon(PaintLegendItemEventArgs args)
    {
      if (this.PaintIcon == null)
        return;
      this.PaintIcon((object) this, args);
    }

    protected internal virtual void OnPaintText(PaintLegendItemEventArgs args)
    {
      if (this.PaintText == null)
        return;
      this.PaintText((object) this, args);
    }

    protected internal virtual void OnLegendItemBrush(LegendItemBrushEventArgs args)
    {
      if (this.LegendItemBrush == null)
        return;
      this.LegendItemBrush((object) this, args);
    }

    [Editor(typeof (LegendItemUIEditor), typeof (UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public LegendItemCollection Items => this._Items;

    [DefaultValue(LegendItemTextAlign.Right)]
    public LegendItemTextAlign ItemTextAlign
    {
      get => this._ItemTextAlign;
      set
      {
        this._ItemTextAlign = value;
        this.Invalidate();
      }
    }

    [DefaultValue(LegendItemLayout.Vertical)]
    public LegendItemLayout LayoutType
    {
      get => this._LayoutType;
      set
      {
        this._LayoutType = value;
        this.Invalidate();
      }
    }

    [DefaultValue(true)]
    public bool ShowItemText
    {
      get => this._ShowItemText;
      set
      {
        this._ShowItemText = value;
        this.Invalidate();
      }
    }

    public Size ItemMargin
    {
      get => this._ItemMargin;
      set
      {
        this._ItemMargin = value;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeItemMargin() => this.ItemMargin.Width != 4 || this.ItemMargin.Height != 4;

    [DefaultValue(8)]
    public int InternalMargin
    {
      get => this._InternalMargin;
      set
      {
        this._InternalMargin = value;
        this.Invalidate();
      }
    }

    public Size IconSize
    {
      get => this._IconSize;
      set
      {
        this._IconSize = value;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeIconSize() => this.IconSize.Width != 32 || this.IconSize.Height != 32;

    public ImageList ImageList
    {
      get => this._ImageList;
      set
      {
        this._ImageList = value;
        this.Invalidate();
      }
    }

    public AlphaImageList AlphaImageList
    {
      get => this._AlphaImageList;
      set
      {
        this._AlphaImageList = value;
        this.Invalidate();
      }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      base.OnPaint(e);
      this.DoPainting(e);
    }

    protected virtual void DoPainting(PaintEventArgs e)
    {
      Point location = new Point(0, 0);
      foreach (LegendItem legendItem in (CollectionBase) this.Items)
      {
        if (legendItem.Visible)
        {
          Size size = legendItem.GetSize();
          Rectangle bounds = new Rectangle(location, size);
          PaintLegendItemEventArgs args = new PaintLegendItemEventArgs(legendItem, bounds, e.Graphics);
          legendItem.OnPaint(args);
          location = this.LayoutType != LegendItemLayout.Vertical ? new Point(location.X + size.Width, location.Y) : new Point(location.X, location.Y + size.Height);
        }
      }
    }

    public virtual LegendItem HitTest(Point hitLocation, out LegendItemHitTest hitTest)
    {
      hitTest = LegendItemHitTest.Nowhere;
      Point point = new Point(0, 0);
      foreach (LegendItem legendItem in (CollectionBase) this.Items)
      {
        Size size = legendItem.GetSize();
        Rectangle rect = new Rectangle(point, size);
        if (rect.Contains(hitLocation))
        {
          hitTest = legendItem.HitTest(rect, point);
          return legendItem;
        }
        point = this.LayoutType != LegendItemLayout.Vertical ? new Point(point.X + size.Width, point.Y) : new Point(point.X, point.Y + size.Height);
      }
      return (LegendItem) null;
    }

    public LegendItem HitTest(Point hitLocation) => this.HitTest(hitLocation, out LegendItemHitTest _);

    protected override void OnMouseMove(MouseEventArgs e)
    {
      LegendItem legendItem = this.HitTest(this.PointToClient(Control.MousePosition));
      if (legendItem != this.lastTooltipItem && legendItem != null)
      {
        this.toolTipManager1.Active = false;
        this.toolTipManager1.SetToolTip((Control) this, legendItem.Tooltip);
        this.toolTipManager1.Active = true;
        this.lastTooltipItem = legendItem;
      }
      base.OnMouseMove(e);
    }

    private void toolTipManager1_ToolTip(object sender, ToolTipEventArgs e)
    {
      e.ToolTip = string.Empty;
      e.ShowAtCursor = true;
      LegendItem legendItem = this.HitTest(this.PointToClient(Control.MousePosition));
      if (legendItem != null)
        e.ToolTip = legendItem.Tooltip;
      this.lastTooltipItem = legendItem;
    }
  }
}
