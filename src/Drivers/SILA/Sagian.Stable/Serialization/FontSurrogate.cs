// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.FontSurrogate
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  internal class FontSurrogate : ISerializationSurrogate
  {
    private static readonly Type Font_Type = typeof (Font);
    private static readonly Type String_Type = typeof (string);
    private static readonly Type Float_Type = typeof (float);
    private static readonly Type FontStyle_Type = typeof (FontStyle);
    private static readonly Type GraphicsUnit_Type = typeof (GraphicsUnit);
    private static readonly Type Bool_Type = typeof (bool);
    private static readonly Type Byte_Type = typeof (byte);

    public void GetObjectData(object obj, SerializationInfo info, StreamingContext context) => (obj as ISerializable).GetObjectData(info, context);

    public object SetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context,
      ISurrogateSelector selector)
    {
      (FontSurrogate.Font_Type.GetMethod("Initialize", BindingFlags.Instance | BindingFlags.NonPublic, (Binder) null, new Type[6]
      {
        FontSurrogate.String_Type,
        FontSurrogate.Float_Type,
        FontSurrogate.FontStyle_Type,
        FontSurrogate.GraphicsUnit_Type,
        FontSurrogate.Byte_Type,
        FontSurrogate.Bool_Type
      }, (ParameterModifier[]) null) ?? throw new ApplicationException("Unable to deserialize a font object;  the internal format must have changed.")).Invoke(obj, new object[6]
      {
        (object) info.GetString("Name"),
        (object) (float) info.GetDouble("Size"),
        (object) (FontStyle) Enum.Parse(FontSurrogate.FontStyle_Type, info.GetString("Style")),
        (object) (GraphicsUnit) Enum.Parse(FontSurrogate.GraphicsUnit_Type, info.GetString("Unit")),
        (object) (byte) 1,
        (object) false
      });
      return obj;
    }
  }
}
