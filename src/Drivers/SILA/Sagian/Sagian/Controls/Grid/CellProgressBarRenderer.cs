
// Type: Sagian.Controls.Grid.CellProgressBarRenderer




using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellProgressBarRenderer : CellRenderer
  {
    private ThemedProgressRenderer ThemedRenderer;
    private bool _ShowProgressPercent = false;
    private CellProgressBarAlignment _Alignment = CellProgressBarAlignment.Center;
    private int _ProgressBarHeight = 10;
    private Color _ProgressColor1 = Color.DarkBlue;
    private Color _ProgressColor2 = Color.Blue;
    private bool _Themed = true;
    private int _Margin = 2;

    public CellProgressBarRenderer()
    {
    }

    public CellProgressBarRenderer(CellProgressBarAlignment alignment) => this._Alignment = alignment;

    public CellProgressBarRenderer(CellProgressBarAlignment alignment, bool themed)
    {
      this._Alignment = alignment;
      this._Themed = themed;
    }

    public CellProgressBarRenderer(
      CellProgressBarAlignment alignment,
      bool themed,
      bool showPercentText)
    {
      this._Alignment = alignment;
      this._Themed = themed;
      this._ShowProgressPercent = showPercentText;
    }

    protected override void OnAssignedOwner()
    {
      base.OnAssignedOwner();
      if (!ThemedControlRenderer.OperatingSystemSupportsThemes)
        return;
      this.ThemedRenderer = new ThemedProgressRenderer((Control) this.Owner);
    }

    public override CellRendererData CreateCellData(Cell cell) => (CellRendererData) new CellProgressBarData(cell);

    public CellProgressBarRenderer Default => new CellProgressBarRenderer();

    [DefaultValue(false)]
    public bool ShowProgressPercent
    {
      get => this._ShowProgressPercent;
      set
      {
        if (this._ShowProgressPercent == value)
          return;
        this._ShowProgressPercent = value;
        this.ContentsChanged();
      }
    }

    [DefaultValue(CellProgressBarAlignment.Center)]
    public CellProgressBarAlignment Alignment
    {
      get => this._Alignment;
      set
      {
        if (this._Alignment == value)
          return;
        this._Alignment = value;
        this.ContentsChanged();
      }
    }

    [DefaultValue(10)]
    public int ProgressBarHeight
    {
      get => this._ProgressBarHeight;
      set
      {
        if (this._ProgressBarHeight == value)
          return;
        this._ProgressBarHeight = value;
        this.ContentsChanged();
      }
    }

    public Color ProgressColor1
    {
      get => this._ProgressColor1;
      set
      {
        this._ProgressColor1 = value;
        this.ContentsChanged();
      }
    }

    public Color ProgressColor2
    {
      get => this._ProgressColor2;
      set
      {
        this._ProgressColor2 = value;
        this.ContentsChanged();
      }
    }

    [DefaultValue(true)]
    public bool Themed
    {
      get => this._Themed;
      set
      {
        if (this._Themed == value)
          return;
        this._Themed = value;
        this.ContentsChanged();
      }
    }

    [DefaultValue(2)]
    public int Margin
    {
      get => this._Margin;
      set
      {
        if (this._Margin == value)
          return;
        this._Margin = value;
        this.ContentsChanged();
      }
    }

    public override bool AllowInPlaceEdit(Cell cell) => false;

    public override bool CanDelete(Cell cell) => false;

    public override bool CanPaste(Cell cell) => false;

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }

    public override void RenderCellExtras(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      base.RenderCellExtras(view, cell, graphics, destination, hasFocus);
      string text = string.Format("{0}%", (object) Math.Round(((CellProgressBarData) cell.RendererData).Percent * 100.0));
      SizeF progressPercentTextSize = this.GetProgressPercentTextSize(graphics, cell);
      Rectangle barRect = this.GetBarRect(graphics, cell, destination);
      if (barRect == Rectangle.Empty)
        return;
      this.DrawProgressBar(graphics, cell, barRect);
      if (!this.ShowProgressPercent)
        return;
      Rectangle layoutRect = new Rectangle(destination.X + destination.Width - (int) progressPercentTextSize.Width, barRect.Y + barRect.Height / 2 - (int) progressPercentTextSize.Height / 2, (int) progressPercentTextSize.Width, (int) progressPercentTextSize.Height);
      using (Brush brush = (Brush) new SolidBrush(cell.TextColor))
      {
        using (StringFormat format = new StringFormat(StringFormat.GenericTypographic))
        {
          format.Alignment = StringAlignment.Far;
          this.DrawString(cell, text, graphics, cell.Font, brush, layoutRect, format);
        }
      }
    }

    protected SizeF GetProgressPercentTextSize(Graphics graphics, Cell cell)
    {
      SizeF progressPercentTextSize = new SizeF(0.0f, 0.0f);
      if (this.ShowProgressPercent)
      {
        progressPercentTextSize = graphics.MeasureString("100%", cell.Font);
        progressPercentTextSize = new SizeF(progressPercentTextSize.Width + (float) this.Margin, progressPercentTextSize.Height);
      }
      return progressPercentTextSize;
    }

    protected Rectangle GetBarRect(Graphics graphics, Cell cell, Rectangle destination)
    {
      SizeF progressPercentTextSize = this.GetProgressPercentTextSize(graphics, cell);
      int x = destination.X + this.Margin;
      int width = destination.Width - this.Margin * 2 - (int) progressPercentTextSize.Width;
      int y = destination.Y + this.Margin;
      int height = Math.Min(this.ProgressBarHeight, destination.Height - this.Margin * 2);
      if (height < 0 || width < 0)
        return Rectangle.Empty;
      switch (this.Alignment)
      {
        case CellProgressBarAlignment.Center:
          y = destination.Y + destination.Height / 2 - this.ProgressBarHeight / 2;
          break;
        case CellProgressBarAlignment.Fill:
          height = destination.Height - this.Margin * 2;
          break;
        case CellProgressBarAlignment.Bottom:
          y = destination.Bottom - this.Margin - this.ProgressBarHeight;
          break;
      }
      return new Rectangle(x, y, width, height);
    }

    protected void DrawProgressBar(Graphics g, Cell cell, Rectangle destination)
    {
      double percent = ((CellProgressBarData) cell.RendererData).Percent;
      int width = (int) Math.Round((double) destination.Width * percent);
      Rectangle rect = new Rectangle(destination.X, destination.Y, width, destination.Height);
      if (this.Themed && this.ThemedRenderer != null && this.ThemedRenderer.ThemeIsOpen)
      {
        rect.Inflate(-1, -1);
        if (cell.Enabled)
        {
          this.ThemedRenderer.DrawProgressBar(g, destination, ThemedProgressRenderer.Style.Normal);
          this.ThemedRenderer.DrawProgressChunk(g, rect, ThemedProgressRenderer.Style.Normal);
        }
        else
        {
          this.ThemedRenderer.DrawProgressBar(g, destination, ThemedProgressRenderer.Style.Disabled);
          this.ThemedRenderer.DrawProgressChunk(g, rect, ThemedProgressRenderer.Style.Disabled);
        }
      }
      else
      {
        using (Brush brush = (Brush) new LinearGradientBrush(destination, this.ProgressColor1, this.ProgressColor2, LinearGradientMode.Horizontal))
          g.FillRectangle(brush, rect);
        ControlPaint.DrawBorder3D(g, destination, Border3DStyle.Sunken);
      }
    }

    public override void RenderCellText(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      Rectangle barRect = this.GetBarRect(graphics, cell, destination);
      switch (this.Alignment)
      {
        case CellProgressBarAlignment.Center:
          destination = cell.VerticalAlignment != CellVerticalAlignment.Bottom ? Rectangle.FromLTRB(destination.X, destination.Top, destination.Right, barRect.Top - this.Margin) : Rectangle.FromLTRB(destination.X, barRect.Bottom, destination.Right, destination.Bottom);
          break;
        case CellProgressBarAlignment.Fill:
          return;
        case CellProgressBarAlignment.Top:
          destination = Rectangle.FromLTRB(destination.X, barRect.Bottom, destination.Right, destination.Bottom);
          break;
        case CellProgressBarAlignment.Bottom:
          destination = Rectangle.FromLTRB(destination.X, destination.Y, destination.Right, barRect.Top - this.Margin);
          break;
      }
      base.RenderCellText(view, cell, graphics, destination, hasFocus);
    }
  }
}
