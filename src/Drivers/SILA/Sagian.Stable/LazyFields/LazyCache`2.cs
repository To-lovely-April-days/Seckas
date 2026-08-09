// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.LazyFields.LazyCache`2
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System.Collections.Generic;

namespace Sagian.Stable.LazyFields
{
  public struct LazyCache<TCacheKey, TCacheValue>
  {
    private LazyField<Dictionary<TCacheKey, TCacheValue>> Cache;

    public TCacheValue Get(TCacheKey key, Thunk<TCacheValue> makeItem)
    {
      Dictionary<TCacheKey, TCacheValue> dictionary = this.Cache.Value;
      TCacheValue cacheValue;
      if (!dictionary.TryGetValue(key, out cacheValue))
      {
        cacheValue = makeItem();
        dictionary[key] = cacheValue;
      }
      return cacheValue;
    }

    public void Add(TCacheKey key, TCacheValue val) => this.Cache.Value[key] = val;

    public bool ContainsKey(TCacheKey key) => this.Cache.IsCreated && this.Cache.Value.ContainsKey(key);

    public TCacheValue Get<TArg>(
      TCacheKey key,
      TArg arg,
      LazyCache<TCacheKey, TCacheValue>.CreateProc<TCacheValue, TArg> make)
    {
      Dictionary<TCacheKey, TCacheValue> dictionary = this.Cache.Value;
      TCacheValue cacheValue;
      if (!dictionary.TryGetValue(key, out cacheValue))
      {
        cacheValue = make(arg);
        dictionary[key] = cacheValue;
      }
      return cacheValue;
    }

    public TCacheValue Get<TArg1, TArg2>(
      TCacheKey key,
      TArg1 arg1,
      TArg2 arg2,
      LazyCache<TCacheKey, TCacheValue>.CreateProc<TCacheValue, TArg1, TArg2> make)
    {
      Dictionary<TCacheKey, TCacheValue> dictionary = this.Cache.Value;
      TCacheValue cacheValue;
      if (!dictionary.TryGetValue(key, out cacheValue))
      {
        cacheValue = make(arg1, arg2);
        dictionary[key] = cacheValue;
      }
      return cacheValue;
    }

    public delegate TReturns CreateProc<TReturns, TArg>(TArg arg);

    public delegate TReturns CreateProc<TReturns, TArg1, TArg2>(TArg1 arg1, TArg2 arg2);
  }
}
