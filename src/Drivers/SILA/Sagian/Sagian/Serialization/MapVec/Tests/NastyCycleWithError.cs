 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class NastyCycleWithError
  {
    public EventHandler Ev;
    public EventHandler Ev2;
    public EventHandler Ev3;
    public NastyCycleWithError.Evt Evto;

    public NastyCycleWithError()
    {
      this.Ev = new EventHandler(this.OnEvent);
      this.Evto = new NastyCycleWithError.Evt((object) this);
      this.Ev2 = new EventHandler(this.Evto.OnEvent);
      this.Ev3 = new EventHandler(new NastyCycleWithError.Evt((object) this).OnEvent);
    }

    public void OnEvent(object sender, EventArgs e)
    {
    }

    public class Evt
    {
      private object Who;

      public Evt(object who) => this.Who = who;

      public void OnEvent(object sender, EventArgs e)
      {
      }
    }
  }
}
