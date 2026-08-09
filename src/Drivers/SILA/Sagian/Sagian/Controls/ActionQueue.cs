
// Type: Sagian.Controls.ActionQueue




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ActionQueue : Component
  {
    private Container components = (Container) null;
    private Queue _Queue = new Queue();

    public ActionQueue(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
    }

    public ActionQueue() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.Clear();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    public event ActionEventHandler ActionStarted;

    public event ActionEventHandler ActionFinished;

    protected virtual void OnActionStarted(ActionEventArgs e)
    {
      if (this.ActionStarted == null)
        return;
      this.ActionStarted((object) this, e);
    }

    protected virtual void OnActionFinished(ActionEventArgs e)
    {
      if (this.ActionFinished == null)
        return;
      this.ActionFinished((object) this, e);
    }

    public void Clear()
    {
      while (this._Queue.Count > 0)
        this.DequeueAction();
    }

    public virtual void OnFinished(ActionQueue.Action action)
    {
      this.OnActionFinished(new ActionEventArgs(action));
      if (this._Queue.Count <= 0)
        return;
      this.DequeueAction();
      this.RunNextAction();
    }

    public virtual void Enqueue(ActionQueue.Action action)
    {
      action.SetOwner(this);
      this._Queue.Enqueue((object) action);
      if (this._Queue.Count != 1)
        return;
      this.RunNextAction();
    }

    protected virtual void RunNextAction()
    {
      if (this._Queue.Count == 0)
        return;
      ActionQueue.Action action = (ActionQueue.Action) this._Queue.Peek();
      CancelEventArgs e = new CancelEventArgs();
      action.OnActionStarting(e);
      if (!e.Cancel)
      {
        this.OnActionStarted(new ActionEventArgs(action));
        action.Go();
      }
      else
        this.RunNextAction();
    }

    private void DequeueAction() => ((ActionQueue.Action) this._Queue.Dequeue()).Dispose();

    public abstract class Action : IDisposable
    {
      private ActionQueue _Owner;

      public ActionQueue Owner => this._Owner;

      public event CancelEventHandler Starting;

      public event EventHandler Started;

      internal void SetOwner(ActionQueue aq) => this._Owner = aq;

      public virtual void OnActionStarting(CancelEventArgs e)
      {
        if (this.Starting == null)
          return;
        this.Starting((object) this, e);
      }

      public virtual void OnActionStarted(EventArgs e)
      {
        if (this.Started == null)
          return;
        this.Started((object) this, e);
      }

      public abstract void Go();

      public void Finished()
      {
        if (this.Owner == null)
          return;
        this.Owner.OnFinished(this);
      }

      public virtual void Dispose()
      {
      }
    }

    public class InterpolateAction : ActionQueue.Action
    {
      private object OwnerControl;
      private int StartAlpha;
      private int EndAlpha;
      private string FieldName;
      private AnimationManager Manager;
      private TimeSpan Duration;

      public InterpolateAction(
        object owner,
        string fieldOrPropertyName,
        AnimationManager manager,
        int startAlpha,
        int endAlpha,
        TimeSpan duration)
      {
        this.OwnerControl = owner;
        this.StartAlpha = startAlpha;
        this.EndAlpha = endAlpha;
        this.FieldName = fieldOrPropertyName;
        this.Manager = manager;
        this.Duration = duration;
      }

      public override void Go()
      {
        this.SetAlpha(this.StartAlpha);
        Animation animation = new Animation(this.Manager);
        animation.Duration = this.Duration;
        animation.Animate += new AnimateEventHandler(this.OnAnimate);
        animation.AnimationEnd += new EventHandler(this.OnAnimateFinished);
        animation.Active = true;
      }

      private void OnAnimate(object sender, AnimateEventArgs e) => this.SetAlpha(ActionQueue.InterpolateAction.Interpolate(this.StartAlpha, this.EndAlpha, ((Animation) sender).Value));

      private static int Interpolate(int start, int end, double v) => start + (int) ((double) (end - start) * v);

      private void OnAnimateFinished(object sender, EventArgs e)
      {
        this.SetAlpha(this.EndAlpha);
        this.Finished();
      }

      private void SetAlpha(int alpha)
      {
        PropertyInfo property = this.OwnerControl.GetType().GetProperty(this.FieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (property != null)
          property.SetValue(this.OwnerControl, (object) alpha, (object[]) null);
        else
          this.OwnerControl.GetType().GetField(this.FieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).SetValue(this.OwnerControl, (object) alpha);
      }
    }

    public class ChangeVisibilityAction : ActionQueue.Action
    {
      private Control Control;
      private bool Visible;

      public ChangeVisibilityAction(Control ctrl, bool visible)
      {
        this.Control = ctrl;
        this.Visible = visible;
      }

      public override void Go()
      {
        this.Control.Visible = this.Visible;
        this.Finished();
      }
    }

    public class ChangeWidthAction : ActionQueue.Action
    {
      private Control Control;
      private int Width;

      public ChangeWidthAction(Control ctrl, int width)
      {
        this.Control = ctrl;
        this.Width = width;
      }

      public override void Go()
      {
        this.Control.Width = this.Width;
        this.Finished();
      }
    }

    public class ChangeHeightAction : ActionQueue.Action
    {
      private Control Control;
      private int Height;

      public ChangeHeightAction(Control ctrl, int height)
      {
        this.Control = ctrl;
        this.Height = height;
      }

      public override void Go()
      {
        this.Control.Height = this.Height;
        this.Finished();
      }
    }

    public class FireEventAction : ActionQueue.Action
    {
      private Delegate _Delegate;
      private object[] _Args;

      public FireEventAction(Delegate func, params object[] args)
      {
        this._Delegate = func;
        this._Args = args;
      }

      public override void Go()
      {
        this._Delegate.DynamicInvoke(this._Args);
        this.Finished();
      }
    }

    public class SetPropertyAction : ActionQueue.Action
    {
      private PropertyInfo _Property;
      private object _Instance;
      private object _Value;

      public SetPropertyAction(PropertyInfo prop, object instance, object value)
      {
        this._Property = prop;
        this._Instance = instance;
        this._Value = value;
      }

      public SetPropertyAction(string propertyName, object instance, object value)
      {
        BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        this._Property = instance.GetType().GetProperty(propertyName, bindingAttr);
        this._Instance = instance;
        this._Value = value;
      }

      public override void Go()
      {
        this._Property.SetValue(this._Instance, this._Value, (object[]) null);
        this.Finished();
      }
    }

    public class FadeFormAction : ActionQueue.Action
    {
      private Form _Form;
      private double _StartOpacity;
      private double _EndOpacity;
      private Animation _Animation;

      public FadeFormAction(
        AnimationManager manager,
        Form form,
        double startOpacity,
        double endOpacity,
        TimeSpan duration)
      {
        this._Form = form;
        this._StartOpacity = startOpacity;
        this._EndOpacity = endOpacity;
        this._Animation = new Animation(manager);
        this._Animation.Duration = duration;
        this._Animation.AnimationEnd += new EventHandler(this.OnAnimationEnd);
        this._Animation.Animate += new AnimateEventHandler(this.OnAnimate);
      }

      public override void Go()
      {
        this._Form.Opacity = this._StartOpacity;
        this._Animation.Active = true;
      }

      private void OnAnimationEnd(object sender, EventArgs e)
      {
        this._Form.Opacity = this._EndOpacity;
        this.Finished();
      }

      private void OnAnimate(object sender, AnimateEventArgs e) => this._Form.Opacity = this._StartOpacity + (this._EndOpacity - this._StartOpacity) * this._Animation.Value;
    }

    public class PauseAction : ActionQueue.Action
    {
      private TimeSpan _Duration;
      private SyncWindow _SyncWin;
      private System.Threading.Timer _Timer;

      public PauseAction(TimeSpan duration)
      {
        this._Duration = duration;
        this._SyncWin = new SyncWindow();
      }

      public override void Go() => this._Timer = new System.Threading.Timer(new TimerCallback(this.OnTimerExpired), (object) null, this._Duration, TimeSpan.FromMilliseconds(-1.0));

      private void OnTimerExpired(object state) => this._SyncWin.BeginInvoke((Delegate) new EventHandler(this.OnFinished), (object) this, (object) EventArgs.Empty);

      private void OnFinished(object sender, EventArgs e) => this.Finished();

      public override void Dispose()
      {
        if (this._SyncWin != null)
        {
          this._SyncWin.Dispose();
          this._Timer.Dispose();
          this._SyncWin = (SyncWindow) null;
        }
        base.Dispose();
      }
    }
  }
}
