 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [CustomSaveAndLoadFields(new string[] {"foop,foop2,foop3"})]
  [CustomSaveFields(new string[] {"foop"})]
  [CustomLoadFields(new string[] {"foop2"})]
  [Serializable]
  internal class CustomSaverLoader3 : ISerializeSomeFields, IDeserializeSomeFields
  {
    public NoCanSave foop = new NoCanSave();
    public NoCanSave foop2 = new NoCanSave();
    public NoCanSave foop3 = new NoCanSave();
    [NonSerialized]
    public bool SawFoopSave;
    [NonSerialized]
    public bool SawFoop2Save;
    [NonSerialized]
    public bool SawFoop3Save;
    [NonSerialized]
    public bool SawFoopLoad;
    [NonSerialized]
    public bool SawFoop2Load;
    [NonSerialized]
    public bool SawFoop3Load;

    public void SerializeField(string fieldName, SerializationInfo saveTo)
    {
      switch (fieldName)
      {
        case "foop":
          this.SawFoopSave = true;
          break;
        case "foop2":
          this.SawFoop2Save = true;
          break;
        case "foop3":
          this.SawFoop3Save = true;
          break;
        default:
          TestSet.Assert(false);
          break;
      }
    }

    public void DeserializeField(string fieldName, IDictionary loadFrom)
    {
      switch (fieldName)
      {
        case "foop":
          this.SawFoopLoad = true;
          break;
        case "foop2":
          this.SawFoop2Load = true;
          break;
        case "foop3":
          this.SawFoop3Load = true;
          break;
        default:
          TestSet.Assert(false);
          break;
      }
    }
  }
}
