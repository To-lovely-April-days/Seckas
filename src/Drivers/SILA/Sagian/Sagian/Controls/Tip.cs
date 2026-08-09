
// Type: Sagian.Controls.Tip




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class Tip : Form
  {
    private static readonly bool SupportsNoActivate = Environment.OSVersion.Version.Major >= 5;
    private LocationSniffer _Sniffer;
    private Point _Offset;
    private Control _Control;
    private bool NeedToUpdateSize = true;
    private bool _CustomPaint = false;
    private ContentAlignment _Alignment = ContentAlignment.TopLeft;
    public static readonly bool SupportsShadows = Environment.OSVersion.Version.Major == 5 && Environment.OSVersion.Version.Minor >= 1 || Environment.OSVersion.Version.Major > 5;
    private bool _DropShadow = true;

    public Tip()
    {
      this.ControlBox = false;
      this.Text = (string) null;
      this.TopLevel = true;
      this.BackColor = SystemColors.Info;
      this.FormBorderStyle = FormBorderStyle.None;
      this.ShowInTaskbar = false;
      this.Enabled = false;
      this.SetStyle(ControlStyles.Selectable, false);
    }

    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams createParams = base.CreateParams;
        createParams.Style = 0;
        createParams.ExStyle = !this.TopLevel ? 0 : 8;
        if (Tip.SupportsNoActivate)
          createParams.ExStyle |= 134217728;
        createParams.ClassStyle = 2560;
        if (this.DropShadow && Tip.SupportsShadows)
          createParams.ClassStyle |= 131072;
        return createParams;
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this._Sniffer != null)
      {
        this._Sniffer.ControlToSniff = (Control) null;
        this._Sniffer = (LocationSniffer) null;
      }
      base.Dispose(disposing);
    }

    protected override void WndProc(ref Message m)
    {
      if (this.DesignMode)
      {
        base.WndProc(ref m);
      }
      else
      {
        switch (m.Msg)
        {
          case 6:
            if (((int) m.WParam & (int) byte.MaxValue) != 0)
            {
              NativeMethods.SetActiveWindow(m.LParam);
              break;
            }
            base.WndProc(ref m);
            break;
          case 33:
            m.Result = (IntPtr) 4;
            break;
          case 131:
            break;
          case 132:
            m.Result = (IntPtr) -1;
            break;
          case 134:
            m.Result = IntPtr.Zero;
            break;
          case 161:
            this.Hide();
            break;
          case 275:
            if ((int) m.WParam == 1)
            {
              this.Hide();
              NativeMethods.KillTimer(this.Handle, 1);
              break;
            }
            base.WndProc(ref m);
            break;
          default:
            base.WndProc(ref m);
            break;
        }
      }
    }

    private LocationSniffer Sniffer
    {
      get
      {
        if (this._Sniffer == null)
        {
          this._Sniffer = new LocationSniffer((Control) null);
          this._Sniffer.Activated += new EventHandler(this.ControlActivated);
          this._Sniffer.Deactivated += new EventHandler(this.ControlDeactivated);
          this._Sniffer.LocationChanged += new EventHandler(this.ControlLocationChanged);
        }
        return this._Sniffer;
      }
    }

    private void ControlActivated(object sender, EventArgs e)
    {
      if (!this.IsAllowedToReShow())
        return;
      this.MoveToLocation(this._Control);
      this.Visible = true;
    }

    private void ControlDeactivated(object sender, EventArgs e) => this.Visible = false;

    private void ControlLocationChanged(object sender, EventArgs e)
    {
      if (!this.IsAllowedToReShow())
        return;
      this.MoveToLocation(this._Control);
    }

    private void MoveToLocation(Control c)
    {
      Point screen1 = c.PointToScreen(this._Offset);
      this.AdjustLocation(ref screen1);
      Screen screen2 = Screen.PrimaryScreen;
      foreach (Screen allScreen in Screen.AllScreens)
      {
        if (allScreen.Bounds.Contains(Cursor.Position))
        {
          screen2 = allScreen;
          break;
        }
      }
      ref Point local = ref screen1;
      Point hotSpot = this.HotSpot;
      int dx = -hotSpot.X;
      hotSpot = this.HotSpot;
      int dy = -hotSpot.Y;
      local.Offset(dx, dy);
      this.ForceOnScreen(screen2, ref screen1);
      NativeMethods.SetWindowPos(this.Handle, IntPtr.Zero, screen1.X, screen1.Y, 0, 0, 81U);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
      base.OnHandleCreated(e);
      this.NeedToUpdateSize = true;
    }

    protected void UpdateSize(bool force)
    {
      if (!this.Visible && !force)
        this.NeedToUpdateSize = true;
      else
        this.Size = this.PerformGetSize();
    }

    protected virtual Point HotSpot => Point.Empty;

    protected override Size DefaultSize
    {
      get
      {
        using (Graphics graphics = this.CreateGraphics())
        {
          Size defaultSize = Size.Round(graphics.MeasureString(this.Text, this.Font, new PointF(0.0f, 0.0f), StringFormat.GenericTypographic));
          defaultSize.Width += 4;
          defaultSize.Height += 4;
          return defaultSize;
        }
      }
    }

    protected virtual Point OffsetForControl(Control c) => new Point(c.Width, 0);

    public Size PerformGetSize()
    {
      SizeEventArgs e = new SizeEventArgs(this.DefaultSize);
      this.OnGetSize(e);
      return e.Size;
    }

    protected virtual void ForceOnScreen(Screen screen, ref Point location)
    {
      Rectangle rectangle = new Rectangle(location, this.Size);
      Rectangle workingArea;
      if (rectangle.Left < screen.WorkingArea.Left)
      {
        location.X += screen.WorkingArea.Left - rectangle.Left;
      }
      else
      {
        int right1 = rectangle.Right;
        workingArea = screen.WorkingArea;
        int right2 = workingArea.Right;
        if (right1 > right2)
        {
          ref Point local = ref location;
          int x = local.X;
          int right3 = rectangle.Right;
          workingArea = screen.WorkingArea;
          int right4 = workingArea.Right;
          int num = right3 - right4;
          local.X = x - num;
        }
      }
      int top1 = rectangle.Top;
      workingArea = screen.WorkingArea;
      int top2 = workingArea.Top;
      if (top1 < top2)
      {
        ref Point local = ref location;
        int y = local.Y;
        workingArea = screen.WorkingArea;
        int num = workingArea.Top - rectangle.Top;
        local.Y = y + num;
      }
      else
      {
        int bottom1 = rectangle.Bottom;
        workingArea = screen.WorkingArea;
        int bottom2 = workingArea.Bottom;
        if (bottom1 <= bottom2)
          return;
        ref Point local = ref location;
        int y = local.Y;
        int bottom3 = rectangle.Bottom;
        workingArea = screen.WorkingArea;
        int bottom4 = workingArea.Bottom;
        int num = bottom3 - bottom4;
        local.Y = y - num;
      }
    }

    protected virtual void OnAlignmentChanged()
    {
    }

    protected virtual void AdjustLocation(ref Point location)
    {
      switch (this._Alignment)
      {
        case ContentAlignment.TopCenter:
          location.X -= this.Width / 2;
          break;
        case ContentAlignment.TopRight:
          location.X -= this.Width;
          break;
        case ContentAlignment.MiddleLeft:
          location.Y -= this.Height / 2;
          break;
        case ContentAlignment.MiddleCenter:
          location.X -= this.Width / 2;
          location.Y -= this.Height / 2;
          break;
        case ContentAlignment.MiddleRight:
          location.X -= this.Width;
          location.Y -= this.Height / 2;
          break;
        case ContentAlignment.BottomLeft:
          location.Y -= this.Height;
          break;
        case ContentAlignment.BottomCenter:
          location.X -= this.Width / 2;
          location.Y -= this.Height;
          break;
        case ContentAlignment.BottomRight:
          location.X -= this.Width;
          location.Y -= this.Height;
          break;
      }
    }

    public override string Text
    {
      set
      {
        if (!(value != this.Text))
          return;
        base.Text = value;
        this.UpdateSize(false);
      }
    }

    [DefaultValue(false)]
    public bool CustomPaint
    {
      get => this._CustomPaint;
      set => this._CustomPaint = value;
    }

    public ContentAlignment TipAlignment
    {
      get => this._Alignment;
      set
      {
        if (value == this._Alignment)
          return;
        this._Alignment = value;
        this.OnAlignmentChanged();
      }
    }

    public bool DropShadow
    {
      get => this._DropShadow;
      set
      {
        if (value == this._DropShadow)
          return;
        this._DropShadow = value;
        if (!Tip.SupportsShadows || !this.IsHandleCreated)
          return;
        this.RecreateHandle();
      }
    }

    public void Show(Control c, bool trackLocation) => this.Show(c, trackLocation, this.OffsetForControl(c));

    public void Show(Control c, bool trackLocation, Point offset)
    {
      if (!this.IsHandleCreated)
        this.CreateHandle();
      this.OnBeforeShow();
      this._Control = c;
      if (trackLocation)
        this.Sniffer.ControlToSniff = c.TopLevelControl;
      this._Offset = offset;
      this.MoveToLocation(c);
      this.Visible = true;
    }

    public void Hide(int msTimeout)
    {
      if (msTimeout <= 0)
        this.Hide();
      else
        NativeMethods.SetTimer(this.Handle, 1, (uint) msTimeout, IntPtr.Zero);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      if (!this.CustomPaint)
      {
        e.Graphics.DrawRectangle(SystemPens.InfoText, 0, 0, this.Width - 1, this.Height - 1);
        using (Brush brush = (Brush) new SolidBrush(this.ForeColor))
          e.Graphics.DrawString(this.Text, this.Font, brush, new PointF(2f, 1f), StringFormat.GenericTypographic);
      }
      else
        base.OnPaint(e);
    }

    protected virtual void OnGetSize(SizeEventArgs e)
    {
      if (this.GetSize == null)
        return;
      this.GetSize((object) this, e);
    }

    protected virtual void OnBeforeShow()
    {
      if (!this.NeedToUpdateSize)
        return;
      this.UpdateSize(true);
    }

    protected virtual bool IsAllowedToReShow() => true;

    public event SizeEventHandler GetSize;
  }
}
