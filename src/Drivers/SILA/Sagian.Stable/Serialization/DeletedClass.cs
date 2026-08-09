// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.DeletedClass
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  [Serializable]
  public class DeletedClass : ISerializable
  {
    private DeletedClass(SerializationInfo info, StreamingContext context)
    {
    }

    void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) => throw new InvalidOperationException("An attempt was made to reserialize a class marked as deleted by a DeletedClass attribute.");
  }
}
