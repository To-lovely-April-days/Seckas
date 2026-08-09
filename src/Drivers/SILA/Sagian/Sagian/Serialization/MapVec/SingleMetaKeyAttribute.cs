 

using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization.MapVec
{
  [Tested]
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum, AllowMultiple = false, Inherited = true)]
  public class SingleMetaKeyAttribute : MetaKeyAttribute
  {
    protected string Key;
    protected object Value;

    public SingleMetaKeyAttribute(string key, object value)
    {
      this.Key = key.StartsWith(".") && key.Length >= 2 && key[1] != '.' ? key : throw new Exception("The SingleMetaKey attribute key name must begin with a single dot followed by one or more non-dot characters.");
      this.Value = value;
    }

    protected override void WriteMetaKeys(WriteMetaKeyHandler writer, Type type) => writer(this.Key, this.Value);

    protected override int MetaKeyCount => 1;
  }
}
