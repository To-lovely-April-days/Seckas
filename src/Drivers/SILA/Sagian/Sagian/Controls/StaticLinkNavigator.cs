
// Type: Sagian.Controls.StaticLinkNavigator




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class StaticLinkNavigator : Control
  {
    private IContainer components;
    private ToolTipManager toolTipManager1;
    private Bitmap CachedBmp = (Bitmap) null;
    private LinkNavigatorHelper _Helper = new LinkNavigatorHelper();
    private int _UpdateCount = 0;
    private bool _AutoSizeHeight = true;
    private bool _AllowKeyboardControl = true;
    private Point mouseDownAt = Point.Empty;

    public event StaticLinkClickedEventHandler LinkClicked;

    public StaticLinkNavigator()
    {
      this.InitializeComponent();
      this._Helper.LinkClicked += new StaticLinkClickedEventHandler(this.OnLinkClicked);
      this.toolTipManager1.SetToolTip((Control) this, "Tooltip goes here");
      if (this.DesignMode)
        return;
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.ResetBitmap();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      this.toolTipManager1 = new ToolTipManager(this.components);
      this.toolTipManager1.AutoPopDelay = 1000;
      this.toolTipManager1.DelayHide = false;
      this.toolTipManager1.DropShadows = true;
      this.toolTipManager1.Font = new Font("Courier New", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.toolTipManager1.Style = ToolTipStyle.Standard;
      this.toolTipManager1.ToolTip += new ToolTipEventHandler(this.toolTipManager1_ToolTip);
      this.Name = nameof (StaticLinkNavigator);
      this.Size = new Size(424, 128);
    }

    public void BeginUpdate() => ++this._UpdateCount;

    public void EndUpdate() => this.EndUpdate(true);

    public void EndUpdate(bool autoSize)
    {
      if (this._UpdateCount > 0)
        --this._UpdateCount;
      if (this._UpdateCount != 0)
        return;
      if (autoSize)
        this.PerformAutoSize();
      this.ResetBitmap();
      this.Invalidate();
    }

    public bool Updating => this._UpdateCount > 0;

    [DefaultValue(true)]
    public bool AutoSizeHeight
    {
      get => this._AutoSizeHeight;
      set
      {
        if (this._AutoSizeHeight == value)
          return;
        this._AutoSizeHeight = value;
        this.SetStyle(ControlStyles.FixedWidth, this._AutoSizeHeight);
        this.PerformAutoSize();
      }
    }

    private void ResetBitmap()
    {
      if (this.CachedBmp != null)
        this.CachedBmp.Dispose();
      this.CachedBmp = (Bitmap) null;
    }

    protected void PerformAutoSize()
    {
      if (!this._AutoSizeHeight || this.Updating)
        return;
      this.BeginUpdate();
      try
      {
        this.CreateBitmap();
        this.Height = this.OptimalHeight;
      }
      finally
      {
        this.EndUpdate(false);
      }
    }

    protected override void SetBoundsCore(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this._AutoSizeHeight && !this.Updating)
      {
        this.CreateBitmap(width);
        base.SetBoundsCore(x, y, width, this.OptimalHeight, specified);
      }
      else
        base.SetBoundsCore(x, y, width, height, specified);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      if (this.CachedBmp == null)
        this.CreateBitmap();
      if (this.CachedBmp == null)
        return;
      e.Graphics.DrawImageUnscaled((Image) this.CachedBmp, 0, 0);
    }

    private void CreateBitmap(int width)
    {
      if (width == 0)
        return;
      this.ResetBitmap();
      if (this.CachedBmp != null)
        this.CachedBmp.Dispose();
      this.CachedBmp = this._AutoSizeHeight ? new Bitmap(width, 1200) : new Bitmap(width, this.Height);
      using (Graphics g = Graphics.FromImage((Image) this.CachedBmp))
        this._Helper.DrawTo(g, new Rectangle(0, 0, this.CachedBmp.Width, this.CachedBmp.Height), this.Font, this.BackColor);
    }

    private void CreateBitmap() => this.CreateBitmap(this.Width);

    [DefaultValue(8)]
    public int Margin
    {
      get => this._Helper.Margin;
      set
      {
        if (value == this.Margin)
          return;
        this._Helper.Margin = value;
        this.PerformAutoSize();
        this.Invalidate();
      }
    }

    public int OptimalHeight => this._Helper.OptimalHeight;

    public override string Text => this._Helper.Text;

    public Color DefaultLinkColor
    {
      get => this._Helper.DefaultLinkColor;
      set
      {
        if (!(value != this.DefaultLinkColor))
          return;
        this._Helper.DefaultLinkColor = value;
        this.Invalidate();
      }
    }

    protected bool ShouldSerializeDefaultLinkColor() => this.DefaultLinkColor != Color.Blue;

    [DefaultValue(true)]
    public bool AllowKeyboardControl
    {
      get => this._AllowKeyboardControl;
      set => this._AllowKeyboardControl = value;
    }

    internal LinkNavigatorHelper.LinkEntry[] Links => this._Helper.Links;

    private void OnLinkClicked(object sender, StaticLinkClickedEventArgs e)
    {
      this.Invalidate();
      if (this.LinkClicked == null)
        return;
      this.LinkClicked((object) this, e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      this.mouseDownAt = new Point(e.X, e.Y);
      base.OnMouseDown(e);
    }

    protected override void OnClick(EventArgs e)
    {
      this._Helper.FireLinkClickedEvent(this.mouseDownAt);
      base.OnClick(e);
    }

    public virtual void Clear()
    {
      this._Helper.Clear();
      this.PerformAutoSize();
      this.Invalidate();
    }

    protected override void WndProc(ref Message m)
    {
      if (m.Msg == 32)
      {
        m.Result = (IntPtr) 1;
        if (this._Helper.IsOnLink(this.PointToClient(Cursor.Position)))
          Cursor.Current = Cursors.Hand;
        else
          Cursor.Current = Cursors.Default;
      }
      else
        base.WndProc(ref m);
    }

    protected void TabToPreviousLink()
    {
      this._Helper.TabToPreviousLink();
      this.Invalidate();
    }

    protected void TabToNextLink()
    {
      this._Helper.TabToNextLink();
      this.Invalidate();
    }

    public LinkNavigatorHelper.LinkEntry FindLink(int startIndex) => this._Helper.FindLink(startIndex);

    public void SetLinkTooltip(int linkStartIndex, string tooltip)
    {
      LinkNavigatorHelper.LinkEntry link = this.FindLink(linkStartIndex);
      if (link == null)
        throw new ArgumentException("There is no link that starts at the given index.", nameof (linkStartIndex));
      link.Tooltip = tooltip;
    }

    public virtual void ChangeLinkColor(int linkStartIndex, Color newColor)
    {
      this._Helper.ChangeLinkColor(linkStartIndex, newColor);
      this.Invalidate();
    }

    protected override bool ProcessDialogKey(Keys key)
    {
      if (this.AllowKeyboardControl)
      {
        switch (key)
        {
          case Keys.Tab:
          case Keys.Tab | Keys.Shift:
            if ((key & Keys.Shift) != Keys.None)
            {
              this.TabToPreviousLink();
              break;
            }
            this.TabToNextLink();
            break;
          case Keys.Space:
            if (this._Helper.FocusedLink != null)
            {
              this._Helper.FireLinkClickedEvent(this._Helper.FocusedLink);
              break;
            }
            break;
        }
      }
      return base.ProcessDialogKey(key);
    }

    public LinkNavigatorHelper.TextEntry TextAtPoint(Point p) => this._Helper.TextAtPoint(p);

    public LinkNavigatorHelper.LinkEntry GetLinkByIndex(int index) => this._Helper.Links[index];

    private void toolTipManager1_ToolTip(object sender, ToolTipEventArgs e)
    {
      LinkNavigatorHelper.TextEntry textEntry = this.TextAtPoint(this.PointToClient(Control.MousePosition));
      if (textEntry is LinkNavigatorHelper.LinkEntry)
      {
        LinkNavigatorHelper.LinkEntry linkEntry = (LinkNavigatorHelper.LinkEntry) textEntry;
        e.ShowAtCursor = true;
        e.ToolTip = linkEntry.Tooltip;
      }
      else
        e.ToolTip = string.Empty;
    }

    public void AddText(string text, Font font, Color color)
    {
      this._Helper.AddText(text, font, color);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddText(string text, Font font)
    {
      this._Helper.AddText(text, font, this.ForeColor);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddText(string text)
    {
      this._Helper.AddText(text, this.Font, this.ForeColor);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(string text, Font font, Color color)
    {
      this._Helper.AddLink(text, font, color);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(string text, Color color)
    {
      this._Helper.AddLink(text, this.Font, color);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(string text)
    {
      this._Helper.AddLink(text, this.Font, this.DefaultLinkColor);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(string text, Color color, Delegate callback, params object[] args)
    {
      this._Helper.AddLink(text, this.Font, color, callback, args);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(string text, Font font, Delegate callback, params object[] args)
    {
      this._Helper.AddLink(text, font, this.DefaultLinkColor, callback, args);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(string text, Delegate callback, params object[] args)
    {
      this._Helper.AddLink(text, this.Font, this.DefaultLinkColor, callback, args);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddLink(
      string text,
      Font font,
      Color color,
      Delegate callback,
      params object[] args)
    {
      this._Helper.AddLink(text, font, color, callback, args);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }

    public void AddImage(Image img)
    {
      this._Helper.AddImage(img, this.Font);
      if (this.Updating)
        return;
      this.PerformAutoSize();
      this.Invalidate();
    }
  }
}
