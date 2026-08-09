 
using Sagian.TestingFramework;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Sagian.Serialization.Tests
{
  [Owner("Jason Parkhurst")]
  [Serializable]
  public class TestMS
  {
    public EventHandler Evt;

    public TestMS() => this.Evt = new EventHandler(new TestMS.EventThing().OnEvent);

    [Test]
    public void Go()
    {
      StreamingContext context = new StreamingContext(StreamingContextStates.All);
      SurrogateSelector surrogateSelector = new SurrogateSelector();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      surrogateSelector.AddSurrogate(typeof (TestMS), context, (ISerializationSurrogate) new TestMS.TestSurrogate());
      surrogateSelector.AddSurrogate(typeof (TestMS.EventThing), context, (ISerializationSurrogate) new TestMS.TestSurrogate());
      MemoryStream serializationStream = new MemoryStream();
      TestMS graph = new TestMS();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((TestMS) formatter.Deserialize((Stream) serializationStream)).Evt != null);
    }

    [Serializable]
    public class EventThing
    {
      public void OnEvent(object sender, EventArgs e)
      {
      }
    }

    public class TestSurrogate : ISerializationSurrogate
    {
      public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
      {
        if (!(obj is TestMS))
          return;
        info.AddValue("e", (object) ((TestMS) obj).Evt);
      }

      public object SetObjectData(
        object obj,
        SerializationInfo info,
        StreamingContext context,
        ISurrogateSelector selector)
      {
        if (obj is TestMS)
          ((TestMS) obj).Evt = (EventHandler) info.GetValue("e", typeof (EventHandler));
        return obj;
      }
    }
  }
}
