// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.MVFormatter`1
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;

namespace Sagian.Stable.Serialization.MV
{
  public class MVFormatter<TCompressor> : IFormatter where TCompressor : ICompressor, new()
  {
    private Dictionary<string, Type> TypeNameToType = new Dictionary<string, Type>();
    private Dictionary<Type, string> TypeToTypeName = new Dictionary<Type, string>();
    private static readonly FormatterConverter Converter = new FormatterConverter();
    private static readonly Type ArrayList_Type = typeof (ArrayList);
    private static readonly Type Vector_Type = typeof (MVFormatter<TCompressor>.Vector);
    private static readonly Type Array_Type = typeof (Array);
    private static readonly Type String_Type = typeof (string);
    private static readonly Type Byte_Type = typeof (byte);
    private static readonly Type SByte_Type = typeof (sbyte);
    private static readonly Type Decimal_Type = typeof (Decimal);
    private static readonly Type DBNull_Type = typeof (DBNull);
    private static readonly Type DateTime_Type = typeof (DateTime);
    private static readonly Type TimeSpan_Type = typeof (TimeSpan);
    private static readonly Type Bool_Type = typeof (bool);
    private static readonly Type Int_Type = typeof (int);
    private static readonly Type Int64_Type = typeof (long);
    private static readonly Type Int16_Type = typeof (short);
    private static readonly Type Single_Type = typeof (float);
    private static readonly Type Double_Type = typeof (double);
    private static readonly Type Byte_Array_Type = typeof (byte[]);
    private static readonly Type SortedMap_Type = typeof (MVFormatter<TCompressor>.SortedMap);
    private static readonly Type SerializationInfo_Type = typeof (SerializationInfo);
    private static readonly Type Char_Type = typeof (char);
    private static readonly Type UInt16_Type = typeof (ushort);
    private static readonly Type UInt32_Type = typeof (uint);
    private static readonly Type UInt64_Type = typeof (ulong);
    private static readonly Type MapDictionary_Type = typeof (MVFormatter<TCompressor>.MapDictionary);
    private static readonly string Class_Name_Key = ".Type";
    private static readonly string Array_Type_Name = "TypedArray";
    private static readonly string Array_Type_Key = "ArrayType";
    private static readonly string Array_Data_Key = "ArrayData";
    private static readonly string Current_Format_String = "MVF1";
    private static readonly bool Commonize_Strings = true;
    private VersioningBinder _Binder;
    private StreamingContext _Context;
    private ISurrogateSelector _SurrogateSelector;

    private static object ReadBlob(object value)
    {
      byte[] buffer = (byte[]) value;
      BinaryReader binaryReader = new BinaryReader((Stream) new MemoryStream(buffer));
      switch (binaryReader.ReadInt32())
      {
        case 0:
          return (object) binaryReader.ReadBytes(buffer.Length - 4);
        case 1:
          return (object) binaryReader.ReadUInt64();
        case 2:
          return (object) binaryReader.ReadInt64();
        case 3:
          return (object) binaryReader.ReadDecimal();
        default:
          throw new FormatterException("Illegal blob-type data found.");
      }
    }

    private static byte[] MakeBlob(object value, MVFormatter<TCompressor>.BlobType type)
    {
      MemoryStream output = new MemoryStream();
      BinaryWriter binaryWriter = new BinaryWriter((Stream) output);
      binaryWriter.Write((int) type);
      switch (type)
      {
        case MVFormatter<TCompressor>.BlobType.ByteArray:
          binaryWriter.Write((byte[]) value);
          break;
        case MVFormatter<TCompressor>.BlobType.UInt64:
          binaryWriter.Write((ulong) value);
          break;
        case MVFormatter<TCompressor>.BlobType.Int64:
          binaryWriter.Write((long) value);
          break;
        case MVFormatter<TCompressor>.BlobType.Decimal:
          binaryWriter.Write((Decimal) value);
          break;
        default:
          throw new FormatterException("Attempt made to write unknown blob type.");
      }
      return output.ToArray();
    }

    public VersioningBinder Binder
    {
      get => this._Binder;
      set => this._Binder = value;
    }

    SerializationBinder IFormatter.Binder
    {
      get => (SerializationBinder) this.Binder;
      set => throw new NotSupportedException("The binder cannot be set.");
    }

    public StreamingContext Context
    {
      get => this._Context;
      set => this._Context = value;
    }

    public ISurrogateSelector SurrogateSelector
    {
      get => this._SurrogateSelector;
      set => this._SurrogateSelector = value;
    }

    public MVFormatter()
    {
      this.ResetContext();
      this.TypeNameToType[MVFormatter<TCompressor>.Array_Type_Name] = MVFormatter<TCompressor>.Array_Type;
    }

    private void ResetContext()
    {
      VersioningBinder binder;
      VersioningSelector vs;
      FormatterSetup.BuildContextBinderAndSelector(out this._Context, out binder, out vs);
      vs.ForAllTypes = false;
      this.SurrogateSelector = (ISurrogateSelector) vs;
      this.Binder = binder;
    }

    public static IDictionary MakeMapCompatibleDictionary() => (IDictionary) new MVFormatter<TCompressor>.MapDictionary(5);

    public static bool StreamedItemsMatch(object x, object y)
    {
      MVFormatter formatter = MVFormatter.Formatter;
      MemoryStream memoryStream1 = new MemoryStream();
      formatter.Serialize((Stream) memoryStream1, x);
      MemoryStream memoryStream2 = new MemoryStream();
      formatter.Serialize((Stream) memoryStream2, y);
      return Streaming.ContainSameData((Stream) memoryStream1, (Stream) memoryStream2);
    }

    public static void ReleaseFileLock(FileStream fs) => fs.Unlock(0L, (long) uint.MaxValue);

    public static bool GetFileLock(FileStream fs)
    {
      bool fileLock = false;
      for (int index = 0; index < 1000; ++index)
      {
        try
        {
          fs.Lock(0L, (long) uint.MaxValue);
          fileLock = true;
          break;
        }
        catch
        {
          Thread.Sleep(10);
        }
      }
      return fileLock;
    }

    public object Deserialize(string file) => MVFormatter<TCompressor>.ReadHandler.Deserialize(this, file);

    public object Deserialize(Stream fromStream) => MVFormatter<TCompressor>.ReadHandler.Deserialize(this, fromStream);

    public object DeserializeFromGraph(object graph) => MVFormatter<TCompressor>.ReadHandler.DeserializeFromGraph(this, graph);

    public object DeserializeMapsAndVecs(Stream stream) => MVFormatter<TCompressor>.ReadHandler.DeserializeMapsAndLists(this, stream);

    public void Serialize(Stream serializationStream, object graph, IDictionary objectsToSkip) => MVFormatter<TCompressor>.WriteHandler.Serialize(this, serializationStream, graph, objectsToSkip);

    public void Serialize(Stream serializationStream, object graph) => MVFormatter<TCompressor>.WriteHandler.Serialize(this, serializationStream, graph, (IDictionary) null);

    public void Serialize(string file, object graph, IDictionary objectsToSkip) => MVFormatter<TCompressor>.WriteHandler.Serialize(this, file, graph, objectsToSkip);

    public void Serialize(string file, object graph) => MVFormatter<TCompressor>.WriteHandler.Serialize(this, file, graph, (IDictionary) null);

    public object SerializeToGraph(object graph, IDictionary objectsToSkip) => MVFormatter<TCompressor>.WriteHandler.ConvertToMapsAndLists(this, graph, objectsToSkip);

    private class TypedArray
    {
      public static readonly Type Type = typeof (MVFormatter<TCompressor>.TypedArray);
    }

    private interface IMapVec
    {
      object NewObject { get; set; }
    }

    private interface IReadingMap : 
      IDictionary<string, object>,
      ICollection<KeyValuePair<string, object>>,
      IEnumerable<KeyValuePair<string, object>>,
      IEnumerable,
      MVFormatter<TCompressor>.IMapVec
    {
      Type DotType(MVFormatter<TCompressor> formatter);
    }

    private class SortedMap : 
      SortedList<string, object>,
      MVFormatter<TCompressor>.IReadingMap,
      IDictionary<string, object>,
      ICollection<KeyValuePair<string, object>>,
      IEnumerable<KeyValuePair<string, object>>,
      IEnumerable,
      MVFormatter<TCompressor>.IMapVec
    {
      private static readonly MVFormatter<TCompressor>.SortedMap.WorkspaceKeyComparer Sorter = new MVFormatter<TCompressor>.SortedMap.WorkspaceKeyComparer();
      private Type _DotType = (Type) null;
      private object _NewObject;

      public SortedMap()
        : base((IComparer<string>) MVFormatter<TCompressor>.SortedMap.Sorter)
      {
      }

      public SortedMap(int len)
        : base(len, (IComparer<string>) MVFormatter<TCompressor>.SortedMap.Sorter)
      {
      }

      public Type DotType
      {
        get => this._DotType;
        set => this._DotType = value;
      }

      Type MVFormatter<TCompressor>.IReadingMap.DotType(
        MVFormatter<TCompressor> formatter)
      {
        return this._DotType;
      }

      public object NewObject
      {
        get => this._NewObject;
        set => this._NewObject = value;
      }

      public MVFormatter<TCompressor>.MapDictionary ToMapDictionary()
      {
        MVFormatter<TCompressor>.MapDictionary mapDictionary = new MVFormatter<TCompressor>.MapDictionary(this.Count);
        foreach (KeyValuePair<string, object> keyValuePair in (SortedList<string, object>) this)
          mapDictionary.AddUnique(keyValuePair.Key, keyValuePair.Value);
        return mapDictionary;
      }

      private class WorkspaceKeyComparer : IComparer<string>, IEqualityComparer<string>
      {
        public int Compare(string x, string y) => string.CompareOrdinal(x, y);

        public bool Equals(string x, string y) => this.Compare(x, y) == 0;

        public int GetHashCode(string obj) => obj.GetHashCode();
      }
    }

    [Serializable]
    public class MapDictionary : 
      Dictionary<string, object>,
      MVFormatter<TCompressor>.IReadingMap,
      IDictionary<string, object>,
      ICollection<KeyValuePair<string, object>>,
      IEnumerable<KeyValuePair<string, object>>,
      IEnumerable,
      MVFormatter<TCompressor>.IMapVec
    {
      private string _RawDotType;
      private object _NewObject;

      public string RawDotType
      {
        get => this._RawDotType;
        set => this._RawDotType = value;
      }

      public MapDictionary()
        : base(5)
      {
      }

      public MapDictionary(int count)
        : base(count)
      {
      }

      public void AddUnique(string key, object value) => this.Add(key, value);

      public object NewObject
      {
        get => this._NewObject;
        set => this._NewObject = value;
      }

      public Type DotType(MVFormatter<TCompressor> formatter) => this._RawDotType == null ? (Type) null : MVFormatter<TCompressor>.ReadHandler.GetWorkspaceObjectType(formatter, this._RawDotType);
    }

    public class Vector : MVFormatter<TCompressor>.IMapVec, IList, ICollection, IEnumerable
    {
      private ArrayList InnerList;
      private bool Visited;

      public object NewObject
      {
        get => this.Visited ? (object) this.InnerList : (object) (ArrayList) null;
        set => this.Visited = true;
      }

      public Vector()
        : this(5)
      {
      }

      public Vector(int size) => this.InnerList = new ArrayList(size);

      public void Add(object o) => this.InnerList.Add(o);

      public int Count => this.InnerList.Count;

      public object this[int index]
      {
        get => this.InnerList[index];
        set => this.InnerList[index] = value;
      }

      public ArrayList GetInnerList() => this.InnerList;

      public bool IsReadOnly => this.InnerList.IsReadOnly;

      public void RemoveAt(int index) => this.InnerList.RemoveAt(index);

      public void Insert(int index, object value) => this.InnerList.Insert(index, value);

      public void Remove(object value) => this.InnerList.Remove(value);

      public bool Contains(object value) => this.InnerList.Contains(value);

      public void Clear() => this.InnerList.Clear();

      public int IndexOf(object value) => this.InnerList.IndexOf(value);

      int IList.Add(object value) => this.InnerList.Add(value);

      public bool IsFixedSize => this.InnerList.IsFixedSize;

      public bool IsSynchronized => this.InnerList.IsSynchronized;

      public void CopyTo(Array array, int index) => this.InnerList.CopyTo(array, index);

      public object SyncRoot => this.InnerList.SyncRoot;

      public IEnumerator GetEnumerator() => this.InnerList.GetEnumerator();
    }

    private enum BlobType
    {
      ByteArray,
      UInt64,
      Int64,
      Decimal,
    }

    protected class ReadHandler
    {
      private MVFormatter<TCompressor> Formatter;
      private List<MVFormatter<TCompressor>.ReadHandler.ObjectRecord> ObjectList;
      private List<MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup> ValueTypeFixups;
      private bool HandleErrors;

      private ReadHandler(MVFormatter<TCompressor> formatter)
      {
        this.Formatter = formatter;
        this.Init();
      }

      private void Init()
      {
        this.ObjectList = new List<MVFormatter<TCompressor>.ReadHandler.ObjectRecord>();
        this.ValueTypeFixups = new List<MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup>();
      }

      public static object Deserialize(MVFormatter<TCompressor> formatter, string file) => new MVFormatter<TCompressor>.ReadHandler(formatter).Deserialize(file);

      public static object Deserialize(MVFormatter<TCompressor> formatter, Stream fromStream) => new MVFormatter<TCompressor>.ReadHandler(formatter).Deserialize(fromStream);

      public static object DeserializeFromGraph(MVFormatter<TCompressor> formatter, object graph) => new MVFormatter<TCompressor>.ReadHandler(formatter).InternalDeserializeFromGraph(graph);

      public static object DeserializeMapsAndLists(
        MVFormatter<TCompressor> formatter,
        Stream fromStream)
      {
        return new MVFormatter<TCompressor>.ReadHandler(formatter).DeserializeMapsAndLists(fromStream);
      }

      private int ReadHeader(BinaryReader reader)
      {
        string str = "unknown";
        try
        {
          str = new string(reader.ReadChars(4));
        }
        catch
        {
        }
        if (str != MVFormatter<TCompressor>.Current_Format_String)
          throw new FormatException("Incorrect file format detected: " + str);
        return (int) reader.ReadUInt32();
      }

      private object Deserialize(string file)
      {
        using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
          if (!MVFormatter<TCompressor>.GetFileLock(fileStream))
            throw new FormatterException(string.Format("Unable to obtain file lock on {0}.", (object) file));
          try
          {
            return this.Deserialize((Stream) fileStream);
          }
          finally
          {
            MVFormatter<TCompressor>.ReleaseFileLock(fileStream);
          }
        }
      }

      private Stream ReadHeaderAndUncompress(Stream fromStream)
      {
        fromStream.Seek(0L, SeekOrigin.Begin);
        BinaryReader binaryReader = new BinaryReader((Stream) new NonClosingStreamAdapter(fromStream));
        MemoryStream memoryStream = new TCompressor().UncompressData(binaryReader, this.ReadHeader(binaryReader));
        memoryStream.Seek(0L, SeekOrigin.Begin);
        return (Stream) memoryStream;
      }

      private object GetMapsAndListsFromUncompressedStream(Stream s)
      {
        Stream stream = (Stream) new NonClosingStreamAdapter(s);
        return MVFormatter<TCompressor>.ReadHandler.MapListReader.Read(new BinaryReader(stream), stream, this.Formatter);
      }

      private object DeserializeMapsAndLists(Stream fromStream)
      {
        fromStream.Seek(0L, SeekOrigin.Begin);
        return this.GetMapsAndListsFromUncompressedStream(this.ReadHeaderAndUncompress(fromStream));
      }

      private object Deserialize(Stream fromStream)
      {
        object root = this.DeserializeMapsAndLists(fromStream);
        this.HandleErrors = false;
        try
        {
          return this.InternalDeserializeFromGraph(root);
        }
        catch
        {
          this.HandleErrors = true;
          this.Init();
          return this.InternalDeserializeFromGraph(this.DeserializeMapsAndLists(fromStream));
        }
      }

      private object InternalDeserializeFromGraph(object root)
      {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
          return this.DeserializeFrom(root);
        }
        finally
        {
          Thread.CurrentThread.CurrentCulture = currentCulture;
          this.Formatter.ResetContext();
        }
      }

      private object DeserializeFrom(object fromRoot)
      {
        object obj1 = this.DeserializeInternal(fromRoot, MVFormatter<TCompressor>.ReadHandler.LivesInInfo.Root, "", 0);
        object obj2 = this.CompleteValueTypes();
        if (obj2 != null)
          obj1 = obj2;
        string currentPath = "";
        try
        {
          this.ObjectList.Sort();
          foreach (MVFormatter<TCompressor>.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
          {
            if (!objectRecord.Delay && !(objectRecord.Obj is IObjectReference))
            {
              currentPath = objectRecord.Path;
              this.CompleteObject(objectRecord.Obj, objectRecord.Info);
            }
          }
          foreach (MVFormatter<TCompressor>.ReadHandler.ObjectRecord rec in this.ObjectList)
          {
            if (!rec.Delay && rec.Obj is IObjectReference)
              this.CompleteObjectReferenceObject(rec, ref currentPath);
          }
          foreach (MVFormatter<TCompressor>.ReadHandler.ObjectRecord rec in this.ObjectList)
          {
            if (rec.Delay && rec.Obj is IObjectReference)
              this.CompleteObjectReferenceObject(rec, ref currentPath);
          }
          foreach (MVFormatter<TCompressor>.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
          {
            if (objectRecord.Delay && !(objectRecord.Obj is IObjectReference))
            {
              currentPath = objectRecord.Path;
              this.CompleteObject(objectRecord.Obj, objectRecord.Info);
            }
          }
          foreach (MVFormatter<TCompressor>.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
          {
            if (objectRecord.Obj is IDeserializationCallback)
            {
              currentPath = objectRecord.Path;
              (objectRecord.Obj as IDeserializationCallback).OnDeserialization((object) null);
            }
          }
          return obj1 is MVFormatter<TCompressor>.ReadHandler.ObjectRecord ? ((MVFormatter<TCompressor>.ReadHandler.ObjectRecord) obj1).Obj : obj1;
        }
        catch (Exception ex)
        {
          throw new FormatterException(string.Format("Error at {0}: {1}", (object) currentPath.TrimStart('.'), (object) ex.Message));
        }
      }

      private object CompleteObjectReferenceObject(
        MVFormatter<TCompressor>.ReadHandler.ObjectRecord rec,
        ref string currentPath)
      {
        currentPath = rec.Path;
        this.CompleteObject(rec.Obj, rec.Info);
        object realObject = (rec.Obj as IObjectReference).GetRealObject(this.Formatter._Context);
        ((MVFormatter<TCompressor>.IMapVec) rec.CameFrom).NewObject = realObject;
        object obj = (object) null;
        if (rec.Fixups.IsCreated)
        {
          foreach (MVFormatter<TCompressor>.ReadHandler.ObjectRefFixup objectRefFixup in rec.Fixups.Value)
          {
            if (objectRefFixup.DoFixup(realObject))
              obj = realObject;
          }
        }
        return obj;
      }

      private Type GetWorkspaceObjectType(object workspaceObject)
      {
        switch (workspaceObject)
        {
          case MVFormatter<TCompressor>.IReadingMap readingMap:
            return readingMap.DotType(this.Formatter) ?? MVFormatter<TCompressor>.MapDictionary_Type;
          case MVFormatter<TCompressor>.Vector _:
            return MVFormatter<TCompressor>.Vector_Type;
          default:
            throw new FormatException("An object that was not a map or vector was found in the workspace!");
        }
      }

      internal static Type GetWorkspaceObjectType(
        MVFormatter<TCompressor> formatter,
        string fullyQualifiedName)
      {
        if (fullyQualifiedName == MVFormatter<TCompressor>.Array_Type_Name)
          return MVFormatter<TCompressor>.TypedArray.Type;
        Type type;
        if (!formatter.TypeNameToType.TryGetValue(fullyQualifiedName, out type))
        {
          type = formatter.Binder.BindToType(fullyQualifiedName);
          formatter.TypeNameToType[fullyQualifiedName] = type;
        }
        return type;
      }

      private static SerializationInfo DictToSInfo(
        object obj,
        IDictionary<string, object> info)
      {
        SerializationInfo sinfo = new SerializationInfo(obj.GetType(), (IFormatterConverter) MVFormatter<TCompressor>.Converter);
        foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) info)
          sinfo.AddValue(keyValuePair.Key, keyValuePair.Value);
        return sinfo;
      }

      private void CompleteObject(object newObject, IDictionary<string, object> info)
      {
        if (this.Formatter.SurrogateSelector == null)
        {
          VersionableObjectSupport.Construct(newObject, info, this.Formatter.Context);
        }
        else
        {
          ISurrogateSelector selector;
          ISerializationSurrogate surrogate = this.Formatter.SurrogateSelector.GetSurrogate(newObject.GetType(), this.Formatter.Context, out selector);
          if (surrogate == null || surrogate == VersioningSelector.Surrogate)
            VersionableObjectSupport.Construct(newObject, info, this.Formatter.Context);
          else
            surrogate.SetObjectData(newObject, MVFormatter<TCompressor>.ReadHandler.DictToSInfo(newObject, info), this.Formatter.Context, selector);
        }
      }

      private static bool IsPrimitive(Type type) => type.IsPrimitive || type == MVFormatter<TCompressor>.Decimal_Type || type == MVFormatter<TCompressor>.String_Type || type == MVFormatter<TCompressor>.DBNull_Type || type == MVFormatter<TCompressor>.DateTime_Type;

      private string AppendToPath(string p1, string p2) => this.HandleErrors ? p1 + "." + p2 : "";

      private string AppendToPath(string p1, object p2) => this.HandleErrors ? this.AppendToPath(p1, p2.ToString()) : "";

      private string AppendToPath(string p1, int p2) => this.HandleErrors ? this.AppendToPath(p1, p2.ToString()) : "";

      private object DeserializeInternal(
        object toVisit,
        MVFormatter<TCompressor>.ReadHandler.LivesInInfo livesIn,
        string fullPath,
        int depth)
      {
        ++depth;
        try
        {
          object obj;
          switch (toVisit)
          {
            case MVFormatter<TCompressor>.IReadingMap map:
              Type type = map.DotType(this.Formatter);
              obj = type == null ? this.DeserializeDictionary(toVisit, map, fullPath, depth) : (type != MVFormatter<TCompressor>.TypedArray.Type ? this.DeserializeObject(toVisit, livesIn, map, fullPath, depth) : this.DeserializeTypedArray(toVisit, map, fullPath, depth));
              break;
            case MVFormatter<TCompressor>.Vector _:
              obj = this.DeserializeList(toVisit, fullPath, depth);
              break;
            default:
              throw new FormatterException("An object that was not a map or vector was found in the graph!");
          }
          return obj;
        }
        catch (SerializationException ex)
        {
          throw;
        }
        catch (Exception ex)
        {
          throw new SerializationException("Error at " + fullPath + ": " + ex.Message);
        }
      }

      private object GetInterpretedValue(object value, out bool isObject, out bool changed)
      {
        switch (value)
        {
          case MVFormatter<TCompressor>.IMapVec _:
            isObject = true;
            changed = false;
            break;
          case byte[] _:
            isObject = false;
            value = MVFormatter<TCompressor>.ReadBlob(value);
            changed = true;
            break;
          default:
            changed = false;
            isObject = false;
            break;
        }
        return value;
      }

      private object DeserializeTypedArray(
        object toVisit,
        MVFormatter<TCompressor>.IReadingMap map,
        string path,
        int depth)
      {
        string assemblyQualifiedName = (string) map[MVFormatter<TCompressor>.Array_Type_Key];
        if (assemblyQualifiedName.IndexOf(',') == -1)
          throw new FormatterException("A bad .Net class name was found: " + assemblyQualifiedName);
        Type type = this.Formatter.Binder.BindToType(assemblyQualifiedName);
        MVFormatter<TCompressor>.Vector vector = (MVFormatter<TCompressor>.Vector) map[MVFormatter<TCompressor>.Array_Data_Key];
        Array instance = Array.CreateInstance(type, vector.Count);
        ((MVFormatter<TCompressor>.IMapVec) toVisit).NewObject = (object) instance;
        for (int index = 0; index < vector.Count; ++index)
        {
          bool delayAssignment;
          object obj = this.GetValue(vector[index], new MVFormatter<TCompressor>.ReadHandler.LivesInInfo((object) instance, index), this.AppendToPath(path, index), depth, out delayAssignment, out bool _);
          if (!delayAssignment)
            instance.SetValue(obj, index);
        }
        return (object) instance;
      }

      private void GetNewObject(
        object toVisit,
        MVFormatter<TCompressor>.ReadHandler.LivesInInfo livesIn,
        string fullPath,
        int depth,
        out object newObject,
        out Type newObjectType,
        out MVFormatter<TCompressor>.ReadHandler.ObjectRecord objRecord,
        out IDictionary<string, object> info)
      {
        newObjectType = this.GetWorkspaceObjectType(toVisit);
        info = toVisit as IDictionary<string, object>;
        objRecord = (MVFormatter<TCompressor>.ReadHandler.ObjectRecord) null;
        if (newObjectType.IsValueType)
        {
          MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup valueTypeFixup = new MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup(info, livesIn, fullPath, depth, newObjectType);
          this.ValueTypeFixups.Add(valueTypeFixup);
          newObject = (object) valueTypeFixup;
        }
        else
        {
          newObject = FormatterServices.GetUninitializedObject(newObjectType);
          objRecord = new MVFormatter<TCompressor>.ReadHandler.ObjectRecord(newObject, info, fullPath, toVisit, depth);
          if (newObject is IObjectReference)
            newObject = (object) objRecord;
          this.ObjectList.Add(objRecord);
        }
        ((MVFormatter<TCompressor>.IMapVec) toVisit).NewObject = newObject;
      }

      private object DeserializeObject(
        object toVisit,
        MVFormatter<TCompressor>.ReadHandler.LivesInInfo livesIn,
        MVFormatter<TCompressor>.IReadingMap map,
        string fullPath,
        int depth)
      {
        object newObject;
        Type newObjectType;
        MVFormatter<TCompressor>.ReadHandler.ObjectRecord objRecord;
        IDictionary<string, object> info;
        this.GetNewObject(toVisit, livesIn, fullPath, depth, out newObject, out newObjectType, out objRecord, out info);
        object livesIn1 = newObjectType == MVFormatter<TCompressor>.MapDictionary_Type ? newObject : (object) info;
        foreach (KeyValuePair<string, object> keyValuePair in new List<KeyValuePair<string, object>>((IEnumerable<KeyValuePair<string, object>>) map))
        {
          string key = keyValuePair.Key;
          bool delayAssignment;
          bool changed;
          object obj = this.GetValue(keyValuePair.Value, new MVFormatter<TCompressor>.ReadHandler.LivesInInfo(livesIn1, key), this.AppendToPath(fullPath, key), depth, out delayAssignment, out changed);
          if (delayAssignment)
          {
            if (objRecord != null)
              objRecord.Delay = true;
          }
          else if (changed)
            info[key] = obj;
        }
        return newObject;
      }

      private object DeserializeDictionary(
        object toVisit,
        MVFormatter<TCompressor>.IReadingMap map,
        string fullPath,
        int depth)
      {
        IDictionary<string, object> livesIn = map is MVFormatter<TCompressor>.MapDictionary ? (IDictionary<string, object>) map : (IDictionary<string, object>) ((MVFormatter<TCompressor>.SortedMap) map).ToMapDictionary();
        ((MVFormatter<TCompressor>.IMapVec) toVisit).NewObject = (object) livesIn;
        foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) map)
        {
          bool delayAssignment;
          bool changed;
          object obj = this.GetValue(keyValuePair.Value, new MVFormatter<TCompressor>.ReadHandler.LivesInInfo((object) livesIn, keyValuePair.Key), this.AppendToPath(fullPath, keyValuePair.Key), depth, out delayAssignment, out changed);
          if (!delayAssignment && changed)
            livesIn[keyValuePair.Key] = obj;
        }
        return (object) livesIn;
      }

      private object DeserializeList(object toVisit, string fullPath, int depth)
      {
        MVFormatter<TCompressor>.Vector vector = (MVFormatter<TCompressor>.Vector) toVisit;
        int count = vector.Count;
        ArrayList innerList = vector.GetInnerList();
        vector.NewObject = (object) innerList;
        for (int index = 0; index < count; ++index)
        {
          bool delayAssignment;
          bool changed;
          object obj = this.GetValue(vector[index], new MVFormatter<TCompressor>.ReadHandler.LivesInInfo((object) innerList, index), this.AppendToPath(fullPath, index), depth, out delayAssignment, out changed);
          if (changed && !delayAssignment)
            innerList[index] = obj;
        }
        return (object) innerList;
      }

      private object GetValue(
        object inputValue,
        MVFormatter<TCompressor>.ReadHandler.LivesInInfo livesIn,
        string path,
        int depth,
        out bool delayAssignment,
        out bool changed)
      {
        bool isObject;
        object interpretedValue = this.GetInterpretedValue(inputValue, out isObject, out changed);
        if (isObject)
        {
          changed = true;
          object obj = ((MVFormatter<TCompressor>.IMapVec) interpretedValue).NewObject ?? this.DeserializeInternal(interpretedValue, livesIn, path, depth);
          int num;
          switch (obj)
          {
            case MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup _:
              delayAssignment = true;
              goto label_8;
            case MVFormatter<TCompressor>.ReadHandler.ObjectRecord _:
              num = !(((MVFormatter<TCompressor>.ReadHandler.ObjectRecord) obj).Obj is IObjectReference) ? 1 : 0;
              break;
            default:
              num = 1;
              break;
          }
          if (num == 0)
          {
            ((MVFormatter<TCompressor>.ReadHandler.ObjectRecord) obj).Fixups.Value.Add(new MVFormatter<TCompressor>.ReadHandler.ObjectRefFixup(livesIn, interpretedValue));
            delayAssignment = true;
          }
          else
            delayAssignment = false;
label_8:
          return obj;
        }
        delayAssignment = false;
        return interpretedValue;
      }

      private object CompleteValueTypes()
      {
        object obj = (object) null;
        this.ValueTypeFixups.Sort();
        foreach (MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup valueTypeFixup in this.ValueTypeFixups)
        {
          object uninitializedObject = FormatterServices.GetUninitializedObject(valueTypeFixup.Type);
          try
          {
            this.CompleteObject(uninitializedObject, valueTypeFixup.Info);
          }
          catch (Exception ex)
          {
            throw new FormatterException(string.Format("Error at {0}: {1}", (object) valueTypeFixup.Path.TrimStart('.'), (object) ex.Message));
          }
          if (valueTypeFixup.DoFixup(uninitializedObject))
            obj = uninitializedObject;
        }
        return obj;
      }

      public class MapListReader
      {
        private const int Boxed_Int_Count = 255;
        private List<object> ReferencesList = new List<object>();
        private BinaryReader Reader;
        private Stream ReaderStream;
        private MVFormatter<TCompressor> Formatter;
        private static object FalseBox = (object) false;
        private static object TrueBox = (object) true;
        private static object[] BoxedInts = new object[(int) byte.MaxValue];

        public static object Read(
          BinaryReader reader,
          Stream readerStream,
          MVFormatter<TCompressor> formatter)
        {
          return new MVFormatter<TCompressor>.ReadHandler.MapListReader(reader, readerStream, formatter).Read();
        }

        private MapListReader(
          BinaryReader reader,
          Stream readerStream,
          MVFormatter<TCompressor> formatter)
        {
          this.Reader = reader;
          this.ReaderStream = readerStream;
          this.Formatter = formatter;
        }

        static MapListReader()
        {
          for (int index = 0; index < (int) byte.MaxValue; ++index)
            MVFormatter<TCompressor>.ReadHandler.MapListReader.BoxedInts[index] = (object) index;
        }

        private static object BoxInt(int i) => i >= 0 && i < (int) byte.MaxValue ? MVFormatter<TCompressor>.ReadHandler.MapListReader.BoxedInts[i] : (object) i;

        private object Read()
        {
          byte num = (byte) this.ReaderStream.ReadByte();
          switch ((char) num)
          {
            case ' ':
              return (object) null;
            case '"':
              byte[] bytes = this.Reader.ReadBytes(this.Read7BitEncodedInt());
              string str;
              try
              {
                str = new string(Encoding.UTF8.GetChars(bytes));
              }
              catch
              {
                str = new string(Encoding.Default.GetChars(bytes));
              }
              this.ReferencesList.Add((object) str);
              return (object) str;
            case '+':
              return MVFormatter<TCompressor>.ReadHandler.MapListReader.BoxInt(this.Read7BitEncodedInt());
            case '-':
              return MVFormatter<TCompressor>.ReadHandler.MapListReader.BoxInt(-this.Read7BitEncodedInt());
            case '=':
              return this.ReferencesList[this.Read7BitEncodedInt()];
            case 'b':
              return (object) this.Reader.ReadBytes(this.Read7BitEncodedInt());
            case 'c':
              return (object) this.Reader.ReadByte();
            case 'd':
              return (object) this.Reader.ReadDouble();
            case 'f':
              return MVFormatter<TCompressor>.ReadHandler.MapListReader.FalseBox;
            case 'm':
              int count = this.Read7BitEncodedInt();
              MVFormatter<TCompressor>.MapDictionary map = new MVFormatter<TCompressor>.MapDictionary(count);
              this.ReferencesList.Add((object) map);
              for (int index = 0; index < count; ++index)
              {
                string key = (string) this.Read();
                if (key.Length > 0 && key[0] == '.')
                {
                  if (key.Length > 1 && key[1] == '.')
                  {
                    key = key.Substring(1, key.Length - 1);
                  }
                  else
                  {
                    if (key == MVFormatter<TCompressor>.Class_Name_Key)
                    {
                      this.ReadDotType(map);
                      continue;
                    }
                    this.Read();
                    continue;
                  }
                }
                map.AddUnique(key, this.Read());
              }
              return (object) map;
            case 't':
              return MVFormatter<TCompressor>.ReadHandler.MapListReader.TrueBox;
            case 'u':
              return (object) this.Reader.ReadChar();
            case 'v':
              int size = this.Read7BitEncodedInt();
              MVFormatter<TCompressor>.Vector vector = new MVFormatter<TCompressor>.Vector(size);
              this.ReferencesList.Add((object) vector);
              for (int index = 0; index < size; ++index)
                vector.Add(this.Read());
              return (object) vector;
            default:
              throw new Exception(string.Format("Unrecognized character in the input stream: {0}", (object) num));
          }
        }

        private void ReadDotType(MVFormatter<TCompressor>.MapDictionary map)
        {
          char ch = (char) this.ReaderStream.ReadByte();
          switch (ch)
          {
            case '"':
              string str = new string(Encoding.UTF8.GetChars(this.Reader.ReadBytes(this.Read7BitEncodedInt())));
              this.ReferencesList.Add((object) str);
              map.RawDotType = str;
              break;
            case '=':
              map.RawDotType = (string) this.ReferencesList[this.Read7BitEncodedInt()];
              break;
            default:
              throw new Exception(string.Format("Unexpected character in the input stream for the value of a .Type: {0}", (object) ch));
          }
        }

        private int Read7BitEncodedInt()
        {
          byte num1 = (byte) this.ReaderStream.ReadByte();
          int num2 = (int) num1 & (int) sbyte.MaxValue;
          while (num1 >= (byte) 128)
          {
            num1 = (byte) this.ReaderStream.ReadByte();
            num2 = num2 << 7 | (int) num1 & (int) sbyte.MaxValue;
          }
          return num2;
        }
      }

      private abstract class Fixup
      {
        public abstract bool DoFixup(object completedValue);

        public static MVFormatter<TCompressor>.ReadHandler.Fixup Make(
          MVFormatter<TCompressor>.ReadHandler.LivesInInfo where)
        {
          if (where.LivesIn is MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup)
            return (MVFormatter<TCompressor>.ReadHandler.Fixup) new MVFormatter<TCompressor>.ReadHandler.LivesInValueType(where.LivesIn as MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup, where.LivesInField);
          if (where.LivesIn is Array)
            return (MVFormatter<TCompressor>.ReadHandler.Fixup) new MVFormatter<TCompressor>.ReadHandler.LivesInArray(where.LivesIn as Array, where.LivesInIndex);
          if (where.LivesIn is ArrayList)
            return (MVFormatter<TCompressor>.ReadHandler.Fixup) new MVFormatter<TCompressor>.ReadHandler.LivesInArrayList(where.LivesIn as ArrayList, where.LivesInIndex);
          if (where.LivesIn == null)
            return (MVFormatter<TCompressor>.ReadHandler.Fixup) new MVFormatter<TCompressor>.ReadHandler.LivesAtRoot();
          if (where.LivesIn is MVFormatter<TCompressor>.IReadingMap)
            return (MVFormatter<TCompressor>.ReadHandler.Fixup) new MVFormatter<TCompressor>.ReadHandler.LivesInObject((MVFormatter<TCompressor>.IReadingMap) where.LivesIn, where.LivesInField);
          if (where.LivesIn.GetType() == MVFormatter<TCompressor>.MapDictionary_Type)
            return (MVFormatter<TCompressor>.ReadHandler.Fixup) new MVFormatter<TCompressor>.ReadHandler.LivesInMapDictionary(where.LivesIn as IDictionary, where.LivesInField);
          Debug.Assert(false);
          throw new Exception("Internal formatter error;  bad LivesInInfo.");
        }
      }

      private class LivesInValueType : MVFormatter<TCompressor>.ReadHandler.Fixup
      {
        private MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup LivesIn;
        private string LivesInField;

        public LivesInValueType(
          MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup livesIn,
          string livesInField)
        {
          this.LivesIn = livesIn;
          this.LivesInField = livesInField;
        }

        public override bool DoFixup(object completedValue)
        {
          this.LivesIn.Info[this.LivesInField] = completedValue;
          return false;
        }
      }

      private class LivesInArray : MVFormatter<TCompressor>.ReadHandler.Fixup
      {
        private Array LivesIn;
        private int LivesInIndex;

        public LivesInArray(Array livesIn, int livesInIndex)
        {
          this.LivesIn = livesIn;
          this.LivesInIndex = livesInIndex;
        }

        public override bool DoFixup(object completedValue)
        {
          this.LivesIn.SetValue(completedValue, this.LivesInIndex);
          return false;
        }
      }

      private class LivesInArrayList : MVFormatter<TCompressor>.ReadHandler.Fixup
      {
        private ArrayList LivesIn;
        private int LivesInIndex;

        public LivesInArrayList(ArrayList livesIn, int livesInIndex)
        {
          this.LivesIn = livesIn;
          this.LivesInIndex = livesInIndex;
        }

        public override bool DoFixup(object completedValue)
        {
          this.LivesIn[this.LivesInIndex] = completedValue;
          return false;
        }
      }

      private class LivesAtRoot : MVFormatter<TCompressor>.ReadHandler.Fixup
      {
        public override bool DoFixup(object completedValue) => true;
      }

      private class LivesInMapDictionary : MVFormatter<TCompressor>.ReadHandler.Fixup
      {
        private IDictionary LivesIn;
        private string LivesInField;

        public LivesInMapDictionary(IDictionary livesIn, string livesInField)
        {
          this.LivesIn = livesIn;
          this.LivesInField = livesInField;
        }

        public override bool DoFixup(object completedValue)
        {
          this.LivesIn[(object) this.LivesInField] = completedValue;
          return false;
        }
      }

      private class LivesInObject : MVFormatter<TCompressor>.ReadHandler.Fixup
      {
        private MVFormatter<TCompressor>.IReadingMap Info;
        private string LivesInField;

        public LivesInObject(MVFormatter<TCompressor>.IReadingMap info, string livesInField)
        {
          this.Info = info;
          this.LivesInField = livesInField;
        }

        public override bool DoFixup(object completedValue)
        {
          this.Info[this.LivesInField] = completedValue;
          return false;
        }
      }

      private class ValueTypeFixup : IComparable
      {
        public int Depth;
        public string Path;
        public IDictionary<string, object> Info;
        public Type Type;
        private MVFormatter<TCompressor>.ReadHandler.Fixup Fixup;

        public int CompareTo(object obj) => ((MVFormatter<TCompressor>.ReadHandler.ValueTypeFixup) obj).Depth - this.Depth;

        public ValueTypeFixup(
          IDictionary<string, object> info,
          MVFormatter<TCompressor>.ReadHandler.LivesInInfo livesIn,
          string path,
          int depth,
          Type type)
        {
          this.Fixup = MVFormatter<TCompressor>.ReadHandler.Fixup.Make(livesIn);
          this.Type = type;
          this.Info = info;
          this.Path = path;
          this.Depth = depth;
        }

        public bool DoFixup(object completedValue) => this.Fixup != null && this.Fixup.DoFixup(completedValue);
      }

      private class ObjectRefFixup
      {
        public object CameFrom;
        private MVFormatter<TCompressor>.ReadHandler.Fixup Fixup;

        public ObjectRefFixup(
          MVFormatter<TCompressor>.ReadHandler.LivesInInfo livesIn,
          object cameFrom)
        {
          this.Fixup = MVFormatter<TCompressor>.ReadHandler.Fixup.Make(livesIn);
          this.CameFrom = cameFrom;
        }

        public bool DoFixup(object completedValue) => this.Fixup != null && this.Fixup.DoFixup(completedValue);
      }

      private class ObjectRecord : IComparable
      {
        public bool Delay = false;
        public object CameFrom;
        public object Obj;
        public IDictionary<string, object> Info;
        public string Path;
        public int Depth;
        public LazyField<List<MVFormatter<TCompressor>.ReadHandler.ObjectRefFixup>> Fixups;

        public ObjectRecord(
          object obj,
          IDictionary<string, object> info,
          string path,
          object cameFrom,
          int depth)
        {
          this.Info = info;
          this.Obj = obj;
          this.Path = path;
          this.CameFrom = cameFrom;
          this.Depth = depth;
        }

        public int CompareTo(object obj) => ((MVFormatter<TCompressor>.ReadHandler.ObjectRecord) obj).Depth - this.Depth;
      }

      private struct LivesInInfo
      {
        public object LivesIn;
        public string LivesInField;
        public int LivesInIndex;
        public static MVFormatter<TCompressor>.ReadHandler.LivesInInfo Root = new MVFormatter<TCompressor>.ReadHandler.LivesInInfo((object) null, "", -1);

        public LivesInInfo(object livesIn, string livesInField)
          : this(livesIn, livesInField, -1)
        {
        }

        public LivesInInfo(object livesIn, int livesInIndex)
          : this(livesIn, (string) null, livesInIndex)
        {
        }

        private LivesInInfo(object livesIn, string livesInField, int livesInIndex)
        {
          this.LivesIn = livesIn;
          this.LivesInField = livesInField;
          this.LivesInIndex = livesInIndex;
        }
      }
    }

    protected class WriteHandler
    {
      private MVFormatter<TCompressor> Formatter;
      private List<MVFormatter<TCompressor>.WriteHandler.ObjRef> FixupRefs = new List<MVFormatter<TCompressor>.WriteHandler.ObjRef>();
      private Dictionary<long, object> ObjectIDToWorkspaceObject = new Dictionary<long, object>();
      private Dictionary<object, MVFormatter<TCompressor>.WriteHandler.ObjRef> ObjectToRef = new Dictionary<object, MVFormatter<TCompressor>.WriteHandler.ObjRef>((IEqualityComparer<object>) RefEqualComparer.Comparer);
      private Dictionary<Type, ISerializationSurrogate> TypeToSurrogate = new Dictionary<Type, ISerializationSurrogate>();
      private MVFormatter<TCompressor>.WriteHandler.ObjectQueue ObjectScheduler = new MVFormatter<TCompressor>.WriteHandler.ObjectQueue();
      private LazyCache<Type, bool> IsEnumCache;

      private static void NullCheck(object graph)
      {
        if (graph == null)
          throw new Exception("The \"graph\" parameter cannot be null.");
      }

      public static void Serialize(
        MVFormatter<TCompressor> formatter,
        Stream serializationStream,
        object graph,
        IDictionary objectsToSkip)
      {
        MVFormatter<TCompressor>.WriteHandler.NullCheck(graph);
        MVFormatter<TCompressor>.WriteHandler writeHandler = new MVFormatter<TCompressor>.WriteHandler(formatter);
        writeHandler.WriteMapVecStream(serializationStream, writeHandler.CompressGraph(graph, objectsToSkip));
      }

      public static void Serialize(
        MVFormatter<TCompressor> formatter,
        string file,
        object graph,
        IDictionary objectsToSkip)
      {
        MVFormatter<TCompressor>.WriteHandler.NullCheck(graph);
        MVFormatter<TCompressor>.WriteHandler writeHandler = new MVFormatter<TCompressor>.WriteHandler(formatter);
        writeHandler.WriteWorkspaceFile(file, writeHandler.CompressGraph(graph, objectsToSkip));
      }

      public static object ConvertToMapsAndLists(
        MVFormatter<TCompressor> formatter,
        object graph,
        IDictionary objectsToSkip)
      {
        return new MVFormatter<TCompressor>.WriteHandler(formatter).ConvertToMapsAndLists(graph, objectsToSkip);
      }

      private WriteHandler(MVFormatter<TCompressor> formatter) => this.Formatter = formatter;

      private void WriteWorkspaceFile(string fileName, MemoryStream compressedData)
      {
        using (FileStream fileStream = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read))
        {
          if (!MVFormatter<TCompressor>.GetFileLock(fileStream))
            throw new FormatterException(string.Format("Unable to obtain file lock on {0}.", (object) fileName));
          try
          {
            fileStream.SetLength(0L);
            this.WriteMapVecStream((Stream) fileStream, compressedData);
          }
          finally
          {
            MVFormatter<TCompressor>.ReleaseFileLock(fileStream);
          }
        }
      }

      private void WriteMapVecStream(Stream dest, MemoryStream compressedData)
      {
        BinaryWriter binaryWriter = new BinaryWriter((Stream) new NonClosingStreamAdapter(dest));
        binaryWriter.Write(MVFormatter<TCompressor>.Current_Format_String.ToCharArray());
        binaryWriter.Write((uint) compressedData.Length);
        binaryWriter.Write(compressedData.GetBuffer(), 0, (int) compressedData.Length);
      }

      private MemoryStream CompressGraph(object graph, IDictionary objectsToSkip)
      {
        MemoryStream output = new MemoryStream();
        using (BinaryWriter wr = new BinaryWriter((Stream) output))
        {
          this.WriteGraph(wr, graph, objectsToSkip);
          return new TCompressor().CompressData(output.GetBuffer(), (int) output.Position);
        }
      }

      private void WriteGraph(BinaryWriter wr, object graph, IDictionary objectsToSkip) => MVFormatter<TCompressor>.WriteHandler.MapListWriter.Write(this.ConvertToMapsAndLists(graph, objectsToSkip), wr, this);

      private string GetPath(object from, object toObject)
      {
        string str = "";
        MVFormatter<TCompressor>.WriteHandler.ObjRef objRef;
        while (this.ObjectToRef.TryGetValue(toObject, out objRef))
        {
          str = "." + objRef.Key + str;
          toObject = objRef.OriginalFrom;
          if (toObject == null || toObject == from)
            break;
        }
        return "Root" + str;
      }

      private string GetObjectTypeName(Type t)
      {
        string assemblyQualifiedName;
        if (!this.Formatter.TypeToTypeName.TryGetValue(t, out assemblyQualifiedName))
        {
          assemblyQualifiedName = t.AssemblyQualifiedName;
          this.Formatter.TypeToTypeName[t] = t.AssemblyQualifiedName;
        }
        return assemblyQualifiedName;
      }

      private Type GetContainedType(SerializationInfo info) => Type.GetType(info.FullTypeName + "," + info.AssemblyName);

      private void ConvertArray(Array arr, long currentObjectID)
      {
        MVFormatter<TCompressor>.Vector vec = new MVFormatter<TCompressor>.Vector();
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation = (MVFormatter<TCompressor>.WriteHandler.GraphLocation) new MVFormatter<TCompressor>.WriteHandler.VecLocation((object) arr, vec);
        MVFormatter<TCompressor>.SortedMap sortedMap = new MVFormatter<TCompressor>.SortedMap(3);
        sortedMap.DotType = MVFormatter<TCompressor>.TypedArray.Type;
        sortedMap[MVFormatter<TCompressor>.Array_Type_Key] = (object) arr.GetType().GetElementType().AssemblyQualifiedName;
        sortedMap[MVFormatter<TCompressor>.Array_Data_Key] = (object) vec;
        this.ObjectIDToWorkspaceObject[currentObjectID] = (object) sortedMap;
        for (int lowerBound = arr.GetLowerBound(0); lowerBound <= arr.GetUpperBound(0); ++lowerBound)
          this.AddMember("", arr.GetValue(lowerBound), currentLocation);
      }

      private void ConvertArrayList(ArrayList arr, long currentObjectID)
      {
        MVFormatter<TCompressor>.Vector vec = new MVFormatter<TCompressor>.Vector();
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation = (MVFormatter<TCompressor>.WriteHandler.GraphLocation) new MVFormatter<TCompressor>.WriteHandler.VecLocation((object) arr, vec);
        this.ObjectIDToWorkspaceObject[currentObjectID] = (object) vec;
        for (int index = 0; index < arr.Count; ++index)
          this.AddMember("", arr[index], currentLocation);
      }

      private void ConvertDictionary(IDictionary dict, long currentObjectID)
      {
        MVFormatter<TCompressor>.SortedMap map = new MVFormatter<TCompressor>.SortedMap(dict.Count);
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation = (MVFormatter<TCompressor>.WriteHandler.GraphLocation) new MVFormatter<TCompressor>.WriteHandler.MapLocation((object) dict, map);
        this.ObjectIDToWorkspaceObject[currentObjectID] = (object) map;
        foreach (DictionaryEntry dictionaryEntry in dict)
          this.AddMember((string) dictionaryEntry.Key, dictionaryEntry.Value, currentLocation);
      }

      private ISerializationSurrogate GetSurrogate(Type objectType)
      {
        ISerializationSurrogate surrogate;
        if (!this.TypeToSurrogate.TryGetValue(objectType, out surrogate))
        {
          surrogate = this.Formatter.SurrogateSelector == null ? (ISerializationSurrogate) null : this.Formatter.SurrogateSelector.GetSurrogate(objectType, this.Formatter.Context, out ISurrogateSelector _);
          this.TypeToSurrogate[objectType] = surrogate;
        }
        return surrogate;
      }

      private void ConvertObject(object obj, long currentObjectID, Type objectType)
      {
        ISerializationSurrogate surrogate = this.GetSurrogate(objectType);
        SerializationInfo info = new SerializationInfo(objectType, (IFormatterConverter) MVFormatter<TCompressor>.Converter);
        if (surrogate == null)
          VersionableObjectSupport.GetObjectData(obj, info, this.Formatter.Context);
        else
          surrogate.GetObjectData(obj, info, this.Formatter.Context);
        MVFormatter<TCompressor>.SortedMap map = new MVFormatter<TCompressor>.SortedMap(info.MemberCount);
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation = (MVFormatter<TCompressor>.WriteHandler.GraphLocation) new MVFormatter<TCompressor>.WriteHandler.MapLocation(obj, map);
        this.ObjectIDToWorkspaceObject[currentObjectID] = (object) map;
        map.DotType = obj is ISerializable ? this.GetContainedType(info) : objectType;
        foreach (SerializationEntry serializationEntry in info)
          this.AddMember(serializationEntry.Name, serializationEntry.Value, currentLocation);
      }

      private object ConvertToMapsAndLists(object graph, IDictionary objectsToSkip)
      {
        Replacement.SkipsToReplacements(objectsToSkip, this.Formatter.Context);
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
          long key = this.ObjectScheduler.Schedule(graph);
          this.DoConversions(graph);
          this.DoFixups();
          return this.ObjectIDToWorkspaceObject[key];
        }
        finally
        {
          Thread.CurrentThread.CurrentCulture = currentCulture;
          this.Formatter.ResetContext();
        }
      }

      private void DoConversions(object graph)
      {
        object next;
        long ID;
        while ((next = this.ObjectScheduler.GetNext(out ID)) != null)
        {
          try
          {
            Type type = next.GetType();
            if (type.IsArray)
              this.ConvertArray((Array) next, ID);
            else if (next is ArrayList)
              this.ConvertArrayList((ArrayList) next, ID);
            else if (type == MVFormatter<TCompressor>.MapDictionary_Type)
              this.ConvertDictionary((IDictionary) next, ID);
            else if (type != MVFormatter<TCompressor>.String_Type)
              this.ConvertObject(next, ID, type);
          }
          catch (Exception ex)
          {
            throw new FormatterException(string.Format("Serialization failed at {0}:\r\n{1}", (object) this.GetPath(graph, next), (object) ex.Message));
          }
        }
      }

      private void DoFixups()
      {
        foreach (MVFormatter<TCompressor>.WriteHandler.ObjRef fixupRef in this.FixupRefs)
          fixupRef.Apply((IDictionary<long, object>) this.ObjectIDToWorkspaceObject);
      }

      private void AddObjectRef(
        object obj,
        string name,
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation)
      {
        this.AddFixup(obj, currentLocation.MakeRef(name, this.ObjectScheduler.Schedule(obj)));
      }

      private void AddFixup(object refTo, MVFormatter<TCompressor>.WriteHandler.ObjRef oref)
      {
        if (!this.ObjectToRef.ContainsKey(refTo))
          this.ObjectToRef[refTo] = oref;
        this.FixupRefs.Add(oref);
      }

      private bool IsEnum(Type t) => this.IsEnumCache.Get<Type>(t, t, (LazyCache<Type, bool>.CreateProc<bool, Type>) (type => type.IsEnum));

      private void AddMember(
        string memberName,
        object data,
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation)
      {
        if (data == null)
        {
          currentLocation.AddValue((object) null, memberName);
        }
        else
        {
          Type type = data.GetType();
          if (this.IsEnum(type))
          {
            this.AddObjectRef(data, memberName, currentLocation);
          }
          else
          {
            object obj;
            switch (Type.GetTypeCode(type))
            {
              case TypeCode.Object:
                if (type.IsArray)
                {
                  this.AddArray(data, memberName, currentLocation);
                  return;
                }
                if (type == MVFormatter<TCompressor>.TimeSpan_Type)
                {
                  currentLocation.AddValue((object) data.ToString(), memberName);
                  return;
                }
                data = VersionableObjectSupport.InterceptValue(data, this.Formatter.Context);
                if (data != null)
                  this.AddObjectRef(data, memberName, currentLocation);
                else
                  currentLocation.AddValue((object) null, memberName);
                return;
              case TypeCode.DBNull:
                obj = (object) null;
                break;
              case TypeCode.SByte:
                obj = (object) (int) (sbyte) data;
                break;
              case TypeCode.Int16:
                obj = (object) (int) (short) data;
                break;
              case TypeCode.UInt16:
                obj = (object) (int) (ushort) data;
                break;
              case TypeCode.UInt32:
                obj = (object) MVFormatter<TCompressor>.MakeBlob((object) (ulong) (uint) data, MVFormatter<TCompressor>.BlobType.UInt64);
                break;
              case TypeCode.Int64:
                obj = (object) MVFormatter<TCompressor>.MakeBlob(data, MVFormatter<TCompressor>.BlobType.Int64);
                break;
              case TypeCode.UInt64:
                obj = (object) MVFormatter<TCompressor>.MakeBlob(data, MVFormatter<TCompressor>.BlobType.UInt64);
                break;
              case TypeCode.Single:
                obj = (object) (double) (float) data;
                break;
              case TypeCode.Decimal:
                obj = (object) MVFormatter<TCompressor>.MakeBlob(data, MVFormatter<TCompressor>.BlobType.Decimal);
                break;
              case TypeCode.DateTime:
                obj = (object) ((DateTime) data).ToString("MM/dd/yyyy HH:mm:ss.ffffff");
                break;
              default:
                obj = data;
                break;
            }
            currentLocation.AddValue(obj, memberName);
          }
        }
      }

      private void AddArray(
        object obj,
        string name,
        MVFormatter<TCompressor>.WriteHandler.GraphLocation currentLocation)
      {
        Array array = (Array) obj;
        if (array.Rank != 1)
          throw new FormatterException("Arrays with a rank greater than 1 are not allowed.");
        if (array.GetType().GetElementType() == MVFormatter<TCompressor>.Byte_Type)
          currentLocation.AddValue((object) MVFormatter<TCompressor>.MakeBlob((object) array, MVFormatter<TCompressor>.BlobType.ByteArray), name);
        else
          this.AddObjectRef(obj, name, currentLocation);
      }

      private class ObjectQueue
      {
        private Queue ToVisit = new Queue();
        private Dictionary<object, long> Seen = new Dictionary<object, long>((IEqualityComparer<object>) RefEqualComparer.Comparer);
        private long CurrentID = 0;

        public long Schedule(object obj)
        {
          long num;
          if (this.Seen.TryGetValue(obj, out num))
            return num;
          this.Seen[obj] = this.CurrentID;
          this.ToVisit.Enqueue(obj);
          return this.CurrentID++;
        }

        public object GetNext(out long ID)
        {
          if (this.ToVisit.Count == 0)
          {
            ID = 0L;
            return (object) null;
          }
          object key = this.ToVisit.Dequeue();
          ID = this.Seen[key];
          return key;
        }
      }

      private abstract class ObjRef
      {
        private long RefTo;
        public object OriginalFrom;

        protected ObjRef(long refTo, object originalFrom)
        {
          this.RefTo = refTo;
          this.OriginalFrom = originalFrom;
        }

        public abstract void Apply(
          IDictionary<long, object> objectIDToWorkspaceObject);

        protected object Resolve(
          IDictionary<long, object> objectIDToWorkspaceObject)
        {
          object obj;
          if (!objectIDToWorkspaceObject.TryGetValue(this.RefTo, out obj))
            throw new FormatterException("Internal error: an object to be fixed up was not in the new object table.");
          return obj;
        }

        public abstract string Key { get; }
      }

      private class MapRef : MVFormatter<TCompressor>.WriteHandler.ObjRef
      {
        private MVFormatter<TCompressor>.SortedMap From;
        private string RefName;

        public MapRef(
          object originalFrom,
          MVFormatter<TCompressor>.SortedMap from,
          string refName,
          long refTo)
          : base(refTo, originalFrom)
        {
          this.From = from;
          this.RefName = refName;
        }

        public override void Apply(
          IDictionary<long, object> objectIDToWorkspaceObject)
        {
          this.From[this.RefName] = this.Resolve(objectIDToWorkspaceObject);
        }

        public override string Key => this.RefName;
      }

      private class VecRef : MVFormatter<TCompressor>.WriteHandler.ObjRef
      {
        private MVFormatter<TCompressor>.Vector From;
        private int Index;

        public VecRef(
          object originalFrom,
          MVFormatter<TCompressor>.Vector from,
          int index,
          long refTo)
          : base(refTo, originalFrom)
        {
          this.From = from;
          this.Index = index;
        }

        public override void Apply(
          IDictionary<long, object> objectIDToWorkspaceObject)
        {
          this.From[this.Index] = this.Resolve(objectIDToWorkspaceObject);
        }

        public override string Key => Convert.ToString(this.Index);
      }

      private abstract class GraphLocation
      {
        protected object ComesFrom;

        protected GraphLocation(object comesFrom) => this.ComesFrom = comesFrom;

        public abstract void AddValue(object value, string memberName);

        public abstract MVFormatter<TCompressor>.WriteHandler.ObjRef MakeRef(
          string refName,
          long refTo);
      }

      private class MapLocation : MVFormatter<TCompressor>.WriteHandler.GraphLocation
      {
        private MVFormatter<TCompressor>.SortedMap Map;

        public MapLocation(object comesFrom, MVFormatter<TCompressor>.SortedMap map)
          : base(comesFrom)
        {
          this.Map = map;
        }

        public override void AddValue(object value, string memberName) => this.Map[memberName] = value;

        public override MVFormatter<TCompressor>.WriteHandler.ObjRef MakeRef(
          string refName,
          long refTo)
        {
          return (MVFormatter<TCompressor>.WriteHandler.ObjRef) new MVFormatter<TCompressor>.WriteHandler.MapRef(this.ComesFrom, this.Map, refName, refTo);
        }
      }

      private class VecLocation : MVFormatter<TCompressor>.WriteHandler.GraphLocation
      {
        private MVFormatter<TCompressor>.Vector Vec;

        public VecLocation(object comesFrom, MVFormatter<TCompressor>.Vector vec)
          : base(comesFrom)
        {
          this.Vec = vec;
        }

        public override void AddValue(object value, string memberName) => this.Vec.Add(value);

        public override MVFormatter<TCompressor>.WriteHandler.ObjRef MakeRef(
          string refName,
          long refTo)
        {
          this.Vec.Add((object) null);
          return (MVFormatter<TCompressor>.WriteHandler.ObjRef) new MVFormatter<TCompressor>.WriteHandler.VecRef(this.ComesFrom, this.Vec, this.Vec.Count - 1, refTo);
        }
      }

      private class MapListWriter
      {
        private BinaryWriter OutputWriter;
        private Dictionary<string, int> StringTable = new Dictionary<string, int>();
        private Dictionary<object, int> References = new Dictionary<object, int>((IEqualityComparer<object>) RefEqualComparer.Comparer);
        private int CurrentObjectIDDuringWrite = 0;
        private MVFormatter<TCompressor>.WriteHandler WriteHandler;
        private WriteMetaKeyHandler MetaKeyWriter;

        public static void Write(
          object mapListRoot,
          BinaryWriter output,
          MVFormatter<TCompressor>.WriteHandler writeHandler)
        {
          new MVFormatter<TCompressor>.WriteHandler.MapListWriter(output, writeHandler).Write(mapListRoot);
        }

        private MapListWriter(
          BinaryWriter outputWriter,
          MVFormatter<TCompressor>.WriteHandler writeHandler)
        {
          this.OutputWriter = outputWriter;
          this.WriteHandler = writeHandler;
          this.MetaKeyWriter = new WriteMetaKeyHandler(this.WriteMetaKey);
        }

        private void WriteUint(int v) => this.WriteUint((uint) v);

        private void WriteUint(uint v)
        {
          if (v < 128U)
          {
            this.OutputWriter.Write((byte) v);
          }
          else
          {
            uint num = v >> 7;
            if (num < 128U)
            {
              this.OutputWriter.Write((byte) (num + 128U));
            }
            else
            {
              this.WriteUintRec(num >> 7);
              this.OutputWriter.Write((byte) (((int) num & (int) sbyte.MaxValue) + 128));
            }
            this.OutputWriter.Write((byte) (v & (uint) sbyte.MaxValue));
          }
        }

        private void WriteUintRec(uint v)
        {
          if (v < 128U)
          {
            this.OutputWriter.Write((byte) (v + 128U));
          }
          else
          {
            this.WriteUintRec(v >> 7);
            this.OutputWriter.Write((byte) (((int) v & (int) sbyte.MaxValue) + 128));
          }
        }

        private void WriteMetaKey(string key, object value)
        {
          this.Write((object) key);
          this.Write(value is Type ? (object) this.WriteHandler.GetObjectTypeName((Type) value) : value);
        }

        private void Write(object val)
        {
          if (val == null)
          {
            this.OutputWriter.Write(' ');
          }
          else
          {
            Type type = val.GetType();
            if (type == MVFormatter<TCompressor>.Bool_Type)
              this.OutputWriter.Write((bool) val ? 't' : 'f');
            else if (type == MVFormatter<TCompressor>.Byte_Type)
            {
              this.OutputWriter.Write('c');
              this.OutputWriter.Write((byte) val);
            }
            else if (type == MVFormatter<TCompressor>.Char_Type)
            {
              this.OutputWriter.Write('u');
              this.OutputWriter.Write((char) val);
            }
            else if (type == MVFormatter<TCompressor>.Int_Type)
            {
              int num = (int) val;
              bool flag = num >= 0;
              this.OutputWriter.Write(flag ? '+' : '-');
              this.WriteUint(flag ? num : -num);
            }
            else if (type == MVFormatter<TCompressor>.Double_Type)
            {
              this.OutputWriter.Write('d');
              this.OutputWriter.Write((double) val);
            }
            else if (type == MVFormatter<TCompressor>.Byte_Array_Type)
            {
              byte[] buffer = (byte[]) val;
              this.OutputWriter.Write('b');
              this.WriteUint(buffer.Length);
              this.OutputWriter.Write(buffer);
            }
            else if (type == MVFormatter<TCompressor>.String_Type)
            {
              int v;
              if (MVFormatter<TCompressor>.Commonize_Strings && this.StringTable.TryGetValue((string) val, out v))
              {
                this.OutputWriter.Write('=');
                this.WriteUint(v);
              }
              else
              {
                string str = (string) val;
                int num = this.CurrentObjectIDDuringWrite++;
                this.StringTable[str] = num;
                this.OutputWriter.Write('"');
                byte[] bytes = Encoding.UTF8.GetBytes(str);
                this.WriteUint(bytes.Length);
                this.OutputWriter.Write(bytes);
              }
            }
            else
            {
              int v;
              if (this.References.TryGetValue(val, out v))
              {
                this.OutputWriter.Write('=');
                this.WriteUint(v);
              }
              else
              {
                int num1 = this.CurrentObjectIDDuringWrite++;
                this.References[val] = num1;
                if (type == MVFormatter<TCompressor>.SortedMap_Type)
                {
                  MVFormatter<TCompressor>.SortedMap sortedMap = (MVFormatter<TCompressor>.SortedMap) val;
                  bool flag = sortedMap.DotType == null || sortedMap.DotType == MVFormatter<TCompressor>.MapDictionary_Type;
                  int num2 = flag ? 0 : 1 + MetaKeyAttribute.GetMetaKeyCount(sortedMap.DotType);
                  this.OutputWriter.Write('m');
                  this.WriteUint(sortedMap.Count + num2);
                  if (!flag)
                  {
                    this.Write((object) MVFormatter<TCompressor>.Class_Name_Key);
                    this.Write((object) this.WriteHandler.GetObjectTypeName(sortedMap.DotType));
                    if (num2 > 1)
                      MetaKeyAttribute.WriteOutMetaKeys(this.MetaKeyWriter, sortedMap.DotType);
                  }
                  int count = sortedMap.Count;
                  for (int index = 0; index < count; ++index)
                  {
                    string val1 = sortedMap.Keys[index];
                    if (val1.Length > 0 && val1[0] == '.')
                      val1 = '.'.ToString() + val1;
                    this.Write((object) val1);
                    this.Write(sortedMap.Values[index]);
                  }
                }
                else
                {
                  if (type != MVFormatter<TCompressor>.Vector_Type)
                    throw new FormatterException(string.Format("Unacceptable type in the data being streamed: {0}", (object) type.FullName));
                  MVFormatter<TCompressor>.Vector vector = (MVFormatter<TCompressor>.Vector) val;
                  this.OutputWriter.Write('v');
                  int count = vector.Count;
                  this.WriteUint(count);
                  for (int index = 0; index < count; ++index)
                    this.Write(vector[index]);
                }
              }
            }
          }
        }
      }
    }
  }
}
