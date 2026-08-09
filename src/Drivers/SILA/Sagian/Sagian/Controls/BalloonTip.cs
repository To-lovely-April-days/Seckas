
// Type: Sagian.Controls.BalloonTip




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class BalloonTip : Tip
  {
    private GraphicsPath path = (GraphicsPath) null;
    private int radius = 7;
    private Point _HotSpot = Point.Empty;
    private Rectangle _BalloonContents = Rectangle.Empty;
    private bool NeedToUpdateRegion = true;
    private int _ImageIndex = -1;
    private ImageList _ImageList;
    private MessageBoxIcon _StandardIcon = MessageBoxIcon.None;
    private CalloutSide _CalloutSide = CalloutSide.Bottom;
    private float _CalloutPosition = 0.25f;

    protected override Point HotSpot => this._HotSpot;

    protected GraphicsPath UpdatePath()
    {
      GraphicsPath graphicsPath = new GraphicsPath();
      int num = this.radius * 2;
      bool flag1 = (double) this.CalloutPosition == 0.5;
      bool flag2 = (double) this.CalloutPosition < 0.5;
      Rectangle rectangle1 = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
      switch (this.CalloutSide)
      {
        case CalloutSide.Left:
          rectangle1.X += this.radius;
          rectangle1.Width -= this.radius;
          this._HotSpot = new Point(0, (int) ((double) this.radius + (double) (rectangle1.Height - num) * (double) this.CalloutPosition));
          break;
        case CalloutSide.Top:
          rectangle1.Y += this.radius;
          rectangle1.Height -= this.radius;
          this._HotSpot = new Point((int) ((double) this.radius + (double) (rectangle1.Width - num) * (double) this.CalloutPosition), 0);
          break;
        case CalloutSide.Right:
          rectangle1.Width -= this.radius;
          this._HotSpot = new Point(this.Width - 1, (int) ((double) this.radius + (double) (rectangle1.Height - num) * (double) this.CalloutPosition));
          break;
        case CalloutSide.Bottom:
          rectangle1.Height -= this.radius;
          this._HotSpot = new Point((int) ((double) this.radius + (double) (rectangle1.Width - num) * (double) this.CalloutPosition), this.Height - 1);
          break;
      }
      this._BalloonContents = rectangle1;
      Rectangle rectangle2 = rectangle1;
      rectangle2.Inflate(-this.radius, -this.radius);
      graphicsPath.AddCurve(new Point[4]
      {
        new Point(rectangle1.Left, rectangle2.Top),
        new Point(rectangle1.Left + 2, rectangle1.Top + 3),
        new Point(rectangle1.Left + 3, rectangle1.Top + 2),
        new Point(rectangle2.Left, rectangle1.Top)
      });
      if (this.CalloutSide == CalloutSide.Top)
      {
        if (rectangle2.Width < this.radius)
          graphicsPath.AddLines(new Point[3]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(rectangle2.Left + rectangle2.Width / 2, this._HotSpot.Y),
            new Point(rectangle2.Right, rectangle1.Top)
          });
        else if (flag1)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(this._HotSpot.X - this.radius / 2, rectangle1.Top),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(this._HotSpot.X + this.radius / 2, rectangle1.Top),
            new Point(rectangle2.Right, rectangle1.Top)
          });
        else if (flag2)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(this._HotSpot.X, rectangle1.Top),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(this._HotSpot.X + this.radius, rectangle1.Top),
            new Point(rectangle2.Right, rectangle1.Top)
          });
        else
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(this._HotSpot.X - this.radius, rectangle1.Top),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(this._HotSpot.X, rectangle1.Top),
            new Point(rectangle2.Right, rectangle1.Top)
          });
      }
      else
        graphicsPath.AddLine(rectangle2.Left, rectangle1.Top, rectangle2.Right, rectangle1.Top);
      graphicsPath.AddCurve(new Point[4]
      {
        new Point(rectangle2.Right, rectangle1.Top),
        new Point(rectangle1.Right - 3, rectangle1.Top + 2),
        new Point(rectangle1.Right - 2, rectangle1.Top + 3),
        new Point(rectangle1.Right, rectangle2.Top)
      });
      if (this.CalloutSide == CalloutSide.Right)
      {
        if (rectangle2.Height < this.radius)
          graphicsPath.AddLines(new Point[3]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(this._HotSpot.X, rectangle2.Top + rectangle2.Height / 2),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
        else if (flag1)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(rectangle1.Right, this._HotSpot.Y - this.radius / 2),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(rectangle1.Right, this._HotSpot.Y + this.radius / 2),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
        else if (flag2)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(rectangle1.Right, this._HotSpot.Y),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(rectangle1.Right, this._HotSpot.Y + this.radius),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
        else
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(rectangle1.Right, this._HotSpot.Y - this.radius),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(rectangle1.Right, this._HotSpot.Y),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
      }
      else
        graphicsPath.AddLine(rectangle1.Right, rectangle2.Top, rectangle1.Right, rectangle2.Bottom);
      graphicsPath.AddCurve(new Point[4]
      {
        new Point(rectangle1.Right, rectangle2.Bottom),
        new Point(rectangle1.Right - 2, rectangle1.Bottom - 3),
        new Point(rectangle1.Right - 3, rectangle1.Bottom - 2),
        new Point(rectangle2.Right, rectangle1.Bottom)
      });
      if (this.CalloutSide == CalloutSide.Bottom)
      {
        if (rectangle2.Width < this.radius)
          graphicsPath.AddLines(new Point[3]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(rectangle2.Left + rectangle2.Width / 2, this._HotSpot.Y),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
        else if (flag1)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(this._HotSpot.X + this.radius / 2, rectangle1.Bottom),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(this._HotSpot.X - this.radius / 2, rectangle1.Bottom),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
        else if (flag2)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(this._HotSpot.X + this.radius, rectangle1.Bottom),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(this._HotSpot.X, rectangle1.Bottom),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
        else
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(this._HotSpot.X, rectangle1.Bottom),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(this._HotSpot.X - this.radius, rectangle1.Bottom),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
      }
      else
        graphicsPath.AddLine(rectangle2.Right, rectangle1.Bottom, rectangle2.Left, rectangle1.Bottom);
      graphicsPath.AddCurve(new Point[4]
      {
        new Point(rectangle2.Left, rectangle1.Bottom),
        new Point(rectangle1.Left + 3, rectangle1.Bottom - 2),
        new Point(rectangle1.Left + 2, rectangle1.Bottom - 3),
        new Point(rectangle1.Left, rectangle2.Bottom)
      });
      if (this.CalloutSide == CalloutSide.Left)
      {
        if (rectangle2.Height < this.radius)
          graphicsPath.AddLines(new Point[3]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(this._HotSpot.X, rectangle2.Top + rectangle2.Height / 2),
            new Point(rectangle1.Left, rectangle2.Top)
          });
        else if (flag1)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(rectangle1.Left, this._HotSpot.Y + this.radius / 2),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(rectangle1.Left, this._HotSpot.Y - this.radius / 2),
            new Point(rectangle1.Left, rectangle2.Top)
          });
        else if (flag2)
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(rectangle1.Left, this._HotSpot.Y + this.radius),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(rectangle1.Left, this._HotSpot.Y),
            new Point(rectangle1.Left, rectangle2.Top)
          });
        else
          graphicsPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(rectangle1.Left, this._HotSpot.Y),
            new Point(this._HotSpot.X, this._HotSpot.Y),
            new Point(rectangle1.Left, this._HotSpot.Y - this.radius),
            new Point(rectangle1.Left, rectangle2.Top)
          });
      }
      else
        graphicsPath.AddLine(rectangle1.Left, rectangle2.Bottom, rectangle1.Left, rectangle2.Top);
      return graphicsPath;
    }

    protected GraphicsPath NewUpdatePath() => BalloonTip.GetBalloonPath(this.Width, this.Height, this.radius, this.CalloutPosition, this.CalloutSide, out this._HotSpot, out this._BalloonContents);

    public static GraphicsPath GetBalloonPath(
      int width,
      int height,
      int radius,
      float calloutPosition,
      CalloutSide calloutSide,
      out Point hotSpot,
      out Rectangle contents)
    {
      hotSpot = new Point(0, 0);
      GraphicsPath balloonPath = new GraphicsPath();
      int num = radius * 2;
      bool flag1 = (double) calloutPosition == 0.5;
      bool flag2 = (double) calloutPosition < 0.5;
      Rectangle rectangle1 = new Rectangle(0, 0, width - 1, height - 1);
      switch (calloutSide)
      {
        case CalloutSide.Left:
          rectangle1.X += radius;
          rectangle1.Width -= radius;
          hotSpot = new Point(0, (int) ((double) radius + (double) (rectangle1.Height - num) * (double) calloutPosition));
          break;
        case CalloutSide.Top:
          rectangle1.Y += radius;
          rectangle1.Height -= radius;
          hotSpot = new Point((int) ((double) radius + (double) (rectangle1.Width - num) * (double) calloutPosition), 0);
          break;
        case CalloutSide.Right:
          rectangle1.Width -= radius;
          hotSpot = new Point(width - 1, (int) ((double) radius + (double) (rectangle1.Height - num) * (double) calloutPosition));
          break;
        case CalloutSide.Bottom:
          rectangle1.Height -= radius;
          hotSpot = new Point((int) ((double) radius + (double) (rectangle1.Width - num) * (double) calloutPosition), height - 1);
          break;
      }
      contents = rectangle1;
      Rectangle rectangle2 = rectangle1;
      rectangle2.Inflate(-radius, -radius);
      balloonPath.AddCurve(new Point[4]
      {
        new Point(rectangle1.Left, rectangle2.Top),
        new Point(rectangle1.Left + 2, rectangle1.Top + 3),
        new Point(rectangle1.Left + 3, rectangle1.Top + 2),
        new Point(rectangle2.Left, rectangle1.Top)
      });
      if (calloutSide == CalloutSide.Top)
      {
        if (rectangle2.Width < radius)
          balloonPath.AddLines(new Point[3]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(rectangle2.Left + rectangle2.Width / 2, hotSpot.Y),
            new Point(rectangle2.Right, rectangle1.Top)
          });
        else if (flag1)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(hotSpot.X - radius / 2, rectangle1.Top),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(hotSpot.X + radius / 2, rectangle1.Top),
            new Point(rectangle2.Right, rectangle1.Top)
          });
        else if (flag2)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(hotSpot.X, rectangle1.Top),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(hotSpot.X + radius, rectangle1.Top),
            new Point(rectangle2.Right, rectangle1.Top)
          });
        else
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Left, rectangle1.Top),
            new Point(hotSpot.X - radius, rectangle1.Top),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(hotSpot.X, rectangle1.Top),
            new Point(rectangle2.Right, rectangle1.Top)
          });
      }
      else
        balloonPath.AddLine(rectangle2.Left, rectangle1.Top, rectangle2.Right, rectangle1.Top);
      balloonPath.AddCurve(new Point[4]
      {
        new Point(rectangle2.Right, rectangle1.Top),
        new Point(rectangle1.Right - 3, rectangle1.Top + 2),
        new Point(rectangle1.Right - 2, rectangle1.Top + 3),
        new Point(rectangle1.Right, rectangle2.Top)
      });
      if (calloutSide == CalloutSide.Right)
      {
        if (rectangle2.Height < radius)
          balloonPath.AddLines(new Point[3]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(hotSpot.X, rectangle2.Top + rectangle2.Height / 2),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
        else if (flag1)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(rectangle1.Right, hotSpot.Y - radius / 2),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(rectangle1.Right, hotSpot.Y + radius / 2),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
        else if (flag2)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(rectangle1.Right, hotSpot.Y),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(rectangle1.Right, hotSpot.Y + radius),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
        else
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Right, rectangle2.Top),
            new Point(rectangle1.Right, hotSpot.Y - radius),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(rectangle1.Right, hotSpot.Y),
            new Point(rectangle1.Right, rectangle2.Bottom)
          });
      }
      else
        balloonPath.AddLine(rectangle1.Right, rectangle2.Top, rectangle1.Right, rectangle2.Bottom);
      balloonPath.AddCurve(new Point[4]
      {
        new Point(rectangle1.Right, rectangle2.Bottom),
        new Point(rectangle1.Right - 2, rectangle1.Bottom - 3),
        new Point(rectangle1.Right - 3, rectangle1.Bottom - 2),
        new Point(rectangle2.Right, rectangle1.Bottom)
      });
      if (calloutSide == CalloutSide.Bottom)
      {
        if (rectangle2.Width < radius)
          balloonPath.AddLines(new Point[3]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(rectangle2.Left + rectangle2.Width / 2, hotSpot.Y),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
        else if (flag1)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(hotSpot.X + radius / 2, rectangle1.Bottom),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(hotSpot.X - radius / 2, rectangle1.Bottom),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
        else if (flag2)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(hotSpot.X + radius, rectangle1.Bottom),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(hotSpot.X, rectangle1.Bottom),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
        else
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle2.Right, rectangle1.Bottom),
            new Point(hotSpot.X, rectangle1.Bottom),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(hotSpot.X - radius, rectangle1.Bottom),
            new Point(rectangle2.Left, rectangle1.Bottom)
          });
      }
      else
        balloonPath.AddLine(rectangle2.Right, rectangle1.Bottom, rectangle2.Left, rectangle1.Bottom);
      balloonPath.AddCurve(new Point[4]
      {
        new Point(rectangle2.Left, rectangle1.Bottom),
        new Point(rectangle1.Left + 3, rectangle1.Bottom - 2),
        new Point(rectangle1.Left + 2, rectangle1.Bottom - 3),
        new Point(rectangle1.Left, rectangle2.Bottom)
      });
      if (calloutSide == CalloutSide.Left)
      {
        if (rectangle2.Height < radius)
          balloonPath.AddLines(new Point[3]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(hotSpot.X, rectangle2.Top + rectangle2.Height / 2),
            new Point(rectangle1.Left, rectangle2.Top)
          });
        else if (flag1)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(rectangle1.Left, hotSpot.Y + radius / 2),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(rectangle1.Left, hotSpot.Y - radius / 2),
            new Point(rectangle1.Left, rectangle2.Top)
          });
        else if (flag2)
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(rectangle1.Left, hotSpot.Y + radius),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(rectangle1.Left, hotSpot.Y),
            new Point(rectangle1.Left, rectangle2.Top)
          });
        else
          balloonPath.AddLines(new Point[5]
          {
            new Point(rectangle1.Left, rectangle2.Bottom),
            new Point(rectangle1.Left, hotSpot.Y),
            new Point(hotSpot.X, hotSpot.Y),
            new Point(rectangle1.Left, hotSpot.Y - radius),
            new Point(rectangle1.Left, rectangle2.Top)
          });
      }
      else
        balloonPath.AddLine(rectangle1.Left, rectangle2.Bottom, rectangle1.Left, rectangle2.Top);
      return balloonPath;
    }

    protected void UpdateRegion(bool force)
    {
      if (!force && !this.Visible)
      {
        this.NeedToUpdateRegion = true;
      }
      else
      {
        Region region1 = this.Region;
        if (this.path != null)
          this.path.Dispose();
        this.path = this.UpdatePath();
        Region region2 = new Region(this.path);
        GraphicsPath path = (GraphicsPath) this.path.Clone();
        using (Pen pen = new Pen(SystemColors.InfoText))
          path.Widen(pen);
        region2.Union(path);
        path.Dispose();
        region2.Exclude(new Rectangle(this._BalloonContents.Left, this._BalloonContents.Top, 3, 3));
        region2.Exclude(new Rectangle(this._BalloonContents.Right - 2, this._BalloonContents.Top, 3, 3));
        region2.Exclude(new Rectangle(this._BalloonContents.Left, this._BalloonContents.Bottom - 2, 3, 3));
        region2.Exclude(new Rectangle(this._BalloonContents.Right - 2, this._BalloonContents.Bottom - 2, 3, 3));
        region2.Exclude(new Rectangle(this._BalloonContents.Right, this._BalloonContents.Top + 6, 1, 1));
        this.Region = region2;
        region1?.Dispose();
        this.NeedToUpdateRegion = false;
      }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
      if (this.Visible)
        this.UpdateRegion(true);
      else
        this.NeedToUpdateRegion = true;
      base.OnSizeChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      if (!this.CustomPaint)
      {
        using (Pen pen = new Pen(SystemColors.InfoText))
          e.Graphics.DrawPath(pen, this.path);
        int x = this._BalloonContents.Left + 8;
        if (this.HasImage)
        {
          Size imageSize = this.ImageSize;
          int y = this._BalloonContents.Top + (this._BalloonContents.Height - imageSize.Height) / 2;
          if (this.ImageList != null && this.ImageIndex >= 0)
            this.ImageList.Draw(e.Graphics, x, y, this.ImageIndex);
          else
            e.Graphics.DrawIcon(this.GetStandardIcon(), new Rectangle(x, y, imageSize.Width, imageSize.Height));
          x += this.ImageSize.Width + 4;
        }
        using (Brush brush = (Brush) new SolidBrush(this.ForeColor))
          e.Graphics.DrawString(this.Text, this.Font, brush, new PointF((float) x, (float) (this._BalloonContents.Top + 8)), StringFormat.GenericTypographic);
      }
      else
        base.OnPaint(e);
    }

    protected override Point OffsetForControl(Control c) => new Point(c.Width / 2, 0);

    protected override Size DefaultSize
    {
      get
      {
        using (Graphics graphics = this.CreateGraphics())
        {
          SizeF sizeF = graphics.MeasureString(this.Text, this.Font, new PointF(0.0f, 0.0f), StringFormat.GenericTypographic);
          Size imageSize = this.ImageSize;
          if (imageSize.Width > 0)
            imageSize.Width += 4;
          Size defaultSize = new Size((int) sizeF.Width + 16 + imageSize.Width, Math.Max((int) sizeF.Height, imageSize.Height) + 16);
          if (this.CalloutSide == CalloutSide.Left || this.CalloutSide == CalloutSide.Right)
            defaultSize.Width += this.radius;
          else
            defaultSize.Height += this.radius;
          defaultSize.Width = Math.Max(defaultSize.Width, this.radius * 3);
          defaultSize.Height = Math.Max(defaultSize.Height, this.radius * 3);
          return defaultSize;
        }
      }
    }

    public static SizeF CalculateBalloonSize(
      SizeF contentSize,
      CalloutSide calloutSide,
      int radius)
    {
      bool flag = calloutSide == CalloutSide.Left || calloutSide == CalloutSide.Right;
      return new SizeF(Math.Max((float) (radius * 3), (float) ((double) contentSize.Width + 16.0 + (flag ? (double) radius : 0.0))), Math.Max((float) (radius * 3), (float) ((double) contentSize.Height + 16.0 + (flag ? 0.0 : (double) radius))));
    }

    [DefaultValue(MessageBoxIcon.None)]
    public MessageBoxIcon StandardIcon
    {
      get => this._StandardIcon;
      set
      {
        if (value == this._StandardIcon)
          return;
        this._StandardIcon = value;
        this._ImageIndex = -1;
        this.UpdateSize(false);
      }
    }

    protected bool HasImage => this._ImageList != null && this._ImageIndex >= 0 || this._StandardIcon != MessageBoxIcon.None;

    protected Size ImageSize
    {
      get
      {
        if (this._ImageList != null && this._ImageIndex >= 0)
          return this._ImageList.ImageSize;
        if (this._StandardIcon == MessageBoxIcon.None)
          return Size.Empty;
        Size size = this.GetStandardIcon().Size;
        size.Width /= 2;
        size.Height /= 2;
        return size;
      }
    }

    protected Icon GetStandardIcon()
    {
      switch (this._StandardIcon)
      {
        case MessageBoxIcon.Hand:
          return SystemIcons.Error;
        case MessageBoxIcon.Question:
          return SystemIcons.Question;
        case MessageBoxIcon.Exclamation:
          return SystemIcons.Warning;
        case MessageBoxIcon.Asterisk:
          return SystemIcons.Information;
        default:
          return (Icon) null;
      }
    }

    [DefaultValue(-1)]
    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        if (value == this._ImageIndex)
          return;
        if (value >= 0)
          this._StandardIcon = MessageBoxIcon.None;
        this._ImageIndex = value;
        this.UpdateSize(false);
        if (!this.Visible || !this.HasImage)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(null)]
    public ImageList ImageList
    {
      get => this._ImageList;
      set
      {
        if (value == this._ImageList)
          return;
        if (value != null)
          this._StandardIcon = MessageBoxIcon.None;
        this._ImageList = value;
        this.UpdateSize(false);
        if (!this.Visible || !this.HasImage)
          return;
        this.Invalidate();
      }
    }

    public CalloutSide CalloutSide
    {
      get => this._CalloutSide;
      set
      {
        if (value == this._CalloutSide)
          return;
        this._CalloutSide = value;
        this.UpdateRegion(false);
      }
    }

    public float CalloutPosition
    {
      get => this._CalloutPosition;
      set
      {
        if ((double) value < 0.0 || (double) value > 1.0)
          throw new ArgumentOutOfRangeException(nameof (value), (object) value, "CalloutPosition must be between 0 and 1, inclusive.");
        if ((double) value == (double) this._CalloutPosition)
          return;
        this._CalloutPosition = value;
        this.UpdateRegion(false);
      }
    }

    protected override void AdjustLocation(ref Point location)
    {
    }

    protected override void OnAlignmentChanged()
    {
      switch (this.TipAlignment)
      {
        case ContentAlignment.TopLeft:
          this._CalloutPosition = 0.0f;
          this._CalloutSide = CalloutSide.Top;
          break;
        case ContentAlignment.TopCenter:
          this._CalloutPosition = 0.5f;
          this._CalloutSide = CalloutSide.Top;
          break;
        case ContentAlignment.TopRight:
          this._CalloutPosition = 1f;
          this._CalloutSide = CalloutSide.Top;
          break;
        case ContentAlignment.MiddleLeft:
          this._CalloutPosition = 0.5f;
          this._CalloutSide = CalloutSide.Left;
          break;
        case ContentAlignment.MiddleCenter:
          this._CalloutPosition = 0.5f;
          this._CalloutSide = CalloutSide.Bottom;
          break;
        case ContentAlignment.MiddleRight:
          this._CalloutPosition = 0.5f;
          this._CalloutSide = CalloutSide.Right;
          break;
        case ContentAlignment.BottomLeft:
          this._CalloutPosition = 0.0f;
          this._CalloutSide = CalloutSide.Bottom;
          break;
        case ContentAlignment.BottomCenter:
          this._CalloutPosition = 0.5f;
          this._CalloutSide = CalloutSide.Bottom;
          break;
        case ContentAlignment.BottomRight:
          this._CalloutPosition = 1f;
          this._CalloutSide = CalloutSide.Bottom;
          break;
      }
      this.UpdateRegion(false);
    }

    protected override void OnBeforeShow()
    {
      base.OnBeforeShow();
      if (!this.NeedToUpdateRegion)
        return;
      this.UpdateRegion(true);
    }
  }
}
