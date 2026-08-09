 
using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class SelfVersioner : IReformatOtherVersions
  {
    public static bool Fail = false;
    public int x = 1;
    public string y = "2";
    private double z = 3.0;
    public Hashtable h = new Hashtable();

    public bool Reformat(Version fromVersion, SerializationInfo fromInfo, SerializationInfo toInfo)
    {
      ++this.z;
      if (SelfVersioner.Fail)
        throw new Exception("Take that!");
      foreach (SerializationEntry serializationEntry in fromInfo)
      {
        if (serializationEntry.Name != "z")
          toInfo.AddValue(serializationEntry.Name, serializationEntry.Value);
      }
      toInfo.AddValue("z", 42.0);
      return true;
    }
  }
}
