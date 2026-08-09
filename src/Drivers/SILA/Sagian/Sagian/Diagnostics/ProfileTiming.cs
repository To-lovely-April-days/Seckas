
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Diagnostics
{
  [Owner("Chris Frolik")]
  public class ProfileTiming
  {
    private Hashtable _Starts = new Hashtable();
    private Hashtable _RunningTimes = new Hashtable();
    private long PerformanceFrequency = 0;

    protected Hashtable Starts => this._Starts;

    protected Hashtable RunningTimes => this._RunningTimes;

    public void Start(object key)
    {
      long lpValue;
      Timing.QueryPerformanceCounter(out lpValue);
      this.Starts[key] = (object) lpValue;
    }

    public void End(object key)
    {
      if (!this.Starts.ContainsKey(key))
        return;
      if (this.PerformanceFrequency == 0L)
        Timing.QueryPerformanceFrequency(out this.PerformanceFrequency);
      long lpValue;
      Timing.QueryPerformanceCounter(out lpValue);
      double milliseconds = 1000.0 * (double) (lpValue - (long) this.Starts[key]) / (double) this.PerformanceFrequency;
      this.Starts.Remove(key);
      this.AddToRunningTotal(key, milliseconds);
    }

    protected void AddToRunningTotal(object key, double milliseconds)
    {
      if (this.RunningTimes.ContainsKey(key))
        this.RunningTimes[key] = (object) ((double) this.RunningTimes[key] + milliseconds);
      else
        this.RunningTimes[key] = (object) milliseconds;
    }

    public void Reset() => this.RunningTimes.Clear();

    public double GetRunningTime(object key) => this.RunningTimes.ContainsKey(key) ? (double) this.RunningTimes[key] : 0.0;

    public IDisposable TimingBlock(object key) => (IDisposable) new ProfileTiming.TimingBlockHelper(this, key);

    protected class TimingBlockHelper : IDisposable
    {
      private ProfileTiming Owner;
      private object Key;

      public TimingBlockHelper(ProfileTiming owner, object key)
      {
        this.Owner = owner;
        this.Key = key;
        this.Owner.Start(key);
      }

      public void Dispose() => this.Owner.End(this.Key);
    }
  }
}
