
// Type: Sagian.Controls.ToolTipManager




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [ProvideProperty("ToolTip", typeof (Control))]
  public class ToolTipManager : Component, IExtenderProvider
  {
    private const int DEFAULT_AUTO_POP_DELAY = 5000;
    private const int DEFAULT_INITIAL_DELAY = 500;
    private const int DEFAULT_RESHOW_DELAY = 100;
    private Tip _TipWindow;
    private NativeTimer _Timer;
    private bool _Active = true;
    private int _AutoPopDelay = 5000;
    private int _InitialDelay = 500;
    private int _ReshowDelay = 100;
    private bool _ShowAlways = true;
    private bool _DelayHide = true;
    private ToolTipStyle _Style = ToolTipStyle.Standard;
    private Hashtable _ToolTips = new Hashtable();
    private Form _Hooked = (Form) null;
    private Rectangle _bounds = Rectangle.Empty;
    private Control _last = (Control) null;
    private Control _ActiveControl;
    private string _ActiveTip;

    public ToolTipManager()
      : this((IContainer) null)
    {
    }

    public ToolTipManager(IContainer container)
    {
      container?.Add((IComponent) this);
      this._TipWindow = new Tip();
      this._Timer = new NativeTimer();
      this._Timer.Enabled = false;
      this._Timer.Interval = 500;
      this._Timer.Tick += new EventHandler(this.TimerFired);
      MouseSniffer.AddManager(this);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this._Active = false;
        if (this._TipWindow != null)
        {
          this._TipWindow.Dispose();
          this._TipWindow = (Tip) null;
        }
        if (this._Timer != null)
        {
          this._Timer.Dispose();
          this._Timer = (NativeTimer) null;
        }
        MouseSniffer.RemoveManager(this);
      }
      base.Dispose(disposing);
    }

    [DefaultValue(true)]
    [Description("Gets or sets a value indicating whether the ToolTip is currently active.")]
    public bool Active
    {
      get => this._Active;
      set
      {
        if (value == this._Active)
          return;
        this._Active = value;
        if (!this._Active)
        {
          this.HideToolTip();
          this._Timer.Stop();
        }
        else
        {
          this._Timer.Interval = this._InitialDelay;
          this._Timer.Start();
        }
      }
    }

    [Description("Gets or sets the period of time the ToolTip remains visible if the mouse pointer is stationary within a control with specified ToolTip text.")]
    [DefaultValue(5000)]
    public int AutoPopDelay
    {
      get => this._AutoPopDelay;
      set => this._AutoPopDelay = value;
    }

    [Description("Gets or sets the time that passes before the ToolTip appears.")]
    [DefaultValue(500)]
    public int InitialDelay
    {
      get => this._InitialDelay;
      set
      {
        this._InitialDelay = value;
        this._Timer.Interval = value;
      }
    }

    [DefaultValue(100)]
    [Description("Gets or sets the length of time that must transpire before subsequent ToolTip windows appear as the mouse pointer moves from one control to another.")]
    public int ReshowDelay
    {
      get => this._ReshowDelay;
      set => this._ReshowDelay = value;
    }

    [Description("Gets or sets a value indicating whether a ToolTip window is displayed even when its parent control is not active.")]
    [DefaultValue(true)]
    public bool ShowAlways
    {
      get => this._ShowAlways;
      set => this._ShowAlways = value;
    }

    [Description("Gets or sets the Font for the ToolTip window.")]
    public Font Font
    {
      get => this._TipWindow.Font;
      set => this._TipWindow.Font = value;
    }

    [Description("Gets or sets the setting for automatically hiding the ToolTip after a delay.")]
    [DefaultValue(true)]
    public bool DelayHide
    {
      get => this._DelayHide;
      set => this._DelayHide = value;
    }

    [Description("Gets or sets the style of the ToolTip window. Use the Custom style along with the SizeToolTip and PaintToolTip for custom tips.")]
    public ToolTipStyle Style
    {
      get => this._Style;
      set
      {
        if (value == this._Style)
          return;
        Font font = this._TipWindow.Font;
        bool dropShadow = this._TipWindow.DropShadow;
        if (this._Style == ToolTipStyle.Custom)
        {
          this._TipWindow.Paint -= new PaintEventHandler(this.TipWindowPaint);
          this._TipWindow.GetSize -= new SizeEventHandler(this.TipWindowSize);
        }
        this._TipWindow.Dispose();
        this._Style = value;
        this._TipWindow = this._Style != ToolTipStyle.Balloon ? new Tip() : (Tip) new BalloonTip();
        this._TipWindow.Font = font;
        this._TipWindow.DropShadow = dropShadow;
        if (this._Style != ToolTipStyle.Custom)
          return;
        this._TipWindow.CustomPaint = true;
        this._TipWindow.Paint += new PaintEventHandler(this.TipWindowPaint);
        this._TipWindow.GetSize += new SizeEventHandler(this.TipWindowSize);
      }
    }

    public bool DropShadows
    {
      get => this._TipWindow.DropShadow;
      set => this._TipWindow.DropShadow = value;
    }

    public bool CanExtend(object value) => value is Control;

    protected string this[Control c]
    {
      get => this._ToolTips.Contains((object) c) ? (string) this._ToolTips[(object) c] : "";
      set
      {
        if (value == "" || value == null)
        {
          if (this._ToolTips.Contains((object) c))
          {
            this.UnhookEvents(c);
            this._ToolTips.Remove((object) c);
          }
          if (this._ActiveControl == c)
          {
            this.HideToolTip();
            this._ActiveControl = (Control) null;
          }
          if (this._last != c)
            return;
          this._last = (Control) null;
        }
        else
        {
          if (!this._ToolTips.Contains((object) c))
            this.HookEvents(c);
          this._ToolTips[(object) c] = (object) value;
        }
      }
    }

    public bool ContainsToolTip(Control c) => this._ToolTips.Contains((object) c);

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Control CurrentToolTipControl => this._last;

    [DefaultValue("")]
    public string GetToolTip(Control control) => this[control];

    public void SetToolTip(Control control, string toolTip) => this[control] = toolTip;

    protected Form GetParentForm(Control control)
    {
      while (!(control is Form) && control.Parent != null)
        control = control.Parent;
      return control as Form;
    }

    protected void HookParentForm(Control control)
    {
      this.UnhookParentForm();
      this._Hooked = this.GetParentForm(control);
      if (this._Hooked == null)
        return;
      this._Hooked.Deactivate += new EventHandler(this.FormDeactivate);
    }

    protected void UnhookParentForm()
    {
      if (this._Hooked == null)
        return;
      this._Hooked.Deactivate -= new EventHandler(this.FormDeactivate);
    }

    private void FormDeactivate(object sender, EventArgs e) => this.HideToolTip();

    protected void HookEvents(Control control)
    {
      control.MouseMove += new MouseEventHandler(this.MouseMove);
      control.MouseLeave += new EventHandler(this.MouseLeave);
      control.MouseDown += new MouseEventHandler(this.MouseDown);
      control.MouseUp += new MouseEventHandler(this.MouseUp);
    }

    protected void UnhookEvents(Control control)
    {
      control.MouseMove -= new MouseEventHandler(this.MouseMove);
      control.MouseLeave -= new EventHandler(this.MouseLeave);
      control.MouseDown -= new MouseEventHandler(this.MouseDown);
      control.MouseUp -= new MouseEventHandler(this.MouseUp);
    }

    protected internal void MouseMove(object sender, MouseEventArgs e)
    {
      if (!this._Active)
        return;
      Control c = (Control) sender;
      Point p = new Point(e.X, e.Y);
      ControlUtils.MapToChild(ref c, ref p);
      if (this._last != null && c != this._last)
        this.MouseLeave((object) this._last, EventArgs.Empty);
      if (!this._ToolTips.Contains((object) c))
        return;
      this._last = c;
      if (!this._Active || e.Button != MouseButtons.None)
        return;
      if (!this._bounds.IsEmpty)
      {
        if (this._bounds.Contains(p))
          return;
        this.HideToolTip();
        if (this._ReshowDelay > 0)
          this._Timer.Interval = this._ReshowDelay;
        else
          this.TimerFired((object) this._Timer, EventArgs.Empty);
      }
      else
      {
        this._Timer.Stop();
        this._Timer.Start();
      }
    }

    protected internal void MouseLeave(object sender, EventArgs e)
    {
      if (!this._Active)
        return;
      Control control = (Control) sender;
      if (this._bounds.IsEmpty)
      {
        if ((control.Parent != null ? new Rectangle(control.Parent.PointToScreen(control.Location), control.Size) : control.Bounds).Contains(Cursor.Position))
          return;
      }
      else if (this._bounds.Contains(control.PointToClient(Cursor.Position)))
        return;
      this._last = (Control) null;
      this._Timer.Interval = this._InitialDelay;
      this._Timer.Stop();
      this.HideToolTip();
    }

    protected internal void MouseDown(object sender, MouseEventArgs e)
    {
      if (!this._Active)
        return;
      this._Timer.Stop();
      this._Timer.Interval = this._InitialDelay;
      this.HideToolTip();
    }

    protected internal void MouseUp(object sender, MouseEventArgs e)
    {
      if (!this._Active)
        return;
      this._Timer.Stop();
      this._Timer.Interval = this._InitialDelay;
      this._Timer.Start();
    }

    protected void TimerFired(object sender, EventArgs e)
    {
      this._Timer.Stop();
      this.ShowToolTip(this._last);
    }

    protected void HideToolTip()
    {
      if (this._TipWindow == null)
        return;
      this._bounds = Rectangle.Empty;
      this._TipWindow.Hide(0);
      this.UnhookParentForm();
    }

    protected bool ShowToolTip(Control control)
    {
      if (control == null || control.IsDisposed || !control.IsHandleCreated || !control.Visible)
        return false;
      ToolTipEventArgs e = new ToolTipEventArgs(control, this[control]);
      this.OnToolTip(e);
      if (e.ToolTip == "" || e.ToolTip == null || !e.Bounds.Contains(e.Control.PointToClient(Cursor.Position)) || !NativeMethods.ControlActiveAndContainsPoint(control, Cursor.Position) && !(control.FindForm() is PopupForm))
        return false;
      this._ActiveControl = control;
      this._ActiveTip = e.ToolTip;
      this.HookParentForm(this._ActiveControl);
      this._bounds = e.Bounds;
      this._TipWindow.Text = e.ToolTip;
      Point offset;
      if (e.ShowAtCursor)
      {
        Control control1 = control;
        int num1 = Cursor.Position.X + 16;
        Point point = e.Location;
        int x1 = point.X;
        int x2 = num1 + x1;
        point = Cursor.Position;
        int num2 = point.Y + 16;
        point = e.Location;
        int y1 = point.Y;
        int y2 = num2 + y1;
        Point p = new Point(x2, y2);
        offset = control1.PointToClient(p);
      }
      else
        offset = e.Location;
      this._TipWindow.TipAlignment = e.Alignment;
      this._TipWindow.Show(control, false, offset);
      if (this.DelayHide)
        this._TipWindow.Hide(this.AutoPopDelay);
      return true;
    }

    private void TipWindowPaint(object sender, PaintEventArgs e) => this.OnPaintToolTip(new PaintToolTipEventArgs(e.Graphics, e.ClipRectangle, this._ActiveControl, this._ActiveTip));

    private void TipWindowSize(object sender, SizeEventArgs e)
    {
      SizeToolTipEventArgs e1 = new SizeToolTipEventArgs(this._ActiveControl, this._ActiveTip, e.Size);
      this.OnSizeToolTip(e1);
      e.Size = e1.Size;
    }

    protected virtual void OnToolTip(ToolTipEventArgs e)
    {
      if (this.ToolTip == null)
        return;
      this.ToolTip((object) this, e);
    }

    public event ToolTipEventHandler ToolTip;

    protected virtual void OnSizeToolTip(SizeToolTipEventArgs e)
    {
      if (this.SizeToolTip == null)
        return;
      this.SizeToolTip((object) this, e);
    }

    public event SizeToolTipEventHandler SizeToolTip;

    protected virtual void OnPaintToolTip(PaintToolTipEventArgs e)
    {
      if (this.PaintToolTip == null)
        return;
      this.PaintToolTip((object) this, e);
    }

    public event PaintToolTipEventHandler PaintToolTip;
  }
}
