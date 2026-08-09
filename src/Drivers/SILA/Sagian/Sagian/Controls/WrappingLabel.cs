
// Type: Sagian.Controls.WrappingLabel




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Rachel York")]
  public class WrappingLabel : ControlBase
  {
    private Container components = (Container) null;
    private bool _AutoSize = true;
    private int _ImageIndex;
    private ImageList _ImageList;
    private ImageAlign _ImageAlign = ImageAlign.Top;
    private int _Margin = 0;
    private int _TextMargin = 8;
    private int _LinkStart = 0;
    private int _LinkLength = 0;
    private LockAspect _LockAspect = LockAspect.Width;
    private Point mouseDownAt = Point.Empty;
    private ArrayList LinkBounds = new ArrayList();
    private int _UpdateCount = 0;

    public WrappingLabel()
    {
      this.InitializeComponent();
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.Name = nameof (WrappingLabel);
      this.Size = new Size(100, 23);
    }

    [DefaultValue(true)]
    public new bool AutoSize
    {
      get => this._AutoSize;
      set
      {
        if (this._AutoSize == value)
          return;
        this._AutoSize = value;
        this.UpdateFixedSize();
        this.PerformAutoSize();
      }
    }

    [DefaultValue(-1)]
    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        if (this._ImageIndex == value)
          return;
        this._ImageIndex = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    [DefaultValue(null)]
    public ImageList ImageList
    {
      get => this._ImageList;
      set
      {
        if (this._ImageList == value)
          return;
        this._ImageList = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    [DefaultValue(ImageAlign.Top)]
    public ImageAlign ImageAlign
    {
      get => this._ImageAlign;
      set
      {
        this._ImageAlign = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    [DefaultValue(0)]
    public int Margin
    {
      get => this._Margin;
      set
      {
        if (value == this._Margin)
          return;
        this._Margin = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    [DefaultValue(8)]
    public int TextMargin
    {
      get => this._TextMargin;
      set
      {
        if (value == this._TextMargin)
          return;
        this._TextMargin = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    [DefaultValue(0)]
    public int LinkStart
    {
      get => this._LinkStart;
      set
      {
        if (value == this._LinkStart)
          return;
        this._LinkStart = value;
        this.Invalidate();
      }
    }

    [DefaultValue(0)]
    public int LinkLength
    {
      get => this._LinkLength;
      set
      {
        if (value == this._LinkLength)
          return;
        this._LinkLength = value;
        this.Invalidate();
      }
    }

    [DefaultValue(LockAspect.Width)]
    public LockAspect LockAspect
    {
      get => this._LockAspect;
      set
      {
        this._LockAspect = value;
        this.UpdateFixedSize();
        this.PerformAutoSize();
      }
    }

    public event EventHandler LinkClicked;

    protected virtual void OnLinkClicked(EventArgs e)
    {
      if (this.LinkClicked == null)
        return;
      this.LinkClicked((object) this, e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
      this.PerformAutoSize();
      this.Invalidate();
      base.OnTextChanged(e);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
      this.PerformAutoSize();
      this.Invalidate();
      base.OnHandleCreated(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      this.mouseDownAt = new Point(e.X, e.Y);
      base.OnMouseDown(e);
    }

    protected override void OnClick(EventArgs e)
    {
      foreach (RectangleF linkBound in this.LinkBounds)
      {
        if (!linkBound.IsEmpty && linkBound.Contains((PointF) this.mouseDownAt))
        {
          this.OnLinkClicked(e);
          break;
        }
      }
      base.OnClick(e);
    }

    protected override void WndProc(ref Message m)
    {
      if (m.Msg == 32)
      {
        m.Result = (IntPtr) 1;
        bool flag = false;
        foreach (RectangleF linkBound in this.LinkBounds)
        {
          if (linkBound.Contains((PointF) this.PointToClient(Cursor.Position)))
          {
            Cursor.Current = Cursors.Hand;
            flag = true;
            break;
          }
        }
        if (flag)
          return;
        Cursor.Current = Cursors.Default;
      }
      else
        base.WndProc(ref m);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      int x1 = this.Margin;
      if (this._ImageList != null && this._ImageIndex != -1 && this._ImageIndex < this._ImageList.Images.Count)
      {
        Size imageSize1;
        if (this._ImageAlign == ImageAlign.Center)
        {
          ImageList imageList = this._ImageList;
          Graphics graphics = e.Graphics;
          int x2 = x1;
          int y = (this.Height - this._ImageList.ImageSize.Height) / 2;
          imageSize1 = this._ImageList.ImageSize;
          int width = imageSize1.Width;
          imageSize1 = this._ImageList.ImageSize;
          int height = imageSize1.Height;
          int imageIndex = this._ImageIndex;
          imageList.Draw(graphics, x2, y, width, height, imageIndex);
        }
        else if (this._ImageAlign == ImageAlign.Top)
        {
          ImageList imageList = this._ImageList;
          Graphics graphics = e.Graphics;
          int x3 = x1;
          int margin = this.Margin;
          Size imageSize2 = this._ImageList.ImageSize;
          int width = imageSize2.Width;
          imageSize2 = this._ImageList.ImageSize;
          int height = imageSize2.Height;
          int imageIndex = this._ImageIndex;
          imageList.Draw(graphics, x3, margin, width, height, imageIndex);
        }
        else
        {
          ImageList imageList = this._ImageList;
          Graphics graphics = e.Graphics;
          int x4 = x1;
          int y = this.Height - this.Margin - this._ImageList.ImageSize.Height;
          imageSize1 = this._ImageList.ImageSize;
          int width = imageSize1.Width;
          imageSize1 = this._ImageList.ImageSize;
          int height = imageSize1.Height;
          int imageIndex = this._ImageIndex;
          imageList.Draw(graphics, x4, y, width, height, imageIndex);
        }
        int num1 = x1;
        imageSize1 = this._ImageList.ImageSize;
        int num2 = imageSize1.Width + this.TextMargin;
        x1 = num1 + num2;
      }
      int width1 = this.Width - x1 - this.Margin;
      SizeF sizeF = e.Graphics.MeasureString(this.Text, this.Font, width1, StringFormat.GenericTypographic);
      RectangleF rectangleF = new RectangleF((float) x1, (float) Math.Round((double) this.Margin + ((double) (this.Height - 2 * this.Margin) - (double) Math.Min(sizeF.Height, (float) (this.Height - 2 * this.Margin))) / 2.0), (float) width1, sizeF.Height + 1f);
      if (this.Enabled)
      {
        using (Brush brush1 = (Brush) new SolidBrush(this.ForeColor))
        {
          if (this.LinkStart >= 0 && this.LinkStart <= this.Text.Length && this.LinkLength > 0)
          {
            using (Brush brush2 = (Brush) new SolidBrush(Color.FromArgb(0, 0, (int) byte.MaxValue)))
            {
              PointF location = rectangleF.Location;
              float top = rectangleF.Top;
              TextRendering.RenderText(this.Text.Substring(0, this.LinkStart), e.Graphics, this.Font, brush1, rectangleF, ref location, ref top);
              string str = this.Text.Substring(this.LinkStart, this.LinkLength);
              StringBuilder stringBuilder = new StringBuilder(str.Length * 2, str.Length * 2);
              foreach (char ch in str)
              {
                stringBuilder.Append('&');
                stringBuilder.Append(ch);
              }
              TextRendering.RenderText(stringBuilder.ToString(), e.Graphics, this.Font, brush2, rectangleF, ref location, ref top, this.LinkBounds);
              TextRendering.RenderText(this.Text.Substring(this.LinkStart + this.LinkLength), e.Graphics, this.Font, brush1, rectangleF, ref location, ref top);
            }
          }
          else
          {
            e.Graphics.DrawString(this.Text, this.Font, brush1, rectangleF, StringFormat.GenericTypographic);
            this.LinkBounds.Clear();
          }
        }
      }
      else
        ControlPaint.DrawStringDisabled(e.Graphics, this.Text, this.Font, this.BackColor, rectangleF, StringFormat.GenericTypographic);
    }

    protected bool AutoSizingHeight => this.LockAspect == LockAspect.Width;

    protected override void SetBoundsCore(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this.IsHandleCreated && this.AutoSize && !this.Updating)
      {
        Size size = Size.Ceiling(this.CalculatePreferredSize(width, height));
        if (this.AutoSizingHeight)
          base.SetBoundsCore(x, y, width, size.Height, BoundsSpecified.Height | specified);
        else
          base.SetBoundsCore(x, y, size.Width, height, BoundsSpecified.Width | specified);
      }
      else
        base.SetBoundsCore(x, y, width, height, specified);
    }

    protected SizeF CalculatePreferredSize(int width, int height)
    {
      SizeF preferredSize = new SizeF((float) (2 * this.Margin), (float) (2 * this.Margin));
      if (this._ImageList != null && this._ImageIndex != -1 && this._ImageIndex < this._ImageList.Images.Count)
      {
        preferredSize.Width += (float) (this._ImageList.ImageSize.Width + this.TextMargin);
        preferredSize.Height += (float) this._ImageList.ImageSize.Height;
      }
      Bitmap bitmap = (Bitmap) null;
      Graphics graphics;
      if (this.IsHandleCreated)
      {
        graphics = this.CreateGraphics();
      }
      else
      {
        bitmap = new Bitmap(1, 1);
        graphics = Graphics.FromImage((Image) bitmap);
      }
      try
      {
        if (this.AutoSizingHeight)
        {
          SizeF sizeF = graphics.MeasureString(this.Text, this.Font, (int) ((double) width - (double) preferredSize.Width), StringFormat.GenericTypographic);
          preferredSize.Height = Math.Max(preferredSize.Height, sizeF.Height + (float) (this.Margin * 2));
        }
        else
        {
          double width1 = (double) preferredSize.Width;
          int width2 = this.Parent != null ? this.Parent.Width : Screen.PrimaryScreen.WorkingArea.Width;
          SizeF sizeF = graphics.MeasureString(this.Text, this.Font, width2, StringFormat.GenericTypographic);
          preferredSize.Width += sizeF.Width;
        }
      }
      finally
      {
        bitmap?.Dispose();
        graphics.Dispose();
      }
      return preferredSize;
    }

    protected void UpdateFixedSize()
    {
      if (this.AutoSizingHeight)
        this.SetStyle(ControlStyles.FixedHeight, this._AutoSize);
      else
        this.SetStyle(ControlStyles.FixedWidth, this._AutoSize);
    }

    protected void PerformAutoSize()
    {
      if (!this._AutoSize)
        return;
      this.BeginUpdate();
      try
      {
        Size size = Size.Ceiling(this.CalculatePreferredSize(this.Width, this.Height));
        if (this.AutoSizingHeight)
          this.Height = size.Height;
        else
          this.Width = size.Width;
      }
      finally
      {
        this.EndUpdate();
      }
    }

    public void BeginUpdate() => ++this._UpdateCount;

    public void EndUpdate()
    {
      if (this._UpdateCount > 0)
        --this._UpdateCount;
      if (this._UpdateCount != 0)
        return;
      this.Invalidate();
    }

    public bool Updating => this._UpdateCount > 0;
  }
}
