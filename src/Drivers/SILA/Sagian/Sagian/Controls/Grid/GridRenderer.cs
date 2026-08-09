
// Type: Sagian.Controls.Grid.GridRenderer




using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  public class GridRenderer
  {
    private Pen _FocusBorderPen = new Pen(Brushes.Black, 3f);
    private Pen _InactiveFocusBorderPen = new Pen(Brushes.Gray, 3f);
    private Color _SelectionColor = Color.FromArgb(64, 49, 106, 197);
    private Color _ResizeAnchorColor = Color.DarkBlue;
    private GridResizeType _ResizeType = GridResizeType.None;
    private ShowFocusStyle _ShowActiveCellFocusRectangle = ShowFocusStyle.Always;
    private Cell _ResizingCell;
    private int _ResizingOffset = 0;
    private bool _ExtendHeaderBackground = false;
    private Color _ResizeLineColor = Color.Blue;
    private DashStyle _ResizeLineDashStyle = DashStyle.DashDotDot;
    private float _ResizeLineWidth = 2f;
    private GridBase _Owner;

    [Browsable(false)]
    public Pen FocusBorderPen
    {
      get => this._FocusBorderPen;
      set
      {
        this._FocusBorderPen = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [Browsable(false)]
    public Pen InactiveFocusBorderPen
    {
      get => this._InactiveFocusBorderPen == null ? this.FocusBorderPen : this._InactiveFocusBorderPen;
      set
      {
        this._InactiveFocusBorderPen = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [Description("Specifies the selection color that is drawn overlaid on top of each selected cell.  It typically has an alpha component that is less than the maximum alpha.")]
    public Color SelectionColor
    {
      get => this._SelectionColor;
      set
      {
        if (!(this._SelectionColor != value))
          return;
        this._SelectionColor = value;
        this.Owner.InvalidateAllViews();
      }
    }

    protected bool ShouldSerializeSelectionColor() => this.SelectionColor != Color.FromArgb(64, 49, 106, 197);

    [Description("Specifies the color of the Resize Anchor line.  This is the fixed line that is drawn during a resize operation to denote where the current row or column boundary is located.")]
    public Color ResizeAnchorColor
    {
      get => this._ResizeAnchorColor;
      set => this._ResizeAnchorColor = value;
    }

    protected bool ShouldSerializeResizeAnchorColor() => this.ResizeAnchorColor != Color.DarkBlue;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public GridResizeType ResizeType
    {
      get => this._ResizeType;
      set
      {
        if (this._ResizeType == value)
          return;
        this._ResizeType = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [DefaultValue(ShowFocusStyle.Always)]
    [Description("Specifies when the focus rectangle (typically drawn as a black rectangle) is shown on the Active Cell.")]
    public ShowFocusStyle ShowActiveCellFocusRectangle
    {
      get => this._ShowActiveCellFocusRectangle;
      set
      {
        if (this._ShowActiveCellFocusRectangle == value)
          return;
        this._ShowActiveCellFocusRectangle = value;
        if (!(this.Core.ActiveCell != (Cell) null))
          return;
        this.Owner.InvalidateCellAndSurroundingArea(this.Core.ActiveCell);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public Cell ResizingCell
    {
      get => this._ResizingCell;
      set
      {
        if (!(this._ResizingCell != value))
          return;
        this._ResizingCell = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int ResizingOffset
    {
      get => this._ResizingOffset;
      set
      {
        if (this._ResizingOffset == value)
          return;
        this.Owner.InvalidateResizeLine();
        this._ResizingOffset = value;
        this.Owner.InvalidateResizeLine();
      }
    }

    [DefaultValue(false)]
    [Description("If set to true, the header background will be drawn even beyond the grid bottom and right boundaries.")]
    public bool ExtendHeaderBackground
    {
      get => this._ExtendHeaderBackground;
      set
      {
        this._ExtendHeaderBackground = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [Description("Specifies the resize line color.  The resize line is the line that is shown when the user resizes a row or column by clicking + dragging inbetween header cells.")]
    public Color ResizeLineColor
    {
      get => this._ResizeLineColor;
      set
      {
        if (!(this._ResizeLineColor != value))
          return;
        this._ResizeLineColor = value;
        this.Owner.InvalidateAllViews();
      }
    }

    protected bool ShouldSerializeResizeLineColor() => this.ResizeLineColor != Color.Blue;

    [Description("Specifies the resize line dash style.  The resize line is the line that is shown when the user resizes a row or column by clicking + dragging inbetween header cells.")]
    [DefaultValue(DashStyle.DashDotDot)]
    public DashStyle ResizeLineDashStyle
    {
      get => this._ResizeLineDashStyle;
      set
      {
        if (this._ResizeLineDashStyle == value)
          return;
        this._ResizeLineDashStyle = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [DefaultValue(2f)]
    [Description("Specifies how wide the resize line is.  The resize line is the line that is shown when the user resizes a row or column by clicking + dragging inbetween header cells.")]
    public float ResizeLineWidth
    {
      get => this._ResizeLineWidth;
      set
      {
        if ((double) this._ResizeLineWidth == (double) value)
          return;
        this._ResizeLineWidth = value;
        this.Owner.InvalidateAllViews();
      }
    }

    [Browsable(false)]
    public GridBase Owner => this._Owner;

    [Browsable(false)]
    public GridCore Core => this._Owner.Core;

    internal void SetOwner(GridBase value) => this._Owner = value;

    protected virtual Pen MakeResizeLinePen() => new Pen(this.ResizeLineColor, this.ResizeLineWidth)
    {
      DashStyle = this.ResizeLineDashStyle
    };

    public virtual bool ShouldShowActiveCellFocusRectangle(GridView view)
    {
      switch (this.ShowActiveCellFocusRectangle)
      {
        case ShowFocusStyle.Always:
          return true;
        case ShowFocusStyle.Never:
          return false;
        case ShowFocusStyle.WhenFocused:
          return view.Window.Focused;
        default:
          return true;
      }
    }

    public virtual bool DrawActiveCellAsSelected(GridView view)
    {
      switch (this.ShowActiveCellFocusRectangle)
      {
        case ShowFocusStyle.Always:
          return false;
        case ShowFocusStyle.Never:
          return true;
        case ShowFocusStyle.WhenFocused:
          return false;
        default:
          return true;
      }
    }

    public virtual void DrawFocusRectangle(
      GridView view,
      Graphics graphics,
      Point viewDrawingOffset,
      bool gridHasFocus)
    {
      if (!(this.Core.ActiveCell != (Cell) null) || !this.ShouldShowActiveCellFocusRectangle(view))
        return;
      Pen pen = gridHasFocus ? this.FocusBorderPen : this.InactiveFocusBorderPen;
      Rectangle rect = view.RelativeCellBounds(this.Core.ActiveCell);
      rect.Offset(viewDrawingOffset);
      graphics.DrawRectangle(pen, rect);
    }

    public virtual void DrawSelectionHighlight(
      GridView view,
      Graphics graphics,
      Point viewDrawingOffset,
      Cell cell)
    {
      using (SolidBrush solidBrush = new SolidBrush(this.SelectionColor))
      {
        Rectangle rect = view.RelativeCellBounds(cell);
        rect.Offset(viewDrawingOffset);
        graphics.FillRectangle((Brush) solidBrush, rect);
      }
    }

    public void DrawResizeAnchorLine(
      GridView view,
      Graphics graphics,
      Point viewDrawingOffset,
      Cell cell)
    {
      if (this.ResizeType == GridResizeType.Column)
      {
        if (cell.Column != this.ResizingCell.Column)
          return;
        Rectangle rectangle = view.RelativeCellBounds(cell);
        rectangle.Offset(viewDrawingOffset);
        this.DrawResizeAnchorLine(view, graphics, new Point(rectangle.Right, rectangle.Top), new Point(rectangle.Right, rectangle.Bottom));
      }
      else
      {
        if (this.ResizeType != GridResizeType.Row || cell.Row != this.ResizingCell.Row)
          return;
        Rectangle rectangle = view.RelativeCellBounds(cell);
        rectangle.Offset(viewDrawingOffset);
        this.DrawResizeAnchorLine(view, graphics, new Point(rectangle.Left, rectangle.Bottom), new Point(rectangle.Right, rectangle.Bottom));
      }
    }

    public virtual void DrawResizeAnchorLine(GridView view, Graphics graphics, Point p1, Point p2)
    {
      using (Pen pen = new Pen(this.ResizeAnchorColor, 2f))
        graphics.DrawLine(pen, p1, p2);
    }

    public Point ResizeLineStart(GridView view)
    {
      if (this.ResizeType == GridResizeType.Column)
        return new Point(view.RelativeCellBounds(this.ResizingCell).X + this.ResizingOffset, 0);
      return this.ResizeType == GridResizeType.Row ? new Point(0, view.RelativeCellBounds(this.ResizingCell).Y + this.ResizingOffset) : Point.Empty;
    }

    public Point ResizeLineEnd(GridView view)
    {
      if (this.ResizeType == GridResizeType.Column)
        return new Point(view.RelativeCellBounds(this.ResizingCell).X + this.ResizingOffset, view.Size.Height);
      if (this.ResizeType != GridResizeType.Row)
        return Point.Empty;
      Rectangle rectangle = view.RelativeCellBounds(this.ResizingCell);
      return new Point(view.Size.Width, rectangle.Y + this.ResizingOffset);
    }

    public virtual void DrawResizeLine(GridView view, Graphics graphics, Point viewDrawingOffset)
    {
      if (view.ViewType != GridViewType.Cells && view.ViewType != GridViewType.Custom)
        return;
      if (this.ResizeType == GridResizeType.Column)
      {
        Rectangle rectangle = view.RelativeCellBounds(this.ResizingCell);
        using (Pen pen = this.MakeResizeLinePen())
          graphics.DrawLine(pen, viewDrawingOffset.X + rectangle.X + this.ResizingOffset, viewDrawingOffset.Y, viewDrawingOffset.X + rectangle.X + this.ResizingOffset, viewDrawingOffset.Y + view.Size.Height);
      }
      else
      {
        if (this.ResizeType != GridResizeType.Row)
          return;
        Rectangle rectangle = view.RelativeCellBounds(this.ResizingCell);
        using (Pen pen = this.MakeResizeLinePen())
          graphics.DrawLine(pen, viewDrawingOffset.X, viewDrawingOffset.Y + rectangle.Y + this.ResizingOffset, viewDrawingOffset.X + view.Size.Width, viewDrawingOffset.Y + rectangle.Y + this.ResizingOffset);
      }
    }

    public virtual int MeasureTextWidth(string text, Font font)
    {
      using (Graphics graphics = this.Owner.CreateGraphics())
        return (int) graphics.MeasureString(text, font).Width;
    }

    public virtual int MeasureTextHeight(string text, Font font)
    {
      using (Graphics graphics = this.Owner.CreateGraphics())
        return (int) graphics.MeasureString(text, font).Height;
    }
  }
}
