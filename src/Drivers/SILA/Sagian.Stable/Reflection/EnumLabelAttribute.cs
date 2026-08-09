// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.EnumLabelAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Reflection
{
  [AttributeUsage(AttributeTargets.All)]
  [Owner("Jason Parkhurst")]
  public class EnumLabelAttribute : EnumDecorationAttribute
  {
    public EnumLabelAttribute(string label)
      : base("Label", (object) label)
    {
    }
  }
}
