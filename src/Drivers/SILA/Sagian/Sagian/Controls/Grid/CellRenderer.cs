
// Type: Sagian.Controls.Grid.CellRenderer




using Sagian.Diagnostics;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public abstract class CellRenderer : IDisposable
  {
    private GridBase _Owner;
    private Cell _EditingCell;
    public static ProfileTiming Timing = new ProfileTiming();

    public GridBase Owner => this._Owner;

    internal void SetOwner(GridBase owner)
    {
      if (owner == null || owner == this._Owner)
        return;
      this._Owner = owner;
      this.OnAssignedOwner();
    }

    public GridCore Core => this._Owner.Core;

    public Cell EditingCell => this._EditingCell;

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs args)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, args);
    }

    protected void ContentsChanged() => this.OnChanged(EventArgs.Empty);

    public virtual int GetOptimalCellWidth(Cell cell) => cell.FormattedText == "" ? 0 : this.Owner.GridRenderer.MeasureTextWidth(cell.FormattedText, cell.Font) + cell.TextMargin.Width;

    public virtual int GetOptimalCellHeight(Cell cell) => cell.FormattedText == "" ? 0 : this.Owner.GridRenderer.MeasureTextHeight(cell.FormattedText, cell.Font) + cell.TextMargin.Height;

    public virtual object GetDefaultCellValue() => (object) string.Empty;

    protected virtual void OnAssignedOwner() => this.Owner.InputHandler.RegisterRenderer(this);

    public virtual CellRendererData CreateCellData(Cell cell) => (CellRendererData) null;

    public virtual CellRendererData GetOrCreateCellData(Cell cell)
    {
      cell.EnsureCellExists();
      if (cell.RendererData == null)
        cell.RendererData = this.CreateCellData(cell);
      return cell.RendererData;
    }

    public virtual void OnCellGotFocus(Cell cell)
    {
    }

    public virtual void OnCellLostFocus(Cell cell)
    {
    }

    public abstract bool AllowInPlaceEdit(Cell cell);

    public virtual Rectangle GetCellEditArea(Cell cell, Size size) => new Rectangle(0, 0, size.Width, size.Height);

    public void OnBeginInPlaceEdit(Cell cell, IEditInPlaceInfo info) => this.OnBeginInPlaceEdit(cell, cell.Text, info);

    public virtual void OnBeginInPlaceEdit(Cell cell, string initialText, IEditInPlaceInfo info) => this._EditingCell = cell;

    public virtual void OnEndInPlaceEdit(Cell cell, bool acceptChanges) => this._EditingCell = (Cell) null;

    public virtual void OnCellDoubleClick(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
    }

    public virtual void OnCellClick(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys,
      bool clickGaveFocus)
    {
    }

    public virtual bool OnCellMouseDown(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys)
    {
      return false;
    }

    public virtual void OnCellMouseUp(Cell cell, Point p, MouseButtons button, Keys modifierKeys)
    {
    }

    public virtual void OnCellMouseMove(
      Cell cell,
      Point p,
      MouseButtons button,
      Keys modifierKeys,
      bool capturedFocus)
    {
    }

    public virtual void OnCellMouseEnter(Cell cell, Point p)
    {
    }

    public virtual void OnCellMouseLeave(Cell cell)
    {
    }

    public virtual bool ChildControlHasFocus() => false;

    public virtual bool InterceptKeyDown(Cell cell, Keys keyCode, Keys modifierKeys) => false;

    public virtual void OnCellKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
    }

    public virtual void OnCellKeyUp(Cell cell, Keys keyCode, Keys modifierKeys)
    {
    }

    public virtual void OnCellKeyPress(Cell cell, char keyChar, Keys modifierKeys)
    {
    }

    public virtual void OnSelectionKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
    }

    public virtual string GetActiveCellText(Cell cell) => cell.Text;

    public virtual bool CellAcceptsFocus(Cell cell, FocusChangeReason reason) => true;

    public virtual bool CellAcceptsSelectionAnchor(Cell cell) => true;

    public virtual bool CanDelete(Cell cell) => false;

    public virtual bool CanPaste(Cell cell) => false;

    public virtual void PasteText(Cell cell, string text)
    {
    }

    public abstract void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus);

    public static CellRenderer Default => (CellRenderer) new CellTextBoxRenderer();

    public virtual void DoDefaultRendering(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.RenderCellBackground(view, cell, graphics, destination, hasFocus);
      this.RenderCellAppearance(view, cell, graphics, destination, hasFocus);
      this.RenderCellImage(view, cell, graphics, destination, hasFocus);
      this.RenderCellText(view, cell, graphics, destination, hasFocus);
      this.RenderCellExtras(view, cell, graphics, destination, hasFocus);
      this.RenderCellBorders(view, cell, graphics, destination, hasFocus);
    }

    public virtual void RenderCellExtras(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
    }

    public virtual void RenderCellAppearance(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      Rectangle rectangle = destination;
      rectangle.Inflate(-1, -1);
      switch (cell.Appearance)
      {
        case CellAppearance.Raised:
          graphics.DrawLine(Pens.White, rectangle.Left, rectangle.Bottom, rectangle.Left, rectangle.Top);
          graphics.DrawLine(Pens.White, rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Top);
          graphics.DrawLine(Pens.DimGray, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
          graphics.DrawLine(Pens.DimGray, rectangle.Right, rectangle.Bottom, rectangle.Right, rectangle.Top);
          break;
        case CellAppearance.Sunken:
          graphics.DrawLine(Pens.DimGray, rectangle.Left, rectangle.Bottom, rectangle.Left, rectangle.Top);
          graphics.DrawLine(Pens.DimGray, rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Top);
          graphics.DrawLine(Pens.White, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
          graphics.DrawLine(Pens.White, rectangle.Right, rectangle.Bottom, rectangle.Right, rectangle.Top);
          break;
      }
    }

    public virtual void RenderCellBackground(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      Rectangle rect = new Rectangle(destination.X + 1, destination.Y + 1, destination.Width, destination.Height);
      graphics.FillRectangle(cell.Background.ToBrush(rect), rect);
    }

    public virtual void RenderCellImage(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      if (cell.ImageInfo.Image == null)
        return;
      Rectangle cellEditArea = this.GetCellEditArea(cell, destination.Size);
      cellEditArea.Offset(destination.X, destination.Y);
      Size size = new Size(cellEditArea.Width - cell.ImageInfo.Margin.Width * 2, cellEditArea.Height - cell.ImageInfo.Margin.Height * 2);
      if (size.Width <= 0 || size.Height <= 0)
        return;
      float val1_1 = (float) cell.ImageInfo.Image.Width;
      float val1_2 = (float) cell.ImageInfo.Image.Height;
      float num1 = val1_1 / val1_2;
      switch (cell.ImageInfo.SizeMode)
      {
        case CellImageSizeMode.Stretch:
          if ((double) size.Height * (double) num1 < (double) size.Width)
          {
            val1_2 = (float) size.Height;
            val1_1 = val1_2 * num1;
            break;
          }
          val1_1 = (float) size.Width;
          val1_2 = val1_1 / num1;
          break;
        case CellImageSizeMode.Crop:
          val1_1 = Math.Min(val1_1, (float) size.Width);
          val1_2 = Math.Min(val1_2, (float) size.Height);
          break;
      }
      Rectangle destination1 = Rectangle.Empty;
      int width1 = cell.ImageInfo.Margin.Width;
      int height1 = cell.ImageInfo.Margin.Height;
      int width2 = (int) val1_1;
      int height2 = (int) val1_2;
      int num2 = destination.Left + destination.Width / 2;
      int num3 = destination.Top + destination.Height / 2;
      switch (cell.ImageInfo.Align)
      {
        case ContentAlignment.TopLeft:
          destination1 = new Rectangle(cellEditArea.Left + width1, cellEditArea.Top + height1, width2, height2);
          break;
        case ContentAlignment.TopCenter:
          destination1 = new Rectangle(num2 - width2 / 2, cellEditArea.Top + height1, width2, height2);
          break;
        case ContentAlignment.TopRight:
          destination1 = new Rectangle(cellEditArea.Right - width1 - width2, cellEditArea.Top + height1, width2, height2);
          break;
        case ContentAlignment.MiddleLeft:
          destination1 = new Rectangle(cellEditArea.Left + width1, num3 - height2 / 2, width2, height2);
          break;
        case ContentAlignment.MiddleCenter:
          destination1 = new Rectangle(num2 - width2 / 2, num3 - height2 / 2, width2, height2);
          break;
        case ContentAlignment.MiddleRight:
          destination1 = new Rectangle(cellEditArea.Right - width1 - width2, num3 - height2 / 2, width2, height2);
          break;
        case ContentAlignment.BottomLeft:
          destination1 = new Rectangle(cellEditArea.Left + width1, cellEditArea.Bottom - height1 - height2, width2, height2);
          break;
        case ContentAlignment.BottomCenter:
          destination1 = new Rectangle(num2 - width2 / 2, cellEditArea.Bottom - height1 - height2, width2, height2);
          break;
        case ContentAlignment.BottomRight:
          destination1 = new Rectangle(cellEditArea.Right - width1 - width2, cellEditArea.Bottom - height1 - height2, width2, height2);
          break;
      }
      if (!(destination1 != Rectangle.Empty))
        return;
      CellRenderer.DrawImage(graphics, destination1, cell.ImageInfo.Image, cell.ImageInfo.SizeMode);
    }

    protected static void DrawImage(
      Graphics graphics,
      Rectangle destination,
      Image image,
      CellImageSizeMode sizemode)
    {
      switch (sizemode)
      {
        case CellImageSizeMode.Stretch:
          graphics.DrawImage(image, destination, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
          break;
        case CellImageSizeMode.Crop:
          graphics.DrawImage(image, destination, 0, 0, destination.Width, destination.Height, GraphicsUnit.Pixel);
          break;
      }
    }

    public virtual Size GetTextMargin(Cell cell) => cell.TextMargin;

    public virtual Size GetWeakSideMargin(Cell cell) => new Size(0, 0);

    protected virtual void DrawString(
      Cell cell,
      string text,
      Graphics graphics,
      Font font,
      Brush brush,
      Rectangle layoutRect,
      StringFormat format)
    {
      if (cell.Enabled)
        graphics.DrawString(text, font, brush, (RectangleF) layoutRect, format);
      else
        ControlPaint.DrawStringDisabled(graphics, text, font, SystemColors.GrayText, (RectangleF) layoutRect, format);
    }

    public virtual void RenderCellText(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      string formattedText = cell.FormattedText;
      if (formattedText == string.Empty)
        return;
      Region clip = graphics.Clip;
      graphics.SetClip(destination);
      try
      {
        using (SolidBrush solidBrush = new SolidBrush(cell.TextColor))
        {
          Size textMargin = this.GetTextMargin(cell);
          Size weakSideMargin = this.GetWeakSideMargin(cell);
          Rectangle layoutRect = Rectangle.FromLTRB(destination.Left + (cell.HorizontalAlignment == CellHorizontalAlignment.Left ? textMargin.Width : weakSideMargin.Width), destination.Top + (cell.VerticalAlignment == CellVerticalAlignment.Top ? textMargin.Height : weakSideMargin.Height), destination.Right - (cell.HorizontalAlignment == CellHorizontalAlignment.Right ? textMargin.Width : weakSideMargin.Width), destination.Bottom - (cell.VerticalAlignment == CellVerticalAlignment.Bottom ? textMargin.Height : weakSideMargin.Height));
          StringFormat stringFormat = cell.StringFormat;
          try
          {
            this.DrawString(cell, formattedText, graphics, cell.Font, (Brush) solidBrush, layoutRect, stringFormat);
          }
          finally
          {
            if (!cell.ShouldCacheStringFormat)
              cell.StringFormat = (StringFormat) null;
          }
        }
      }
      finally
      {
        graphics.SetClip(clip, CombineMode.Replace);
      }
    }

    public virtual void RenderCellBorders(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      if (!cell.Border.Top.IsNone)
        graphics.DrawLine(cell.Border.Top.Pen, destination.Left, destination.Top, destination.Right, destination.Top);
      if (!cell.Border.Left.IsNone)
        graphics.DrawLine(cell.Border.Left.Pen, destination.Left, destination.Top, destination.Left, destination.Bottom);
      if (!cell.Border.Right.IsNone)
        graphics.DrawLine(cell.Border.Right.Pen, destination.Right, destination.Top, destination.Right, destination.Bottom);
      if (cell.Border.Bottom.IsNone)
        return;
      graphics.DrawLine(cell.Border.Bottom.Pen, destination.Left, destination.Bottom, destination.Right, destination.Bottom);
    }

    public virtual void Dispose()
    {
    }
  }
}
