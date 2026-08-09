// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.BadTypeNameException
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Serializable]
  public class BadTypeNameException : Exception
  {
    public BadTypeNameException(string message, string typeName)
      : base(message)
    {
    }

    public BadTypeNameException(string message, string typeName, Exception inner)
      : base(message, inner)
    {
    }

    protected BadTypeNameException(SerializationInfo info, StreamingContext context)
      : base(info, context)
    {
    }
  }
}
