
// Type: Sagian.Controls.DripDropPanel




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [ToolboxBitmap(typeof (DripDropPanel), "Panels.DripDropPanel.bmp")]
  [Designer(typeof (ParentControlDesigner))]
  public class DripDropPanel : ContainerControlBase, ISupportInitialize
  {
    protected internal static AnimationManager Manager = new AnimationManager();
    private Container components = (Container) null;
    private Animation _Animation;
    private Color _headerFore = SystemColors.ActiveCaptionText;
    private Color _headerBack = SystemColors.ActiveCaption;
    private int _headerSize = 19;
    private bool _mouseDownOnButton;
    private bool _mouseDownOnHeader;
    private bool _collapsed;
    private int _expandedSize;
    private bool _Animate = true;
    private int _updateCount = 0;
    private bool _mouseInButton;
    private bool _mouseInRect;
    private int _halfHeaderSize = 9;
    private bool _headerClick = true;
    private bool _canAnimate = true;
    private bool _autoExpand = false;
    private bool _mouseDownCollapsed = false;
    private bool _wordWrap = false;
    private int _margin = 4;
    private ImageList _ImageList = (ImageList) null;
    private int _ImageIndex = -1;
    private LeftRightAlignment _ImageAlignment = LeftRightAlignment.Left;
    private StringTrimming _trimming = StringTrimming.EllipsisWord;
    private DripDropState _state = DripDropState.Invalid;
    private Bitmap _HeaderBitmap;

    public DripDropPanel()
    {
      this.InitializeComponent();
      this._Animation = (Animation) new SineAnimation(DripDropPanel.Manager);
      this._Animation.Active = true;
      this._Animation.Increasing = true;
      this._Animation.MoveToEnd();
      this._Animation.Animate += new AnimateEventHandler(this.OnAnimate);
      this._Animation.AnimationEnd += new EventHandler(this.OnAnimateEnd);
      this.SetStyle(ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.DisposeHeaderBitmap();
        this.Animation.Active = false;
        this._canAnimate = false;
        if (this.components != null)
          this.components.Dispose();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.Name = nameof (DripDropPanel);
      this.Size = new Size(184, 192);
    }

    public void BeginInit()
    {
      this._Animation.Active = false;
      this._canAnimate = false;
    }

    public void EndInit()
    {
      if (this.IsCollapsed)
      {
        this._state = DripDropState.Collapsed;
        this._Animation.Increasing = false;
        this._Animation.MoveToStart();
      }
      else
      {
        this._Animation.Increasing = true;
        this._Animation.MoveToEnd();
        this._state = DripDropState.Expanded;
      }
      this._canAnimate = true;
      this._Animation.Active = true;
    }

    protected virtual double DesiredHeight => !(this.Parent is DripDropContainer parent) || parent.DripDropPanelLayout != DripDropPanelLayout.Fill ? (double) this.ExpandedSize : parent.DesiredPanelHeight(this);

    protected internal void OnAnimate(object sender, AnimateEventArgs e)
    {
      this.BeginUpdate();
      this.Height = this.HeaderSize + (int) Math.Round((this.DesiredHeight - (double) this.HeaderSize) * this.Animation.Value);
      this.Invalidate(this.ButtonRectangle);
      this.EndUpdate();
    }

    protected internal void OnAnimateEnd(object sender, EventArgs e)
    {
      if (this.State == DripDropState.Collapsing)
      {
        this.ChangeState(DripDropState.Collapsed);
      }
      else
      {
        if (this.State != DripDropState.Expanding)
          return;
        this.ChangeState(DripDropState.Expanded);
      }
    }

    protected internal void BeginUpdate() => ++this._updateCount;

    protected internal void EndUpdate()
    {
      if (this._updateCount <= 0)
        return;
      --this._updateCount;
    }

    protected bool Updating => this._updateCount > 0;

    protected bool CanAnimate
    {
      get
      {
        if (this.IsDisposed || this.Disposing || this.DesignMode || !this._canAnimate || !this.Visible || !this.IsHandleCreated)
          return false;
        if (this._Animate && !this.InContainer)
          return true;
        return this.InContainer && (this.Parent as DripDropContainer).AnimatePanels;
      }
    }

    protected internal void ChangeState(DripDropState state)
    {
      switch (state)
      {
        case DripDropState.Collapsed:
          if (this.CanAnimate && this._state != DripDropState.Collapsing)
          {
            this.ChangeState(DripDropState.Collapsing);
            break;
          }
          this._Animation.Increasing = false;
          this._Animation.MoveToStart();
          this._state = state;
          if (!this.CanAnimate || !this.InContainer)
          {
            this.BeginUpdate();
            this.Height = this.HeaderSize;
            this.EndUpdate();
          }
          this.Invalidate(this.ButtonRectangle);
          this.OnCollapsed();
          break;
        case DripDropState.Collapsing:
          if (this._state == DripDropState.Collapsed)
            break;
          this._Animation.Increasing = false;
          if (!this.CanAnimate)
          {
            this.ChangeState(DripDropState.Collapsed);
            break;
          }
          this._state = state;
          break;
        case DripDropState.Expanded:
          if (this.InContainer)
            (this.Parent as DripDropContainer).OnExpanded(this);
          if (this.CanAnimate && this._state != DripDropState.Expanding)
          {
            this.ChangeState(DripDropState.Expanding);
            break;
          }
          this._Animation.Increasing = true;
          this._Animation.MoveToEnd();
          this._state = state;
          if (!this.CanAnimate || !this.InContainer)
          {
            this.BeginUpdate();
            this.Height = (int) this.DesiredHeight;
            this.EndUpdate();
          }
          this.Invalidate(this.ButtonRectangle);
          this.OnExpanded();
          break;
        case DripDropState.Expanding:
          if (this._state == DripDropState.Expanded)
            break;
          this._Animation.Increasing = true;
          if (!this.CanAnimate)
          {
            this.ChangeState(DripDropState.Expanded);
            break;
          }
          this._state = state;
          break;
        case DripDropState.Invalid:
          throw new ArgumentException("Cannot transition to an invalid state.", nameof (state));
      }
    }

    protected bool Initializing => this._state == DripDropState.Invalid;

    protected internal bool IsAnimating => this.Animation != null && this.Animation.IsAnimating;

    protected bool InContainer => this.Parent is DripDropContainer;

    public bool Collapse()
    {
      this.IsCollapsed = true;
      return this.IsCollapsed;
    }

    public bool CollapseImmediately()
    {
      this._canAnimate = false;
      try
      {
        return this.Collapse();
      }
      finally
      {
        this._canAnimate = true;
      }
    }

    public bool Expand()
    {
      this.IsCollapsed = false;
      return !this.IsCollapsed;
    }

    public bool ExpandImmediately()
    {
      this._canAnimate = false;
      try
      {
        return this.Expand();
      }
      finally
      {
        this._canAnimate = true;
      }
    }

    internal Animation Animation => this._Animation;

    private void InvalidateBorders()
    {
      Rectangle headerRectangle = this.HeaderRectangle;
      Region region1 = new Region(this.HeaderRectangle);
      headerRectangle.Inflate(-1, -1);
      region1.Exclude(headerRectangle);
      this.Invalidate(region1);
      Rectangle buttonRectangle = this.ButtonRectangle;
      Region region2 = new Region(buttonRectangle);
      buttonRectangle.Inflate(-1, -1);
      region2.Exclude(buttonRectangle);
      this.Invalidate(region2);
    }

    protected internal bool MouseOverButton
    {
      get => this._mouseInButton;
      set
      {
        if (value == this._mouseInButton)
          return;
        this._mouseInButton = value;
        this.InvalidateBorders();
      }
    }

    protected internal bool MouseOverHeader
    {
      get => this._mouseInRect;
      set
      {
        if (value == this._mouseInRect)
          return;
        this._mouseInRect = value;
        this.InvalidateBorders();
      }
    }

    public event CancelEventHandler Expanding;

    public event EventHandler Expanded;

    public event CancelEventHandler Collapsing;

    public event EventHandler Collapsed;

    public event EventHandler HeaderClick;

    public int ExpandedSize
    {
      get => this._expandedSize;
      set
      {
        if (value == this._expandedSize)
          return;
        this._expandedSize = value;
        if (this._collapsed)
          return;
        this.SetBounds(0, 0, 0, this._expandedSize, BoundsSpecified.Height);
      }
    }

    [DefaultValue(true)]
    public bool Animate
    {
      get => this._Animate;
      set => this._Animate = value;
    }

    [DefaultValue(false)]
    public bool IsCollapsed
    {
      get => this._collapsed;
      set
      {
        if (value == this._collapsed)
          return;
        this._collapsed = value;
        if (value && !this.OnCollapsing() || !value && !this.OnExpanding())
          this._collapsed = !value;
        else if (this._collapsed)
          this.ChangeState(DripDropState.Collapsed);
        else
          this.ChangeState(DripDropState.Expanded);
      }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public DripDropState State
    {
      get => this._state;
      set => this.ChangeState(value);
    }

    protected bool ShouldSerializeState() => false;

    [DefaultValue(true)]
    public bool ClickableHeader
    {
      get => this._headerClick;
      set => this._headerClick = value;
    }

    [DefaultValue(19)]
    public int HeaderSize
    {
      get => this._headerSize;
      set
      {
        if (value == this._headerSize)
          return;
        this._headerSize = value;
        this._halfHeaderSize = this._headerSize / 2;
        this.OnLayout(new LayoutEventArgs((Control) null, (string) null));
        this.Invalidate();
      }
    }

    public override Rectangle DisplayRectangle
    {
      get
      {
        Rectangle displayRectangle = base.DisplayRectangle;
        displayRectangle.Offset(0, this._headerSize);
        displayRectangle.Height -= this._headerSize;
        return displayRectangle;
      }
    }

    public Rectangle HeaderRectangle => new Rectangle(0, 0, this.Width, this._headerSize);

    [Category("Colors")]
    public Color HeaderForeColor
    {
      get => this._headerFore;
      set
      {
        if (!(value != this._headerFore))
          return;
        this._headerFore = value;
        this.Invalidate();
      }
    }

    public bool ShouldSerializeHeaderForeColor() => this._headerFore != SystemColors.ActiveCaptionText;

    [Category("Colors")]
    public Color HeaderBackColor
    {
      get => this._headerBack;
      set
      {
        if (!(value != this._headerBack))
          return;
        this._headerBack = value;
        this.Invalidate();
      }
    }

    public bool ShouldSerializeHeaderBackColor() => this._headerBack != SystemColors.ActiveCaption;

    [DefaultValue(false)]
    [Category("Behavior")]
    public bool AutoExpand
    {
      get => this._autoExpand;
      set => this._autoExpand = value;
    }

    [DefaultValue(false)]
    [Category("Appearance")]
    public bool WordWrap
    {
      get => this._wordWrap;
      set
      {
        if (value == this._wordWrap)
          return;
        this._wordWrap = value;
        this.Invalidate(this.HeaderRectangle);
      }
    }

    [DefaultValue(StringTrimming.EllipsisWord)]
    [Category("Appearance")]
    public StringTrimming Trimming
    {
      get => this._trimming;
      set
      {
        if (value == this._trimming)
          return;
        this._trimming = value;
        this.Invalidate(this.HeaderRectangle);
      }
    }

    [DefaultValue(4)]
    [Category("Appearance")]
    public int Margin
    {
      get => this._margin;
      set
      {
        if (value == this._margin)
          return;
        this._margin = value;
        this.Invalidate(this.HeaderRectangle);
      }
    }

    [Category("Appearance")]
    [DefaultValue(null)]
    public ImageList ImageList
    {
      get => this._ImageList;
      set
      {
        if (value == this._ImageList)
          return;
        this._ImageList = value;
        this.Invalidate(this.HeaderRectangle);
      }
    }

    [Category("Appearance")]
    [DefaultValue(-1)]
    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        if (value == this._ImageIndex)
          return;
        this._ImageIndex = value;
        this.Invalidate(this.HeaderRectangle);
      }
    }

    [Category("Appearance")]
    [DefaultValue(LeftRightAlignment.Left)]
    public LeftRightAlignment ImageAlignment
    {
      get => this._ImageAlignment;
      set
      {
        if (value == this._ImageAlignment)
          return;
        this._ImageAlignment = value;
        this.Invalidate(this.HeaderRectangle);
      }
    }

    protected override void OnTextChanged(EventArgs e) => this.Invalidate(this.HeaderRectangle);

    protected override void SetBoundsCore(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this.Updating || this.IsAnimating)
        base.SetBoundsCore(x, y, width, height, specified);
      else if (this._collapsed)
      {
        base.SetBoundsCore(x, y, width, this._headerSize, specified);
      }
      else
      {
        base.SetBoundsCore(x, y, width, height, specified);
        this._expandedSize = this.Height;
      }
    }

    protected override void OnResize(EventArgs e)
    {
      this.DisposeHeaderBitmap();
      if (!this.Updating)
        this.Invalidate();
      base.OnResize(e);
    }

    private bool MouseInButton(int x, int y) => this.ButtonRectangle.Contains(x, y);

    protected override void OnMouseDown(MouseEventArgs e)
    {
      try
      {
        if ((e.Button & MouseButtons.Left) == MouseButtons.None)
          return;
        if (!this._headerClick)
        {
          this._mouseDownOnButton = this.MouseInButton(e.X, e.Y);
          if (this._mouseDownOnButton)
          {
            this._mouseDownCollapsed = this.IsCollapsed;
            this.InvalidateBorders();
          }
          this._mouseDownOnHeader = false;
        }
        else
        {
          this._mouseDownOnHeader = this.HeaderRectangle.Contains(new Point(e.X, e.Y));
          if (this._mouseDownOnHeader)
          {
            this._mouseDownCollapsed = this.IsCollapsed;
            this.InvalidateBorders();
          }
          this._mouseDownOnButton = false;
        }
      }
      finally
      {
        base.OnMouseDown(e);
      }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      if (this._mouseDownOnButton || this._mouseDownOnHeader)
      {
        this._mouseDownOnButton = false;
        this._mouseDownOnHeader = false;
        this.InvalidateBorders();
      }
      base.OnMouseUp(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      this.MouseOverButton = this.MouseInButton(e.X, e.Y);
      this.MouseOverHeader = this.HeaderRectangle.Contains(new Point(e.X, e.Y));
      base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
      this.MouseOverButton = false;
      this.MouseOverHeader = false;
      base.OnMouseLeave(e);
    }

    protected override void OnMouseHover(EventArgs e)
    {
      if (this._autoExpand && (this.MouseOverButton || this._headerClick && this.MouseOverHeader))
        this.Expand();
      base.OnMouseHover(e);
    }

    protected override void OnClick(EventArgs e)
    {
      if (this._mouseDownOnHeader || this._mouseDownOnButton)
      {
        if (this._mouseDownOnButton && this._mouseInButton || this._mouseDownOnHeader && this._mouseInRect)
          this.IsCollapsed = !this._mouseDownCollapsed;
        this.InvalidateBorders();
        this.OnHeaderClick(e);
      }
      else
        base.OnClick(e);
    }

    protected override void OnDoubleClick(EventArgs e)
    {
      if (this._mouseDownOnHeader || this._mouseDownOnButton)
      {
        if (this._mouseDownOnButton && this._mouseInButton || this._mouseDownOnHeader && this._mouseInRect)
          this.IsCollapsed = !this._mouseDownCollapsed;
        this.InvalidateBorders();
        this.OnHeaderClick(e);
      }
      base.OnDoubleClick(e);
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      if (e.KeyChar == ' ')
        this.IsCollapsed = !this.IsCollapsed;
      base.OnKeyPress(e);
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
      using (Brush brush = (Brush) new SolidBrush(this.BackColor))
        pevent.Graphics.FillRectangle(brush, this.DisplayRectangle);
    }

    private void DisposeHeaderBitmap()
    {
      if (this._HeaderBitmap == null)
        return;
      this._HeaderBitmap.Dispose();
      this._HeaderBitmap = (Bitmap) null;
    }

    private Bitmap HeaderBitmap(Graphics g)
    {
      if (this._HeaderBitmap == null)
        this._HeaderBitmap = new Bitmap(this.Width, this._headerSize, g);
      return this._HeaderBitmap;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      using (Graphics g = Graphics.FromImage((Image) this.HeaderBitmap(e.Graphics)))
      {
        using (Brush brush1 = (Brush) new SolidBrush(this._headerFore))
        {
          using (Brush brush2 = (Brush) new SolidBrush(this._headerBack))
          {
            using (Pen pen1 = new Pen(brush1, 1f))
            {
              Rectangle rectangle = new Rectangle(0, 0, this.Width, this._headerSize);
              g.FillRectangle(brush2, rectangle);
              if (this._headerClick && (this._mouseDownOnHeader || this._mouseInRect))
                ControlUtils.DrawBorder3D(g, rectangle, this.HeaderBackColor, (Control.MouseButtons & MouseButtons.Left) == MouseButtons.None ^ !this._mouseInRect);
              if (!this._headerClick && (this._mouseDownOnButton || this._mouseInButton))
                ControlUtils.DrawBorder3D(g, this.ButtonRectangle, this.HeaderBackColor, (Control.MouseButtons & MouseButtons.Left) == MouseButtons.None ^ !this._mouseInButton);
              if (this.Focused)
              {
                Rectangle buttonRectangle = this.ButtonRectangle;
                using (HatchBrush hatchBrush = new HatchBrush(HatchStyle.Percent50, this.HeaderBackColor, this.HeaderForeColor))
                {
                  using (Pen pen2 = new Pen((Brush) hatchBrush, 1f))
                    g.DrawRectangle(pen2, buttonRectangle);
                }
              }
              Rectangle layoutRectangle = new Rectangle(this._margin * 2 + 16, 0, this.Width - 16 - this._margin * 3, this._headerSize);
              if (this._ImageList != null && this._ImageIndex >= 0)
              {
                int num = this._ImageList.ImageSize.Width + this._margin;
                int x;
                if (this._ImageAlignment == LeftRightAlignment.Left)
                {
                  x = layoutRectangle.Left;
                  layoutRectangle.X += num;
                }
                else
                  x = layoutRectangle.Right - this._ImageList.ImageSize.Width;
                layoutRectangle.Width -= num;
                this._ImageList.Draw(g, x, (layoutRectangle.Height - this._ImageList.ImageSize.Height) / 2, this._ImageIndex);
              }
              StringFormat format = new StringFormat(StringFormat.GenericTypographic);
              if (!this._wordWrap)
                format.FormatFlags |= StringFormatFlags.NoWrap;
              format.LineAlignment = StringAlignment.Center;
              format.Trimming = this._trimming;
              g.DrawString(this.Text, this.Font, brush1, (RectangleF) layoutRectangle, format);
              GraphicsPath path = new GraphicsPath();
              using (path)
              {
                if (this.IsCollapsed && !this.Animation.IsAnimating)
                  path.AddLines(new Point[3]
                  {
                    new Point(this._margin + 4, this._halfHeaderSize - 4),
                    new Point(this._margin + 12, this._halfHeaderSize),
                    new Point(this._margin + 4, this._halfHeaderSize + 4)
                  });
                else
                  path.AddLines(new Point[3]
                  {
                    new Point(this._margin + 8, this._halfHeaderSize + 4),
                    new Point(this._margin + 12, this._halfHeaderSize - 4),
                    new Point(this._margin + 4, this._halfHeaderSize - 4)
                  });
                path.CloseFigure();
                if (this.Animation.IsAnimating)
                {
                  g.TranslateTransform((float) (this._margin + 8), (float) this._halfHeaderSize);
                  g.RotateTransform((float) (90.0 * this._Animation.Value - 90.0));
                  g.TranslateTransform((float) -(this._margin + 8), (float) -this._halfHeaderSize);
                }
                g.DrawPath(pen1, path);
              }
              e.Graphics.DrawImage((Image) this._HeaderBitmap, 0, 0);
            }
          }
        }
      }
      base.OnPaint(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
      this.Invalidate(this.HeaderRectangle);
      base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
      this.Invalidate(this.HeaderRectangle);
      base.OnLostFocus(e);
    }

    protected override void Select(bool directed, bool forward)
    {
      if (directed && (forward || this.IsCollapsed))
        this.Select();
      else
        base.Select(directed, forward);
    }

    protected override bool ProcessTabKey(bool forward)
    {
      if (this.IsCollapsed)
        return false;
      if (forward)
        return base.ProcessTabKey(forward);
      if (this.Focused)
        return false;
      bool flag = base.ProcessTabKey(forward);
      if (flag)
        return flag;
      this.ActiveControl = (Control) null;
      this.Select();
      return true;
    }

    protected virtual bool OnCollapsing()
    {
      if (this.Collapsing == null)
        return true;
      CancelEventArgs e = new CancelEventArgs();
      this.Collapsing((object) this, e);
      return !e.Cancel;
    }

    protected virtual void OnCollapsed()
    {
      if (this.Collapsed == null)
        return;
      this.Collapsed((object) this, EventArgs.Empty);
    }

    protected virtual bool OnExpanding()
    {
      if (this.Expanding == null)
        return true;
      CancelEventArgs e = new CancelEventArgs();
      this.Expanding((object) this, e);
      return !e.Cancel;
    }

    protected virtual void OnExpanded()
    {
      if (this.Expanded == null)
        return;
      this.Expanded((object) this, EventArgs.Empty);
    }

    protected virtual void OnHeaderClick(EventArgs e)
    {
      if (this.HeaderClick == null)
        return;
      this.HeaderClick((object) this, e);
    }

    protected internal Rectangle ButtonRectangle => new Rectangle(this._margin, this._halfHeaderSize - 8, 16, 16);
  }
}
