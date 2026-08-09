
// Type: Sagian.Controls.ScrollableControlBase




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ScrollableControlBase : Control
  {
    private bool _TrackScrollbars = true;
    private bool _AllowVerticalScrollbar = true;
    private bool _AllowHorizontalScrollbar = true;
    private bool _HorzThumbtrack = false;
    private bool _VertThumbtrack = false;
    private bool _UpdatingScrollbars = false;

    public event EventHandler ScrollPositionChanged;

    protected virtual void OnScrollPositionChanged(EventArgs e)
    {
      if (this.ScrollPositionChanged == null)
        return;
      this.ScrollPositionChanged((object) this, e);
    }

    [Browsable(false)]
    protected virtual Size VirtualSize => this.ClientSize;

    protected virtual int LineHeight => 1;

    protected virtual int LineWidth => 1;

    protected virtual int PageHeight => this.ClientSize.Height;

    protected virtual int PageWidth => this.ClientSize.Width;

    [DefaultValue(true)]
    [Description("When true, updates the control dynamically as the scrollbar is moved.")]
    [Category("Behavior")]
    public bool TrackScrollbars
    {
      get => this._TrackScrollbars;
      set => this._TrackScrollbars = value;
    }

    [Category("Behavior")]
    [DefaultValue(true)]
    [Description("Show vertical scrollbar when necessary?  If this is false, it will never be shown.")]
    public bool AllowVerticalScrollbar
    {
      get => this._AllowVerticalScrollbar;
      set
      {
        if (this._AllowVerticalScrollbar == value)
          return;
        this._AllowVerticalScrollbar = value;
        this.UpdateScrollbars();
      }
    }

    [Description("Show horizontal scrollbar when necessary?  If this is false, it will never be shown.")]
    [DefaultValue(true)]
    [Category("Behavior")]
    public bool AllowHorizontalScrollbar
    {
      get => this._AllowHorizontalScrollbar;
      set => this._AllowHorizontalScrollbar = value;
    }

    protected int VertScrollPos => this.IsHandleCreated ? NativeMethods.GetScrollPos(this.Handle, 1) : 0;

    protected int HorzScrollPos => this.IsHandleCreated ? NativeMethods.GetScrollPos(this.Handle, 0) : 0;

    public void ScrollHBy(int deltaX)
    {
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
      int horzScrollPos = this.HorzScrollPos;
      int pos = Math.Max(Math.Min(horzScrollPos + deltaX, lpsi.nMax - this.ClientSize.Width), lpsi.nMin);
      if (pos == horzScrollPos)
        return;
      this.ScrollHTo(pos);
    }

    public void ScrollVBy(int deltaY)
    {
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
      int vertScrollPos = this.VertScrollPos;
      int pos = Math.Max(Math.Min(vertScrollPos + deltaY, lpsi.nMax - this.ClientSize.Height), lpsi.nMin);
      if (pos == vertScrollPos)
        return;
      this.ScrollVTo(pos);
    }

    public void ScrollHTo(int pos)
    {
      if (pos < 0)
        return;
      int horzScrollPos = this.HorzScrollPos;
      if (horzScrollPos == pos)
        return;
      NativeMethods.RECT prcUpdate = new NativeMethods.RECT();
      NativeMethods.SetScrollPos(this.Handle, 0, pos, true);
      NativeMethods.ScrollWindowEx(this.Handle, horzScrollPos - pos, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref prcUpdate, 1);
      this.Invalidate(NativeMethods.RECT.ToRectangle(prcUpdate), true);
      this.OnScrollPositionChanged(EventArgs.Empty);
    }

    public void ScrollVTo(int pos)
    {
      int vertScrollPos = this.VertScrollPos;
      if (vertScrollPos == pos)
        return;
      int val2 = Math.Max(this.VirtualSize.Height - this.ClientSize.Height, 0);
      pos = Math.Max(pos, 0);
      pos = Math.Min(pos, val2);
      int dy = vertScrollPos - pos;
      NativeMethods.RECT prcUpdate = new NativeMethods.RECT();
      NativeMethods.ScrollWindowEx(this.Handle, 0, dy, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref prcUpdate, 1);
      this.Invalidate(NativeMethods.RECT.ToRectangle(prcUpdate), true);
      NativeMethods.SetScrollPos(this.Handle, 1, pos, true);
      this.OnScrollPositionChanged(EventArgs.Empty);
    }

    protected internal int HorzScrollHeight => !this.HorzScrollbarShowing ? 0 : SystemInformation.HorizontalScrollBarHeight;

    protected internal int VertScrollWidth => !this.VertScrollbarShowing ? 0 : SystemInformation.VerticalScrollBarWidth;

    protected bool HorzScrollbarShowing
    {
      get
      {
        if (!this.IsHandleCreated)
          return false;
        NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
        lpsi.fMask = 1U;
        NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
        return lpsi.nMax > this.ClientSize.Width;
      }
    }

    protected bool VertScrollbarShowing
    {
      get
      {
        if (!this.IsHandleCreated)
          return false;
        NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
        lpsi.fMask = 1U;
        NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
        return lpsi.nMax > this.ClientSize.Height;
      }
    }

    public virtual void UpdateScrollbars()
    {
      if (!this.IsHandleCreated)
        return;
      Size size;
      int num1;
      if (!this.AllowVerticalScrollbar)
      {
        num1 = 0;
      }
      else
      {
        size = this.VirtualSize;
        num1 = size.Height;
      }
      int max1 = num1;
      int num2;
      if (!this.AllowHorizontalScrollbar)
      {
        num2 = 0;
      }
      else
      {
        size = this.VirtualSize;
        num2 = size.Width;
      }
      int max2 = num2;
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      size = this.ClientSize;
      int height = size.Height;
      NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
      if (lpsi.nMax != max1 || (long) lpsi.nPage != (long) height)
      {
        lpsi = new NativeMethods.SCROLLINFO(0, max1, height);
        NativeMethods.SetScrollInfo(this.Handle, 1, ref lpsi, true);
      }
      size = this.ClientSize;
      int width = size.Width;
      NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
      if (lpsi.nMax == max2 && (long) lpsi.nPage == (long) width)
        return;
      lpsi = new NativeMethods.SCROLLINFO(0, max2, width);
      NativeMethods.SetScrollInfo(this.Handle, 0, ref lpsi, true);
    }

    public event EventHandler ThumbtrackChanged;

    protected virtual void OnThumbtrackChanged(EventArgs e)
    {
      if (this.ThumbtrackChanged == null)
        return;
      this.ThumbtrackChanged((object) this, e);
    }

    public bool HorzThumbtrack => this._HorzThumbtrack;

    protected void SetHorzThumbtrack(bool value)
    {
      if (this._HorzThumbtrack == value)
        return;
      this._HorzThumbtrack = value;
      this.OnThumbtrackChanged(EventArgs.Empty);
    }

    public bool VertThumbtrack => this._VertThumbtrack;

    protected void SetVertThumbtrack(bool value)
    {
      if (this._VertThumbtrack == value)
        return;
      this._VertThumbtrack = value;
      this.OnThumbtrackChanged(EventArgs.Empty);
    }

    private void WhenResized()
    {
      if (this._UpdatingScrollbars)
        return;
      this._UpdatingScrollbars = true;
      try
      {
        this.UpdateScrollbars();
      }
      finally
      {
        this._UpdatingScrollbars = false;
      }
    }

    protected override void OnResize(EventArgs e)
    {
      this.WhenResized();
      base.OnResize(e);
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 7:
        case 8:
          this.Invalidate();
          this.Update();
          base.WndProc(ref m);
          break;
        case 31:
        case 533:
          this.Update();
          base.WndProc(ref m);
          break;
        case 276:
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              this.ScrollHBy(-this.LineWidth);
              break;
            case 1:
              this.ScrollHBy(this.LineWidth);
              break;
            case 2:
              this.ScrollHBy(-this.PageWidth);
              break;
            case 3:
              this.ScrollHBy(this.PageWidth);
              break;
            case 4:
              this.SetHorzThumbtrack(false);
              if (!this.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
                this.ScrollHTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 5:
              this.SetHorzThumbtrack(true);
              if (this.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
                this.ScrollHTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 8:
              this.SetHorzThumbtrack(false);
              break;
          }
          m.Result = IntPtr.Zero;
          break;
        case 277:
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              this.ScrollVBy(-this.LineHeight);
              break;
            case 1:
              this.ScrollVBy(this.LineHeight);
              break;
            case 2:
              this.ScrollVBy(-this.PageHeight);
              break;
            case 3:
              this.ScrollVBy(this.PageHeight);
              break;
            case 4:
              this.SetVertThumbtrack(false);
              if (!this.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
                this.ScrollVTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 5:
              this.SetVertThumbtrack(true);
              if (this.TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
                this.ScrollVTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 8:
              this.SetVertThumbtrack(false);
              break;
          }
          m.Result = IntPtr.Zero;
          break;
        default:
          base.WndProc(ref m);
          break;
      }
    }
  }
}
