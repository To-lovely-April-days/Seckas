 
using Sagian.Serialization;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Sagian.DataStructures
{
  [ComVisible(true)]
  [Owner("Jason Parkhurst")]
  [Serializable]
  public class NEEOR : 
    IDictionary,
    ICollection,
    IEnumerable,
    ISaveUnusedFields,
    IDeserializationCallback,
    INEEOR
  {
    [NonSerialized]
    protected bool NotDeserializingNow = true;
    [ThreadStatic]
    private static IDictionary _TypeToFieldInfoDictionary;
    [NonSerialized]
    protected IDictionary DataStorage;
    private static readonly Type String_Type = typeof (string);

    public NEEOR()
    {
      this.DataStorage = (IDictionary) new NEEORDictionary();
      if (this.AlwaysInitializeFieldsToDefaults())
        VersionableObjectSupport.InitializeFields((object) this);
      this.AfterConstructOrDeserialize();
    }

    protected virtual void AfterDeserialization()
    {
    }

    protected virtual void AfterConstructOrDeserialize()
    {
    }

    protected virtual bool AlwaysInitializeFieldsToDefaults() => false;

    public object Get(string key) => this.Get(key, (object) null, true);

    public object GetDefault(string key, object defaultValue) => this.Get(key, defaultValue, false);

    public void Put(string key, object value)
    {
      if (this.DataStorage.Contains((object) key))
      {
        this.DataStorage[(object) key] = value;
      }
      else
      {
        MemberInfo reflectionInfo = NEEOR.GetReflectionInfo(this.GetType(), key);
        if (reflectionInfo == null)
          this.DataStorage[(object) key] = value;
        else
          NEEOR.PutViaInfo((object) this, reflectionInfo, value);
      }
    }

    public object this[string key]
    {
      get => this.GetDefault(key, (object) null);
      set => this.Put(key, value);
    }

    public bool CanRead(string key)
    {
      if (this.DataStorage.Contains((object) key))
        return true;
      MemberInfo reflectionInfo = NEEOR.GetReflectionInfo(this.GetType(), key);
      switch (reflectionInfo)
      {
        case null:
        case FieldInfo _:
          return true;
        default:
          return ((PropertyInfo) reflectionInfo).CanRead;
      }
    }

    public bool CanWrite(string key)
    {
      if (this.DataStorage.Contains((object) key))
        return true;
      MemberInfo reflectionInfo = NEEOR.GetReflectionInfo(this.GetType(), key);
      return reflectionInfo == null || reflectionInfo is FieldInfo && !((FieldInfo) reflectionInfo).IsInitOnly || ((PropertyInfo) reflectionInfo).CanWrite;
    }

    public int Count => NEEOR.GetKeyToFieldInfoDictionary(this.GetType()).Count + this.DataStorage.Count;

    public bool Contains(string key) => this.DataStorage.Contains((object) key) || NEEOR.GetReflectionInfo(this.GetType(), key) != null;

    public void Remove(string key)
    {
      if (this.DataStorage.Contains((object) key))
        this.DataStorage.Remove((object) key);
      else if (NEEOR.GetReflectionInfo(this.GetType(), key) != null)
        throw new Exception(string.Format("Key \"{0}\" is a field or property and cannot be removed.", (object) key));
    }

    public bool CanRemove(string key) => this.DataStorage.Contains((object) key) || NEEOR.GetReflectionInfo(this.GetType(), key) == null;

    public bool IsProperty(string key) => !this.DataStorage.Contains((object) key) && NEEOR.GetReflectionInfo(this.GetType(), key) is PropertyInfo;

    void IDeserializationCallback.OnDeserialization(object sender)
    {
      if (this.DataStorage != null)
        this.MapExtraDataToProperties();
      else
        this.DataStorage = (IDictionary) new NEEORDictionary();
      this.AfterDeserialization();
      this.AfterConstructOrDeserialize();
      this.NotDeserializingNow = true;
    }

    private bool IgnoreBadExpandoDataForInfo(MemberInfo info) => info.GetCustomAttributes(typeof (IgnoreBadExpandoDataAttribute), false).Length == 1;

    protected void MapExtraDataToProperties()
    {
      IDictionary fieldInfoDictionary = NEEOR.GetKeyToFieldInfoDictionary(this.GetType());
      ArrayList arrayList = (ArrayList) null;
      foreach (DictionaryEntry dictionaryEntry in this.DataStorage)
      {
        if (fieldInfoDictionary[dictionaryEntry.Key] is PropertyInfo info)
        {
          if (arrayList == null)
            arrayList = new ArrayList();
          arrayList.Add((object) dictionaryEntry);
          if (info.GetCustomAttributes(typeof (AlwaysIgnoreExpandoData), false).Length == 0)
          {
            try
            {
              NEEOR.PutViaInfo((object) this, (MemberInfo) info, dictionaryEntry.Value);
            }
            catch (CannotSetReadonlyFieldOrPropertyException ex)
            {
            }
            catch (Exception ex)
            {
              if (this.IgnoreBadExpandoDataForInfo((MemberInfo) info))
                throw;
            }
          }
        }
      }
      if (arrayList == null)
        return;
      foreach (DictionaryEntry dictionaryEntry in arrayList)
        this.DataStorage.Remove(dictionaryEntry.Key);
    }

    private string MustBeStringKey(object key) => key is string ? (string) key : throw new ArgumentException("NEEOR keys must be strings.");

    public bool Contains(object key) => this.Contains(this.MustBeStringKey(key));

    public void Add(object key, object value)
    {
      this.MustBeStringKey(key);
      this.Put((string) key, value);
    }

    public void Clear() => this.DataStorage.Clear();

    public IDictionaryEnumerator GetEnumerator() => (IDictionaryEnumerator) new NEEOR.NEEOREnumerator(this);

    public void Remove(object key) => this.Remove(this.MustBeStringKey(key));

    public bool IsFixedSize => false;

    public bool IsReadOnly => false;

    public ICollection Values
    {
      get
      {
        IDictionary fieldInfoDictionary = NEEOR.GetKeyToFieldInfoDictionary(this.GetType());
        ArrayList values = new ArrayList(fieldInfoDictionary.Count + this.DataStorage.Count);
        foreach (DictionaryEntry dictionaryEntry in fieldInfoDictionary)
          values.Add(this.GetFromInfo((MemberInfo) dictionaryEntry.Value));
        foreach (DictionaryEntry dictionaryEntry in this.DataStorage)
          values.Add(dictionaryEntry.Value);
        return (ICollection) values;
      }
    }

    public ICollection Keys
    {
      get
      {
        IDictionary fieldInfoDictionary = NEEOR.GetKeyToFieldInfoDictionary(this.GetType());
        ArrayList keys = new ArrayList(fieldInfoDictionary.Count + this.DataStorage.Count);
        foreach (DictionaryEntry dictionaryEntry in fieldInfoDictionary)
          keys.Add(dictionaryEntry.Value is FieldInfo ? (object) (dictionaryEntry.Value as FieldInfo).Name : (object) (dictionaryEntry.Value as PropertyInfo).Name);
        foreach (DictionaryEntry dictionaryEntry in this.DataStorage)
          keys.Add(dictionaryEntry.Key);
        return (ICollection) keys;
      }
    }

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

    public void CopyTo(Array array, int index) => throw new NotSupportedException("NEEOR cannot be copied to an array because it has keys and values.");

    public bool IsSynchronized => false;

    public object SyncRoot => (object) this;

    object IDictionary.this[object key]
    {
      get => this.GetDefault(this.MustBeStringKey(key), (object) null);
      set => this.Put(this.MustBeStringKey(key), value);
    }

    IDictionary ISaveUnusedFields.UnusedFields
    {
      get => this.DataStorage;
      set => this.DataStorage = value;
    }

    private static IDictionary TypeToFieldInfoDictionary
    {
      get
      {
        if (NEEOR._TypeToFieldInfoDictionary == null)
          NEEOR._TypeToFieldInfoDictionary = (IDictionary) new Hashtable(30);
        return NEEOR._TypeToFieldInfoDictionary;
      }
    }

    private static IDictionary GetKeyToFieldInfoDictionary(Type theClass)
    {
      IDictionary fieldInfoDictionary = (IDictionary) NEEOR.TypeToFieldInfoDictionary[(object) theClass];
      if (fieldInfoDictionary == null)
      {
        FieldInfo[] fields = theClass.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
        PropertyInfo[] properties = theClass.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
        fieldInfoDictionary = (IDictionary) new HybridDictionary(fields.Length + properties.Length, true);
        NEEOR.TypeToFieldInfoDictionary[(object) theClass] = (object) fieldInfoDictionary;
        foreach (FieldInfo element in fields)
        {
          if (!Attribute.IsDefined((MemberInfo) element, typeof (NEEOR.NotInDictionary)) && !element.DeclaringType.Equals(typeof (NEEOR)))
            fieldInfoDictionary[(object) element.Name] = (object) element;
        }
        foreach (PropertyInfo element in properties)
        {
          if (!Attribute.IsDefined((MemberInfo) element, typeof (NEEOR.NotInDictionary)) && !element.DeclaringType.Equals(typeof (NEEOR)) && element.GetIndexParameters().Length == 0)
            fieldInfoDictionary[(object) element.Name] = (object) element;
        }
      }
      return fieldInfoDictionary;
    }

    private static MemberInfo GetReflectionInfo(Type theClass, string key) => (MemberInfo) NEEOR.GetKeyToFieldInfoDictionary(theClass)[(object) key];

    private object GetFromInfo(MemberInfo info) => info is FieldInfo ? (info as FieldInfo).GetValue((object) this) : (info as PropertyInfo).GetValue((object) this, (object[]) null);

    private object Get(string key, object defaultValue, bool failOnNotFound)
    {
      if (this.DataStorage.Contains((object) key))
        return this.DataStorage[(object) key];
      MemberInfo reflectionInfo = NEEOR.GetReflectionInfo(this.GetType(), key);
      if (reflectionInfo != null)
        return this.GetFromInfo(reflectionInfo);
      if (failOnNotFound)
        throw new ArgumentException(string.Format("Key \"{0}\" not found.", (object) key));
      return defaultValue;
    }

    public static void PutViaInfo(object obj, MemberInfo info, object value)
    {
      if (info is FieldInfo)
      {
        FieldInfo fieldInfo = (FieldInfo) info;
        if (fieldInfo.IsInitOnly)
          throw new CannotSetReadonlyFieldOrPropertyException(string.Format("Unable to set field {0} in class {1} because it is read-only.", (object) fieldInfo.Name, (object) obj.GetType().FullName));
        try
        {
          if (fieldInfo.FieldType.IsEnum && value is string)
            value = Enum.Parse(fieldInfo.FieldType, (string) value, true);
          if (value != null)
          {
            if (!fieldInfo.FieldType.IsPrimitive)
            {
              if (fieldInfo.FieldType != NEEOR.String_Type)
                goto label_9;
            }
            fieldInfo.SetValue(obj, Convert.ChangeType(value, fieldInfo.FieldType));
            return;
          }
label_9:
          try
          {
            fieldInfo.SetValue(obj, value);
          }
          catch
          {
            fieldInfo.SetValue(obj, Convert.ChangeType(value, fieldInfo.FieldType));
          }
        }
        catch (InvalidCastException ex)
        {
          throw new ArgumentException(string.Format("Unable to set field {0} in class {1} because the data is of type {2} and the field is of type {3}.", (object) fieldInfo.Name, (object) obj.GetType().FullName, (object) value.GetType().Name, (object) fieldInfo.FieldType.Name));
        }
        catch (Exception ex)
        {
          throw new Exception(string.Format("Unable to set field {0} in class {1}: {2}", (object) fieldInfo.Name, (object) obj.GetType().FullName, (object) ex.Message));
        }
      }
      else
      {
        PropertyInfo propertyInfo = (PropertyInfo) info;
        if (!propertyInfo.CanWrite)
          throw new CannotSetReadonlyFieldOrPropertyException(string.Format("Unable to set property {0} in class {1} because it is read-only.", (object) propertyInfo.Name, (object) obj.GetType().FullName));
        try
        {
          try
          {
            propertyInfo.SetValue(obj, value, (object[]) null);
          }
          catch
          {
            propertyInfo.SetValue(obj, Convert.ChangeType(value, propertyInfo.PropertyType), (object[]) null);
          }
        }
        catch (InvalidCastException ex)
        {
          throw new ArgumentException(string.Format("Unable to set property {0} in class {1} because the data is of type {2} and the property is of type {3}.", (object) propertyInfo.Name, (object) obj.GetType().FullName, (object) value.GetType().Name, (object) propertyInfo.PropertyType.Name));
        }
        catch (Exception ex)
        {
          throw new Exception(string.Format("Unable to set property {0} in class {1}: {2}", (object) propertyInfo.Name, (object) obj.GetType().FullName, (object) ex.Message));
        }
      }
    }

    private void RefuseWriteOnlyProperties()
    {
      foreach (DictionaryEntry keyToFieldInfo in NEEOR.GetKeyToFieldInfoDictionary(this.GetType()))
      {
        MemberInfo memberInfo = (MemberInfo) keyToFieldInfo.Value;
        if (memberInfo is PropertyInfo && !((PropertyInfo) memberInfo).CanRead)
          throw new Exception(string.Format("Class {0} is derived from NEEOR and has a write-only property ({1}).  This is not allowed.", (object) this.GetType().FullName, (object) memberInfo.Name));
      }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class NotInDictionary : Attribute
    {
    }

    private class NEEOREnumerator : IDictionaryEnumerator, IEnumerator
    {
      private bool InFields;
      private NEEOR EnumThis;
      private IDictionaryEnumerator CurrentEnum;

      public DictionaryEntry Entry => this.InFields ? new DictionaryEntry(this.Key, this.Value) : this.CurrentEnum.Entry;

      public object Value => this.InFields ? this.EnumThis.GetFromInfo((MemberInfo) this.CurrentEnum.Entry.Value) : this.CurrentEnum.Entry.Value;

      public object Key => this.CurrentEnum.Key;

      public NEEOREnumerator(NEEOR objectToEnumerate)
      {
        this.EnumThis = objectToEnumerate;
        this.Reset();
      }

      public void Reset()
      {
        this.InFields = true;
        this.CurrentEnum = NEEOR.GetKeyToFieldInfoDictionary(this.EnumThis.GetType()).GetEnumerator();
      }

      public bool MoveNext()
      {
        bool flag = this.CurrentEnum.MoveNext();
        if (!flag && this.InFields)
        {
          this.InFields = false;
          this.CurrentEnum = this.EnumThis.DataStorage.GetEnumerator();
          flag = this.CurrentEnum.MoveNext();
        }
        return flag;
      }

      public DictionaryEntry Current => this.Entry;

      object IEnumerator.Current => (object) this.Entry;
    }
  }
}
