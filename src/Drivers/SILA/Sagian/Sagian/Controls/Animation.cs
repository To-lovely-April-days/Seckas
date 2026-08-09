
// Type: Sagian.Controls.Animation




using System;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Sagian.TestingFramework.Owner("Nate Terpstra")]
  public class Animation
  {
    private bool _Active;
    private AnimationManager _Owner;
    private TimeSpan _Duration;
    private TimeSpan _Total;
    private DateTime _LastStep;
    private bool _Increasing;
    private object _Tag;

    public Animation(AnimationManager owner)
    {
      this._Owner = owner != null ? owner : throw new ArgumentNullException(nameof (owner), "An Animation must be associated with an AnimationManager.");
      this._Active = false;
      this._Duration = TimeSpan.FromTicks(owner.Frequency.Ticks * 10L);
      this._Total = TimeSpan.Zero;
      this._LastStep = DateTime.Now;
      this._Increasing = true;
      this._Tag = (object) null;
    }

    public AnimationManager Owner => this._Owner;

    protected void Enqueue() => this._Owner.Animations.Add(this);

    protected internal virtual void PerformStep(DateTime time, AnimateEventArgs e)
    {
      if (this._Increasing)
        this._Total += time - this._LastStep;
      else
        this._Total -= time - this._LastStep;
      if (this._Total < TimeSpan.Zero)
        this._Total = TimeSpan.Zero;
      else if (this._Total > this._Duration)
        this._Total = this._Duration;
      this._LastStep = time;
      this.OnAnimate(e);
      if (!this.Complete)
        return;
      this.OnAnimationEnd();
    }

    protected virtual void OnAnimate(AnimateEventArgs e)
    {
      if (this.Animate == null)
        return;
      this.Animate((object) this, e);
    }

    protected virtual void OnAnimationStart()
    {
      if (this.AnimationStart == null)
        return;
      this.AnimationStart((object) this, EventArgs.Empty);
    }

    protected virtual void OnAnimationEnd()
    {
      if (this.AnimationEnd == null)
        return;
      this.AnimationEnd((object) this, EventArgs.Empty);
    }

    protected virtual void OnIncreasingChanged()
    {
    }

    protected virtual void OnActiveChanged()
    {
    }

    public void MoveToStart()
    {
      bool flag = this.Active && this.Increasing && this.Complete;
      this._LastStep = DateTime.Now;
      this._Total = TimeSpan.Zero;
      if (!flag)
        return;
      this.Enqueue();
    }

    public void MoveToEnd()
    {
      bool flag = this.Active && !this.Increasing && this.Complete;
      this._LastStep = DateTime.Now;
      this._Total = this.Duration;
      if (!flag)
        return;
      this.Enqueue();
    }

    public bool IsAnimating => this.Active && !this.Complete;

    [Description("Indicates whether the animation is live.")]
    public bool Active
    {
      get => this._Active;
      set
      {
        if (value == this._Active)
          return;
        this._Active = value;
        if (value && !this.Complete)
        {
          this._LastStep = DateTime.Now;
          this.Enqueue();
          this.OnAnimationStart();
        }
        this.OnActiveChanged();
      }
    }

    [Description("Indicates the duration of the animation.")]
    public TimeSpan Duration
    {
      get => this._Duration;
      set
      {
        if (!(value != this._Duration))
          return;
        this._Total = TimeSpan.FromMilliseconds(value.TotalMilliseconds * this.Value);
        this._Duration = value;
      }
    }

    [Description("Indicates the current position of the animation along its travel (between 0 and 1, inclusive).")]
    public virtual double Value => Math.Min(1.0, Math.Max(0.0, this._Total.TotalMilliseconds / this._Duration.TotalMilliseconds));

    [Description("Indicates the direction of travel for this animation.")]
    public virtual bool Increasing
    {
      get => this._Increasing;
      set
      {
        if (value == this._Increasing)
          return;
        if (this.Active && this.Complete)
        {
          this._LastStep = DateTime.Now;
          this.Enqueue();
        }
        this._Increasing = value;
        this.OnIncreasingChanged();
      }
    }

    [Description("Indicates whether this animation has completed its travel.")]
    public virtual bool Complete
    {
      get
      {
        if (this.Increasing && this._Total >= this._Duration)
          return true;
        return !this.Increasing && this._Total <= TimeSpan.Zero;
      }
    }

    [Description("An application-defined tag for this animation.")]
    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    [Description("Fires when the animation starts its travel.")]
    public event EventHandler AnimationStart;

    [Description("Fires when the animation is stepping along its travel.")]
    public event AnimateEventHandler Animate;

    [Description("Fires when the animation has finished or is cancelled.")]
    public event EventHandler AnimationEnd;
  }
}
