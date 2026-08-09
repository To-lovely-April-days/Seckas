
 
using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  internal class FontSurrogate : ISerializationSurrogate
  {
    private static readonly Type Font_Type = typeof (Font);
    private static readonly Type String_Type = typeof (string);
    private static readonly Type Float_Type = typeof (float);
    private static readonly Type FontStyle_Type = typeof (FontStyle);
    private static readonly Type GraphicsUnit_Type = typeof (GraphicsUnit);

    public void GetObjectData(object obj, SerializationInfo info, StreamingContext context) => (obj as ISerializable).GetObjectData(info, context);

    public object SetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context,
      ISurrogateSelector selector)
    {
      (FontSurrogate.Font_Type.GetMethod("Initialize", BindingFlags.Instance | BindingFlags.NonPublic, (Binder) null, new Type[4]
      {
        FontSurrogate.String_Type,
        FontSurrogate.Float_Type,
        FontSurrogate.FontStyle_Type,
        FontSurrogate.GraphicsUnit_Type
      }, (ParameterModifier[]) null) ?? throw new ApplicationException("Unable to deserialize a font object;  the internal format must have changed.")).Invoke(obj, new object[4]
      {
        (object) info.GetString("Name"),
        (object) (float) info.GetDouble("Size"),
        (object) (FontStyle) Enum.Parse(FontSurrogate.FontStyle_Type, info.GetString("Style")),
        (object) (GraphicsUnit) Enum.Parse(FontSurrogate.GraphicsUnit_Type, info.GetString("Unit"))
      });
      return obj;
    }
  }
}
