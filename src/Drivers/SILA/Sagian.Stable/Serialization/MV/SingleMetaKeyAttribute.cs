// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.SingleMetaKeyAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Serialization.MV
{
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
