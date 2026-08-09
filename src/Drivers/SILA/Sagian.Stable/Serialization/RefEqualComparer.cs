// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.RefEqualComparer
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  [Serializable]
  internal class RefEqualComparer : IEqualityComparer, IEqualityComparer<object>
  {
    public static readonly RefEqualComparer Comparer = new RefEqualComparer();

    public bool Equals(object x, object y) => object.ReferenceEquals(x, y);

    public int GetHashCode(object obj) => obj == null ? 0 : obj.GetHashCode();
  }
}
