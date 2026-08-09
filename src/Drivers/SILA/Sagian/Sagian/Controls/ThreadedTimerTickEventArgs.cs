
// Type: Sagian.Controls.ThreadedTimerTickEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class ThreadedTimerTickEventArgs : EventArgs
  {
    private object _Tag;
    private object _Key;

    public object Tag => this._Tag;

    public object Key => this._Key;

    public ThreadedTimerTickEventArgs(object tag, object key)
    {
      this._Tag = tag;
      this._Key = key;
    }

    internal ThreadedTimerTickEventArgs(EventInfo info)
    {
      this._Tag = info.Tag;
      this._Key = info.Key;
    }

    internal ThreadedTimerTickEventArgs(ThreadedTimerTickEventArgs e)
    {
      this._Tag = e._Tag;
      this._Key = e._Key;
    }
  }
}
