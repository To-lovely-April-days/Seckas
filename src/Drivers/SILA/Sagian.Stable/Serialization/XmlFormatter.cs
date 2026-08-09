// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.XmlFormatter
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Globalization;
using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class XmlFormatter : IFormatter
  {
    private const string Array_Item_Prefix = "Item";
    private VersioningBinder _Binder;
    private StreamingContext _Context;
    private ISurrogateSelector _SurrogateSelector;
    [ThreadStatic]
    private static FormatterConverter _Converter;
    private bool _WriteOutAssemblies = true;
    private bool _WriteOutTypes = true;
    private XmlTextWriter Writer;
    private Dictionary<Assembly, string> ReferencedAssemblies;
    private Dictionary<Type, string> ReferencedTypes;
    private Dictionary<object, XmlFormatter.SerializationRecord> SerializationRecords;
    private Queue<XmlFormatter.SerializationRecord> VisitChildrenOf;
    private int _MaxAttributeCount;
    private static VersioningSerializationSurrogate _Surrogate;
    private static readonly Type String_Type = typeof (string);
    private static readonly Type DateTime_Type = typeof (DateTime);
    private static readonly Type TimeSpan_Type = typeof (TimeSpan);
    private Dictionary<string, Type> TypeBindings;
    private Dictionary<string, string> AssemblyNames;
    private List<XmlFormatter.FixupRef> Fixups;
    private Dictionary<string, object> ObjectsByID;
    private Dictionary<string, bool> DelayedObjectsByID;
    private Dictionary<string, bool> ObjRefObjectsByID;
    private XmlTextReader Reader;
    private List<XmlFormatter.ObjectRecord> ObjectsToComplete;
    private List<XmlFormatter.ValueTypeRecord> ValueTypeFixups;
    private Stack<object> ObjectsBeingBuilt;
    private Stack<string> ObjectIDStack;

    public XmlFormatter()
    {
      this.Setup();
      this.MaxAttributeCount = 20;
    }

    public XmlFormatter(int maxAttributeCount)
    {
      this.Setup();
      this.MaxAttributeCount = maxAttributeCount;
    }

    public XmlFormatter(bool ignoreVersionsOnStrongNamedAssemblies)
    {
      this.Setup();
      this.IgnoreVersionsOnStrongNamedAssemblies = ignoreVersionsOnStrongNamedAssemblies;
      this.MaxAttributeCount = 8;
    }

    private static string IntToStr(int i) => i.ToString((IFormatProvider) CultureInfo.InvariantCulture);

    private void Setup()
    {
      StreamingContext context;
      VersioningBinder binder;
      VersioningSelector vs;
      FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out vs);
      vs.ForAllTypes = true;
      this._SurrogateSelector = (ISurrogateSelector) vs;
      this._Binder = binder;
      this._Context = context;
    }

    public bool IgnoreVersionsOnStrongNamedAssemblies
    {
      get => this._Binder.AlwaysIgnoreVersionOnDeserialize;
      set => this._Binder.AlwaysIgnoreVersionOnDeserialize = value;
    }

    private string ToXmlName(string name) => XmlConvert.EncodeLocalName(name);

    private string FromXmlName(string name) => XmlConvert.DecodeName(name);

    private string AppendToPath(string path, string toAppend) => path == "" ? toAppend : path + "." + toAppend;

    SerializationBinder IFormatter.Binder
    {
      get => (SerializationBinder) this._Binder;
      set => this._Binder = (VersioningBinder) value;
    }

    StreamingContext IFormatter.Context
    {
      get => this._Context;
      set => this._Context = value;
    }

    ISurrogateSelector IFormatter.SurrogateSelector
    {
      get => this._SurrogateSelector;
      set => this._SurrogateSelector = value;
    }

    private static FormatterConverter Converter
    {
      get
      {
        if (XmlFormatter._Converter == null)
          XmlFormatter._Converter = new FormatterConverter();
        return XmlFormatter._Converter;
      }
    }

    public bool WriteOutAssemblies
    {
      get => this._WriteOutAssemblies;
      set => this._WriteOutAssemblies = false;
    }

    public bool WriteOutTypes
    {
      get => this._WriteOutTypes;
      set => this._WriteOutTypes = value;
    }

    public int MaxAttributeCount
    {
      get => this._MaxAttributeCount;
      set => this._MaxAttributeCount = value;
    }

    private void DetermineTypeShortNames()
    {
      Dictionary<string, Type> dictionary = new Dictionary<string, Type>((IEqualityComparer<string>) StringComparer.Ordinal);
      foreach (KeyValuePair<Type, string> referencedType in this.ReferencedTypes)
        dictionary[referencedType.Key.FullName] = referencedType.Key;
      List<Type> typeList = new List<Type>((IEnumerable<Type>) this.ReferencedTypes.Keys);
      for (int index = 0; index < typeList.Count; ++index)
      {
        Type key1 = typeList[index];
        string xmlName = this.ToXmlName(TypeName.Parse(key1.AssemblyQualifiedName).BaseTypeName);
        int num = xmlName.LastIndexOf('.');
        if (num != -1)
        {
          string key2 = xmlName.Substring(num + 1, xmlName.Length - num - 1);
          if (!dictionary.ContainsKey(key2))
          {
            this.ReferencedTypes[key1] = key2;
            dictionary[key2] = key1;
          }
          else
          {
            this.ReferencedTypes.Remove(key1);
            this.ReferencedTypes.Remove(dictionary[key2]);
          }
        }
      }
    }

    private void WriteAssemblyMappings()
    {
      this.Writer.WriteStartElement("Assemblies");
      foreach (KeyValuePair<Assembly, string> referencedAssembly in this.ReferencedAssemblies)
      {
        this.Writer.WriteStartElement(this.ToXmlName(referencedAssembly.Value));
        this.Writer.WriteAttributeString("FullName", referencedAssembly.Key.FullName);
        this.Writer.WriteEndElement();
      }
      this.Writer.WriteEndElement();
    }

    private void WriteTypeMappings()
    {
      this.Writer.WriteStartElement("Types");
      foreach (KeyValuePair<Type, string> referencedType in this.ReferencedTypes)
      {
        this.Writer.WriteStartElement(this.ToXmlName(referencedType.Value));
        this.Writer.WriteAttributeString("FullName", referencedType.Key.FullName + ", " + this.ReferencedAssemblies[referencedType.Key.Assembly]);
        this.Writer.WriteEndElement();
      }
      this.Writer.WriteEndElement();
    }

    public StringBuilder WriteToString(object graph)
    {
      StringWriter writer = new StringWriter();
      this.Serialize((TextWriter) writer, graph);
      return writer.GetStringBuilder();
    }

    public void Serialize(string file, object graph)
    {
      using (FileStream serializationStream = File.Create(file))
        this.Serialize((Stream) serializationStream, graph, (IDictionary) null);
    }

    public void Serialize(Stream serializationStream, object graph) => this.Serialize(serializationStream, graph, (IDictionary) null);

    public void Serialize(Stream serializationStream, object graph, IDictionary objectsToSkip) => this.Serialize((TextWriter) new StreamWriter(serializationStream, Encoding.UTF8), graph, objectsToSkip);

    public void Serialize(TextWriter writer, object graph) => this.Serialize(writer, graph, (IDictionary) null);

    public void Serialize(TextWriter writer, object graph, IDictionary objectsToSkip)
    {
      using (InvariantCultureBlock.Create())
      {
        Replacement.SkipsToReplacements(objectsToSkip, this._Context);
        this.ReferencedAssemblies = new Dictionary<Assembly, string>();
        this.ReferencedTypes = new Dictionary<Type, string>();
        this.SerializationRecords = new Dictionary<object, XmlFormatter.SerializationRecord>(100, (IEqualityComparer<object>) new RefEqualComparer());
        this.VisitChildrenOf = new Queue<XmlFormatter.SerializationRecord>(100);
        this.Visit(graph, 0, "");
        while (this.VisitChildrenOf.Count > 0)
          this.VisitChildren(this.VisitChildrenOf.Dequeue());
        this.DetermineTypeShortNames();
        this.Writer = new XmlTextWriter(writer);
        try
        {
          this.Writer.Formatting = Formatting.Indented;
          this.Writer.Indentation = 2;
          this.Writer.WriteStartElement("root");
          if (this.WriteOutAssemblies)
            this.WriteAssemblyMappings();
          if (this.WriteOutTypes)
            this.WriteTypeMappings();
          this.Write(graph, 0, "GraphRoot");
          this.Writer.WriteEndElement();
        }
        finally
        {
          this.Writer.Flush();
          this.SerializationRecords = (Dictionary<object, XmlFormatter.SerializationRecord>) null;
          this.VisitChildrenOf = (Queue<XmlFormatter.SerializationRecord>) null;
        }
      }
    }

    private static VersioningSerializationSurrogate Surrogate
    {
      get
      {
        if (XmlFormatter._Surrogate == null)
          XmlFormatter._Surrogate = new VersioningSerializationSurrogate();
        return XmlFormatter._Surrogate;
      }
    }

    private XmlFormatter.SerializationRecord GetSerializationRecord(
      object obj,
      Type objectType,
      string ID,
      int depth)
    {
      SerializationInfo info = new SerializationInfo(objectType, (IFormatterConverter) XmlFormatter.Converter);
      (this._SurrogateSelector.GetSurrogate(objectType, this._Context, out ISurrogateSelector _) ?? (ISerializationSurrogate) XmlFormatter.Surrogate).GetObjectData(obj, info, this._Context);
      return new XmlFormatter.SerializationRecord(obj, ID, info, depth);
    }

    private void Visit(object objectToVisit, int depth, string ID)
    {
      objectToVisit = VersionableObjectSupport.InterceptValue(objectToVisit, this._Context);
      if (objectToVisit == null || objectToVisit is string)
        return;
      Type type = objectToVisit.GetType();
      if (type.IsValueType || !this.SerializationRecords.TryGetValue(objectToVisit, out XmlFormatter.SerializationRecord _))
      {
        XmlFormatter.SerializationRecord serializationRecord;
        if (type.IsArray)
        {
          this.TypeIsReferenced(type.GetElementType());
          serializationRecord = new XmlFormatter.SerializationRecord(objectToVisit, ID, (SerializationInfo) null, depth);
        }
        else if (type == typeof (ArrayList))
        {
          serializationRecord = new XmlFormatter.SerializationRecord(objectToVisit, ID, (SerializationInfo) null, depth);
        }
        else
        {
          this.TypeIsReferenced(type);
          if (type.IsEnum)
            return;
          serializationRecord = this.GetSerializationRecord(objectToVisit, type, ID, depth);
          if (type.IsValueType)
          {
            this.VisitChildrenOf.Enqueue(serializationRecord);
            return;
          }
        }
        this.SerializationRecords[objectToVisit] = serializationRecord;
        this.VisitChildrenOf.Enqueue(serializationRecord);
      }
    }

    private void VisitIfObject(object val, int depth, string ID, bool needType)
    {
      if (val == null)
        return;
      if (!this.IsSimpleType(val))
      {
        this.Visit(val, depth + 1, ID);
      }
      else
      {
        Type type = val.GetType();
        if (needType && type != typeof (string))
          this.TypeIsReferenced(type);
      }
    }

    internal void VisitChildren(XmlFormatter.SerializationRecord record)
    {
      Type type = record.Obj.GetType();
      if (type.IsArray)
      {
        Array array = (Array) record.Obj;
        if (array.Rank > 1)
          throw new Exception("Multi-dimensional arrays are not supported by the XML Formatter.");
        for (int lowerBound = array.GetLowerBound(0); lowerBound <= array.GetUpperBound(0); ++lowerBound)
          this.VisitIfObject(array.GetValue(lowerBound), record.ShortestPath, this.AppendToPath(record.ID, "Item" + XmlFormatter.IntToStr(lowerBound)), type.GetElementType() == typeof (object));
      }
      else if (type == typeof (ArrayList))
      {
        ArrayList arrayList = (ArrayList) record.Obj;
        for (int index = 0; index < arrayList.Count; ++index)
          this.VisitIfObject(arrayList[index], record.ShortestPath, this.AppendToPath(record.ID, "Item" + XmlFormatter.IntToStr(index)), true);
      }
      else
      {
        foreach (SerializationEntry serializationEntry in record.Info)
          this.VisitIfObject(serializationEntry.Value, record.ShortestPath, this.AppendToPath(record.ID, serializationEntry.Name), serializationEntry.ObjectType == typeof (object));
      }
    }

    private string GetTypeName(Type type)
    {
      string typeName;
      if (this.ReferencedTypes.TryGetValue(type, out typeName))
        return typeName;
      string str;
      this.ReferencedAssemblies.TryGetValue(type.Assembly, out str);
      return type.FullName + (str == null ? ", mscorlib" : ", " + str);
    }

    private bool IsSimpleType(object val)
    {
      if (val == null)
        return false;
      Type type = val.GetType();
      return type.IsPrimitive || type == XmlFormatter.String_Type || type == XmlFormatter.DateTime_Type;
    }

    private Type GetContainedType(SerializationInfo info) => Type.GetType(info.FullTypeName + "," + info.AssemblyName);

    private void Write(object toWrite, int depth, string name)
    {
      toWrite = VersionableObjectSupport.InterceptValue(toWrite, this._Context);
      if (toWrite == null)
        this.WriteXmlObjectReference("0", name);
      else if (toWrite is string)
      {
        this.WriteSimpleType(toWrite, name, false, false);
      }
      else
      {
        XmlFormatter.SerializationRecord serializationRecord;
        if (!this.SerializationRecords.TryGetValue(toWrite, out serializationRecord) || serializationRecord.ShortestPath == depth)
        {
          if (serializationRecord != null)
            serializationRecord.ShortestPath = -1;
          Type type = toWrite.GetType();
          if (type.IsArray)
          {
            Array buffer = (Array) toWrite;
            this.Writer.WriteStartElement(this.ToXmlName(name));
            this.Writer.WriteAttributeString("Type.", "Array");
            Type elementType = type.GetElementType();
            this.Writer.WriteAttributeString("ElementType", this.GetTypeName(elementType));
            if (elementType == typeof (byte))
            {
              this.Writer.WriteAttributeString("Size", XmlFormatter.IntToStr(buffer.Length));
              this.Writer.WriteBase64((byte[]) buffer, 0, buffer.Length);
            }
            else
            {
              bool includeType = elementType == typeof (object);
              for (int lowerBound = buffer.GetLowerBound(0); lowerBound <= buffer.GetUpperBound(0); ++lowerBound)
              {
                object obj = buffer.GetValue(lowerBound);
                if (this.IsSimpleType(obj))
                  this.WriteSimpleType(obj, "Item" + XmlFormatter.IntToStr(lowerBound), false, includeType);
                else
                  this.Write(obj, depth + 1, "Item" + XmlFormatter.IntToStr(lowerBound));
              }
            }
            this.Writer.WriteEndElement();
          }
          else if (type == typeof (ArrayList))
          {
            ArrayList arrayList = (ArrayList) toWrite;
            this.Writer.WriteStartElement(this.ToXmlName(name));
            this.Writer.WriteAttributeString("Type.", "ArrayList");
            for (int index = 0; index < arrayList.Count; ++index)
            {
              object obj = arrayList[index];
              if (this.IsSimpleType(obj))
                this.WriteSimpleType(obj, "Item" + XmlFormatter.IntToStr(index), false, true);
              else
                this.Write(obj, depth + 1, "Item" + XmlFormatter.IntToStr(index));
            }
            this.Writer.WriteEndElement();
          }
          else
          {
            bool flag = toWrite is ISerializable;
            this.Writer.WriteStartElement(this.ToXmlName(name));
            this.Writer.WriteAttributeString("Type.", this.GetTypeName(flag ? this.GetContainedType(serializationRecord.Info) : type));
            if (type.IsEnum)
              this.Writer.WriteString(Enum.Format(type, toWrite, "g"));
            else if (type == XmlFormatter.TimeSpan_Type)
            {
              this.Writer.WriteString(Convert.ToString(toWrite, (IFormatProvider) CultureInfo.InvariantCulture));
            }
            else
            {
              if (type.IsValueType)
                serializationRecord = this.GetSerializationRecord(toWrite, type, "", 0);
              SerializationEntry serializationEntry1;
              if (!flag)
              {
                int num = 0;
                foreach (SerializationEntry serializationEntry2 in serializationRecord.Info)
                {
                  serializationEntry1 = serializationEntry2;
                  if (this.IsSimpleType(serializationEntry1.Value) && serializationEntry1.ObjectType != typeof (object))
                  {
                    this.WriteSimpleType(serializationEntry1.Value, serializationEntry1.Name, num < this.MaxAttributeCount, false);
                    ++num;
                  }
                }
              }
              foreach (SerializationEntry serializationEntry3 in serializationRecord.Info)
              {
                serializationEntry1 = serializationEntry3;
                if (!this.IsSimpleType(serializationEntry1.Value))
                  this.Write(serializationEntry1.Value, depth + 1, serializationEntry1.Name);
                else if (flag || serializationEntry1.ObjectType == typeof (object))
                  this.WriteSimpleType(serializationEntry1.Value, serializationEntry1.Name, false, true);
              }
            }
            this.Writer.WriteEndElement();
          }
        }
        else
          this.WriteXmlObjectReference(serializationRecord.ID, name);
      }
    }

    private void WriteXmlObjectReference(string id, string name)
    {
      this.Writer.WriteStartElement(this.ToXmlName(name));
      this.Writer.WriteAttributeString("Ref", id);
      this.Writer.WriteEndElement();
    }

    private void WriteSimpleType(object value, string name, bool asAttribute, bool includeType)
    {
      string text;
      switch (value)
      {
        case null:
          text = "";
          break;
        case DateTime dateTime:
          text = dateTime.ToString("MM/dd/yyyy HH:mm:ss.fffffff");
          break;
        case double num1:
          text = num1.ToString("R");
          break;
        case float num2:
          text = num2.ToString("R");
          break;
        default:
          text = Convert.ToString(value, (IFormatProvider) CultureInfo.InvariantCulture);
          break;
      }
      Debug.Assert(!asAttribute || !includeType);
      if (asAttribute)
      {
        this.Writer.WriteAttributeString(this.ToXmlName(name), text);
      }
      else
      {
        this.Writer.WriteStartElement(this.ToXmlName(name));
        if (includeType && value.GetType() != typeof (string))
          this.Writer.WriteAttributeString("Type.", this.GetTypeName(value.GetType()));
        this.Writer.WriteString(text);
        this.Writer.WriteEndElement();
      }
    }

    private void TypeIsReferenced(Type t)
    {
      Assembly assembly = t.Assembly;
      if (!this.ReferencedAssemblies.ContainsKey(assembly))
        this.ReferencedAssemblies[assembly] = assembly.FullName.Split(',')[0].Trim();
      this.ReferencedTypes[t] = t.FullName;
    }

    private Type GetObjectType(string fullyQualifiedName)
    {
      Type type;
      if (!this.TypeBindings.TryGetValue(fullyQualifiedName, out type))
      {
        TypeName typeName = TypeName.Parse(fullyQualifiedName);
        if (!this.AssemblyNames.TryGetValue(typeName.AssemblyName, out string _) && string.Compare(typeName.AssemblyName, "mscorlib", true) != 0)
          throw new Exception("Unidentified assembly: " + typeName.AssemblyName + "\r\nAll assemblies must be declared.");
        type = this._Binder.BindToType(fullyQualifiedName);
      }
      return type != null ? type : throw new Exception("Unknown type: " + fullyQualifiedName);
    }

    private void CompleteObject(object newObject, Dictionary<string, object> info) => VersionableObjectSupport.Construct(newObject, (IDictionary<string, object>) info, this._Context);

    private void ReadAssembliesAndTypes(XmlReader reader)
    {
      this.TypeBindings = new Dictionary<string, Type>(25, (IEqualityComparer<string>) StringComparer.Ordinal);
      this.AssemblyNames = new Dictionary<string, string>(10, (IEqualityComparer<string>) StringComparer.Ordinal);
      reader.ReadStartElement("Assemblies");
      bool flag1 = false;
      do
      {
        switch (reader.NodeType)
        {
          case XmlNodeType.Element:
            this.AssemblyNames[reader.Name] = reader.GetAttribute("FullName");
            break;
          case XmlNodeType.EndElement:
            flag1 = true;
            reader.Read();
            break;
        }
      }
      while (!flag1 && reader.Read());
      reader.ReadStartElement("Types");
      bool flag2 = false;
      do
      {
        switch (reader.NodeType)
        {
          case XmlNodeType.Element:
            TypeName typeName = TypeName.Parse(reader.GetAttribute("FullName"));
            string assemblyName;
            if (!this.AssemblyNames.TryGetValue(typeName.AssemblyName, out assemblyName))
              throw new SerializationException(string.Format("Type {0} was listed with an unknown assembly name: {1}", (object) reader.Name, (object) typeName.AssemblyName));
            Type type = this._Binder.BindToType(assemblyName, typeName.TypeNameWithoutAssembly);
            this.TypeBindings[this.FromXmlName(reader.Name)] = type;
            break;
          case XmlNodeType.EndElement:
            flag2 = true;
            break;
        }
      }
      while (!flag2 && reader.Read());
    }

    private void HandleArray(string objType, string curName, ref object root)
    {
      string topObjectId1 = this.GetTopObjectID();
      bool isArrayList = objType == "ArrayList";
      Type elementType = isArrayList ? typeof (object) : this.GetObjectType(this.Reader.GetAttribute("ElementType"));
      string topObjectId2 = this.GetTopObjectID(curName);
      if (elementType == typeof (byte))
      {
        byte[] array = new byte[int.Parse(this.Reader.GetAttribute("Size"))];
        this.Reader.ReadBase64(array, 0, array.Length);
        this.ObjectsByID[topObjectId2] = (object) array;
        if (this.ObjectsBeingBuilt.Count == 0)
        {
          root = (object) array;
        }
        else
        {
          object obj = this.ObjectsBeingBuilt.Peek();
          switch (obj)
          {
            case ArrayList _:
              (obj as ArrayList).Add((object) array);
              break;
            case XmlFormatter.ValueTypeRecord _:
              ((XmlFormatter.ValueTypeRecord) obj).Info[curName] = (object) array;
              break;
            default:
              ((Dictionary<string, object>) obj)[curName] = (object) array;
              break;
          }
        }
      }
      else
      {
        object array = (object) new ArrayList();
        this.ObjectsToComplete.Add(new XmlFormatter.ObjectRecord(array, elementType, topObjectId2, isArrayList));
        object obj = this.ObjectsBeingBuilt.Count == 0 ? (object) null : this.ObjectsBeingBuilt.Peek();
        string field = !(obj is ArrayList) ? curName : XmlFormatter.IntToStr((obj as ArrayList).Add((object) null));
        this.Fixups.Add(new XmlFormatter.FixupRef(topObjectId1, obj, field, topObjectId2));
        if (!this.Reader.IsEmptyElement)
        {
          this.ObjectIDStack.Push(topObjectId2);
          this.ObjectsBeingBuilt.Push(array);
        }
      }
    }

    private void ReadPrimitiveOrEnum(
      XmlTextReader reader,
      Type newObjectType,
      string curName,
      object inObject)
    {
      string attribute = reader.GetAttribute("Type.");
      object s;
      if (reader.IsEmptyElement)
      {
        s = (object) "";
      }
      else
      {
        reader.Read();
        s = (object) reader.Value;
      }
      if (attribute != null)
      {
        newObjectType = this.GetObjectType(attribute);
        s = !newObjectType.IsEnum ? (newObjectType != XmlFormatter.TimeSpan_Type ? Convert.ChangeType(s, newObjectType) : (object) TimeSpan.Parse((string) s)) : Enum.Parse(newObjectType, (string) s, true);
      }
      Dictionary<string, object> dictionary;
      switch (inObject)
      {
        case ArrayList _:
          (inObject as ArrayList).Add(s);
          goto label_10;
        case XmlFormatter.ValueTypeRecord _:
          dictionary = ((XmlFormatter.ValueTypeRecord) inObject).Info;
          break;
        default:
          dictionary = (Dictionary<string, object>) inObject;
          break;
      }
      dictionary[curName] = s;
label_10:
      this.HandleElementWithNoNestedItems();
    }

    private string GetTopObjectID(string append) => this.ObjectIDStack.Count == 0 ? "" : this.AppendToPath(this.ObjectIDStack.Peek(), append);

    private string GetTopObjectID() => this.ObjectIDStack.Count == 0 ? "" : this.ObjectIDStack.Peek();

    public object ReadFromString(string readFrom) => this.Deserialize((TextReader) new StringReader(readFrom));

    public object Deserialize(string file)
    {
      using (FileStream serializationStream = File.OpenRead(file))
        return this.Deserialize((Stream) serializationStream);
    }

    public object Deserialize(Stream serializationStream) => this.Deserialize((TextReader) new StreamReader(serializationStream, Encoding.UTF8));

    public object Deserialize(TextReader reader)
    {
      using (InvariantCultureBlock.Create())
      {
        this.Reader = new XmlTextReader(reader);
        this.Reader.WhitespaceHandling = WhitespaceHandling.None;
        try
        {
          this.Reader.ReadStartElement("root");
          this.ReadAssembliesAndTypes((XmlReader) this.Reader);
          this.SetupForDeserialize();
          try
          {
            object root = this.ReadElements();
            this.Reader = (XmlTextReader) null;
            this.ObjectIDStack = (Stack<string>) null;
            this.ObjectsBeingBuilt = (Stack<object>) null;
            this.TypeBindings = (Dictionary<string, Type>) null;
            this.AssemblyNames = (Dictionary<string, string>) null;
            this.ArrayListsToTypedArrays();
            this.ObjRefFixupsForValueTypes();
            object obj = this.DoValueTypeFixups();
            if (obj != null)
              return obj;
            this.ValueTypeFixups = (List<XmlFormatter.ValueTypeRecord>) null;
            this.DoFixups(false, ref root);
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Info != null && !this.DelayedObjectsByID.ContainsKey(objectRecord.ID) && !(objectRecord.Obj is IObjectReference))
                this.CompleteObject(objectRecord.Obj, objectRecord.Info);
            }
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Info != null && objectRecord.Obj is IObjectReference)
                this.CompleteObject(objectRecord.Obj, objectRecord.Info);
            }
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Info != null && objectRecord.Obj is IObjectReference)
              {
                object realObject = (objectRecord.Obj as IObjectReference).GetRealObject(this._Context);
                this.ObjectsByID[objectRecord.ID] = realObject;
                objectRecord.Obj = realObject;
                this.ObjRefObjectsByID[objectRecord.ID] = true;
              }
            }
            this.DoFixups(true, ref root);
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Info != null && this.DelayedObjectsByID.ContainsKey(objectRecord.ID) && !this.ObjRefObjectsByID.ContainsKey(objectRecord.ID))
                this.CompleteObject(objectRecord.Obj, objectRecord.Info);
            }
            this.DelayedObjectsByID = (Dictionary<string, bool>) null;
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Obj is IDeserializationCallback)
                (objectRecord.Obj as IDeserializationCallback).OnDeserialization((object) null);
            }
            return root;
          }
          finally
          {
            this.TeardownFromDeserialize();
          }
        }
        catch (XmlException ex)
        {
          throw new SerializationException(ex.Message);
        }
      }
    }

    private void SetupForDeserialize()
    {
      this.Fixups = new List<XmlFormatter.FixupRef>();
      this.ObjectsByID = new Dictionary<string, object>(50, (IEqualityComparer<string>) StringComparer.Ordinal);
      this.DelayedObjectsByID = new Dictionary<string, bool>(50, (IEqualityComparer<string>) StringComparer.Ordinal);
      this.ObjRefObjectsByID = new Dictionary<string, bool>(50, (IEqualityComparer<string>) StringComparer.Ordinal);
      this.ObjectsBeingBuilt = new Stack<object>();
      this.ObjectIDStack = new Stack<string>();
      this.ObjectsToComplete = new List<XmlFormatter.ObjectRecord>(50);
      this.ValueTypeFixups = new List<XmlFormatter.ValueTypeRecord>();
    }

    private void TeardownFromDeserialize()
    {
      this.Reader = (XmlTextReader) null;
      this.Fixups = (List<XmlFormatter.FixupRef>) null;
      this.ObjectsByID = (Dictionary<string, object>) null;
      this.DelayedObjectsByID = (Dictionary<string, bool>) null;
      this.ObjRefObjectsByID = (Dictionary<string, bool>) null;
      this.ObjectsBeingBuilt = (Stack<object>) null;
      this.ObjectIDStack = (Stack<string>) null;
      this.ObjectsToComplete = (List<XmlFormatter.ObjectRecord>) null;
      this.ValueTypeFixups = (List<XmlFormatter.ValueTypeRecord>) null;
    }

    private object ReadElements()
    {
      object root = (object) null;
      while (this.Reader.Read())
      {
        switch (this.Reader.NodeType)
        {
          case XmlNodeType.Element:
            this.ReadElement(ref root);
            break;
          case XmlNodeType.EndElement:
            if (this.Reader.Name != "root")
            {
              this.ObjectsBeingBuilt.Pop();
              this.ObjectIDStack.Pop();
              break;
            }
            break;
        }
      }
      return root;
    }

    private object DoValueTypeFixups()
    {
      this.ValueTypeFixups.Sort();
      foreach (XmlFormatter.ValueTypeRecord valueTypeFixup in this.ValueTypeFixups)
      {
        object uninitializedObject = FormatterServices.GetUninitializedObject(valueTypeFixup.FieldType);
        this.CompleteObject(uninitializedObject, valueTypeFixup.Info);
        if (valueTypeFixup.LivesIn is XmlFormatter.ValueTypeRecord)
        {
          (valueTypeFixup.LivesIn as XmlFormatter.ValueTypeRecord).Info[valueTypeFixup.LivesInField] = uninitializedObject;
        }
        else
        {
          object obj = this.ObjectsByID[valueTypeFixup.LivesInID];
          switch (obj)
          {
            case Array _:
              (obj as Array).SetValue(uninitializedObject, int.Parse(valueTypeFixup.LivesInField));
              break;
            case ArrayList _:
              (obj as ArrayList)[int.Parse(valueTypeFixup.LivesInField)] = uninitializedObject;
              break;
            case null:
              return uninitializedObject;
            default:
              ((Dictionary<string, object>) valueTypeFixup.LivesIn)[valueTypeFixup.LivesInField] = uninitializedObject;
              break;
          }
        }
      }
      return (object) null;
    }

    private void ObjRefFixupsForValueTypes()
    {
      foreach (XmlFormatter.FixupRef fixup in this.Fixups)
      {
        if (fixup.OnObject is XmlFormatter.ValueTypeRecord)
        {
          Dictionary<string, object> info = (fixup.OnObject as XmlFormatter.ValueTypeRecord).Info;
          object obj;
          this.ObjectsByID.TryGetValue(fixup.RefID, out obj);
          if (fixup.RefID != "0" && obj == null)
            throw new Exception("Unable to find this reference path: " + fixup.RefID);
          Debug.Assert(!(obj is XmlFormatter.ValueTypeRecord));
          info[fixup.Field] = obj;
        }
      }
    }

    private void ArrayListsToTypedArrays()
    {
      foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
      {
        if (objectRecord.ElementType != null)
        {
          ArrayList arrayList = (ArrayList) objectRecord.Obj;
          if (objectRecord.ArrayList)
          {
            this.ObjectsByID[objectRecord.ID] = (object) arrayList;
          }
          else
          {
            Array instance = Array.CreateInstance(objectRecord.ElementType, arrayList.Count);
            if (objectRecord.ElementType.IsPrimitive || objectRecord.ElementType == typeof (string))
            {
              for (int index = 0; index < arrayList.Count; ++index)
                instance.SetValue(Convert.ChangeType(arrayList[index], objectRecord.ElementType), index);
            }
            else
            {
              for (int index = 0; index < arrayList.Count; ++index)
                instance.SetValue(arrayList[index], index);
            }
            this.ObjectsByID[objectRecord.ID] = (object) instance;
          }
        }
      }
    }

    private void HandleElementWithNoNestedItems()
    {
      if (this.Reader.IsEmptyElement)
        return;
      this.Reader.Read();
    }

    private void ReadElement(ref object root)
    {
      string curName = this.FromXmlName(this.Reader.LocalName);
      string attribute1 = this.Reader.GetAttribute("Type.");
      if (attribute1 == "Array" || attribute1 == "ArrayList")
      {
        this.HandleArray(attribute1, curName, ref root);
      }
      else
      {
        Type newObjectType = attribute1 != null ? this.GetObjectType(attribute1) : (Type) null;
        if (newObjectType == null || newObjectType.IsPrimitive || newObjectType.IsEnum || newObjectType == XmlFormatter.TimeSpan_Type || newObjectType == XmlFormatter.DateTime_Type)
        {
          string attribute2 = this.Reader.GetAttribute("Ref");
          if (attribute2 == null)
            this.ReadPrimitiveOrEnum(this.Reader, newObjectType, curName, this.ObjectsBeingBuilt.Peek());
          else
            this.ReadObjectRef(curName, attribute2);
        }
        else
          this.ReadNewObject(curName, newObjectType, ref root);
      }
    }

    private void ReadNewObject(string curName, Type newObjectType, ref object root)
    {
      string topObjectId = this.GetTopObjectID(curName);
      Dictionary<string, object> info = new Dictionary<string, object>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);
      object obj1;
      object obj2;
      if (newObjectType.IsValueType)
      {
        obj1 = this.ReadValueType(curName, newObjectType, info);
        obj2 = obj1;
      }
      else
      {
        obj1 = FormatterServices.GetUninitializedObject(newObjectType);
        obj2 = (object) info;
        this.ObjectsToComplete.Add(new XmlFormatter.ObjectRecord(obj1, info, topObjectId));
      }
      this.ObjectsByID[topObjectId] = obj1;
      this.ReadAttributes(info);
      this.Reader.MoveToElement();
      if (this.ObjectsBeingBuilt.Count == 0)
        root = obj1;
      else if (!(obj1 is XmlFormatter.ValueTypeRecord))
      {
        object obj3 = this.ObjectsBeingBuilt.Peek();
        Dictionary<string, object> dictionary1;
        switch (obj3)
        {
          case ArrayList _:
            (obj3 as ArrayList).Add(obj1);
            goto label_14;
          case XmlFormatter.ValueTypeRecord _:
            dictionary1 = ((XmlFormatter.ValueTypeRecord) obj3).Info;
            break;
          default:
            dictionary1 = (Dictionary<string, object>) obj3;
            break;
        }
        Dictionary<string, object> dictionary2 = dictionary1;
        string str = this.FromXmlName(this.Reader.LocalName);
        if (obj1 is IObjectReference)
          this.Fixups.Add(new XmlFormatter.FixupRef(this.GetTopObjectID(), obj3, str, topObjectId));
        else
          dictionary2[str] = obj1;
label_14:;
      }
      if (this.Reader.IsEmptyElement)
        return;
      this.ObjectIDStack.Push(topObjectId);
      this.ObjectsBeingBuilt.Push(obj2);
    }

    private void ReadAttributes(Dictionary<string, object> info)
    {
      this.Reader.MoveToFirstAttribute();
      do
      {
        if (this.Reader.Prefix == "")
        {
          string key = this.FromXmlName(this.Reader.LocalName);
          if (!key.EndsWith("+", StringComparison.Ordinal) && key != "Type.")
            info[key] = (object) this.Reader.Value;
        }
      }
      while (this.Reader.MoveToNextAttribute());
    }

    private object ReadValueType(
      string curName,
      Type newObjectType,
      Dictionary<string, object> info)
    {
      object livesIn = this.ObjectsBeingBuilt.Peek();
      string livesInField = !(livesIn is ArrayList) ? curName : XmlFormatter.IntToStr((livesIn as ArrayList).Add((object) null));
      XmlFormatter.ValueTypeRecord valueTypeRecord = new XmlFormatter.ValueTypeRecord(newObjectType, info, livesIn, this.GetTopObjectID(), livesInField, this.ObjectIDStack.Count);
      this.ValueTypeFixups.Add(valueTypeRecord);
      return (object) valueTypeRecord;
    }

    private void ReadObjectRef(string curName, string objRef)
    {
      object obj = this.ObjectsBeingBuilt.Peek();
      string field = !(obj is ArrayList) ? curName : XmlFormatter.IntToStr((obj as ArrayList).Add((object) null));
      this.Fixups.Add(new XmlFormatter.FixupRef(this.GetTopObjectID(), obj, field, objRef));
      this.HandleElementWithNoNestedItems();
    }

    private void DoFixups(bool doIObjectReferencers, ref object root)
    {
      foreach (XmlFormatter.FixupRef fixup in this.Fixups)
      {
        if (!(fixup.OnObject is XmlFormatter.ValueTypeRecord))
        {
          object obj1;
          this.ObjectsByID.TryGetValue(fixup.RefID, out obj1);
          if (fixup.RefID != "0" && obj1 == null)
            throw new Exception("Unable to find this reference path: " + fixup.RefID);
          Debug.Assert(!(obj1 is XmlFormatter.ValueTypeRecord));
          if ((obj1 is IObjectReference ? 1 : (this.ObjRefObjectsByID.ContainsKey(fixup.RefID) ? 1 : 0)) != (doIObjectReferencers ? 1 : 0))
          {
            if (!doIObjectReferencers)
              this.DelayedObjectsByID[fixup.OnObjectID] = true;
          }
          else if (fixup.OnObject == null)
          {
            root = obj1;
          }
          else
          {
            object obj2 = this.ObjectsByID[fixup.OnObjectID];
            if (obj2.GetType().IsArray)
              ((Array) obj2).SetValue(obj1, int.Parse(fixup.Field));
            else if (obj2 is ArrayList)
              ((ArrayList) obj2)[int.Parse(fixup.Field)] = obj1;
            else
              ((Dictionary<string, object>) fixup.OnObject)[fixup.Field] = obj1;
          }
        }
      }
    }

    internal class SerializationRecord : IComparable
    {
      public object Obj;
      public string ID;
      public SerializationInfo Info;
      public int ShortestPath;

      public int CompareTo(object obj) => ((XmlFormatter.SerializationRecord) obj).ShortestPath - this.ShortestPath;

      public SerializationRecord(object obj, string id, SerializationInfo info, int shortestPath)
      {
        this.Obj = obj;
        this.ID = id;
        this.Info = info;
        this.ShortestPath = shortestPath;
      }
    }

    private class ValueTypeRecord : IComparable
    {
      public int Depth;
      public Type FieldType;
      public object LivesIn;
      public string LivesInID;
      public string LivesInField;
      public Dictionary<string, object> Info;

      public int CompareTo(object obj) => ((XmlFormatter.ValueTypeRecord) obj).Depth - this.Depth;

      public ValueTypeRecord(
        Type fieldType,
        Dictionary<string, object> info,
        object livesIn,
        string livesInID,
        string livesInField,
        int depth)
      {
        this.FieldType = fieldType;
        this.LivesIn = livesIn;
        this.LivesInID = livesInID;
        this.LivesInField = livesInField;
        this.Info = info;
        this.Depth = depth;
      }
    }

    private class ObjectRecord
    {
      public object Obj;
      public Dictionary<string, object> Info;
      public string ID;
      public bool ArrayList;
      public Type ElementType;

      public ObjectRecord(object obj, Dictionary<string, object> info, string id)
      {
        this.Info = info;
        this.Obj = obj;
        this.ID = id;
      }

      public ObjectRecord(object array, Type elementType, string id, bool isArrayList)
      {
        this.Info = (Dictionary<string, object>) null;
        this.Obj = array;
        this.ID = id;
        this.ElementType = elementType;
        this.ArrayList = isArrayList;
      }
    }

    private class FixupRef
    {
      public string OnObjectID;
      public object OnObject;
      public string Field;
      public string RefID;

      public FixupRef(string objID, object obj, string field, string refID)
      {
        this.OnObjectID = objID;
        this.OnObject = obj;
        this.Field = field;
        this.RefID = refID;
      }
    }
  }
}
