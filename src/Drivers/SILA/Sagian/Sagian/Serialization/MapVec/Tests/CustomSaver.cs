 
using Sagian.TestingFramework;
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [CustomSaveFields(new string[] {"foop"})]
  [Serializable]
  internal class CustomSaver : ISerializeSomeFields
  {
    public NoCanSave foop = new NoCanSave();

    public void SerializeField(string fieldName, SerializationInfo saveTo)
    {
      TestSet.Assert(fieldName == "foop");
      saveTo.AddValue("foop", (object) null);
    }
  }
}
