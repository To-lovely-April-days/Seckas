
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true)]
  public class VersionableObjectSupport
  {
    private static readonly Type DefaultingBase_Type = typeof (DefaultingBaseAttribute);
    private static readonly Type DefaultTo_Type = typeof (DefaultToAttribute);
    private static readonly Type NonSerialized_Type = typeof (NonSerializedAttribute);
    private static readonly Type WriteOnly_Type = typeof (WriteOnlyAttribute);
    private static IDictionary _ClassToSerializationAttributeData;
    private static readonly Type MapFieldOnDeserialize_Type = typeof (MapFieldOnDeserializeAttribute);
    private static readonly Type CustomSaveFields_Type = typeof (CustomSaveFieldsAttribute);
    private static readonly Type CustomLoadFields_Type = typeof (CustomLoadFieldsAttribute);
    private static readonly Type CustomSaveAndLoadFields_Type = typeof (CustomSaveAndLoadFieldsAttribute);
    [ThreadStatic]
    private static FormatterConverter _Converter;
    private static readonly Type TimeSpan_Type = typeof (TimeSpan);
    private static readonly Type String_Type = typeof (string);
    [ThreadStatic]
    private static Hashtable _TypeToISerializableConstructorInfo;
    private static readonly Type[] SerializableConstructorTypes = new Type[2]
    {
      typeof (SerializationInfo),
      typeof (StreamingContext)
    };
    private static readonly Type Object_Type = typeof (object);

    private VersionableObjectSupport()
    {
    }

    static VersionableObjectSupport() => ResolveFixer.AddThisAssembly();

    public static void InitializeFields(object objectToInit)
    {
      VersionableObjectSupport.SerializationAttributeData serializationData = VersionableObjectSupport.GetSerializationData(objectToInit.GetType());
      foreach (VersionableObjectSupport.SerializationAttributeData.Defaulting nonserializedDefaulting in serializationData.NonserializedDefaultings)
      {
        if (!nonserializedDefaulting.Attribute.SkipDuringInitializeFields)
          nonserializedDefaulting.Attribute.SetField(objectToInit, nonserializedDefaulting.Field, (IDictionary) null);
      }
      foreach (FieldInfo serializableMember in serializationData.SerializableMembers)
      {
        DefaultingBaseAttribute[] customAttributes = (DefaultingBaseAttribute[]) serializableMember.GetCustomAttributes(VersionableObjectSupport.DefaultingBase_Type, false);
        if (customAttributes.Length >= 1)
          customAttributes[0].SetField(objectToInit, serializableMember, (IDictionary) null);
      }
    }

    private static IDictionary ClassToSerializationAttributeData
    {
      get
      {
        if (VersionableObjectSupport._ClassToSerializationAttributeData == null)
          VersionableObjectSupport._ClassToSerializationAttributeData = (IDictionary) new Hashtable();
        return VersionableObjectSupport._ClassToSerializationAttributeData;
      }
    }

    public static VersionableObjectSupport.SerializationAttributeData GetSerializationData(
      Type theClass)
    {
      VersionableObjectSupport.SerializationAttributeData serializationData = (VersionableObjectSupport.SerializationAttributeData) VersionableObjectSupport.ClassToSerializationAttributeData[(object) theClass];
      if (serializationData == null)
      {
        serializationData = new VersionableObjectSupport.SerializationAttributeData(theClass);
        VersionableObjectSupport.ClassToSerializationAttributeData[(object) theClass] = (object) serializationData;
      }
      return serializationData;
    }

    internal static IDictionary SerializationInfoToDictionary(SerializationInfo info)
    {
      IDictionary dictionary = (IDictionary) new HybridDictionary(info.MemberCount, true);
      foreach (SerializationEntry serializationEntry in info)
        dictionary[(object) serializationEntry.Name] = serializationEntry.Value;
      return dictionary;
    }

    private static FormatterConverter Converter
    {
      get
      {
        if (VersionableObjectSupport._Converter == null)
          VersionableObjectSupport._Converter = new FormatterConverter();
        return VersionableObjectSupport._Converter;
      }
    }

    internal static void CheckForVersionMismatch(
      object theObject,
      ref SerializationInfo info,
      ref IDictionary infoDict,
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
          infoDict = (IDictionary) null;
          break;
        case IReformatOtherVersions reformatOtherVersions:
          if (context.Context == null || !(context.Context is VersioningContext))
            break;
          Version persistedVersion = ((VersioningContext) context.Context).Binder.GetPersistedVersion(type.Assembly);
          if (!(persistedVersion != (Version) null))
            break;
          Version version = type.Assembly.GetName().Version;
          if (!(persistedVersion != version))
            break;
          SerializationInfo serializationInfo2 = new SerializationInfo(type, (IFormatterConverter) VersionableObjectSupport.Converter);
          Version fromVersion = persistedVersion;
          SerializationInfo fromInfo2 = info == null ? VersionableObjectSupport.DictToSInfo(theObject, infoDict) : info;
          SerializationInfo toInfo2 = serializationInfo2;
          if (!reformatOtherVersions.Reformat(fromVersion, fromInfo2, toInfo2))
            break;
          info = serializationInfo2;
          infoDict = (IDictionary) null;
          break;
      }
    }

    public static void LoadValueFromMappingsOrDefault(
      object theObject,
      ref FieldInfo field,
      ref string fieldName,
      VersionableObjectSupport.SerializationAttributeData classInfo,
      IDictionary serializedInfo)
    {
      if (field == null)
        field = theObject.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      bool flag = false;
      object obj1 = classInfo.FieldToData[(object) fieldName];
      if (obj1 != null)
      {
        foreach (string key in (ArrayList) obj1)
        {
          if (serializedInfo.Contains((object) key))
          {
            object obj2 = serializedInfo[(object) key];
            fieldName = key;
            flag = true;
            VersionableObjectSupport.SetFieldValue(theObject, field, obj2);
            break;
          }
        }
      }
      if (flag)
        return;
      DefaultingBaseAttribute[] customAttributes = (DefaultingBaseAttribute[]) field.GetCustomAttributes(VersionableObjectSupport.DefaultingBase_Type, true);
      if (customAttributes.Length < 1)
        throw new SerializationException(string.Format("Unable to deserialize a {0} object;  field {1} wasn't found in the data.", (object) theObject.GetType().FullName, (object) fieldName));
      customAttributes[0].SetField(theObject, field, serializedInfo);
    }

    public static string GetFieldAlias(FieldInfo field, Type onType) => VersionableObjectSupport.GetSerializationData(onType).GetCustomFieldInfo(field).Alias ?? field.Name;

    public static void LoadValue(
      object theObject,
      FieldInfo field,
      VersionableObjectSupport.SerializationAttributeData classInfo,
      IDictionary serializedInfo,
      bool removedUsedFields)
    {
      if (classInfo.WriteOnlyFields.Contains((object) field))
        return;
      string fieldName = classInfo.GetCustomFieldInfo(field).Alias ?? field.Name;
      if (theObject is IDeserializeSomeFields && classInfo.CustomLoadFields.Contains((object) fieldName))
      {
        (theObject as IDeserializeSomeFields).DeserializeField(fieldName, serializedInfo);
      }
      else
      {
        object obj = serializedInfo[(object) fieldName];
        if (obj == null && !serializedInfo.Contains((object) fieldName))
          VersionableObjectSupport.LoadValueFromMappingsOrDefault(theObject, ref field, ref fieldName, classInfo, serializedInfo);
        else
          VersionableObjectSupport.SetFieldValue(theObject, field, obj);
      }
      if (!removedUsedFields)
        return;
      serializedInfo.Remove((object) fieldName);
    }

    public static void SetFieldValue(object theObject, FieldInfo field, object value)
    {
      try
      {
        try
        {
          Type c = value == null ? (Type) null : value.GetType();
          Type fieldType = field.FieldType;
          object obj = c == fieldType || c == null || fieldType.IsAssignableFrom(c) ? value : (!fieldType.IsEnum || c != VersionableObjectSupport.String_Type ? (fieldType != VersionableObjectSupport.TimeSpan_Type || c != VersionableObjectSupport.String_Type ? Convert.ChangeType(value, field.FieldType) : (object) TimeSpan.Parse((string) value)) : Enum.Parse(fieldType, (string) value));
          FormatterServices.PopulateObjectMembers(theObject, new MemberInfo[1]
          {
            (MemberInfo) field
          }, new object[1]{ obj });
        }
        catch
        {
          field.SetValue(theObject, Convert.ChangeType(value, field.FieldType));
        }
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

    private static Hashtable TypeToISerializableConstructorInfo
    {
      get
      {
        if (VersionableObjectSupport._TypeToISerializableConstructorInfo == null)
          VersionableObjectSupport._TypeToISerializableConstructorInfo = new Hashtable();
        return VersionableObjectSupport._TypeToISerializableConstructorInfo;
      }
    }

    private static void ConstructISerializable(
      object obj,
      SerializationInfo info,
      StreamingContext context)
    {
      Type type = obj.GetType();
      ConstructorInfo constructor = (ConstructorInfo) VersionableObjectSupport.TypeToISerializableConstructorInfo[(object) type];
      if (constructor == null)
      {
        constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, VersionableObjectSupport.SerializableConstructorTypes, (ParameterModifier[]) null);
        VersionableObjectSupport.TypeToISerializableConstructorInfo[(object) type] = (object) constructor;
      }
      if (constructor == null)
        throw new SerializationException(string.Format("There is no appropriate constructor for deserialization on class {0}.", (object) type.FullName));
      try
      {
        constructor.Invoke(obj, new object[2]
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
      VersionableObjectSupport.ConstructNonISerializable(theObject, info, (IDictionary) null, context);
    }

    public static void ConstructNonISerializable(
      object theObject,
      IDictionary infoDict,
      StreamingContext context)
    {
      VersionableObjectSupport.ConstructNonISerializable(theObject, (SerializationInfo) null, infoDict, context);
    }

    private static void ConstructNonISerializable(
      object theObject,
      SerializationInfo info,
      IDictionary infoDict,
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
        {
          VersionableObjectSupport.LoadExtraFields(saver, infoDict, serializationData.DataToField);
        }
        else
        {
          if (handler == null)
            return;
          VersionableObjectSupport.HandleExtraFields(handler, infoDict, serializationData.DataToField);
        }
      }
    }

    public static void InitializeNonSerializedFields(
      object theObject,
      VersionableObjectSupport.SerializationAttributeData classInfo)
    {
      ArrayList nonserializedDefaultings = classInfo.NonserializedDefaultings;
      int count = nonserializedDefaultings.Count;
      for (int index = 0; index < count; ++index)
      {
        VersionableObjectSupport.SerializationAttributeData.Defaulting defaulting = (VersionableObjectSupport.SerializationAttributeData.Defaulting) nonserializedDefaultings[index];
        defaulting.Attribute.SetField(theObject, defaulting.Field, (IDictionary) null);
      }
    }

    private static void LoadValues(
      object theObject,
      VersionableObjectSupport.SerializationAttributeData classInfo,
      IDictionary infoDict,
      bool removeUsed)
    {
      foreach (FieldInfo serializableMember in classInfo.SerializableMembers)
        VersionableObjectSupport.LoadValue(theObject, serializableMember, classInfo, infoDict, removeUsed);
    }

    private static SerializationInfo DictToSInfo(object obj, IDictionary info)
    {
      SerializationInfo sinfo = new SerializationInfo(obj.GetType(), (IFormatterConverter) VersionableObjectSupport.Converter);
      foreach (DictionaryEntry dictionaryEntry in info)
        sinfo.AddValue((string) dictionaryEntry.Key, dictionaryEntry.Value);
      return sinfo;
    }

    public static void Construct(object theObject, IDictionary info, StreamingContext context)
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
      IDictionary dictionary = saveUnusedFields == null ? handleUnusedFields.UnusedFields : saveUnusedFields.UnusedFields;
      if (dictionary == null)
        return;
      foreach (DictionaryEntry dictionaryEntry in dictionary)
        info.AddValue((string) dictionaryEntry.Key, dictionaryEntry.Value, VersionableObjectSupport.Object_Type);
    }

    private static void HandleExtraFields(
      IHandleUnusedFields handler,
      IDictionary serializedInfo,
      IDictionary mapFieldToDataName)
    {
      foreach (DictionaryEntry dictionaryEntry in serializedInfo)
      {
        string str = (string) mapFieldToDataName[dictionaryEntry.Key];
        handler.HandleField(str == null ? (string) dictionaryEntry.Key : str, dictionaryEntry.Value);
      }
      handler.AllFieldsHandled();
    }

    private static void LoadExtraFields(
      ISaveUnusedFields saver,
      IDictionary serializedInfo,
      IDictionary mapFieldToDataName)
    {
      IDictionary dictionary = saver.UnusedFields;
      if (dictionary == null)
      {
        dictionary = (IDictionary) new HybridDictionary(serializedInfo.Count, true);
        saver.UnusedFields = dictionary;
      }
      foreach (DictionaryEntry dictionaryEntry in serializedInfo)
      {
        string str = (string) mapFieldToDataName[dictionaryEntry.Key];
        dictionary[str == null ? dictionaryEntry.Key : (object) str] = dictionaryEntry.Value;
      }
    }

    public static void GetObjectDataNonISerializable(
      object theObject,
      SerializationInfo info,
      StreamingContext context)
    {
      VersionableObjectSupport.GetObjectDataNonISerializable(theObject, info, context, (IDictionary) null);
    }

    public static object InterceptValue(object value, StreamingContext context) => value != null && context.Context is VersioningContext context1 && context1.HaveInterceptors ? context1.InterceptValue(value, context1) : value;

    private static void GetObjectDataNonISerializable(
      object theObject,
      SerializationInfo info,
      StreamingContext context,
      IDictionary keyToFieldInfo)
    {
      Type type = theObject.GetType();
      ISerializationSurrogate serializationSurrogate = (ISerializationSurrogate) FormatterSetup.SurrogatesByType[(object) type];
      if (serializationSurrogate != null)
      {
        serializationSurrogate.GetObjectData(theObject, info, context);
      }
      else
      {
        VersionableObjectSupport.SaveExtraFields(theObject, info);
        VersionableObjectSupport.SerializationAttributeData serializationData = VersionableObjectSupport.GetSerializationData(type);
        foreach (FieldInfo serializableMember in (MemberInfo[]) serializationData.SerializableMembers)
        {
          VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo = serializationData.GetCustomFieldInfo(serializableMember);
          string str = customFieldInfo.Alias ?? serializableMember.Name;
          if (serializationData.CustomSaveFields.Contains((object) str))
          {
            if (theObject is ISerializeSomeFields)
            {
              try
              {
                (theObject as ISerializeSomeFields).SerializeField(str, info);
                continue;
              }
              catch (Exception ex)
              {
                throw new SerializationException(string.Format("Unable to save field \"{0}\": {1}", (object) str, (object) ex.Message));
              }
            }
          }
          object objA = FormatterServices.GetObjectData(theObject, new MemberInfo[1]
          {
            (MemberInfo) serializableMember
          })[0];
          if (!customFieldInfo.ReadOnly && (!customFieldInfo.WriteOnlyIfNotDefault || !object.Equals(objA, customFieldInfo.DefaultValue)))
          {
            info.AddValue(str, objA, serializableMember.FieldType);
            if (keyToFieldInfo != null)
              keyToFieldInfo[(object) str] = (object) serializableMember;
          }
        }
      }
    }

    public static void GetObjectData(
      object theObject,
      SerializationInfo info,
      StreamingContext context,
      IDictionary keyToFieldInfo)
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
      VersionableObjectSupport.GetObjectData(theObject, info, context, (IDictionary) null);
    }

    [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
    [Owner("Jason Parkhurst")]
    public class SerializationAttributeData
    {
      public readonly IDictionary FieldToData = (IDictionary) new HybridDictionary();
      public readonly IDictionary FieldInfoToCustomFieldInfo = (IDictionary) new HybridDictionary();
      public readonly IDictionary DataToField = (IDictionary) new HybridDictionary(true);
      public readonly IDictionary CustomSaveFields = (IDictionary) new HybridDictionary(true);
      public readonly IDictionary CustomLoadFields = (IDictionary) new HybridDictionary(true);
      public readonly IDictionary WriteOnlyFields = (IDictionary) new HybridDictionary();
      public readonly ArrayList NonserializedDefaultings = new ArrayList();
      public readonly ISerializationSurrogate Surrogate;
      internal FieldInfo[] SerializableMembers;

      public VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo GetCustomFieldInfo(
        FieldInfo field)
      {
        VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo customFieldInfo = (VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo) this.FieldInfoToCustomFieldInfo[(object) field];
        if (customFieldInfo == null)
        {
          customFieldInfo = new VersionableObjectSupport.SerializationAttributeData.CustomFieldInfo();
          this.FieldInfoToCustomFieldInfo[(object) field] = (object) customFieldInfo;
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
        this.Surrogate = (ISerializationSurrogate) FormatterSetup.SurrogatesByType[(object) theClass];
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
          if (this.FieldToData.Contains((object) customAttribute.To))
          {
            ((ArrayList) this.FieldToData[(object) customAttribute.To]).Add((object) customAttribute.From);
          }
          else
          {
            ArrayList arrayList = new ArrayList();
            this.FieldToData[(object) customAttribute.To] = (object) arrayList;
            arrayList.Add((object) customAttribute.From);
          }
          this.DataToField[(object) customAttribute.From] = (object) customAttribute.To;
        }
      }

      private void LoadCustomLoadSave(Type theClass)
      {
        foreach (CustomSaveFieldsAttribute customAttribute in (CustomSaveFieldsAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.CustomSaveFields_Type, true))
        {
          foreach (object fieldName in customAttribute.FieldNames)
            this.CustomSaveFields[fieldName] = (object) null;
        }
        foreach (CustomLoadFieldsAttribute customAttribute in (CustomLoadFieldsAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.CustomLoadFields_Type, true))
        {
          foreach (object fieldName in customAttribute.FieldNames)
            this.CustomLoadFields[fieldName] = (object) null;
        }
        foreach (CustomSaveAndLoadFieldsAttribute customAttribute in (CustomSaveAndLoadFieldsAttribute[]) theClass.GetCustomAttributes(VersionableObjectSupport.CustomSaveAndLoadFields_Type, true))
        {
          foreach (string fieldName in customAttribute.FieldNames)
          {
            this.CustomLoadFields[(object) fieldName] = (object) null;
            this.CustomSaveFields[(object) fieldName] = (object) null;
          }
        }
      }

      private void LoadWriteOnlyFields(Type theClass)
      {
        foreach (FieldInfo field in ReflectionUtils.DeepGetFields(theClass, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
          if (field.IsDefined(VersionableObjectSupport.WriteOnly_Type, true))
            this.WriteOnlyFields[(object) field] = (object) field;
        }
      }

      private void LoadDefaultingAndAliases(Type theClass)
      {
        bool flag1 = theClass.IsDefined(typeof (DropLeadingUnderscoreAttribute), true);
        bool flag2 = flag1 || theClass.IsDefined(typeof (BareInheritedFieldNamesAttribute), false);
        foreach (FieldInfo field in ReflectionUtils.DeepGetFields(theClass, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
          if (field.IsNotSerialized && field.IsDefined(VersionableObjectSupport.DefaultingBase_Type, true))
            this.NonserializedDefaultings.Add((object) new VersionableObjectSupport.SerializationAttributeData.Defaulting(field));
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
  }
}
