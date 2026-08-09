// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.VersioningContext
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class VersioningContext
  {
    private IDictionary<Type, object> _CustomContext;
    private VersioningBinder _Binder = new VersioningBinder();
    private LazyField<Dictionary<object, WriteInterceptor>> _KeyedInterceptors;
    private LazyField<List<WriteInterceptor>> _NonKeyedInterceptors;

    internal VersioningContext()
    {
    }

    public IDictionary<Type, object> CustomContext
    {
      get
      {
        if (this._CustomContext == null)
          this._CustomContext = (IDictionary<Type, object>) new Dictionary<Type, object>();
        return this._CustomContext;
      }
    }

    public VersioningBinder Binder => this._Binder;

    private Dictionary<object, WriteInterceptor> KeyedInterceptors => this._KeyedInterceptors.Value;

    private List<WriteInterceptor> NonKeyedInterceptors => this._NonKeyedInterceptors.Value;

    public bool HaveInterceptors => this._KeyedInterceptors.IsCreated && this.KeyedInterceptors.Count > 0 || this._NonKeyedInterceptors.IsCreated && this.NonKeyedInterceptors.Count > 0;

    public void AddInterceptor(WriteInterceptor cp)
    {
      object writingKey = cp.WritingKey;
      if (writingKey == null)
        this.NonKeyedInterceptors.Add(cp);
      else
        this.KeyedInterceptors[writingKey] = cp;
    }

    public object InterceptValue(object value, VersioningContext context)
    {
      WriteInterceptor writeInterceptor;
      if (this._NonKeyedInterceptors.IsCreated)
      {
        foreach (WriteInterceptor keyedInterceptor in this.NonKeyedInterceptors)
        {
          writeInterceptor = keyedInterceptor;
          value = writeInterceptor.InterceptValue(value, context);
        }
      }
      if (this._KeyedInterceptors.IsCreated && this.KeyedInterceptors.TryGetValue(value, out writeInterceptor))
        value = writeInterceptor.InterceptValue(value, context);
      return value;
    }
  }
}
