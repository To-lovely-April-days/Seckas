
// Type: Sagian.Controls.PopupContainer




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class PopupContainer : BorderlessForm
  {
    private AnimationManager animationManager1;
    private ControlAnimator controlAnimator1;
    private ActionQueue actionQueue1;
    private IContainer components = (IContainer) null;
    private TimeSpan _AnimationDuration = TimeSpan.FromSeconds(0.15);
    private bool _HideOnDeactivate = true;
    private bool _HideOnParentMoved = false;
    private bool _HideOnParentMouseDown = false;
    private bool _HideOnParentResized = false;
    private bool _HideOnFocusChanged = false;
    private bool _AllowMouseActivate = false;
    private bool _Animate = false;
    private Control _Owner;
    private Point _Offset;

    public event EventHandler PopupFinished;

    public event EventHandler PopupStarted;

    public event HidePopupEventHandler HideFromMouseClick;

    public PopupContainer()
    {
      this.InitializeComponent();
      this.Enabled = true;
      this.SetStyle(ControlStyles.Selectable, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      this.animationManager1 = new AnimationManager(this.components);
      this.controlAnimator1 = new ControlAnimator(this.components);
      this.actionQueue1 = new ActionQueue(this.components);
      this.animationManager1.Frequency = TimeSpan.Parse("00:00:00.0300000");
      this.controlAnimator1.AnimationManager = this.animationManager1;
      this.controlAnimator1.Control = (Control) this;
      this.controlAnimator1.Duration = TimeSpan.Parse("00:00:00.1500000");
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(48, 8);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (PopupContainer);
      this.StartPosition = FormStartPosition.Manual;
    }

    public TimeSpan AnimationDuration
    {
      get => this._AnimationDuration;
      set => this._AnimationDuration = value;
    }

    private bool ShouldSerializeAnimationDuration() => this._AnimationDuration.TotalSeconds != 0.15;

    [DefaultValue(true)]
    public bool HideOnDeactivate
    {
      get => this._HideOnDeactivate;
      set => this._HideOnDeactivate = value;
    }

    [DefaultValue(false)]
    public bool HideOnParentMoved
    {
      get => this._HideOnParentMoved;
      set => this._HideOnParentMoved = value;
    }

    [DefaultValue(false)]
    public bool HideOnParentMouseDown
    {
      get => this._HideOnParentMouseDown;
      set => this._HideOnParentMouseDown = value;
    }

    [DefaultValue(false)]
    public bool HideOnParentResized
    {
      get => this._HideOnParentResized;
      set => this._HideOnParentResized = value;
    }

    [DefaultValue(false)]
    public bool HideOnFocusChanged
    {
      get => this._HideOnFocusChanged;
      set => this._HideOnFocusChanged = value;
    }

    [DefaultValue(false)]
    public bool AllowMouseActivate
    {
      get => this._AllowMouseActivate;
      set => this._AllowMouseActivate = value;
    }

    protected bool Animate => this._Animate;

    protected virtual void OnHideFromMouseClick(HidePopupEventArgs e)
    {
      if (this.HideFromMouseClick == null)
        return;
      this.HideFromMouseClick((object) this, e);
    }

    protected override void OnActivated(EventArgs e) => base.OnActivated(e);

    protected override void OnDeactivate(EventArgs e)
    {
      if (this._HideOnDeactivate)
        this.Hide(false);
      base.OnDeactivate(e);
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 6:
          if (((int) m.WParam & (int) byte.MaxValue) != 0 && m.LParam == this._Owner.FindForm().Handle && !this.AllowMouseActivate)
          {
            NativeMethods.SetActiveWindow(m.LParam);
            break;
          }
          base.WndProc(ref m);
          break;
        case 33:
          if (!this.AllowMouseActivate)
          {
            m.Result = (IntPtr) 3;
            break;
          }
          base.WndProc(ref m);
          break;
        default:
          base.WndProc(ref m);
          break;
      }
    }

    private void HandlePopupFinished(object sender, EventArgs e) => this.OnPopupFinished(e);

    private void HandlePopupStarted(object sender, EventArgs e) => this.OnPopupStarted(e);

    protected virtual void OnPopupFinished(EventArgs e)
    {
      if (this.PopupFinished == null)
        return;
      this.PopupFinished((object) this, e);
    }

    protected virtual void OnPopupStarted(EventArgs e)
    {
      if (this.PopupStarted == null)
        return;
      this.PopupStarted((object) this, e);
    }

    public bool SufficientSpaceToDropDown(Control owner, Point offset)
    {
      Point screen1 = owner.PointToScreen(offset);
      Screen screen2 = Screen.FromPoint(screen1);
      return screen2 != null && new Rectangle(screen1, new Size(this.Width, this.Height)).Bottom <= screen2.Bounds.Bottom;
    }

    public void Show(Control owner, bool animate)
    {
      Point offset = new Point(0, owner.Height);
      if (this.SufficientSpaceToDropDown(owner, offset))
        this.Show(owner, offset, animate, false);
      else
        this.Show(owner, Point.Empty, animate, true);
    }

    public void Show(Control owner, Point offset, bool animate) => this.Show(owner, offset, animate, false);

    public void Show(Control owner, Point offset, bool animate, bool dropUpInsteadOfDown)
    {
      this._Owner = owner;
      this._Animate = animate;
      this._Offset = offset;
      Point screen = owner.PointToScreen(offset);
      ((Control) this).Location = screen;
      this.HookEvents(owner);
      int height = this.Height;
      if (animate)
      {
        this.Height = 0;
        this.actionQueue1.Clear();
        this.controlAnimator1.Duration = this.AnimationDuration;
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.FireEventAction((Delegate) new EventHandler(this.HandlePopupStarted), new object[2]
        {
          (object) this,
          (object) EventArgs.Empty
        }));
        if (dropUpInsteadOfDown)
          this.controlAnimator1.EnqueueAnimate(this.actionQueue1, new Rectangle(screen.X, screen.Y - height, this.Width, height), ControlAnimator.AnimationType.Height | ControlAnimator.AnimationType.Y);
        else
          this.controlAnimator1.EnqueueAnimateHeight(this.actionQueue1, height);
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.FireEventAction((Delegate) new EventHandler(this.HandlePopupFinished), new object[2]
        {
          (object) this,
          (object) EventArgs.Empty
        }));
      }
      else
      {
        this.SuspendLayout();
        try
        {
          this.OnPopupStarted(EventArgs.Empty);
          this.OnPopupFinished(EventArgs.Empty);
        }
        finally
        {
          this.ResumeLayout(true);
        }
      }
      if (this.HideOnFocusChanged)
        this.actionQueue1.Enqueue((ActionQueue.Action) new PopupContainer.ShowNoActivateAction(this, screen.X, screen.Y, this.Width, height));
      else
        this.Show();
    }

    public void Hide(bool animate)
    {
      if (this._Owner != null)
        this.UnhookEvents(this._Owner);
      if (animate)
      {
        int height = this.Height;
        this.actionQueue1.Clear();
        this.controlAnimator1.Duration = this.AnimationDuration;
        this.controlAnimator1.EnqueueAnimateHeight(this.actionQueue1, 0);
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.ChangeVisibilityAction((Control) this, false));
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.ChangeHeightAction((Control) this, height));
      }
      else
      {
        this.Visible = false;
        if (!this.HideOnFocusChanged)
          return;
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.ChangeVisibilityAction((Control) this, false));
      }
    }

    protected void HideWithPreviousAnimation() => this.Hide(this._Animate);

    private void HookEvents(Control owner)
    {
      if (owner is Form)
        ((Form) owner).Deactivate += new EventHandler(this.OnOwnerDeactivate);
      owner.LocationChanged += new EventHandler(this.OnOwnerLocationChanged);
      owner.LostFocus += new EventHandler(this.OnOwnerLostFocus);
      owner.MouseDown += new MouseEventHandler(this.OnOwnerMouseDown);
      owner.VisibleChanged += new EventHandler(this.OnOwnerVisibleChanged);
      if (owner == this._Owner)
        owner.SizeChanged += new EventHandler(this.OnOwnerSizeChanged);
      if (owner.Parent == null)
        return;
      this.HookEvents(owner.Parent);
    }

    private void UnhookEvents(Control owner)
    {
      if (owner is Form)
        ((Form) owner).Deactivate -= new EventHandler(this.OnOwnerDeactivate);
      owner.LocationChanged -= new EventHandler(this.OnOwnerLocationChanged);
      owner.LostFocus -= new EventHandler(this.OnOwnerLostFocus);
      owner.MouseDown -= new MouseEventHandler(this.OnOwnerMouseDown);
      owner.VisibleChanged -= new EventHandler(this.OnOwnerVisibleChanged);
      if (owner == this._Owner)
        owner.SizeChanged -= new EventHandler(this.OnOwnerSizeChanged);
      if (owner.Parent == null)
        return;
      this.UnhookEvents(owner.Parent);
    }

    private void OnOwnerLocationChanged(object sender, EventArgs e)
    {
      if (this.HideOnParentMoved)
      {
        this.Hide(false);
      }
      else
      {
        if (this._Owner.IsDisposed)
          return;
        ((Control) this).Location = this._Owner.PointToScreen(this._Offset);
      }
    }

    private void OnOwnerSizeChanged(object sender, EventArgs e)
    {
      if (!this.HideOnParentResized)
        return;
      this.Hide(false);
    }

    private void OnOwnerDeactivate(object sender, EventArgs e)
    {
      if (Form.ActiveForm == this || Form.ActiveForm == this._Owner.FindForm())
        return;
      this.Hide(false);
    }

    private void OnOwnerLostFocus(object sender, EventArgs e)
    {
      if (!this.HideOnFocusChanged)
        return;
      this.Hide(false);
    }

    private void OnOwnerMouseDown(object sender, MouseEventArgs e)
    {
      if (!this.HideOnParentMouseDown)
        return;
      HidePopupEventArgs e1 = new HidePopupEventArgs((Control) sender, new Point(e.X, e.Y));
      this.OnHideFromMouseClick(e1);
      if (!e1.AllowHide)
        return;
      this.Hide(false);
    }

    private void OnOwnerVisibleChanged(object sender, EventArgs e) => this.Hide(false);

    protected class ShowNoActivateAction : ActionQueue.Action
    {
      private PopupContainer Control;
      private int X;
      private int Y;
      private int Width;
      private int Height;

      public ShowNoActivateAction(PopupContainer ctrl, int x, int y, int w, int h)
      {
        this.Control = ctrl;
        this.X = x;
        this.Y = y;
        this.Width = w;
        this.Height = h;
      }

      public override void Go()
      {
        this.Control.ShowNoActivate(this.X, this.Y, this.Width, this.Height);
        this.Control.Update();
        this.Finished();
      }
    }
  }
}
