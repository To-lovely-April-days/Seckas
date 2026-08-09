
using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class VersioningContext
  {
    private IDictionary _CustomContext;
    private VersioningBinder _Binder = new VersioningBinder();
    private IDictionary _KeyedInterceptors;
    private ArrayList _NonKeyedInterceptors;

    internal VersioningContext()
    {
    }

    public IDictionary CustomContext
    {
      get
      {
        if (this._CustomContext == null)
          this._CustomContext = (IDictionary) new Hashtable();
        return this._CustomContext;
      }
    }

    public VersioningBinder Binder => this._Binder;

    private IDictionary KeyedInterceptors
    {
      get
      {
        if (this._KeyedInterceptors == null)
          this._KeyedInterceptors = (IDictionary) new Hashtable();
        return this._KeyedInterceptors;
      }
    }

    private ArrayList NonKeyedInterceptors
    {
      get
      {
        if (this._NonKeyedInterceptors == null)
          this._NonKeyedInterceptors = new ArrayList();
        return this._NonKeyedInterceptors;
      }
    }

    public bool HaveInterceptors
    {
      get
      {
        if (this._KeyedInterceptors != null && this._KeyedInterceptors.Count > 0)
          return true;
        return this._NonKeyedInterceptors != null && this._NonKeyedInterceptors.Count > 0;
      }
    }

    public void AddInterceptor(WriteInterceptor cp)
    {
      object writingKey = cp.WritingKey;
      if (writingKey == null)
        this.NonKeyedInterceptors.Add((object) cp);
      else
        this.KeyedInterceptors[writingKey] = (object) cp;
    }

    public object InterceptValue(object value, VersioningContext context)
    {
      if (this._NonKeyedInterceptors != null)
      {
        foreach (WriteInterceptor keyedInterceptor in this._NonKeyedInterceptors)
          value = keyedInterceptor.InterceptValue(value, context);
      }
      if (this._KeyedInterceptors != null)
      {
        WriteInterceptor keyedInterceptor = (WriteInterceptor) this._KeyedInterceptors[value];
        if (keyedInterceptor != null)
          value = keyedInterceptor.InterceptValue(value, context);
      }
      return value;
    }
  }
}
