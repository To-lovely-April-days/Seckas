
// Type: Sagian.Controls.AnimationManager




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class AnimationManager : Component
  {
    protected internal const int DefaultFrequency = 30;
    [ThreadStatic]
    private static ThreadedTimer _Timer;
    private TimeSpan _Frequency;
    private AnimationCollection _Animations;
    private int UpdateCount;
    private bool Changed;

    protected internal static ThreadedTimer Timer
    {
      get
      {
        if (AnimationManager._Timer == null)
          AnimationManager._Timer = new ThreadedTimer();
        return AnimationManager._Timer;
      }
    }

    public AnimationManager(IContainer container)
      : this()
    {
      container?.Add((IComponent) this);
    }

    public AnimationManager()
    {
      this._Frequency = TimeSpan.FromMilliseconds(30.0);
      this._Animations = new AnimationCollection(this);
      this.UpdateCount = 0;
      this.Changed = false;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
        this.StopTimer();
      base.Dispose(disposing);
    }

    public TimeSpan Frequency
    {
      get => this._Frequency;
      set
      {
        if (!(value != this._Frequency))
          return;
        this._Frequency = value;
        if (!AnimationManager.Timer.IsTimerRunning((object) this))
          return;
        this.RestartTimer();
      }
    }

    public event EventHandler AnimationStepBegin;

    public event EventHandler AnimationStepEnd;

    public event AnimationEventHandler AnimationStep;

    public event EventHandler AnimationsChanged;

    public void BeginUpdate()
    {
      int updateCount = this.UpdateCount;
      ++this.UpdateCount;
      if (updateCount != 0)
        return;
      this.Changed = false;
      this.OnUpdatingChanged();
    }

    public void EndUpdate()
    {
      --this.UpdateCount;
      if (this.UpdateCount != 0)
        return;
      this.OnUpdatingChanged();
      this.Changed = false;
    }

    public bool Updating => this.UpdateCount > 0;

    public bool IsAnimating(Animation a) => this.Animations.Contains(a);

    internal AnimationCollection Animations => this._Animations;

    internal void CollectionChanged()
    {
      if (this.Updating)
        return;
      if (this._Animations.Count == 0)
        this.StopTimer();
      else
        this.StartTimer();
      this.OnAnimationsChanged();
    }

    protected void StopTimer()
    {
      if (this.DesignMode)
        return;
      AnimationManager.Timer.StopTimer((object) this);
    }

    protected void StartTimer()
    {
      if (this.DesignMode || AnimationManager.Timer.IsTimerRunning((object) this))
        return;
      AnimationManager.Timer.StartTimer(new ThreadedTimerTickEventHandler(this.TimerTick), this._Frequency, (object) null, (object) this);
    }

    protected void RestartTimer()
    {
      if (this.DesignMode)
        return;
      this.StopTimer();
      this.StartTimer();
    }

    protected void TimerTick(object sender, ThreadedTimerTickEventArgs e) => this.DoStepTimers(DateTime.Now);

    protected void DoStepTimers(DateTime fireTime)
    {
      this.OnAnimationStepBegin();
      foreach (Animation a in new ArrayList((ICollection) this._Animations))
      {
        if (a.Active && !a.Complete)
        {
          AnimationEventArgs e = new AnimationEventArgs(a);
          a.PerformStep(fireTime, (AnimateEventArgs) e);
          if (e.Active)
            this.OnAnimationStep(e);
          if (!e.Active)
            a.Active = false;
        }
        if (!a.Active || a.Complete)
          this._Animations.Remove(a);
      }
      this.OnAnimationStepEnd();
    }

    protected virtual void OnAnimationsChanged()
    {
      if (this.AnimationsChanged == null)
        return;
      this.AnimationsChanged((object) this, EventArgs.Empty);
    }

    protected virtual void OnAnimationStepBegin()
    {
      if (this.AnimationStepBegin == null)
        return;
      this.AnimationStepBegin((object) this, EventArgs.Empty);
    }

    protected virtual void OnAnimationStepEnd()
    {
      if (this.AnimationStepEnd == null)
        return;
      this.AnimationStepEnd((object) this, EventArgs.Empty);
    }

    protected virtual void OnAnimationStep(AnimationEventArgs e)
    {
      if (this.AnimationStep == null)
        return;
      this.AnimationStep((object) this, e);
    }

    protected virtual void OnUpdatingChanged()
    {
      if (!this.Changed)
        return;
      this.CollectionChanged();
    }
  }
}
