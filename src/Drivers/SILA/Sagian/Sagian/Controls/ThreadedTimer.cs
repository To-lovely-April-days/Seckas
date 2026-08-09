
// Type: Sagian.Controls.ThreadedTimer




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class ThreadedTimer : Component
  {
    private Hashtable _Events = new Hashtable();
    private AutoResetEvent EventsChanged = new AutoResetEvent(false);
    private ManualResetEvent ShutdownThread = new ManualResetEvent(false);
    private Thread EventThread;

    private object SyncObject => (object) this._Events;

    public ThreadedTimer()
    {
      this.EventThread = new Thread(new ThreadStart(new ThreadedTimer.ProcessingThread(this).ProcessEvents));
      this.EventThread.IsBackground = true;
      this.EventThread.Name = "Threaded timer";
      this.EventThread.Start();
    }

    protected override void Dispose(bool disposing)
    {
      this.StopRunning();
      base.Dispose(disposing);
    }

    public object StartTimer(ThreadedTimerTickEventHandler tickHandler, TimeSpan interval) => this.StartTimer(tickHandler, DateTime.Now, interval, (object) null, (object) tickHandler);

    public object StartTimer(
      ThreadedTimerTickEventHandler tickHandler,
      TimeSpan interval,
      object tag)
    {
      return this.StartTimer(tickHandler, DateTime.Now, interval, tag, (object) tickHandler);
    }

    public object StartTimer(
      ThreadedTimerTickEventHandler tickHandler,
      TimeSpan interval,
      object tag,
      object key)
    {
      return this.StartTimer(tickHandler, DateTime.Now, interval, tag, key);
    }

    public object StartTimer(
      ThreadedTimerTickEventHandler tickHandler,
      DateTime startTime,
      TimeSpan interval)
    {
      return this.StartTimer(tickHandler, startTime, interval, (object) null, (object) tickHandler);
    }

    public object StartTimer(
      ThreadedTimerTickEventHandler tickHandler,
      DateTime startTime,
      TimeSpan interval,
      object tag)
    {
      return this.StartTimer(tickHandler, startTime, interval, tag, (object) tickHandler);
    }

    public object StartTimer(
      ThreadedTimerTickEventHandler tickHandler,
      DateTime startTime,
      TimeSpan interval,
      object tag,
      object key)
    {
      this.AddEvent(new EventInfo(tickHandler, startTime, interval, tag, key));
      return key;
    }

    public bool IsTimerRunning(object key) => this.ContainsEvent(key);

    public void StopTimer(object key) => this.CancelEvent(key);

    public void StopAll()
    {
      lock (this.SyncObject)
        this._Events.Clear();
    }

    private void AddEvent(EventInfo info)
    {
      lock (this.SyncObject)
      {
        this._Events[info.Key] = (object) info;
        this.DoEventsChanged();
      }
    }

    private bool ContainsEvent(object key)
    {
      lock (this.SyncObject)
        return this._Events.ContainsKey(key);
    }

    private void CancelEvent(object key)
    {
      lock (this.SyncObject)
      {
        if (!this._Events.ContainsKey(key))
          return;
        this._Events.Remove(key);
        this.DoEventsChanged();
      }
    }

    private void StopRunning()
    {
      if (Environment.HasShutdownStarted)
        return;
      lock (this.SyncObject)
      {
        this._Events.Clear();
        this.ShutdownThread.Set();
      }
    }

    private void DoEventsChanged() => this.EventsChanged.Set();

    private class OpenControl : Control
    {
      public new void CreateHandle() => base.CreateHandle();
    }

    private class ProcessingThread
    {
      private Hashtable _Events;
      private ThreadedTimer.OpenControl SyncControl = new ThreadedTimer.OpenControl();
      private object SyncObject;
      private WeakReference Owner;
      private WaitHandle[] Waits;

      public ProcessingThread(ThreadedTimer owner)
      {
        this._Events = owner._Events;
        this.Waits = new WaitHandle[2]
        {
          (WaitHandle) owner.EventsChanged,
          (WaitHandle) owner.ShutdownThread
        };
        this.SyncObject = owner.SyncObject;
        this.SyncControl.CreateHandle();
        this.Owner = new WeakReference((object) owner);
      }

      public bool ContainsEvent(object key)
      {
        lock (this.SyncObject)
          return this._Events.ContainsKey(key);
      }

      public void InvokedFireEvent(EventInfo info)
      {
        bool flag;
        lock (this.SyncObject)
          flag = this.ContainsEvent(info.Key);
        if (!flag)
          return;
        ThreadedTimer target = (ThreadedTimer) this.Owner.Target;
        if (target == null)
          return;
        info.TickEventHandler((object) target, new ThreadedTimerTickEventArgs(info));
      }

      public void FireEvent(EventInfo info)
      {
        info.Update();
        try
        {
          if (!this.SyncControl.IsHandleCreated)
            return;
          this.SyncControl.Invoke((Delegate) new ThreadedTimer.FireEventHandler(this.InvokedFireEvent), (object) info);
        }
        catch (Exception ex)
        {
        }
      }

      public void ProcessEvents()
      {
        while (true)
        {
          EventInfo nextEventToFire;
          lock (this.SyncObject)
            nextEventToFire = this.GetNextEventToFire();
          int num = WaitHandle.WaitAny(this.Waits, nextEventToFire != null ? (int) Math.Max((nextEventToFire.NextFireTime - DateTime.Now).TotalMilliseconds, 0.0) : 10000000, false);
          lock (this.SyncObject)
          {
            if (num == 1)
              break;
            if (nextEventToFire != null)
            {
              if (num == 258)
              {
                if (this.GetNextEventToFire() == nextEventToFire)
                {
                  Monitor.Exit(this.SyncObject);
                  this.FireEvent(nextEventToFire);
                  Monitor.Enter(this.SyncObject);
                }
              }
            }
          }
        }
      }

      private EventInfo GetNextEventToFire()
      {
        DateTime dateTime = DateTime.MaxValue;
        EventInfo nextEventToFire = (EventInfo) null;
        foreach (EventInfo eventInfo in (IEnumerable) this._Events.Values)
        {
          if (eventInfo.NextFireTime < dateTime)
          {
            dateTime = eventInfo.NextFireTime;
            nextEventToFire = eventInfo;
          }
        }
        return nextEventToFire;
      }
    }

    internal delegate void FireEventHandler(EventInfo info);
  }
}
