
// Type: Sagian.Controls.PollTimer




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class PollTimer
  {
    private DateTime start_time;
    private DateTime end_time;
    private TimeSpan pause_time;
    private TimeSpan length;
    private bool running;
    private bool paused;

    public PollTimer()
    {
      this.running = false;
      this.length = TimeSpan.Zero;
      this.start_time = PollTimer.CurrentTime;
      this.end_time = PollTimer.CurrentTime;
      this.pause_time = TimeSpan.Zero;
    }

    public PollTimer(double seconds)
    {
      this.length = TimeSpan.FromSeconds(seconds);
      this.start_time = PollTimer.CurrentTime;
      this.end_time = this.start_time + this.length;
      this.pause_time = this.length;
      this.running = false;
    }

    public PollTimer(TimeSpan time)
    {
      this.length = time;
      this.start_time = PollTimer.CurrentTime;
      this.end_time = this.start_time + this.length;
      this.pause_time = this.length;
      this.running = false;
    }

    public TimeSpan TimeRemaining
    {
      get
      {
        if (this.running)
          return this.end_time - PollTimer.CurrentTime;
        return this.paused ? this.pause_time : this.length;
      }
      set => this.SetTimeRemaining(value);
    }

    public TimeSpan TimeElapsed => this.length - this.TimeRemaining;

    public bool Expired => this.TimeRemaining <= TimeSpan.Zero;

    public bool Running => this.running;

    public bool Paused => this.paused;

    public void Start()
    {
      if (this.paused)
      {
        this.Unpause();
      }
      else
      {
        this.start_time = PollTimer.CurrentTime;
        this.end_time = this.start_time + this.length;
        this.running = true;
        this.paused = false;
      }
    }

    public void Stop()
    {
      this.start_time = PollTimer.CurrentTime;
      this.end_time = this.start_time + this.length;
      this.pause_time = this.length;
      this.running = false;
      this.paused = false;
    }

    public void Pause()
    {
      if (this.paused)
        return;
      this.pause_time = this.end_time - PollTimer.CurrentTime;
      this.running = false;
      this.paused = true;
    }

    public void Unpause()
    {
      if (!this.paused)
        return;
      this.end_time = PollTimer.CurrentTime + this.pause_time;
      this.running = true;
      this.paused = false;
    }

    public void Restart()
    {
      this.Stop();
      this.Start();
    }

    public void SetTimeRemaining(double seconds) => this.SetTimeRemaining(TimeSpan.FromSeconds(seconds));

    public void SetTimeRemaining(TimeSpan len)
    {
      if (!this.running)
      {
        if (this.paused)
        {
          this.length = this.TimeElapsed + len;
          this.pause_time = len;
        }
        else
        {
          this.length = len;
          this.start_time = PollTimer.CurrentTime;
          this.end_time = this.start_time + this.length;
          this.pause_time = this.length;
        }
      }
      else
      {
        this.end_time = PollTimer.CurrentTime + len;
        this.length = this.end_time - this.start_time;
      }
    }

    private static DateTime CurrentTime => DateTime.Now;
  }
}
