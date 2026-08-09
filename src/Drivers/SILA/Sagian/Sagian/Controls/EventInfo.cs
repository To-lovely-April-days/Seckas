
// Type: Sagian.Controls.EventInfo




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  internal class EventInfo
  {
    private DateTime _StartTime;
    private DateTime _LastFired;
    private TimeSpan _Interval;
    private ThreadedTimerTickEventHandler _TickEventHandler;
    private object _Tag;
    private object _Key;

    public DateTime StartTime => this._StartTime;

    public DateTime LastFired => this._LastFired;

    public TimeSpan Interval => this._Interval;

    public ThreadedTimerTickEventHandler TickEventHandler => this._TickEventHandler;

    public object Tag => this._Tag;

    public object Key => this._Key;

    public bool Update()
    {
      this._LastFired = DateTime.Now;
      return true;
    }

    public DateTime NextFireTime => this.LastFired + this.Interval;

    public EventInfo(
      ThreadedTimerTickEventHandler tickHandler,
      DateTime startTime,
      TimeSpan interval,
      object tag,
      object key)
    {
      this._TickEventHandler = tickHandler;
      this._Key = key;
      this._StartTime = startTime;
      this._Interval = interval;
      this._LastFired = startTime;
      this._Tag = tag;
    }
  }
}
