// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.EnumLabel
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Reflection
{
  public static class EnumLabel
  {
    public static string Get(Enum val) => (string) EnumDecorator.GetDecoration(val, "Label") ?? val.ToString();

    public static object LabelToEnum(Type enumType, string label)
    {
      object obj = EnumDecorator.DecorationToValue(enumType, "Label", (object) label);
      if (obj == null)
      {
        try
        {
          obj = Enum.Parse(enumType, label, true);
        }
        catch (ArgumentException ex)
        {
          return (object) null;
        }
      }
      return obj;
    }
  }
}
