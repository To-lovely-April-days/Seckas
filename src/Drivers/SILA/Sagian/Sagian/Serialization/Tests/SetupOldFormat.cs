 
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;

namespace Sagian.Serialization.Tests
{
  internal class SetupOldFormat
  {
    public static string GetAssemblyDir() => Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase.Substring(8));

    public void main()
    {
      FileStream serializationStream = new FileStream(Path.Combine(SetupOldFormat.GetAssemblyDir(), "SerializationTests.bin"), FileMode.Create, FileAccess.Write);
      new BinaryFormatter().Serialize((Stream) serializationStream, (object) new SelfVersioner());
      serializationStream.Close();
    }
  }
}
