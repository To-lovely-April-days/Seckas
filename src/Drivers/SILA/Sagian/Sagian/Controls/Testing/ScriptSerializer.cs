
// Type: Sagian.Controls.Testing.ScriptSerializer




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class ScriptSerializer
  {
    private Hashtable Fields = new Hashtable();

    private static BindingFlags FieldBindingFlags => BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public void Serialize(object scriptObject)
    {
      this.Fields.Clear();
      foreach (FieldInfo field in scriptObject.GetType().GetFields(ScriptSerializer.FieldBindingFlags))
      {
        if (!ScriptSerializer.IsNonSerialized(field))
          this.Fields[(object) field.Name] = field.GetValue(scriptObject);
      }
    }

    public void Deserialize(object scriptObject)
    {
      foreach (string key in (IEnumerable) this.Fields.Keys)
      {
        FieldInfo field = scriptObject.GetType().GetField(key, ScriptSerializer.FieldBindingFlags);
        if (field != null && !ScriptSerializer.IsNonSerialized(field))
          field.SetValue(scriptObject, this.Fields[(object) key]);
      }
    }

    private static bool IsNonSerialized(FieldInfo field) => (field.Attributes & FieldAttributes.NotSerialized) != FieldAttributes.PrivateScope;
  }
}
