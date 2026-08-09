// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.VersionableObjectSupport
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public static class VersionableObjectSupport
  {
    private const int Boxed_Int_Count = 256;
    private static readonly Type DefaultingBase_Type = typeof (DefaultingBaseAttribute);
    private static readonly Type DefaultTo_Type = typeof (DefaultToAttribute);
    private static readonly Type NonSerialized_Type = typeof (NonSerializedAttribute);
    private static readonly Type WriteOnly_Type = typeof (WriteOnlyAttribute);
    [ThreadStatic]
    private static LazyCache<Type, VersionableObjectSupport.SerializationAttributeData> ClassToSerializationAttributeData;
    private static readonly Type MapFieldOnDeserialize_Type = typeof (MapFieldOnDeserializeAttribute);
    private static readonly Type CustomSaveFields_Type = typeof (CustomSaveFieldsAttribute);
    private static readonly Type CustomLoadFields_Type = typeof (CustomLoadFieldsAttribute);
    private static readonly Type CustomSaveAndLoadFields_Type = typeof (CustomSaveAndLoadFieldsAttribute);
    [ThreadStatic]
    private static LazyField<FormatterConverter> _Converter;
    private static readonly Type TimeSpan_Type = typeof (TimeSpan);
    private static readonly Type NullableTimeSpan_Type = typeof (TimeSpan?);
    private static readonly Type NullableDateTime_Type = typeof (DateTime?);
    private static readonly Type String_Type = typeof (string);
    [ThreadStatic]
    private static LazyCache<Type, ConstructorInfo> TypeToISerializableConstructorInfo;
    private static readonly Type[] SerializableConstructorTypes = new Type[2]
    {
      typeof (SerializationInfo),
      typeof (StreamingContext)
    };
    private static readonly Type Object_Type = typeof (object);

    static VersionableObjectSupport() => ResolveFixer.AddThisAssembly();

    public static void InitializeFields(object objectToInit)
    {
      VersionableObjectSupport.SerializationAttributeData serializationData = VersionableObjectSupport.GetSerializationData(objectToInit.GetType());
      foreach (VersionableObjectSupport.SerializationAttributeData.Defaulting nonserializedDefaulting in serializationData.NonserializedDefaultings)
      {
        if (!nonserializedDefaulting.Attribute.SkipDuringInitializeFields)
          nonserializedDefaulting.Attribute.SetField(objectToInit, nonserializedDefaulting.Field, (IDictionary<string, object>) null);
      }
      foreach (FieldInfo serializableMember in serializationData.SerializableMembers)
      {
        DefaultingBaseAttribute[] customAttributes = (DefaultingBaseAttribute[]) serializableMember.GetCustomAttributes(VersionableObjectSupport.DefaultingBase_Type, false);
        if (customAttributes.Length >= 1)
          customAttributes[0].SetField(objectToInit, serializableMember, (IDictionary<string, object>) null);
      }
    }

    public static VersionableObjectSupport.SerializationAttributeData GetSerializationData(
      Type theClass)
    {
      return VersionableObjectSupport.ClassToSerializationAttributeData.Get<Type>(theClass, theClass, (LazyCache<Type, VersionableObjectSupport.SerializationAttributeData>.CreateProc<VersionableObjectSupport.SerializationAttributeData, Type>) (c => new VersionableObjectSupport.SerializationAttributeData(c)));
    }

    internal static IDictionary<string, object> SerializationInfoToDictionary(
      SerializationInfo info)
    {
      Dictionary<string, object> dictionary = new Dictionary<string, object>(info.MemberCount, (IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase);
      foreach (SerializationEntry serializationEntry in info)
        dictionary[serializationEntry.Name] = serializationEntry.Value;
      return (IDictionary<string, object>) dictionary;
    }

    private static FormatterConverter Converter => VersionableObjectSupport._Converter.Value;

    internal static void CheckForVersionMismatch(
      object theObject,
      ref SerializationInfo info,
      ref IDictionary<string, object> infoDict,
      StreamingContext context)
    {
      Type type = theObject.GetType();
      switch (theObject)
      {
        case IReformatAllVersions reformatAllVersions:
          SerializationInfo serializationInfo1 = new SerializationInfo(type, (IFormatterConverter) VersionableObjectSupport.Converter);
          SerializationInfo fromInfo1 = info == null ? VersionableObjectSupport.DictToSInfo(theObject, infoDict) : info;
          SerializationInfo toInfo1 = serializationInfo1;
          if (!reformatAllVersions.Reformat(fromInfo1, toInfo1))
            break;
          info = serializationInfo1;
          infoDict = (IDictionary<string, object>) null;
          break;
        case IReformatOtherVersions reformatOtherVersions:
          if (context.Context != null && context.Context is VersioningContext)
          {
            Version persistedVersion = ((VersioningContext) context.Context).Binder.GetPersistedVersion(type.Assembly);
            if (persistedVersion != (Version) null)
            {
              Version version = type.Assembly.GetName().Version;
              if (persistedVersion != version)
              {
                SerializationInfo serializationInfo2 = new SerializationInfo(type, (IFormatterConverter) VersionableObjectSupport.Converter);
                Version fromVersion = persistedVersion;
                SerializationInfo fromInfo2 = info == null ? VersionableObjectSupport.DictToSInfo(theObject, infoDict) : info;
                SerializationInfo toInfo2 = serializationInfo2;
                if (reformatOtherVersions.Reformat(fromVersion, fromInfo2, toInfo2))
                {
                  info = serializationInfo2;
                  infoDict = (IDictionary<string, object>) null;
                }
              }
            }
          }
          break;
      }
    }

    public static object LoadValueFromMappingsOrDefault(
      object theObject,
      ref FieldInfo field,
      ref string fieldName,
      VersionableObjectSupport.SerializationAttributeData classInfo,
      IDictionary<string, object> serializedInfo)
    {
      if (field == null)
        field = theObject.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      List<string> stringList;
      if (classInfo.FieldToData.TryGetValue(fieldName, out stringList))
      {
        foreach (string key in stringList)
        {
          if (serializedInfo.ContainsKey(key))
          {
            fieldName = key;
            return serializedInfo[key];
          }
        }
      }
      DefaultingBaseAttribute[] customAttributes = (DefaultingBaseAttribute[]) field.GetCustomAttributes(VersionableObjectSupport.DefaultingBase_Type, true);
      if (customAttributes.Length > 0)
        return customAttributes[0].GetDefaultValue(theObject, field, serializedInfo);
      throw new SerializationException(string.Format("Unable to deserialize a {0} object;  field {1} wasn't found in the data.", (object) theObject.GetType().FullName, (object) fieldName));
    }

    private static bool GetValue(
      object theObject,
      FieldInfo field,
      VersionableObjectSupport.SerializationAttributeData classInfo,
      IDictionary<string, object> serializedInfo,
      bool removedUsedFields,
      out object value)
    {
      if (classInfo.WriteOnlyFields.ContainsKey(field))
      {
        value = (object) null;
        return false;
      }
      string fieldName = classInfo.GetCustomFieldInfo(field).Alias ?? field.Name;
      bool flag;
      if (theObject is IDeserializeSomeFields && classInfo.CustomLoadFields.ContainsKey(fieldName))
      {
        (theObject as IDeserializeSomeFields).DeserializeField(fieldName, serializedInfo);
        flag = false;
        value = (object) null;
      }
      else
      {
        if (!serializedInfo.TryGetValue(fieldName, out value))
          value = VersionableObjectSupport.LoadValueFromMappingsOrDefault(theObject, ref field, ref fieldName, classInfo, serializedInfo);
        flag = true;
      }
      if (removedUsedFields)
        serializedInfo.Remove(fieldName);
      return flag;
    }

    public static void SetFieldValue(object theObject, FieldInfo field, object value)
    {
      value = VersionableObjectSupport.MassageValueForField(theObject, field, value);
      try
      {
        FastFieldReflection.SetValue(field, theObject, value);
      }
      catch
      {
        FastFieldReflection.SetValue(field, theObject, Convert.ChangeType(value, field.FieldType));
      }
    }

    private static object MassageValueForField(object theObject, FieldInfo field, object value)
    {
      try
      {
        Type c = value == null ? (Type) null : value.GetType();
        Type fieldType = field.FieldType;
        return c != fieldType && c != null && !fieldType.IsAssignableFrom(c) ? (!fieldType.IsEnum || c != VersionableObjectSupport.String_Type ? (fieldType != VersionableObjectSupport.TimeSpan_Type && fieldType != VersionableObjectSupport.NullableTimeSpan_Type || c != VersionableObjectSupport.String_Type ? (fieldType != VersionableObjectSupport.NullableDateTime_Type || c != VersionableObjectSupport.String_Type ? Convert.ChangeType(value, field.FieldType) : (object) DateTime.Parse((string) value)) : (object) TimeSpan.Parse((string) value)) : Enum.Parse(fieldType, (string) value)) : value;
      }
      catch (InvalidCastException ex)
      {
        throw new SerializationException(string.Format("Unable to load field {0} in class {1} because the serialized data is of type {2} and the field is of type {3}.", (object) field.Name, (object) theObject.GetType().FullName, (object) value.GetType().Name, (object) field.FieldType.Name));
      }
      catch (Exception ex)
      {
        throw new SerializationException(string.Format("Unable to load field {0} in class {1}: {2}", (object) field.Name, (object) theObject.GetType().FullName, (object) ex.Message));
      }
    }

    private static void ConstructISerializable(
      object obj,
      SerializationInfo info,
      StreamingContext context)
    {
      Type type = obj.GetType();
      ConstructorInfo constructorInfo = VersionableObjectSupport.TypeToISerializableConstructorInfo.Get<Type>(type, type, (LazyCache<Type, ConstructorInfo>.CreateProc<ConstructorInfo, Type>) (o => o.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, VersionableObjectSupport.SerializableConstructorTypes, (ParameterModifier[]) null)));
      if (constructorInfo == null)
        throw new SerializationException(string.Format("There is no appropriate constructor for deserialization on class {0}.", (object) type.FullName));
      try
      {
        constructorInfo.Invoke(obj, new object[2]
        {
          (object) info,
          (object) context
        });
      }
      catch (TargetInvocationException ex)
      {
        throw new SerializationException(ex.InnerException.Message);
      }
    }

    public static void ConstructNonISerializable(
      object theObject,
      SerializationInfo info,
      StreamingContext context)
    {
      VersionableObjectSupport.ConstructNonISerializable(theObject, info, (IDictionary<string, object>) null, context);
    }

    public static void ConstructNonISerializable(
      object theObject,
      IDictionary<string, object> infoDict,
      StreamingContext context)
    {
      VersionableObjectSupport.ConstructNonISerializable(theObject, (SerializationInfo) null, infoDict, context);
    }

    private static void ConstructNonISerializable(
      object theObject,
      SerializationInfo info,
      IDictionary<string, object> infoDict,
      StreamingContext context)
    {
      VersionableObjectSupport.SerializationAttributeData serializationData = VersionableObjectSupport.GetSerializationData(theObject.GetType());
      if (serializationData.Surrogate != null)
      {
        serializationData.Surrogate.SetObjectData(theObject, info == null ? VersionableObjectSupport.DictToSInfo(theObject, infoDict) : info, context, (ISurrogateSelector) null);
      }
      else
      {
        VersionableObjectSupport.CheckForVersionMismatch(theObject, ref info, ref infoDict, context);
        if (infoDict == null)
          infoDict = VersionableObjectSupport.SerializationInfoToDictionary(info);
        if (theObject is IReformatDictionary reformatDictionary)
          reformatDictionary.Reformat(infoDict, context);
        VersionableObjectSupport.InitializeNonSerializedFields(theObject, serializationData);
        ISaveUnusedFields saver = theObject as ISaveUnusedFields;
        IHandleUnusedFields handler = theObject as IHandleUnusedFields;
        bool removeUsed = saver != null || handler != null;
        VersionableObjectSupport.LoadValues(theObject, serializationData, infoDict, removeUsed);
        if (saver != null)
          VersionableObjectSupport.LoadExtraFields(saver, infoDict, serializationData.DataToField);
        else if (handler != null)
          VersionableObjectSupport.HandleExtraFields(handler, infoDict, serializationData.DataToField);
      }
    }

    public static void InitializeNonSerializedFields(
      object theObject,
      VersionableObjectSupport.SerializationAttributeData classInfo)
    {
      foreach (VersionableObjectSupport.SerializationAttributeData.Defaulting nonserializedDefaulting in classInfo.NonserializedDefaultings)
        nonserializedDefaulting.Attribute.SetField(theObject, nonserializedDefaulting.Field, (IDictionary<string, object>) null);
    }

    private static void LoadValues(
      object theObject,
      VersionableObjectSupport.SerializationAttributeData classInfo,
      IDictionary<string, object> infoDict,
      bool removeUsed)
    {
      if (classInfo.SetDataFunc != null)
      {
        object[] values = new object[classInfo.NormalLoadMembers.Length];
        for (int index = 0; index < classInfo.NormalLoadMembers.Length; ++index)
        {
          FieldInfo normalLoadMember = classInfo.NormalLoadMembers[index];
          object obj;
          VersionableObjectSupport.GetValue(theObject, normalLoadMember, classInfo, infoDict, removeUsed, out obj);
          values[index] = VersionableObjectSupport.MassageValueForField(theObject, normalLoadMember, obj);
        }
        classInfo.SetDataFunc(theObject, values, classInfo.NormalLoadMembers);
        for (int index = 0; index < classInfo.SerializableMembers.Length; ++index)
        {
          if (classInfo.FieldLoadTypes[index] != VersionableObjectSupport.SerializationAttributeData.FieldLoadingType.Normal)
          {
            FieldInfo serializableMember = classInfo.SerializableMembers[index];
            object obj;
            if (VersionableObjectSupport.GetValue(theObject, serializableMember, classInfo, infoDict, removeUsed, out obj))
              VersionableObjectSupport.SetFieldValue(theObject, serializableMember, obj);
          }
        }
      }
      else
      {
        foreach (FieldInfo serializableMember in classInfo.SerializableMembers)
        {
          object obj;
          if (VersionableObjectSupport.GetValue(theObject, serializableMember, classInfo, infoDict, removeUsed, out obj))
            VersionableObjectSupport.SetFieldValue(theObject, serializableMember, obj);
        }
      }
    }

    private static SerializationInfo DictToSInfo(
      object obj,
      IDictionary<string, object> info)
    {
      SerializationInfo sinfo = new SerializationInfo(obj.GetType(), (IFormatterConverter) VersionableObjectSupport.Converter);
      foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) info)
        sinfo.AddValue(keyValuePair.Key, keyValuePair.Value);
      return sinfo;
    }

    public static void Construct(
      object theObject,
      IDictionary<string, object> info,
      StreamingContext context)
    {
      try
      {
        if (theObject is ISerializable)
          VersionableObjectSupport.ConstructISerializable(theObject, VersionableObjectSupport.DictToSInfo(theObject, info), context);
        else
          VersionableObjectSupport.ConstructNonISerializable(theObject, (SerializationInfo) null, info, context);
      }
      catch (Exception ex)
      {
        throw new SerializationException(string.Format("Deserialization of an object of type {0} failed: {1}", (object) theObject.GetType().Name, (object) ex.Message));
      }
    }

    public static void Construct(
      object theObject,
      SerializationInfo info,
      StreamingContext context)
    {
      try
      {
        if (theObject is ISerializable)
          VersionableObjectSupport.ConstructISerializable(theObject, info, context);
        else
          VersionableObjectSupport.ConstructNonISerializable(theObject, info, context);
      }
      catch (Exception ex)
      {
        throw new SerializationException(string.Format("Deserialization of an object of type {0} failed: {1}", (object) theObject.GetType().Name, (object) ex.Message));
      }
    }

    internal static void SaveExtraFields(object theObject, SerializationInfo info)
    {
      ISaveUnusedFields saveUnusedFields = theObject as ISaveUnusedFields;
      IHandleUnusedFields handleUnusedFields = theObject as IHandleUnusedFields;
      if (saveUnusedFields == null && handleUnusedFields == null)
        return;
      IDictionary<string, object> dictionary = saveUnusedFields == null ? handleUnusedFields.UnusedFields : saveUnusedFields.UnusedFields;
      if (dictionary != null)
      {
        foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) dictionary)
          info.AddValue(keyValuePair.Key, keyValuePair.Value, VersionableObjectSupport.Object_Type);
      }
    }

    private static void HandleExtraFields(
      IHandleUnusedFields handler,
      IDictionary<string, object> serializedInfo,
      Dictionary<string, string> mapFieldToDataName)
    {
      foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) serializedInfo)
      {
        string key;
        if (mapFieldToDataName.TryGetValue(keyValuePair.Key, out key))
          handler.HandleField(key, keyValuePair.Value);
        else
          handler.HandleField(keyValuePair.Key, keyValuePair.Value);
      }
      handler.AllFieldsHandled();
    }

    private static void LoadExtraFields(
      ISaveUnusedFields saver,
      IDictionary<string, object> serializedInfo,
      Dictionary<string, string> mapFieldToDataName)
    {
      IDictionary<string, object> dictionary = saver.UnusedFields;
      if (dictionary == null)
      {
        dictionary = (IDictionary<string, object>) new Dictionary<string, object>(serializedInfo.Count, (IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase);
        saver.UnusedFields = dictionary;
      }
      foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) serializedInfo)
      {
        string key;
        if (mapFieldToDataName.TryGetValue(keyValuePair.Key, out key))
          dictionary[key] = keyValuePair.Value;
        else
          dictionary[keyValuePair.Key] = keyValuePair.Value;
      }
    }

    public static void GetObjectDataNonISerializable(
      object theObject,
      SerializationInfo info,
      StreamingContext context)
    {
      VersionableObjectSupport.GetObjectDataNonISerializable(theObject, info, context, (IDictionary<string, FieldInfo>) null);
    }

    public static object InterceptValue(object value, StreamingContext context) => value != null && context.Context is VersioningContext context1 && context1.HaveInterceptors ? context1.InterceptValue(value, context1) : value;

    private static void GetObjectDataNonISerializable(
      object theObject,
      SerializationInfo info,
      StreamingContext context,
      IDictionary<string, FieldInfo> keyToFieldInfo)
    {
      Type type = theObject.GetType();
      ISerializationSurrogate surrogate = FormatterSetup.GetSurrogate(type);
      if (surrogate != null)
      {
        surrogate.GetObjectData(theObject, info, context);
      }
      else
      {
        VersionableObjectSupport.SaveExtraFields(theObject, info);
        VersionableObjectSupport.SerializationAttributeData serializationData = VersionableObjectSupport.GetSerializationData(type);
        if (serializationData.GetDataFunc != null)
        {
          serializationData.GetDataFunc(theObject, info);
        }
        else
        {
          foreach (FieldInfo serializableMember in (MemberInfo[]) serializationData.SerializableMembers)
          {
            VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo = serializationData.GetCustomFieldInfo(serializableMember);
            string str = customFieldInfo.Alias ?? serializableMember.Name;
            if (serializationData.CustomSaveFields.ContainsKey(str) && theObject is ISerializeSomeFields)
            {
              try
              {
                (theObject as ISerializeSomeFields).SerializeField(str, info);
              }
              catch (Exception ex)
              {
                throw new SerializationException(string.Format("Unable to save field \"{0}\": {1}", (object) str, (object) ex.Message));
              }
            }
            else
            {
              object objA = FastFieldReflection.GetValue(serializableMember, theObject);
              if (!customFieldInfo.ReadOnly && (!customFieldInfo.WriteOnlyIfNotDefault || !object.Equals(objA, customFieldInfo.DefaultValue)))
              {
                info.AddValue(str, objA, serializableMember.FieldType);
                if (keyToFieldInfo != null)
                  keyToFieldInfo[str] = serializableMember;
              }
            }
          }
        }
      }
    }

    public static void GetObjectData(
      object theObject,
      SerializationInfo info,
      StreamingContext context,
      IDictionary<string, FieldInfo> keyToFieldInfo)
    {
      try
      {
        if (theObject is ISerializable)
          ((ISerializable) theObject).GetObjectData(info, context);
        else
          VersionableObjectSupport.GetObjectDataNonISerializable(theObject, info, context, keyToFieldInfo);
        if (!(theObject is IProvideExtraSerializationData serializationData))
          return;
        serializationData.GetAdditionalData(info, context);
      }
      catch (Exception ex)
      {
        throw new SerializationException(string.Format("Serialization of an object of type {0} failed: {1}", (object) theObject.GetType().Name, (object) ex.Message));
      }
    }

    public static void GetObjectData(
      object theObject,
      SerializationInfo info,
      StreamingContext context)
    {
      VersionableObjectSupport.GetObjectData(theObject, info, context, (IDictionary<string, FieldInfo>) null);
    }

    [Owner("Jason Parkhurst")]
    public class SerializationAttributeData
    {
      public readonly Dictionary<string, List<string>> FieldToData = new Dictionary<string, List<string>>();
      public readonly Dictionary<FieldInfo, VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo> FieldInfoToCustomFieldInfo = new Dictionary<FieldInfo, VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo>();
      public readonly Dictionary<string, string> DataToField = new Dictionary<string, string>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);
      public readonly Dictionary<string, bool> CustomSaveFields = new Dictionary<string, bool>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);
      public readonly Dictionary<string, bool> CustomLoadFields = new Dictionary<string, bool>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);
      public readonly Dictionary<FieldInfo, bool> WriteOnlyFields = new Dictionary<FieldInfo, bool>();
      internal readonly List<VersionableObjectSupport.SerializationAttributeData.Defaulting> NonserializedDefaultings = new List<VersionableObjectSupport.SerializationAttributeData.Defaulting>();
      public readonly ISerializationSurrogate Surrogate;
      internal FieldInfo[] SerializableMembers;
      internal FieldInfo[] NormalLoadMembers;
      internal VersionableObjectSupport.SerializationAttributeData.FieldLoadingType[] FieldLoadTypes;
      internal VersionableObjectSupport.GetObjectDataHandler GetDataFunc;
      internal VersionableObjectSupport.SetFieldsHandler SetDataFunc;

      public VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo GetCustomFieldInfo(
        FieldInfo field)
      {
        VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo;
        if (!this.FieldInfoToCustomFieldInfo.TryGetValue(field, out customFieldInfo) && customFieldInfo == null)
        {
          customFieldInfo = new VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo();
          this.FieldInfoToCustomFieldInfo[field] = customFieldInfo;
        }
        return customFieldInfo;
      }

      public SerializationAttributeData(Type theClass)
      {
        if (!theClass.IsSerializable)
          throw new SerializationException(string.Format("The type {0} in Assembly {1} is not marked as serializable.", (object) theClass.FullName, (object) theClass.Assembly.FullName));
        this.LoadFieldMappings(theClass);
        this.LoadCustomLoadSave(theClass);
        this.LoadWriteOnlyFields(theClass);
        this.LoadDefaultingAndAliases(theClass);
        this.GetSerializableMembers(theClass);
        this.DetermineFieldLoadTypes(theClass);
        this.Surrogate = FormatterSetup.GetSurrogate(theClass);
        if (theClass.IsValueType)
          return;
        this.GetDataFunc = VersionableObjectSupport.MethodGenerator.MakeLoadMethod(theClass, this);
        this.SetDataFunc = VersionableObjectSupport.MethodGenerator.MakeSetFieldsMethod(theClass, this);
      }

      private void DetermineFieldLoadTypes(Type theClass)
      {
        List<FieldInfo> fieldInfoList = new List<FieldInfo>(this.SerializableMembers.Length);
        this.FieldLoadTypes = new VersionableObjectSupport.SerializationAttributeData.FieldLoadingType[this.SerializableMembers.Length];
        for (int index = 0; index < this.SerializableMembers.Length; ++index)
        {
          FieldInfo serializableMember = this.SerializableMembers[index];
          string key = this.GetCustomFieldInfo(serializableMember).Alias ?? serializableMember.Name;
          if (this.WriteOnlyFields.ContainsKey(serializableMember))
            this.FieldLoadTypes[index] = VersionableObjectSupport.SerializationAttributeData.FieldLoadingType.Skip;
          else if (typeof (IDeserializeSomeFields).IsAssignableFrom(theClass) && this.CustomLoadFields.ContainsKey(key))
          {
            this.FieldLoadTypes[index] = VersionableObjectSupport.SerializationAttributeData.FieldLoadingType.IDeserializeSomeFields;
          }
          else
          {
            this.FieldLoadTypes[index] = VersionableObjectSupport.SerializationAttributeData.FieldLoadingType.Normal;
            fieldInfoList.Add(serializableMember);
          }
        }
        this.NormalLoadMembers = new FieldInfo[fieldInfoList.Count];
        fieldInfoList.CopyTo(this.NormalLoadMembers);
      }

      private void GetSerializableMembers(Type theClass)
      {
        FieldInfo[] fields = ReflectionUtils.DeepGetFields(theClass, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        ArrayList arrayList = new ArrayList();
        foreach (FieldInfo fieldInfo in fields)
        {
          if (!fieldInfo.IsNotSerialized)
            arrayList.Add((object) fieldInfo);
        }
        this.SerializableMembers = new FieldInfo[arrayList.Count];
        arrayList.CopyTo((Array) this.SerializableMembers);
      }

      private void LoadFieldMappings(Type theClass)
      {
        foreach (MapFieldOnDeserializeAttribute customAttribute in (MapFieldOnDeserializeAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.MapFieldOnDeserialize_Type, true))
        {
          if (this.FieldToData.ContainsKey(customAttribute.To))
          {
            this.FieldToData[customAttribute.To].Add(customAttribute.From);
          }
          else
          {
            List<string> stringList = new List<string>();
            this.FieldToData[customAttribute.To] = stringList;
            stringList.Add(customAttribute.From);
          }
          this.DataToField[customAttribute.From] = customAttribute.To;
        }
      }

      private void LoadCustomLoadSave(Type theClass)
      {
        foreach (CustomSaveFieldsAttribute customAttribute in (CustomSaveFieldsAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.CustomSaveFields_Type, true))
        {
          foreach (string fieldName in customAttribute.FieldNames)
            this.CustomSaveFields[fieldName] = true;
        }
        foreach (CustomLoadFieldsAttribute customAttribute in (CustomLoadFieldsAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.CustomLoadFields_Type, true))
        {
          foreach (string fieldName in customAttribute.FieldNames)
            this.CustomLoadFields[fieldName] = true;
        }
        foreach (CustomSaveAndLoadFieldsAttribute customAttribute in (CustomSaveAndLoadFieldsAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.CustomSaveAndLoadFields_Type, true))
        {
          foreach (string fieldName in customAttribute.FieldNames)
          {
            this.CustomLoadFields[fieldName] = true;
            this.CustomSaveFields[fieldName] = true;
          }
        }
      }

      private void LoadWriteOnlyFields(Type theClass)
      {
        foreach (FieldInfo field in ReflectionUtils.DeepGetFields(theClass, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
          if (field.IsDefined(VersionableObjectSupport.WriteOnly_Type, true))
            this.WriteOnlyFields[field] = true;
        }
      }

      private void LoadDefaultingAndAliases(Type theClass)
      {
        bool flag1 = theClass.IsDefined(typeof (DropLeadingUnderscoreAttribute), true);
        bool flag2 = flag1 || theClass.IsDefined(typeof (BareInheritedFieldNamesAttribute), false);
        foreach (FieldInfo field in ReflectionUtils.DeepGetFields(theClass, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
          if (field.IsNotSerialized && field.IsDefined(VersionableObjectSupport.DefaultingBase_Type, true))
            this.NonserializedDefaultings.Add(new VersionableObjectSupport.SerializationAttributeData.Defaulting(field));
          if (!field.IsNotSerialized)
          {
            if (field.IsDefined(typeof (AliasAttribute), true))
            {
              string alias = ((AliasAttribute[]) field.GetCustomAttributes(typeof (AliasAttribute), true))[0].Alias;
              this.GetCustomFieldInfo(field).Alias = alias == null ? field.Name : alias;
            }
            else if (!flag2 && !field.IsPublic && field.DeclaringType != theClass)
              this.GetCustomFieldInfo(field).Alias = field.DeclaringType.Name + "+" + field.Name;
            else if (flag1 && field.Name.StartsWith("_"))
              this.GetCustomFieldInfo(field).Alias = field.Name.Substring(1);
          }
          if (field.IsDefined(VersionableObjectSupport.DefaultTo_Type, false))
          {
            DefaultToAttribute customAttribute = ((DefaultToAttribute[]) field.GetCustomAttributes(VersionableObjectSupport.DefaultTo_Type, false))[0];
            VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo = this.GetCustomFieldInfo(field);
            customFieldInfo.ReadOnly = customAttribute is ReadOnlyAttribute;
            customFieldInfo.WriteOnlyIfNotDefault = customAttribute.WriteOnlyIfNotDefault;
            if (customAttribute.WriteOnlyIfNotDefault)
              customFieldInfo.DefaultValue = customAttribute.Value;
          }
        }
      }

      internal enum FieldLoadingType
      {
        Normal,
        Skip,
        IDeserializeSomeFields,
      }

      internal class Defaulting
      {
        public FieldInfo Field;
        public DefaultingBaseAttribute Attribute;

        public Defaulting(FieldInfo field)
        {
          this.Field = field;
          this.Attribute = ((DefaultingBaseAttribute[]) field.GetCustomAttributes(VersionableObjectSupport.DefaultingBase_Type, true))[0];
        }
      }

      public class CustomFieldInfo
      {
        public string Alias;
        public bool ReadOnly;
        public bool WriteOnlyIfNotDefault;
        public object DefaultValue;
      }
    }

    internal delegate void GetObjectDataHandler(object obj, SerializationInfo info);

    public delegate void SetFieldsHandler(object obj, object[] values, FieldInfo[] fields);

    private static class MethodGenerator
    {
      private static MethodInfo SerializationInfoAddValue = typeof (SerializationInfo).GetMethod("AddValue", BindingFlags.Instance | BindingFlags.Public, (Binder) null, new Type[3]
      {
        typeof (string),
        typeof (object),
        typeof (Type)
      }, (ParameterModifier[]) null);
      private static MethodInfo SerializationInfoAddValueNoType = typeof (SerializationInfo).GetMethod("AddValue", BindingFlags.Instance | BindingFlags.Public, (Binder) null, new Type[2]
      {
        typeof (string),
        typeof (object)
      }, (ParameterModifier[]) null);
      private static MethodInfo StrEq = typeof (string).GetMethod("op_Equality", BindingFlags.Static | BindingFlags.Public, (Binder) null, new Type[2]
      {
        typeof (string),
        typeof (string)
      }, (ParameterModifier[]) null);
      private static MethodInfo TypeFromToken = typeof (Type).GetMethod("GetTypeFromHandle", BindingFlags.Static | BindingFlags.Public, (Binder) null, new Type[1]
      {
        typeof (RuntimeTypeHandle)
      }, (ParameterModifier[]) null);
      private static object[] Ints;
      private static FieldInfo IntsField = typeof (VersionableObjectSupport.MethodGenerator).GetField(nameof (Ints), BindingFlags.Static | BindingFlags.NonPublic);
      private static MethodInfo SetValue = typeof (FieldInfo).GetMethod(nameof (SetValue), BindingFlags.Instance | BindingFlags.Public, (Binder) null, new Type[2]
      {
        typeof (object),
        typeof (object)
      }, (ParameterModifier[]) null);
      private static MethodInfo TraceWriteLine = typeof (Trace).GetMethod("WriteLine", BindingFlags.Static | BindingFlags.Public, (Binder) null, new Type[1]
      {
        typeof (string)
      }, (ParameterModifier[]) null);

      static MethodGenerator()
      {
        VersionableObjectSupport.MethodGenerator.Ints = new object[256];
        for (int index = 0; index < 256; ++index)
          VersionableObjectSupport.MethodGenerator.Ints[index] = (object) index;
      }

      private static void EmitTrace(string s, ILGenerator gen)
      {
        gen.Emit(OpCodes.Ldstr, s);
        gen.Emit(OpCodes.Call, VersionableObjectSupport.MethodGenerator.TraceWriteLine);
      }

      internal static VersionableObjectSupport.SetFieldsHandler MakeSetFieldsMethod(
        Type objectType,
        VersionableObjectSupport.SerializationAttributeData classInfo)
      {
        DynamicMethod dynamicMethod = new DynamicMethod("", typeof (void), new Type[3]
        {
          typeof (object),
          typeof (object[]),
          typeof (FieldInfo[])
        }, objectType, true);
        ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
        for (int index = 0; index < classInfo.NormalLoadMembers.Length; ++index)
          VersionableObjectSupport.MethodGenerator.GenerateFieldSet(classInfo.NormalLoadMembers[index], ilGenerator, index);
        ilGenerator.Emit(OpCodes.Ret);
        return (VersionableObjectSupport.SetFieldsHandler) dynamicMethod.CreateDelegate(typeof (VersionableObjectSupport.SetFieldsHandler));
      }

      private static void GenerateFieldSet(FieldInfo field, ILGenerator gen, int index)
      {
        LocalBuilder local = gen.DeclareLocal(typeof (object));
        Label label1 = gen.DefineLabel();
        Label label2 = gen.DefineLabel();
        gen.Emit(OpCodes.Ldarg_1);
        gen.Emit(OpCodes.Ldc_I4, index);
        gen.Emit(OpCodes.Ldelem, typeof (object));
        gen.Emit(OpCodes.Stloc, local.LocalIndex);
        if (field.FieldType.IsClass || field.FieldType.IsInterface)
        {
          Label label3 = gen.DefineLabel();
          gen.Emit(OpCodes.Ldloc, local);
          gen.Emit(OpCodes.Brtrue, label3);
          gen.Emit(OpCodes.Ldarg_0);
          gen.Emit(OpCodes.Ldnull);
          gen.Emit(OpCodes.Stfld, field);
          gen.Emit(OpCodes.Br, label1);
          gen.MarkLabel(label3);
        }
        gen.Emit(OpCodes.Ldloc, local);
        gen.Emit(OpCodes.Isinst, field.FieldType);
        gen.Emit(OpCodes.Brfalse, label2);
        gen.Emit(OpCodes.Ldarg_0);
        gen.Emit(OpCodes.Ldloc, local);
        if (field.FieldType.IsValueType)
          gen.Emit(OpCodes.Unbox_Any, field.FieldType);
        gen.Emit(OpCodes.Stfld, field);
        gen.Emit(OpCodes.Br, label1);
        gen.MarkLabel(label2);
        gen.Emit(OpCodes.Ldarg_2);
        gen.Emit(OpCodes.Ldc_I4, index);
        gen.Emit(OpCodes.Ldelem, typeof (FieldInfo));
        gen.Emit(OpCodes.Ldarg_0);
        gen.Emit(OpCodes.Ldloc, local);
        gen.Emit(OpCodes.Call, VersionableObjectSupport.MethodGenerator.SetValue);
        gen.MarkLabel(label1);
      }

      internal static VersionableObjectSupport.GetObjectDataHandler MakeLoadMethod(
        Type objectType,
        VersionableObjectSupport.SerializationAttributeData classInfo)
      {
        DynamicMethod dynamicMethod = new DynamicMethod("", typeof (void), new Type[2]
        {
          typeof (object),
          typeof (SerializationInfo)
        }, objectType, true);
        ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
        foreach (FieldInfo serializableMember in (MemberInfo[]) classInfo.SerializableMembers)
          VersionableObjectSupport.MethodGenerator.GenerateFieldLoad(objectType, classInfo, ilGenerator, serializableMember);
        ilGenerator.Emit(OpCodes.Ret);
        return (VersionableObjectSupport.GetObjectDataHandler) dynamicMethod.CreateDelegate(typeof (VersionableObjectSupport.GetObjectDataHandler));
      }

      private static void GenerateFieldLoad(
        Type objectType,
        VersionableObjectSupport.SerializationAttributeData classInfo,
        ILGenerator gen,
        FieldInfo field)
      {
        VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo = classInfo.GetCustomFieldInfo(field);
        string str = customFieldInfo.Alias ?? field.Name;
        if (classInfo.CustomSaveFields.ContainsKey(str) && typeof (ISerializeSomeFields).IsAssignableFrom(objectType))
        {
          VersionableObjectSupport.MethodGenerator.GenerateCallToCustomSave(gen, str);
        }
        else
        {
          if (customFieldInfo.ReadOnly)
            return;
          if (field.FieldType == typeof (int))
            VersionableObjectSupport.MethodGenerator.GenerateIntLoad(gen, field, customFieldInfo, str);
          else
            VersionableObjectSupport.MethodGenerator.GenerateBasicFieldLoad(gen, field, customFieldInfo, str);
        }
      }

      private static void GenerateIntLoad(
        ILGenerator gen,
        FieldInfo field,
        VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo,
        string fieldName)
      {
        LocalBuilder localBuilder = gen.DeclareLocal(typeof (int));
        Label label1 = gen.DefineLabel();
        Label label2 = gen.DefineLabel();
        gen.Emit(OpCodes.Ldarg_0);
        gen.Emit(OpCodes.Ldfld, field);
        gen.Emit(OpCodes.Stloc, localBuilder.LocalIndex);
        if (customFieldInfo.WriteOnlyIfNotDefault)
        {
          if (!(customFieldInfo.DefaultValue is int defaultValue))
            throw new SerializationException(string.Format("The default value of {0}.{1} must be an integer.", (object) field.DeclaringType.FullName, (object) field.Name));
          gen.Emit(OpCodes.Ldc_I4, defaultValue);
          gen.Emit(OpCodes.Ldloc, localBuilder.LocalIndex);
          gen.Emit(OpCodes.Beq, label2);
        }
        gen.Emit(OpCodes.Ldloc, localBuilder.LocalIndex);
        gen.Emit(OpCodes.Ldc_I4, 256);
        gen.Emit(OpCodes.Bge, label1);
        gen.Emit(OpCodes.Ldloc, localBuilder.LocalIndex);
        gen.Emit(OpCodes.Ldc_I4_0);
        gen.Emit(OpCodes.Blt, label1);
        gen.Emit(OpCodes.Ldarg_1);
        gen.Emit(OpCodes.Ldstr, fieldName);
        gen.Emit(OpCodes.Ldsfld, VersionableObjectSupport.MethodGenerator.IntsField);
        gen.Emit(OpCodes.Ldloc, localBuilder.LocalIndex);
        gen.Emit(OpCodes.Ldelem, typeof (object));
        gen.Emit(OpCodes.Callvirt, VersionableObjectSupport.MethodGenerator.SerializationInfoAddValueNoType);
        gen.Emit(OpCodes.Br, label2);
        gen.MarkLabel(label1);
        VersionableObjectSupport.MethodGenerator.GenerateBasicFieldLoad(gen, field, customFieldInfo, fieldName);
        gen.MarkLabel(label2);
      }

      private static void GenerateCallToCustomSave(ILGenerator gen, string fieldName)
      {
        gen.DeclareLocal(typeof (Exception));
        gen.DeclareLocal(typeof (object[]));
        gen.BeginExceptionBlock();
        gen.Emit(OpCodes.Ldarg_0);
        gen.Emit(OpCodes.Ldstr, fieldName);
        gen.Emit(OpCodes.Ldarg_1);
        gen.Emit(OpCodes.Callvirt, typeof (ISerializeSomeFields).GetMethod("SerializeField"));
        gen.BeginCatchBlock(typeof (Exception));
        gen.Emit(OpCodes.Stloc_0);
        gen.Emit(OpCodes.Ldc_I4_2);
        gen.Emit(OpCodes.Newarr, typeof (object));
        gen.Emit(OpCodes.Stloc_1);
        gen.Emit(OpCodes.Ldloc_1);
        gen.Emit(OpCodes.Ldc_I4_0);
        gen.Emit(OpCodes.Ldstr, fieldName);
        gen.Emit(OpCodes.Stelem_Ref);
        gen.Emit(OpCodes.Ldloc_1);
        gen.Emit(OpCodes.Ldc_I4_1);
        gen.Emit(OpCodes.Ldloc_0);
        gen.Emit(OpCodes.Callvirt, typeof (Exception).GetProperty("Message").GetGetMethod());
        gen.Emit(OpCodes.Stelem_Ref);
        gen.Emit(OpCodes.Ldstr, "Unable to save field \"{0}\": {1}");
        gen.Emit(OpCodes.Ldloc_1);
        gen.Emit(OpCodes.Call, typeof (string).GetMethod("Format", BindingFlags.Static | BindingFlags.Public, (Binder) null, new Type[2]
        {
          typeof (string),
          typeof (object[])
        }, (ParameterModifier[]) null));
        gen.Emit(OpCodes.Newobj, typeof (SerializationException).GetConstructor(new Type[1]
        {
          typeof (string)
        }));
        gen.Emit(OpCodes.Throw);
        gen.EndExceptionBlock();
      }

      private static void GenerateBasicFieldLoad(
        ILGenerator gen,
        FieldInfo field,
        VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo,
        string fieldName)
      {
        Label label = gen.DefineLabel();
        if (customFieldInfo.WriteOnlyIfNotDefault)
          VersionableObjectSupport.MethodGenerator.GenerateDefaultValueCheck(gen, field, customFieldInfo, label);
        gen.Emit(OpCodes.Ldarg_1);
        gen.Emit(OpCodes.Ldstr, fieldName);
        gen.Emit(OpCodes.Ldarg_0);
        gen.Emit(OpCodes.Ldfld, field);
        if (field.FieldType.IsValueType)
          gen.Emit(OpCodes.Box, field.FieldType);
        gen.Emit(OpCodes.Ldtoken, field.FieldType);
        gen.Emit(OpCodes.Call, VersionableObjectSupport.MethodGenerator.TypeFromToken);
        gen.Emit(OpCodes.Callvirt, VersionableObjectSupport.MethodGenerator.SerializationInfoAddValue);
        gen.MarkLabel(label);
      }

      private static void GenerateDefaultValueCheck(
        ILGenerator gen,
        FieldInfo field,
        VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo,
        Label done)
      {
        object defaultValue = customFieldInfo.DefaultValue;
        switch (defaultValue)
        {
          case string _:
            gen.Emit(OpCodes.Ldstr, (string) defaultValue);
            gen.Emit(OpCodes.Ldarg_0);
            gen.Emit(OpCodes.Ldfld, field);
            gen.Emit(OpCodes.Call, VersionableObjectSupport.MethodGenerator.StrEq);
            gen.Emit(OpCodes.Ldc_I4_0);
            gen.Emit(OpCodes.Beq, done);
            break;
          case null:
            gen.Emit(OpCodes.Ldnull);
            gen.Emit(OpCodes.Ldarg_0);
            gen.Emit(OpCodes.Ldfld, field);
            gen.Emit(OpCodes.Beq, done);
            break;
          case int num1:
            gen.Emit(OpCodes.Ldc_I4, num1);
            gen.Emit(OpCodes.Ldarg_0);
            gen.Emit(OpCodes.Ldfld, field);
            gen.Emit(OpCodes.Beq, done);
            break;
          case double num2:
            gen.Emit(OpCodes.Ldc_R8, num2);
            gen.Emit(OpCodes.Ldarg_0);
            gen.Emit(OpCodes.Ldfld, field);
            gen.Emit(OpCodes.Beq, done);
            break;
          default:
            throw new SerializationException(string.Format("The default value of {0}.{1} must be null, a string, an integer or a double.", (object) field.DeclaringType.FullName, (object) field.Name));
        }
      }
    }
  }
}
