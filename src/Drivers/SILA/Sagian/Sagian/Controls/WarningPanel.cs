
// Type: Sagian.Controls.WarningPanel




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class WarningPanel : ControlBase
  {
    private Container components = (Container) null;
    private bool _AutoSize = true;
    private MessageBoxIcon _Icon = MessageBoxIcon.Exclamation;
    private int _TextMargin = 8;
    private int _Margin = 8;
    private int _LinkStart = 0;
    private int _LinkLength = 0;
    private bool _SmallIcon = true;
    private bool _GradientBackground = false;
    private int _UpdateCount = 0;
    private Point mouseDownAt = Point.Empty;
    private ArrayList LinkBounds = new ArrayList();

    public WarningPanel()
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
      this.BackColor = SystemColors.ControlDark;
      this.Dock = DockStyle.Bottom;
      this.Font = new Font("Tahoma", 8f);
      this.ForeColor = SystemColors.HighlightText;
      this.Name = nameof (WarningPanel);
      this.Size = new Size(100, 42);
      this.Visible = false;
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

    [DefaultValue(MessageBoxIcon.Exclamation)]
    public MessageBoxIcon Icon
    {
      get => this._Icon;
      set
      {
        if (this._Icon == value)
          return;
        bool flag = this._Icon == MessageBoxIcon.None || value == MessageBoxIcon.None;
        this._Icon = value;
        if (flag)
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

    [DefaultValue(8)]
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

    [DefaultValue(true)]
    public bool SmallIcon
    {
      get => this._SmallIcon;
      set
      {
        if (value == this._SmallIcon)
          return;
        this._SmallIcon = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    public bool GradientBackground
    {
      get => this._GradientBackground;
      set
      {
        if (value == this._GradientBackground)
          return;
        this._GradientBackground = value;
        this.Invalidate();
      }
    }

    public event EventHandler LinkClicked;

    public void BeginUpdate() => ++this._UpdateCount;

    public void EndUpdate()
    {
      if (this._UpdateCount <= 0)
        return;
      --this._UpdateCount;
    }

    public bool Updating => this._UpdateCount > 0;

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

    protected System.Drawing.Icon ActualIcon
    {
      get
      {
        switch (this._Icon)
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
            return (System.Drawing.Icon) null;
        }
      }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      if (this.GradientBackground)
      {
        using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(this.ClientRectangle, this.BackColor, ControlPaint.Dark(this.BackColor, 0.25f), 75f))
          e.Graphics.FillRectangle((Brush) linearGradientBrush, this.ClientRectangle);
      }
      System.Drawing.Icon actualIcon = this.ActualIcon;
      int margin = this.Margin;
      if (actualIcon != null)
      {
        int num = this._SmallIcon ? 2 : 1;
        Rectangle targetRect = new Rectangle(margin, (this.Height - actualIcon.Height / num) / 2, actualIcon.Width / num, actualIcon.Height / num);
        margin += targetRect.Width;
        e.Graphics.DrawIcon(actualIcon, targetRect);
      }
      int x = margin + this.TextMargin;
      int width = this.Width - x - this.Margin;
      SizeF sizeF = e.Graphics.MeasureString(this.Text, this.Font, width, StringFormat.GenericTypographic);
      RectangleF rectangleF = new RectangleF((float) x, (float) Math.Round((double) this.Margin + ((double) (this.Height - 2 * this.Margin) - (double) Math.Min(sizeF.Height, (float) (this.Height - 2 * this.Margin))) / 2.0), (float) width, sizeF.Height + 1f);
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

    protected bool AutoSizingHeight => this.Dock == DockStyle.Top || this.Dock == DockStyle.Bottom;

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
          base.SetBoundsCore(x, y, width, size.Height, specified);
        else
          base.SetBoundsCore(x, y, size.Width, height, specified);
      }
      else
        base.SetBoundsCore(x, y, width, height, specified);
    }

    protected SizeF CalculatePreferredSize(int width, int height)
    {
      SizeF preferredSize = new SizeF((float) (2 * this.Margin), (float) (2 * this.Margin));
      System.Drawing.Icon actualIcon = this.ActualIcon;
      if (actualIcon != null)
      {
        preferredSize.Width += (float) (actualIcon.Width + this.TextMargin);
        preferredSize.Height += (float) actualIcon.Height;
      }
      using (Graphics graphics = this.CreateGraphics())
      {
        if (this.AutoSizingHeight)
        {
          SizeF sizeF = graphics.MeasureString(this.Text, this.Font, (int) ((double) width - (double) preferredSize.Width), StringFormat.GenericTypographic);
          preferredSize.Height = Math.Max(preferredSize.Height, sizeF.Height + (float) (this.Margin * 2));
        }
        else
        {
          int width1 = (int) ((double) width - (double) preferredSize.Width);
          int num = this.Parent != null ? this.Parent.Width : Screen.PrimaryScreen.WorkingArea.Width;
          SizeF sizeF;
          for (sizeF = graphics.MeasureString(this.Text, this.Font, width1, StringFormat.GenericTypographic); width1 < num && (double) sizeF.Height > (double) this.Height; sizeF = graphics.MeasureString(this.Text, this.Font, width1, StringFormat.GenericTypographic))
            width1 += 10;
          preferredSize.Width += sizeF.Width;
        }
      }
      return preferredSize;
    }

    protected override void OnDockChanged(EventArgs e)
    {
      this.UpdateFixedSize();
      base.OnDockChanged(e);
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
      if (!this._AutoSize || !this.IsHandleCreated)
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
  }
}
