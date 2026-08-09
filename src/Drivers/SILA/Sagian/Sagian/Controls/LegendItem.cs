
// Type: Sagian.Controls.LegendItem




using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls
{
  [TypeConverter(typeof (LegendItemConverter))]
  [Sagian.TestingFramework.Owner("Chris Frolik")]
  public class LegendItem : IDisposable
  {
    private string _Text = string.Empty;
    private object _Tag = (object) null;
    private bool _Visible = true;
    private string _Tooltip = string.Empty;
    private bool _IOwnFont = false;
    private Font _Font;
    private Color _ForeColor = Color.Empty;
    private Color _BackColor = Color.Empty;
    private Color _IconColor = Color.Blue;
    private Image _Image;
    private int _ImageIndex = -1;
    private Color _IconBorderColor = Color.Black;
    private int _IconBorderWidth = 1;
    private LegendControl _Owner;

    public LegendItem(LegendControl owner)
    {
      this._Owner = owner;
      this._Font = owner.Font;
      this._ForeColor = owner.ForeColor;
      this._BackColor = owner.BackColor;
    }

    public LegendItem()
    {
    }

    public string Text
    {
      get => this._Text;
      set
      {
        this._Text = value;
        this.Invalidate();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    [DefaultValue(true)]
    public bool Visible
    {
      get => this._Visible;
      set
      {
        if (this._Visible == value)
          return;
        this._Visible = value;
        this.Invalidate();
      }
    }

    public string Tooltip
    {
      get => this._Tooltip;
      set => this._Tooltip = value;
    }

    public Font Font
    {
      get => this.Owner != null && this._Font == null ? this.Owner.Font : this._Font;
      set
      {
        this._Font = value;
        this._IOwnFont = true;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeFont() => this.Font != this.Owner.Font;

    public Color ForeColor
    {
      get => this.Owner != null && this._ForeColor == Color.Empty ? this.Owner.ForeColor : this._ForeColor;
      set
      {
        this._ForeColor = value;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeForeColor() => this.ForeColor != this.Owner.ForeColor;

    public Color BackColor
    {
      get => this.Owner != null && this._BackColor == Color.Empty ? this.Owner.BackColor : this._BackColor;
      set
      {
        this._BackColor = value;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeBackColor() => this.BackColor != this.Owner.BackColor;

    public Color IconColor
    {
      get => this._IconColor;
      set
      {
        this._IconColor = value;
        this.Invalidate();
      }
    }

    public Image Image
    {
      get
      {
        if (this._Image != null)
          return this._Image;
        if (this.ImageIndex >= 0)
        {
          if (this.Owner.AlphaImageList != null && this.Owner.AlphaImageList.Images.Count > this.ImageIndex)
            return this.Owner.AlphaImageList.Images[this.ImageIndex].Image;
          if (this.Owner.ImageList != null && this.Owner.ImageList.Images.Count > this.ImageIndex)
            return this.Owner.ImageList.Images[this.ImageIndex];
        }
        return (Image) null;
      }
      set
      {
        this._Image = value;
        this.Invalidate();
      }
    }

    [DefaultValue(-1)]
    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        this._ImageIndex = value;
        this.Invalidate();
      }
    }

    public Color IconBorderColor
    {
      get => this._IconBorderColor;
      set
      {
        this._IconBorderColor = value;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeIconBorderColor() => this._IconBorderColor != Color.Black;

    [DefaultValue(1)]
    public int IconBorderWidth
    {
      get => this._IconBorderWidth;
      set
      {
        this._IconBorderWidth = value;
        this.Invalidate();
      }
    }

    [Browsable(false)]
    public LegendControl Owner => this._Owner;

    public void Dispose()
    {
      if (!this._IOwnFont)
        return;
      this._Font.Dispose();
    }

    public void Invalidate()
    {
      if (this.Owner == null)
        return;
      this.Owner.Invalidate();
    }

    internal void SetOwner(LegendControl owner) => this._Owner = owner;

    protected internal virtual LegendItemHitTest HitTest(Rectangle rect, Point p)
    {
      if (this.ComputeIconBounds(rect).Contains(p))
        return LegendItemHitTest.Icon;
      return this.ComputeTextBounds(rect).Contains(p) ? LegendItemHitTest.Text : LegendItemHitTest.Nowhere;
    }

    public Size GetSize() => this.Owner.LayoutType == LegendItemLayout.Vertical ? new Size(this.Owner.Width, this.GetOptimalHeight(this.Owner.Width)) : new Size(this.GetOptimalWidth(this.Owner.Height), this.Owner.Height);

    public int GetOptimalHeight(int width)
    {
      if (this.Owner == null)
        throw new Exception("Can't call LegendItem.GetOptimalHeight until the Owner has been set");
      int num1 = width;
      Size size1 = this.Owner.ItemMargin;
      int num2 = size1.Width * 2;
      int width1 = num1 - num2;
      string text = this.Owner.ShowItemText ? this.Text : string.Empty;
      using (Graphics graphics = this.Owner.CreateGraphics())
      {
        if (this.Owner.ItemTextAlign == LegendItemTextAlign.Centered)
        {
          Size size2 = Size.Round(graphics.MeasureString(text, this.Font, width1, StringFormat.GenericTypographic));
          size1 = this.Owner.IconSize;
          int num3 = Math.Max(size1.Height, size2.Height);
          size1 = this.Owner.ItemMargin;
          int num4 = size1.Height * 2;
          return num3 + num4;
        }
        if (this.Owner.ItemTextAlign == LegendItemTextAlign.Above || this.Owner.ItemTextAlign == LegendItemTextAlign.Below)
        {
          int height1 = Size.Round(graphics.MeasureString(text, this.Font, width1, StringFormat.GenericTypographic)).Height;
          size1 = this.Owner.ItemMargin;
          int num5 = size1.Height * 2;
          int num6 = height1 + num5 + this.Owner.InternalMargin;
          size1 = this.Owner.IconSize;
          int height2 = size1.Height;
          return num6 + height2;
        }
        if (this.Owner.ItemTextAlign != LegendItemTextAlign.Left && this.Owner.ItemTextAlign != LegendItemTextAlign.Right)
          throw new Exception("ItemTextAlign is an unknown value: " + this.Owner.ItemTextAlign.ToString());
        int num7 = width1;
        size1 = this.Owner.IconSize;
        int width2 = size1.Width;
        int width3 = num7 - width2 - this.Owner.InternalMargin;
        Size size3 = Size.Round(graphics.MeasureString(text, this.Font, width3, StringFormat.GenericTypographic));
        size1 = this.Owner.IconSize;
        int num8 = Math.Max(size1.Height, size3.Height);
        size1 = this.Owner.ItemMargin;
        int num9 = size1.Height * 2;
        return num8 + num9;
      }
    }

    public int GetOptimalWidth(int height)
    {
      if (this.Owner == null)
        throw new Exception("Can't call LegendItem.GetOptimalWidth until the Owner has been set");
      int num1 = height;
      Size size1 = this.Owner.ItemMargin;
      int num2 = size1.Height * 2;
      int height1 = num1 - num2;
      SizeF availableArea1 = new SizeF((float) this.Owner.Width, (float) height1);
      string text = this.Owner.ShowItemText ? this.Text : string.Empty;
      using (Graphics graphics = this.Owner.CreateGraphics())
      {
        if (this.Owner.ItemTextAlign == LegendItemTextAlign.Centered)
        {
          Size size2 = this.MeasureString(graphics, text, availableArea1);
          size1 = this.Owner.IconSize;
          int num3 = Math.Max(size1.Width, size2.Width);
          size1 = this.Owner.ItemMargin;
          int num4 = size1.Width * 2;
          return num3 + num4;
        }
        if (this.Owner.ItemTextAlign == LegendItemTextAlign.Above || this.Owner.ItemTextAlign == LegendItemTextAlign.Below)
        {
          int num5 = height1;
          size1 = this.Owner.IconSize;
          int height2 = size1.Height;
          int height3 = num5 - height2 - this.Owner.InternalMargin;
          SizeF availableArea2 = new SizeF(availableArea1.Width, (float) height3);
          Size size3 = this.MeasureString(graphics, text, availableArea2);
          size1 = this.Owner.IconSize;
          int num6 = Math.Max(size1.Width, size3.Width);
          size1 = this.Owner.ItemMargin;
          int num7 = size1.Width * 2;
          return num6 + num7;
        }
        if (this.Owner.ItemTextAlign != LegendItemTextAlign.Left && this.Owner.ItemTextAlign != LegendItemTextAlign.Right)
          throw new Exception("ItemTextAlign is an unknown value: " + this.Owner.ItemTextAlign.ToString());
        int width1 = this.MeasureString(graphics, text, availableArea1).Width;
        size1 = this.Owner.ItemMargin;
        int num8 = size1.Width * 2;
        int num9 = width1 + num8 + this.Owner.InternalMargin;
        size1 = this.Owner.IconSize;
        int width2 = size1.Width;
        return num9 + width2;
      }
    }

    protected Size MeasureString(Graphics g, string text, SizeF availableArea)
    {
      SizeF sizeF = g.MeasureString(text, this.Font, availableArea, StringFormat.GenericTypographic);
      return Size.Round(new SizeF(sizeF.Width + 2f, sizeF.Height));
    }

    protected internal virtual Rectangle ComputeIconBounds(Rectangle itemBounds)
    {
      Point point = new Point(itemBounds.X + itemBounds.Width / 2, itemBounds.Y + itemBounds.Height / 2);
      Point location;
      Size size1;
      switch (this.Owner.ItemTextAlign)
      {
        case LegendItemTextAlign.Centered:
          location = new Point(point.X - this.Owner.IconSize.Width / 2, point.Y - this.Owner.IconSize.Height / 2);
          break;
        case LegendItemTextAlign.Above:
          ref Point local1 = ref location;
          int x1 = point.X - this.Owner.IconSize.Width / 2;
          int num1 = itemBounds.Bottom - this.Owner.ItemMargin.Height;
          size1 = this.Owner.IconSize;
          int height1 = size1.Height;
          int y1 = num1 - height1;
          local1 = new Point(x1, y1);
          break;
        case LegendItemTextAlign.Below:
          location = new Point(point.X - this.Owner.IconSize.Width / 2, itemBounds.Top + this.Owner.ItemMargin.Height);
          break;
        case LegendItemTextAlign.Left:
          ref Point local2 = ref location;
          int right = itemBounds.Right;
          Size size2 = this.Owner.ItemMargin;
          int width1 = size2.Width;
          int num2 = right - width1;
          size2 = this.Owner.IconSize;
          int width2 = size2.Width;
          int x2 = num2 - width2;
          int y2 = point.Y;
          size1 = this.Owner.IconSize;
          int num3 = size1.Height / 2;
          int y3 = y2 - num3;
          local2 = new Point(x2, y3);
          break;
        case LegendItemTextAlign.Right:
          ref Point local3 = ref location;
          int left = itemBounds.Left;
          Size size3 = this.Owner.ItemMargin;
          int width3 = size3.Width;
          int x3 = left + width3;
          int y4 = point.Y;
          size3 = this.Owner.IconSize;
          int num4 = size3.Height / 2;
          int y5 = y4 - num4;
          local3 = new Point(x3, y5);
          break;
        default:
          throw new Exception("Invalid LegendItemTextAlign value: " + this.Owner.ItemTextAlign.ToString());
      }
      int width4 = itemBounds.Width;
      size1 = this.Owner.ItemMargin;
      int num5 = size1.Width * 2;
      int val1_1 = width4 - num5;
      size1 = this.Owner.IconSize;
      int width5 = size1.Width;
      int width6 = Math.Min(val1_1, width5);
      int height2 = itemBounds.Height;
      size1 = this.Owner.ItemMargin;
      int num6 = size1.Height * 2;
      int val1_2 = height2 - num6;
      size1 = this.Owner.IconSize;
      int height3 = size1.Height;
      int height4 = Math.Min(val1_2, height3);
      return new Rectangle(location, new Size(width6, height4));
    }

    protected internal virtual Rectangle ComputeTextBounds(Rectangle itemBounds)
    {
      Point location;
      Size size1;
      switch (this.Owner.ItemTextAlign)
      {
        case LegendItemTextAlign.Centered:
          ref Point local1 = ref location;
          int x1 = itemBounds.X;
          Size itemMargin1 = this.Owner.ItemMargin;
          int width1 = itemMargin1.Width;
          int x2 = x1 + width1;
          int y1 = itemBounds.Y;
          itemMargin1 = this.Owner.ItemMargin;
          int height1 = itemMargin1.Height;
          int y2 = y1 + height1;
          local1 = new Point(x2, y2);
          ref Size local2 = ref size1;
          int width2 = itemBounds.Width;
          itemMargin1 = this.Owner.ItemMargin;
          int num1 = itemMargin1.Width * 2;
          int width3 = width2 - num1;
          int height2 = itemBounds.Height;
          itemMargin1 = this.Owner.ItemMargin;
          int num2 = itemMargin1.Height * 2;
          int height3 = height2 - num2;
          local2 = new Size(width3, height3);
          break;
        case LegendItemTextAlign.Above:
          ref Point local3 = ref location;
          int x3 = itemBounds.X;
          Size size2 = this.Owner.ItemMargin;
          int width4 = size2.Width;
          int x4 = x3 + width4;
          int y3 = itemBounds.Y;
          size2 = this.Owner.ItemMargin;
          int height4 = size2.Height;
          int y4 = y3 + height4;
          local3 = new Point(x4, y4);
          ref Size local4 = ref size1;
          int width5 = itemBounds.Width;
          size2 = this.Owner.ItemMargin;
          int num3 = size2.Width * 2;
          int width6 = width5 - num3;
          int height5 = itemBounds.Height;
          size2 = this.Owner.ItemMargin;
          int num4 = size2.Height * 2;
          int num5 = height5 - num4;
          size2 = this.Owner.IconSize;
          int height6 = size2.Height;
          int height7 = num5 - height6 - this.Owner.InternalMargin;
          local4 = new Size(width6, height7);
          break;
        case LegendItemTextAlign.Below:
          ref Point local5 = ref location;
          int x5 = itemBounds.X;
          Size size3 = this.Owner.ItemMargin;
          int width7 = size3.Width;
          int x6 = x5 + width7;
          int y5 = itemBounds.Y;
          size3 = this.Owner.ItemMargin;
          int height8 = size3.Height;
          int num6 = y5 + height8;
          size3 = this.Owner.IconSize;
          int height9 = size3.Height;
          int y6 = num6 + height9 + this.Owner.InternalMargin;
          local5 = new Point(x6, y6);
          ref Size local6 = ref size1;
          int width8 = itemBounds.Width;
          Size itemMargin2 = this.Owner.ItemMargin;
          int num7 = itemMargin2.Width * 2;
          int width9 = width8 - num7;
          int height10 = itemBounds.Height;
          itemMargin2 = this.Owner.ItemMargin;
          int num8 = itemMargin2.Height * 2;
          int height11 = height10 - num8 - this.Owner.IconSize.Height - this.Owner.InternalMargin;
          local6 = new Size(width9, height11);
          break;
        case LegendItemTextAlign.Left:
          ref Point local7 = ref location;
          int x7 = itemBounds.X;
          Size itemMargin3 = this.Owner.ItemMargin;
          int width10 = itemMargin3.Width;
          int x8 = x7 + width10;
          int y7 = itemBounds.Y;
          itemMargin3 = this.Owner.ItemMargin;
          int height12 = itemMargin3.Height;
          int y8 = y7 + height12;
          local7 = new Point(x8, y8);
          ref Size local8 = ref size1;
          int num9 = 2 + itemBounds.Width;
          Size size4 = this.Owner.ItemMargin;
          int num10 = size4.Width * 2;
          int num11 = num9 - num10;
          size4 = this.Owner.IconSize;
          int width11 = size4.Width;
          int width12 = num11 - width11 - this.Owner.InternalMargin;
          int height13 = itemBounds.Height;
          size4 = this.Owner.ItemMargin;
          int num12 = size4.Height * 2;
          int height14 = height13 - num12;
          local8 = new Size(width12, height14);
          break;
        case LegendItemTextAlign.Right:
          ref Point local9 = ref location;
          int x9 = itemBounds.X;
          Size size5 = this.Owner.ItemMargin;
          int width13 = size5.Width;
          int num13 = x9 + width13;
          size5 = this.Owner.IconSize;
          int width14 = size5.Width;
          int x10 = num13 + width14 + this.Owner.InternalMargin;
          int y9 = itemBounds.Y;
          size5 = this.Owner.ItemMargin;
          int height15 = size5.Height;
          int y10 = y9 + height15;
          local9 = new Point(x10, y10);
          ref Size local10 = ref size1;
          int num14 = 2 + itemBounds.Width;
          size5 = this.Owner.ItemMargin;
          int num15 = size5.Width * 2;
          int num16 = num14 - num15;
          size5 = this.Owner.IconSize;
          int width15 = size5.Width;
          int width16 = num16 - width15 - this.Owner.InternalMargin;
          int height16 = itemBounds.Height - this.Owner.ItemMargin.Height * 2;
          local10 = new Size(width16, height16);
          break;
        default:
          throw new Exception("Invalid LegendItemTextAlign value: " + this.Owner.ItemTextAlign.ToString());
      }
      return new Rectangle(location, size1);
    }

    protected internal virtual void OnPaint(PaintLegendItemEventArgs args)
    {
      this.Owner.OnPaintLegendItem(args);
      if (!args.PerformDefaultPaint)
        return;
      using (Brush brush = (Brush) new SolidBrush(this.BackColor))
        args.Graphics.FillRectangle(brush, args.Bounds);
      Rectangle iconBounds = this.ComputeIconBounds(args.Bounds);
      this.OnPaintIcon(new PaintLegendItemEventArgs(args.Item, iconBounds, args.Graphics));
      if (this.IconBorderWidth > 0)
      {
        using (Pen pen = new Pen(this.IconBorderColor, (float) this.IconBorderWidth))
          args.Graphics.DrawRectangle(pen, iconBounds);
      }
      if (!this.Owner.ShowItemText || !(this.Text != string.Empty))
        return;
      Rectangle textBounds = this.ComputeTextBounds(args.Bounds);
      this.OnPaintText(new PaintLegendItemEventArgs(args.Item, textBounds, args.Graphics));
    }

    protected internal virtual void OnPaintIcon(PaintLegendItemEventArgs args)
    {
      this.Owner.OnPaintIcon(args);
      if (!args.PerformDefaultPaint)
        return;
      using (Brush iconBrush = this.CreateIconBrush(args))
        args.Graphics.FillRectangle(iconBrush, args.Bounds);
      if (this.Image == null)
        return;
      args.Graphics.DrawImage(this.Image, args.Bounds);
    }

    protected virtual void OnPaintText(PaintLegendItemEventArgs args)
    {
      this.Owner.OnPaintText(args);
      if (!args.PerformDefaultPaint)
        return;
      using (StringFormat stringFormat = this.CreateStringFormat())
      {
        using (SolidBrush solidBrush = new SolidBrush(this.ForeColor))
          args.Graphics.DrawString(this.Text, this.Font, (Brush) solidBrush, (RectangleF) args.Bounds, stringFormat);
      }
    }

    protected virtual StringFormat CreateStringFormat()
    {
      StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
      switch (this.Owner.ItemTextAlign)
      {
        case LegendItemTextAlign.Centered:
          stringFormat.Alignment = StringAlignment.Center;
          stringFormat.LineAlignment = StringAlignment.Center;
          break;
        case LegendItemTextAlign.Above:
          stringFormat.Alignment = StringAlignment.Center;
          stringFormat.LineAlignment = StringAlignment.Far;
          break;
        case LegendItemTextAlign.Below:
          stringFormat.Alignment = StringAlignment.Center;
          stringFormat.LineAlignment = StringAlignment.Near;
          break;
        case LegendItemTextAlign.Left:
          stringFormat.Alignment = StringAlignment.Far;
          stringFormat.LineAlignment = StringAlignment.Center;
          break;
        case LegendItemTextAlign.Right:
          stringFormat.Alignment = StringAlignment.Near;
          stringFormat.LineAlignment = StringAlignment.Center;
          break;
      }
      return stringFormat;
    }

    protected virtual Brush CreateIconBrush(PaintLegendItemEventArgs args)
    {
      LegendItemBrushEventArgs args1 = new LegendItemBrushEventArgs(args, (Brush) new SolidBrush(this.IconColor));
      this.Owner.OnLegendItemBrush(args1);
      return args1.Brush;
    }
  }
}
