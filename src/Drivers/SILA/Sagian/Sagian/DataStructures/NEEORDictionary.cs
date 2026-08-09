 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace Sagian.DataStructures
{
  [Owner("Jason Parkhurst")]
  [Serializable]
  public class NEEORDictionary : HybridDictionary, ISerializable
  {
    private NEEORDictionary(SerializationInfo info, StreamingContext context)
      : base(true)
    {
      foreach (SerializationEntry serializationEntry in info)
        this[(object) serializationEntry.Name] = serializationEntry.Value;
    }

    public void GetObjectData(SerializationInfo info, StreamingContext context)
    {
      foreach (DictionaryEntry dictionaryEntry in (HybridDictionary) this)
        info.AddValue((string) dictionaryEntry.Key, dictionaryEntry.Value);
    }

    public NEEORDictionary(int initializeSize)
      : base(initializeSize, true)
    {
    }

    public NEEORDictionary()
      : base(true)
    {
    }
  }
}
