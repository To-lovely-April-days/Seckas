
// Type: Sagian.Controls.ControlAnimator




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  [ToolboxBitmap(typeof (BorderPanel), "Animation.ControlAnimator.bmp")]
  public class ControlAnimator : Component
  {
    private Container components = (Container) null;
    private bool _IOwnAnimationManager = true;
    private AnimationManager _AnimationManager;
    private TimeSpan _Duration = TimeSpan.FromSeconds(0.25);
    private Control _Control;
    protected ArrayList Instances = new ArrayList();

    public ControlAnimator(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
      this._AnimationManager = new AnimationManager(container);
    }

    public ControlAnimator()
    {
      this.InitializeComponent();
      this._AnimationManager = new AnimationManager();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.AnimationManager = (AnimationManager) null;
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    public AnimationManager AnimationManager
    {
      get => this._AnimationManager;
      set
      {
        if (this._AnimationManager != null && this._IOwnAnimationManager)
          this._AnimationManager.Dispose();
        this._AnimationManager = value;
        this._IOwnAnimationManager = false;
      }
    }

    public TimeSpan Duration
    {
      get => this._Duration;
      set => this._Duration = value;
    }

    protected bool ShouldSerializeDuration() => this._Duration.TotalSeconds != 0.25;

    public Control Control
    {
      get => this._Control;
      set => this._Control = value;
    }

    public void AnimateWidth(int newWidth)
    {
      Point location = this.Control.Location;
      int x = location.X;
      location = this.Control.Location;
      int y = location.Y;
      int width = newWidth;
      int height = this.Control.Height;
      ControlAnimator.AnimationInstance.Create(this, new Rectangle(x, y, width, height), ControlAnimator.AnimationType.Width);
    }

    public void AnimateHeight(int newHeight)
    {
      Point location = this.Control.Location;
      int x = location.X;
      location = this.Control.Location;
      int y = location.Y;
      int width = this.Control.Width;
      int height = newHeight;
      ControlAnimator.AnimationInstance.Create(this, new Rectangle(x, y, width, height), ControlAnimator.AnimationType.Height);
    }

    public void AnimateLocation(Point newLocation) => ControlAnimator.AnimationInstance.Create(this, new Rectangle(newLocation, this.Control.Size), ControlAnimator.AnimationType.X | ControlAnimator.AnimationType.Y);

    public void Animate(Rectangle rect) => ControlAnimator.AnimationInstance.Create(this, rect, ControlAnimator.AnimationType.All);

    public void Animate(Rectangle rect, ControlAnimator.AnimationType type) => ControlAnimator.AnimationInstance.Create(this, rect, type);

    protected ControlAnimator.AnimationInstance CreateAnimate(
      Rectangle rect,
      ControlAnimator.AnimationType type)
    {
      return ControlAnimator.AnimationInstance.Create(this, rect, type);
    }

    public ControlAnimator.ControlAnimateAction CreateAction(
      Rectangle rect,
      ControlAnimator.AnimationType type)
    {
      return new ControlAnimator.ControlAnimateAction(this, rect, type);
    }

    public ControlAnimator.ControlAnimateAction CreateAction(Rectangle rect) => new ControlAnimator.ControlAnimateAction(this, rect);

    public ControlAnimator.ControlAnimateAction CreateAction(Point location) => new ControlAnimator.ControlAnimateAction(this, location);

    public ControlAnimator.ControlAnimateAction CreateAction(Size size) => new ControlAnimator.ControlAnimateAction(this, size);

    public void EnqueueAnimateWidth(ActionQueue queue, int newWidth)
    {
      ActionQueue actionQueue = queue;
      Point location = this.Control.Location;
      int x = location.X;
      location = this.Control.Location;
      int y = location.Y;
      int width = newWidth;
      int height = this.Control.Height;
      ControlAnimator.ControlAnimateAction controlAnimateAction = new ControlAnimator.ControlAnimateAction(this, new Rectangle(x, y, width, height), ControlAnimator.AnimationType.Width);
      actionQueue.Enqueue((ActionQueue.Action) controlAnimateAction);
    }

    public void EnqueueAnimateHeight(ActionQueue queue, int newHeight)
    {
      ActionQueue actionQueue = queue;
      Point location = this.Control.Location;
      int x = location.X;
      location = this.Control.Location;
      int y = location.Y;
      int width = this.Control.Width;
      int height = newHeight;
      ControlAnimator.ControlAnimateAction controlAnimateAction = new ControlAnimator.ControlAnimateAction(this, new Rectangle(x, y, width, height), ControlAnimator.AnimationType.Height);
      actionQueue.Enqueue((ActionQueue.Action) controlAnimateAction);
    }

    public void EnqueueAnimateLocation(ActionQueue queue, Point newLocation) => queue.Enqueue((ActionQueue.Action) new ControlAnimator.ControlAnimateAction(this, new Rectangle(newLocation, this.Control.Size), ControlAnimator.AnimationType.X | ControlAnimator.AnimationType.Y));

    public void EnqueueAnimate(ActionQueue queue, Rectangle rect) => queue.Enqueue((ActionQueue.Action) new ControlAnimator.ControlAnimateAction(this, rect, ControlAnimator.AnimationType.All));

    public void EnqueueAnimate(
      ActionQueue queue,
      Rectangle rect,
      ControlAnimator.AnimationType type)
    {
      queue.Enqueue((ActionQueue.Action) new ControlAnimator.ControlAnimateAction(this, rect, type));
    }

    protected class AnimationInstance
    {
      private Rectangle StartPos;
      private Rectangle CurrentPos;
      private Rectangle EndPos;
      private ControlAnimator.AnimationType Type;
      private Animation _Animation;
      private ControlAnimator Owner;
      private bool _HasFinished = false;

      public bool HasFinished => this._HasFinished;

      public event EventHandler Finished;

      public AnimationInstance(
        ControlAnimator owner,
        Rectangle start,
        Rectangle end,
        ControlAnimator.AnimationType type)
      {
        this.StartPos = start;
        this.CurrentPos = start;
        this.EndPos = end;
        this.Type = type;
        this.Owner = owner;
        this._Animation = new Animation(owner.AnimationManager);
      }

      public static ControlAnimator.AnimationInstance Create(
        ControlAnimator owner,
        Rectangle end,
        ControlAnimator.AnimationType type)
      {
        ControlAnimator.AnimationInstance animationInstance = new ControlAnimator.AnimationInstance(owner, owner.Control.Bounds, end, type);
        animationInstance.Start();
        return animationInstance;
      }

      public void Start()
      {
        this.Owner.Instances.Add((object) this);
        this._Animation.AnimationEnd += new EventHandler(this.OnAnimationEnd);
        this._Animation.Animate += new AnimateEventHandler(this.OnAnimate);
        this._Animation.Duration = this.Owner.Duration;
        this._Animation.Active = true;
      }

      private void OnAnimationEnd(object sender, EventArgs e)
      {
        this.UpdateControl(1.0);
        this.Owner.Instances.Remove((object) this);
        this._HasFinished = true;
        if (this.Finished == null)
          return;
        this.Finished((object) this, EventArgs.Empty);
      }

      private void OnAnimate(object sender, AnimateEventArgs e) => this.UpdateControl(this._Animation.Value);

      private static int Interpolate(int x, int y, double d) => x + (int) ((double) (y - x) * d);

      private void UpdateControl(double v)
      {
        if (this.Owner.Control.IsDisposed)
          return;
        Point location = this.Owner.Control.Location;
        int x = location.X;
        location = this.Owner.Control.Location;
        int y = location.Y;
        int width = this.Owner.Control.Width;
        int height = this.Owner.Control.Height;
        if ((this.Type & ControlAnimator.AnimationType.X) != ControlAnimator.AnimationType.None)
          x = ControlAnimator.AnimationInstance.Interpolate(this.StartPos.X, this.EndPos.X, v);
        if ((this.Type & ControlAnimator.AnimationType.Y) != ControlAnimator.AnimationType.None)
          y = ControlAnimator.AnimationInstance.Interpolate(this.StartPos.Y, this.EndPos.Y, v);
        if ((this.Type & ControlAnimator.AnimationType.Width) != ControlAnimator.AnimationType.None)
          width = ControlAnimator.AnimationInstance.Interpolate(this.StartPos.Width, this.EndPos.Width, v);
        if ((this.Type & ControlAnimator.AnimationType.Height) != ControlAnimator.AnimationType.None)
          height = ControlAnimator.AnimationInstance.Interpolate(this.StartPos.Height, this.EndPos.Height, v);
        if (this.Type == ControlAnimator.AnimationType.Width)
          this.Owner.Control.Width = width;
        else if (this.Type == ControlAnimator.AnimationType.Height)
          this.Owner.Control.Height = height;
        else
          this.Owner.Control.Bounds = new Rectangle(x, y, width, height);
      }
    }

    [Flags]
    public enum AnimationType
    {
      None = 0,
      Width = 1,
      Height = 2,
      X = 4,
      Y = 8,
      All = Y | X | Height | Width, // 0x0000000F
    }

    public class ControlAnimateAction : ActionQueue.Action
    {
      private ControlAnimator Animator;
      private Rectangle Rect;
      private ControlAnimator.AnimationType Type;

      public ControlAnimateAction(
        ControlAnimator animator,
        Rectangle rect,
        ControlAnimator.AnimationType type)
      {
        this.Animator = animator;
        this.Rect = rect;
        this.Type = type;
      }

      public ControlAnimateAction(ControlAnimator animator, Rectangle rect)
        : this(animator, rect, ControlAnimator.AnimationType.All)
      {
      }

      public ControlAnimateAction(ControlAnimator animator, Point location)
        : this(animator, new Rectangle(location, Size.Empty), ControlAnimator.AnimationType.X | ControlAnimator.AnimationType.Y)
      {
      }

      public ControlAnimateAction(ControlAnimator animator, Size size)
        : this(animator, new Rectangle(Point.Empty, size), ControlAnimator.AnimationType.Width | ControlAnimator.AnimationType.Height)
      {
      }

      public override void Go()
      {
        ControlAnimator.AnimationInstance animate = this.Animator.CreateAnimate(this.Rect, this.Type);
        if (animate.HasFinished)
          this.Finished();
        else
          animate.Finished += new EventHandler(this.OnFinished);
      }

      private void OnFinished(object sender, EventArgs e) => this.Finished();
    }
  }
}
