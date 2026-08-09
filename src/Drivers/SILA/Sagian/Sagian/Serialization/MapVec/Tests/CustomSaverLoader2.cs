 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [CustomSaveAndLoadFields(new string[] {"foop"})]
  [Serializable]
  internal class CustomSaverLoader2 : ISerializeSomeFields, IDeserializeSomeFields
  {
    public NoCanSave foop = new NoCanSave();

    public void SerializeField(string fieldName, SerializationInfo saveTo) => TestSet.Assert(fieldName == "foop");

    public void DeserializeField(string fieldName, IDictionary loadFrom)
    {
      TestSet.Assert(fieldName == "foop");
      this.foop = new NoCanSave();
    }
  }
}
