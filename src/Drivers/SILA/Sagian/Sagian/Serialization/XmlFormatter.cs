
using Sagian.DataStructures;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Sagian.Serialization
{
  [Tested(true)]
  [Owner("Jason Parkhurst")]
  public class XmlFormatter : IFormatter
  {
    private const string Underscore_Escape = "_x005f_";
    private const string Underscore_Escape_X = "_x005f_x";
    private const string Array_Item_Prefix = "Item";
    private SerializationBinder _Binder;
    private StreamingContext _Context;
    private ISurrogateSelector _SurrogateSelector;
    [ThreadStatic]
    private static FormatterConverter _Converter;
    private bool _WriteOutAssemblies = true;
    private bool _WriteOutTypes = true;
    private XmlTextWriter Writer;
    private Hashtable ReferencedAssemblies;
    private Hashtable ReferencedTypes;
    private Hashtable SerializationRecords;
    private Queue VisitChildrenOf;
    private int _MaxAttributeCount;
    private static readonly Type String_Type = typeof (string);
    private static readonly Type DateTime_Type = typeof (DateTime);
    private static readonly Type TimeSpan_Type = typeof (TimeSpan);
    private Hashtable TypeBindings;
    private Hashtable AssemblyNames;
    private ArrayList Fixups;
    private Hashtable ObjectsByID;
    private Hashtable DelayedObjectsByID;
    private Hashtable ObjRefObjectsByID;
    private XmlTextReader Reader;
    private ArrayList ObjectsToComplete;
    private ArrayList ValueTypeFixups;
    private Stack ObjectsBeingBuilt;
    private Stack ObjectIDStack;

    public XmlFormatter()
    {
      this.Setup();
      this.MaxAttributeCount = 8;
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

    private void Setup()
    {
      StreamingContext context;
      VersioningBinder binder;
      VersioningSelector vs;
      FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out vs);
      vs.ForAllTypes = true;
      this._SurrogateSelector = (ISurrogateSelector) vs;
      this._Binder = (SerializationBinder) binder;
      this._Context = context;
    }

    public bool IgnoreVersionsOnStrongNamedAssemblies
    {
      get => (this._Binder as VersioningBinder).AlwaysIgnoreVersionOnDeserialize;
      set => (this._Binder as VersioningBinder).AlwaysIgnoreVersionOnDeserialize = value;
    }

    private string ToXmlName(string name) => name.Replace('+', '.').Replace("_x", "_x005f_x");

    private string FromXmlName(string name) => name.Replace('.', '+').Replace("_x005f_", "_");

    private string AppendToPath(string path, string toAppend) => path == "" ? toAppend : path + "." + toAppend;

    SerializationBinder IFormatter.Binder
    {
      get => this._Binder;
      set => this._Binder = value;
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
      Hashtable hashtable = new Hashtable();
      foreach (DictionaryEntry referencedType in this.ReferencedTypes)
        hashtable[(object) ((Type) referencedType.Key).FullName] = referencedType.Key;
      ArrayList arrayList = new ArrayList(this.ReferencedTypes.Keys);
      for (int index = 0; index < arrayList.Count; ++index)
      {
        Type key1 = (Type) arrayList[index];
        string fullName = key1.FullName;
        int num = fullName.LastIndexOf('.');
        if (num != -1)
        {
          string key2 = fullName.Substring(num + 1, fullName.Length - num - 1);
          if (!hashtable.Contains((object) key2))
          {
            this.ReferencedTypes[(object) key1] = (object) key2;
            hashtable[(object) key2] = (object) key1;
          }
          else
          {
            this.ReferencedTypes.Remove((object) key1);
            this.ReferencedTypes.Remove(hashtable[(object) key2]);
          }
        }
      }
    }

    private void WriteAssemblyMappings()
    {
      this.Writer.WriteStartElement("Assemblies");
      foreach (DictionaryEntry referencedAssembly in this.ReferencedAssemblies)
      {
        Assembly key = (Assembly) referencedAssembly.Key;
        this.Writer.WriteStartElement(this.ToXmlName((string) referencedAssembly.Value));
        this.Writer.WriteAttributeString("FullName", key.FullName);
        this.Writer.WriteEndElement();
      }
      this.Writer.WriteEndElement();
    }

    private void WriteTypeMappings()
    {
      this.Writer.WriteStartElement("Types");
      foreach (DictionaryEntry referencedType in this.ReferencedTypes)
      {
        string name = (string) referencedType.Value;
        Type key = (Type) referencedType.Key;
        this.Writer.WriteStartElement(this.ToXmlName(name));
        this.Writer.WriteAttributeString("FullName", key.FullName + ", " + this.ReferencedAssemblies[(object) key.Assembly]);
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
        this.ReferencedAssemblies = new Hashtable();
        this.ReferencedTypes = new Hashtable();
        this.SerializationRecords = new Hashtable(100, (IHashCodeProvider) null, (IComparer) new RefEqualComparer());
        this.VisitChildrenOf = new Queue(100);
        this.Visit(graph, 0, "");
        while (this.VisitChildrenOf.Count > 0)
          this.VisitChildren((XmlFormatter.SerializationRecord) this.VisitChildrenOf.Dequeue());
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
          this.SerializationRecords = (Hashtable) null;
          this.VisitChildrenOf = (Queue) null;
        }
      }
    }

    private XmlFormatter.SerializationRecord GetSerializationRecord(
      object obj,
      Type objectType,
      string ID,
      int depth)
    {
      SerializationInfo info = new SerializationInfo(objectType, (IFormatterConverter) XmlFormatter.Converter);
      (this._SurrogateSelector.GetSurrogate(objectType, this._Context, out ISurrogateSelector _) ?? throw new FormatException("A serialization surrogate for all non-basic types must be provided to use the XmlFormatter.")).GetObjectData(obj, info, this._Context);
      return new XmlFormatter.SerializationRecord(obj, ID, info, depth);
    }

    private void Visit(object objectToVisit, int depth, string ID)
    {
      objectToVisit = VersionableObjectSupport.InterceptValue(objectToVisit, this._Context);
      if (objectToVisit == null || objectToVisit is string)
        return;
      Type type = objectToVisit.GetType();
      XmlFormatter.SerializationRecord serializationRecord1 = (XmlFormatter.SerializationRecord) this.SerializationRecords[objectToVisit];
      if (!type.IsValueType && serializationRecord1 != null)
        return;
      XmlFormatter.SerializationRecord serializationRecord2;
      if (type.IsArray)
      {
        this.TypeIsReferenced(type.GetElementType());
        serializationRecord2 = new XmlFormatter.SerializationRecord(objectToVisit, ID, (SerializationInfo) null, depth);
      }
      else if (type == typeof (ArrayList))
      {
        serializationRecord2 = new XmlFormatter.SerializationRecord(objectToVisit, ID, (SerializationInfo) null, depth);
      }
      else
      {
        this.TypeIsReferenced(type);
        if (type.IsEnum)
          return;
        serializationRecord2 = this.GetSerializationRecord(objectToVisit, type, ID, depth);
        if (type.IsValueType)
        {
          this.VisitChildrenOf.Enqueue((object) serializationRecord2);
          return;
        }
      }
      this.SerializationRecords[objectToVisit] = (object) serializationRecord2;
      this.VisitChildrenOf.Enqueue((object) serializationRecord2);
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
        if (!needType || type == typeof (string))
          return;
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
          this.VisitIfObject(array.GetValue(lowerBound), record.ShortestPath, this.AppendToPath(record.ID, "Item" + lowerBound.ToString()), type.GetElementType() == typeof (object));
      }
      else if (type == typeof (ArrayList))
      {
        ArrayList arrayList = (ArrayList) record.Obj;
        for (int index = 0; index < arrayList.Count; ++index)
          this.VisitIfObject(arrayList[index], record.ShortestPath, this.AppendToPath(record.ID, "Item" + index.ToString()), true);
      }
      else
      {
        foreach (SerializationEntry serializationEntry in record.Info)
          this.VisitIfObject(serializationEntry.Value, record.ShortestPath, this.AppendToPath(record.ID, serializationEntry.Name), serializationEntry.ObjectType == typeof (object));
      }
    }

    private string GetTypeName(Type type)
    {
      object referencedType = this.ReferencedTypes[(object) type];
      if (referencedType != null)
        return (string) referencedType;
      string referencedAssembly = (string) this.ReferencedAssemblies[(object) type.Assembly];
      return type.FullName + (referencedAssembly == null ? ", mscorlib" : ", " + referencedAssembly);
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
      name = name.Replace('+', '.');
      toWrite = VersionableObjectSupport.InterceptValue(toWrite, this._Context);
      if (toWrite == null)
        this.WriteXmlObjectReference("0", name);
      else if (toWrite is string)
      {
        this.WriteSimpleType(toWrite, name, false, false);
      }
      else
      {
        XmlFormatter.SerializationRecord serializationRecord = (XmlFormatter.SerializationRecord) this.SerializationRecords[toWrite];
        if (serializationRecord == null || serializationRecord.ShortestPath == depth)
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
              this.Writer.WriteAttributeString("Size", buffer.Length.ToString());
              this.Writer.WriteBase64((byte[]) buffer, 0, buffer.Length);
            }
            else
            {
              bool includeType = elementType == typeof (object);
              for (int lowerBound = buffer.GetLowerBound(0); lowerBound <= buffer.GetUpperBound(0); ++lowerBound)
              {
                object obj = buffer.GetValue(lowerBound);
                if (this.IsSimpleType(obj))
                  this.WriteSimpleType(obj, "Item" + lowerBound.ToString(), false, includeType);
                else
                  this.Write(obj, depth + 1, "Item" + lowerBound.ToString());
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
                this.WriteSimpleType(obj, "Item" + index.ToString(), false, true);
              else
                this.Write(obj, depth + 1, "Item" + index.ToString());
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
              this.Writer.WriteString(toWrite.ToString());
            }
            else
            {
              if (type.IsValueType)
                serializationRecord = this.GetSerializationRecord(toWrite, type, "", 0);
              if (!flag)
              {
                int num = 0;
                foreach (SerializationEntry serializationEntry in serializationRecord.Info)
                {
                  if (this.IsSimpleType(serializationEntry.Value) && serializationEntry.ObjectType != typeof (object))
                  {
                    this.WriteSimpleType(serializationEntry.Value, serializationEntry.Name, num < this.MaxAttributeCount, false);
                    ++num;
                  }
                }
              }
              foreach (SerializationEntry serializationEntry in serializationRecord.Info)
              {
                if (!this.IsSimpleType(serializationEntry.Value))
                  this.Write(serializationEntry.Value, depth + 1, serializationEntry.Name);
                else if (flag || serializationEntry.ObjectType == typeof (object))
                  this.WriteSimpleType(serializationEntry.Value, serializationEntry.Name, false, true);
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
          text = value.ToString();
          break;
      }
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
      if (!this.ReferencedAssemblies.Contains((object) assembly))
        this.ReferencedAssemblies[(object) assembly] = (object) assembly.FullName.Split(',')[0].Trim();
      this.ReferencedTypes[(object) t] = (object) t.FullName;
    }

    private Type GetObjectType(string fullyQualifiedName)
    {
      Type type = (Type) this.TypeBindings[(object) fullyQualifiedName];
      if (type == null)
      {
        string[] strArray = fullyQualifiedName.Split(',');
        string str = strArray.Length == 2 ? (string) this.AssemblyNames[(object) strArray[1].Trim()] : throw new Exception(string.Format("Invalid type: {0}\r\nThe form must be <type>, <assembly name>", (object) fullyQualifiedName));
        if (str == null)
        {
          str = strArray[1].Trim();
          if (string.Compare(str, "mscorlib", true) != 0)
            throw new Exception("Unidentified assembly: " + str + "\r\nAll assemblies must be declared.");
        }
        type = this._Binder.BindToType(str, strArray[0]);
      }
      return type != null ? type : throw new Exception("Unknown type: " + fullyQualifiedName);
    }

    private void CompleteObject(object newObject, SerializationInfo info)
    {
      ISurrogateSelector selector;
      (this._SurrogateSelector.GetSurrogate(newObject.GetType(), this._Context, out selector) ?? throw new FormatException("A serialization surrogate must be provided to use the XmlFormatter.")).SetObjectData(newObject, info, this._Context, selector);
    }

    private void ReadAssembliesAndTypes(XmlReader reader)
    {
      this.TypeBindings = new Hashtable(25);
      this.AssemblyNames = new Hashtable(10);
      reader.ReadStartElement("Assemblies");
      bool flag1 = false;
      do
      {
        switch (reader.NodeType)
        {
          case XmlNodeType.Element:
            this.AssemblyNames[(object) reader.Name] = (object) reader.GetAttribute("FullName");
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
            string[] strArray = reader.GetAttribute("FullName").Split(',');
            Type type = this._Binder.BindToType((string) this.AssemblyNames[(object) strArray[1].Trim()], strArray[0].Trim());
            this.TypeBindings[(object) this.FromXmlName(reader.Name)] = (object) type;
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
        this.ObjectsByID[(object) topObjectId2] = (object) array;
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
              ((XmlFormatter.ValueTypeRecord) obj).Info.AddValue(curName, (object) array);
              break;
            default:
              ((SerializationInfo) obj).AddValue(curName, (object) array);
              break;
          }
        }
      }
      else
      {
        object array = (object) new ArrayList();
        this.ObjectsToComplete.Add((object) new XmlFormatter.ObjectRecord(array, elementType, topObjectId2, isArrayList));
        object obj = this.ObjectsBeingBuilt.Count == 0 ? (object) null : this.ObjectsBeingBuilt.Peek();
        string field = !(obj is ArrayList) ? curName : (obj as ArrayList).Add((object) null).ToString();
        this.Fixups.Add((object) new XmlFormatter.FixupRef(topObjectId1, obj, field, topObjectId2));
        if (this.Reader.IsEmptyElement)
          return;
        this.ObjectIDStack.Push((object) topObjectId2);
        this.ObjectsBeingBuilt.Push(array);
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
      SerializationInfo serializationInfo;
      switch (inObject)
      {
        case ArrayList _:
          (inObject as ArrayList).Add(s);
          return;
        case XmlFormatter.ValueTypeRecord _:
          serializationInfo = ((XmlFormatter.ValueTypeRecord) inObject).Info;
          break;
        default:
          serializationInfo = (SerializationInfo) inObject;
          break;
      }
      serializationInfo.AddValue(curName, s);
    }

    private string GetTopObjectID(string append) => this.ObjectIDStack.Count != 0 ? this.AppendToPath((string) this.ObjectIDStack.Peek(), append) : "";

    private string GetTopObjectID() => this.ObjectIDStack.Count != 0 ? (string) this.ObjectIDStack.Peek() : "";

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
          this.Fixups = new ArrayList();
          this.ObjectsByID = new Hashtable(50);
          this.DelayedObjectsByID = new Hashtable(50);
          this.ObjRefObjectsByID = new Hashtable(50);
          this.ObjectsBeingBuilt = new Stack();
          this.ObjectIDStack = new Stack();
          this.ObjectsToComplete = new ArrayList(50);
          this.ValueTypeFixups = new ArrayList();
          try
          {
            object root = (object) null;
            while (this.Reader.Read())
            {
              switch (this.Reader.NodeType)
              {
                case XmlNodeType.Element:
                  string str1 = this.FromXmlName(this.Reader.LocalName);
                  string attribute1 = this.Reader.GetAttribute("Type.");
                  if (attribute1 == "Array" || attribute1 == "ArrayList")
                  {
                    this.HandleArray(attribute1, str1, ref root);
                    continue;
                  }
                  Type type = attribute1 != null ? this.GetObjectType(attribute1) : (Type) null;
                  int num;
                  if (type == null || type.IsPrimitive || type.IsEnum || type == XmlFormatter.TimeSpan_Type || type == XmlFormatter.DateTime_Type)
                  {
                    string attribute2 = this.Reader.GetAttribute("Ref");
                    if (attribute2 == null)
                    {
                      this.ReadPrimitiveOrEnum(this.Reader, type, str1, this.ObjectsBeingBuilt.Peek());
                      if (!this.Reader.IsEmptyElement)
                      {
                        this.ObjectsBeingBuilt.Push((object) null);
                        this.ObjectIDStack.Push((object) "");
                        continue;
                      }
                      continue;
                    }
                    object obj = this.ObjectsBeingBuilt.Peek();
                    string field;
                    if (obj is ArrayList)
                    {
                      num = (obj as ArrayList).Add((object) null);
                      field = num.ToString();
                    }
                    else
                      field = str1;
                    this.Fixups.Add((object) new XmlFormatter.FixupRef(this.GetTopObjectID(), obj, field, attribute2));
                    continue;
                  }
                  string topObjectId = this.GetTopObjectID(str1);
                  SerializationInfo info1 = new SerializationInfo(type, (IFormatterConverter) XmlFormatter.Converter);
                  object obj1;
                  object obj2;
                  if (type.IsValueType)
                  {
                    object livesIn = this.ObjectsBeingBuilt.Peek();
                    string livesInField;
                    if (livesIn is ArrayList)
                    {
                      num = (livesIn as ArrayList).Add((object) null);
                      livesInField = num.ToString();
                    }
                    else
                      livesInField = str1;
                    XmlFormatter.ValueTypeRecord valueTypeRecord = new XmlFormatter.ValueTypeRecord(type, info1, livesIn, this.GetTopObjectID(), livesInField, this.ObjectIDStack.Count);
                    this.ValueTypeFixups.Add((object) valueTypeRecord);
                    obj1 = (object) valueTypeRecord;
                    obj2 = (object) valueTypeRecord;
                  }
                  else
                  {
                    obj1 = FormatterServices.GetUninitializedObject(type);
                    obj2 = (object) info1;
                    this.ObjectsToComplete.Add((object) new XmlFormatter.ObjectRecord(obj1, info1, topObjectId));
                  }
                  this.ObjectsByID[(object) topObjectId] = obj1;
                  this.Reader.MoveToFirstAttribute();
                  do
                  {
                    if (this.Reader.Prefix == "" && !this.FromXmlName(this.Reader.LocalName).EndsWith("+"))
                      info1.AddValue(this.FromXmlName(this.Reader.LocalName), (object) this.Reader.Value);
                  }
                  while (this.Reader.MoveToNextAttribute());
                  this.Reader.MoveToElement();
                  if (this.ObjectsBeingBuilt.Count == 0)
                    root = obj1;
                  else if (!(obj1 is XmlFormatter.ValueTypeRecord))
                  {
                    object obj3 = this.ObjectsBeingBuilt.Peek();
                    if (obj3 is ArrayList)
                    {
                      (obj3 as ArrayList).Add(obj1);
                    }
                    else
                    {
                      SerializationInfo serializationInfo = (SerializationInfo) obj3;
                      string str2 = this.FromXmlName(this.Reader.LocalName);
                      if (obj1 is IObjectReference)
                        this.Fixups.Add((object) new XmlFormatter.FixupRef(this.GetTopObjectID(), obj3, str2, topObjectId));
                      else
                        serializationInfo.AddValue(str2, obj1);
                    }
                  }
                  if (!this.Reader.IsEmptyElement)
                  {
                    this.ObjectIDStack.Push((object) topObjectId);
                    this.ObjectsBeingBuilt.Push(obj2);
                    continue;
                  }
                  continue;
                case XmlNodeType.EndElement:
                  if (this.Reader.Name != "root")
                  {
                    this.ObjectsBeingBuilt.Pop();
                    this.ObjectIDStack.Pop();
                    continue;
                  }
                  continue;
                default:
                  continue;
              }
            }
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.ElementType != null)
              {
                ArrayList arrayList = (ArrayList) objectRecord.Obj;
                if (objectRecord.ArrayList)
                {
                  this.ObjectsByID[(object) objectRecord.ID] = (object) arrayList;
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
                  this.ObjectsByID[(object) objectRecord.ID] = (object) instance;
                }
              }
            }
            foreach (XmlFormatter.FixupRef fixup in this.Fixups)
            {
              if (fixup.OnObject is XmlFormatter.ValueTypeRecord)
              {
                SerializationInfo info2 = (fixup.OnObject as XmlFormatter.ValueTypeRecord).Info;
                object obj4 = this.ObjectsByID[(object) fixup.RefID];
                if (fixup.RefID != "0" && obj4 == null)
                  throw new Exception("Unable to find this reference path: " + fixup.RefID);
                info2.AddValue(fixup.Field, obj4);
              }
            }
            this.ValueTypeFixups.Sort();
            foreach (XmlFormatter.ValueTypeRecord valueTypeFixup in this.ValueTypeFixups)
            {
              object uninitializedObject = FormatterServices.GetUninitializedObject(valueTypeFixup.FieldType);
              this.CompleteObject(uninitializedObject, valueTypeFixup.Info);
              if (valueTypeFixup.LivesIn is XmlFormatter.ValueTypeRecord)
              {
                (valueTypeFixup.LivesIn as XmlFormatter.ValueTypeRecord).Info.AddValue(valueTypeFixup.LivesInField, uninitializedObject);
              }
              else
              {
                object obj5 = this.ObjectsByID[(object) valueTypeFixup.LivesInID];
                switch (obj5)
                {
                  case Array _:
                    (obj5 as Array).SetValue(uninitializedObject, int.Parse(valueTypeFixup.LivesInField));
                    continue;
                  case ArrayList _:
                    (obj5 as ArrayList)[int.Parse(valueTypeFixup.LivesInField)] = uninitializedObject;
                    continue;
                  case null:
                    return uninitializedObject;
                  default:
                    ((SerializationInfo) valueTypeFixup.LivesIn).AddValue(valueTypeFixup.LivesInField, uninitializedObject);
                    continue;
                }
              }
            }
            this.DoFixups(false, ref root);
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Info != null && !this.DelayedObjectsByID.Contains((object) objectRecord.ID) && !(objectRecord.Obj is IObjectReference))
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
                this.ObjectsByID[(object) objectRecord.ID] = realObject;
                objectRecord.Obj = realObject;
                this.ObjRefObjectsByID[(object) objectRecord.ID] = (object) this;
              }
            }
            this.DoFixups(true, ref root);
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Info != null && this.DelayedObjectsByID.Contains((object) objectRecord.ID))
                this.CompleteObject(objectRecord.Obj, objectRecord.Info);
            }
            foreach (XmlFormatter.ObjectRecord objectRecord in this.ObjectsToComplete)
            {
              if (objectRecord.Obj is IDeserializationCallback)
                (objectRecord.Obj as IDeserializationCallback).OnDeserialization((object) null);
            }
            return root;
          }
          finally
          {
            this.Fixups = (ArrayList) null;
            this.ObjectsByID = (Hashtable) null;
            this.DelayedObjectsByID = (Hashtable) null;
            this.ObjRefObjectsByID = (Hashtable) null;
            this.ObjectsBeingBuilt = (Stack) null;
            this.ObjectIDStack = (Stack) null;
            this.ObjectsToComplete = (ArrayList) null;
            this.ValueTypeFixups = (ArrayList) null;
          }
        }
        catch (XmlException ex)
        {
          throw new Exception(ex.Message);
        }
      }
    }

    private void DoFixups(bool doIObjectReferencers, ref object root)
    {
      foreach (XmlFormatter.FixupRef fixup in this.Fixups)
      {
        if (!(fixup.OnObject is XmlFormatter.ValueTypeRecord))
        {
          object obj1 = this.ObjectsByID[(object) fixup.RefID];
          if (fixup.RefID != "0" && obj1 == null)
            throw new Exception("Unable to find this reference path: " + fixup.RefID);
          if ((obj1 is IObjectReference ? 1 : (this.ObjRefObjectsByID.Contains((object) fixup.RefID) ? 1 : 0)) != (doIObjectReferencers ? 1 : 0))
          {
            if (!doIObjectReferencers)
              this.DelayedObjectsByID[(object) fixup.OnObjectID] = (object) this;
          }
          else if (fixup.OnObject == null)
          {
            root = obj1;
          }
          else
          {
            object obj2 = this.ObjectsByID[(object) fixup.OnObjectID];
            if (obj2.GetType().IsArray)
              ((Array) obj2).SetValue(obj1, int.Parse(fixup.Field));
            else if (obj2 is ArrayList)
              ((ArrayList) obj2)[int.Parse(fixup.Field)] = obj1;
            else
              ((SerializationInfo) fixup.OnObject).AddValue(fixup.Field, obj1);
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
      public SerializationInfo Info;

      public int CompareTo(object obj) => ((XmlFormatter.ValueTypeRecord) obj).Depth - this.Depth;

      public ValueTypeRecord(
        Type fieldType,
        SerializationInfo info,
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
      public SerializationInfo Info;
      public string ID;
      public bool ArrayList;
      public Type ElementType;

      public ObjectRecord(object obj, SerializationInfo info, string id)
      {
        this.Info = info;
        this.Obj = obj;
        this.ID = id;
      }

      public ObjectRecord(object array, Type elementType, string id, bool isArrayList)
      {
        this.Info = (SerializationInfo) null;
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
