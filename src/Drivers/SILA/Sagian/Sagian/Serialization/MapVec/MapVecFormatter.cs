

using Sagian.DataStructures;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;

namespace Sagian.Serialization.MapVec
{
    [Tested(true)]
    public class MapVecFormatter : IFormatter
    {
        private Hashtable TypeNameToType = new Hashtable();
        private Hashtable TypeToTypeName = new Hashtable();
        private static readonly FormatterConverter Converter = new FormatterConverter();
        private static readonly Type ArrayList_Type = typeof(ArrayList);
        private static readonly Type Vector_Type = typeof(MapVecFormatter.Vector);
        private static readonly Type Array_Type = typeof(Array);
        private static readonly Type String_Type = typeof(string);
        private static readonly Type Byte_Type = typeof(byte);
        private static readonly Type SByte_Type = typeof(sbyte);
        private static readonly Type Decimal_Type = typeof(Decimal);
        private static readonly Type DBNull_Type = typeof(DBNull);
        private static readonly Type DateTime_Type = typeof(DateTime);
        private static readonly Type TimeSpan_Type = typeof(TimeSpan);
        private static readonly Type Bool_Type = typeof(bool);
        private static readonly Type Int_Type = typeof(int);
        private static readonly Type Int64_Type = typeof(long);
        private static readonly Type Int16_Type = typeof(short);
        private static readonly Type Single_Type = typeof(float);
        private static readonly Type Double_Type = typeof(double);
        private static readonly Type Byte_Array_Type = typeof(byte[]);
        private static readonly Type SortedMap_Type = typeof(MapVecFormatter.SortedMap);
        private static readonly Type SerializationInfo_Type = typeof(SerializationInfo);
        private static readonly Type Char_Type = typeof(char);
        private static readonly Type UInt16_Type = typeof(ushort);
        private static readonly Type UInt32_Type = typeof(uint);
        private static readonly Type UInt64_Type = typeof(ulong);
        private static readonly Type MapDictionary_Type = typeof(MapVecFormatter.MapDictionary);
        private static readonly string Class_Name_Key = ".Type";
        private static readonly string Array_Type_Name = "TypedArray";
        private static readonly string Array_Type_Key = "ArrayType";
        private static readonly string Array_Data_Key = "ArrayData";
        private static readonly string Current_Format_String = "SWS1";
        private static readonly int Compression_Level = 3;
        private static readonly bool Commonize_Strings = true;
        private SerializationBinder _Binder;
        private StreamingContext _Context;
        private ISurrogateSelector _SurrogateSelector;
        [ThreadStatic]
        private static MapVecFormatter _Formatter;

        private static object ReadBlob(object value)
        {
            byte[] buffer = (byte[])value;
            BinaryReader binaryReader = new BinaryReader((Stream)new MemoryStream(buffer));
            switch (binaryReader.ReadInt32())
            {
                case 0:
                    return (object)binaryReader.ReadBytes(buffer.Length - 4);
                case 1:
                    return (object)binaryReader.ReadUInt64();
                case 2:
                    return (object)binaryReader.ReadInt64();
                default:
                    throw new FormatterException("Illegal blob-type data found.");
            }
        }

        private static byte[] MakeBlob(object value, MapVecFormatter.BlobType type)
        {
            MemoryStream output = new MemoryStream();
            BinaryWriter binaryWriter = new BinaryWriter((Stream)output);
            binaryWriter.Write((int)type);
            switch (type)
            {
                case MapVecFormatter.BlobType.ByteArray:
                    binaryWriter.Write((byte[])value);
                    break;
                case MapVecFormatter.BlobType.UInt64:
                    binaryWriter.Write((ulong)value);
                    break;
                case MapVecFormatter.BlobType.Int64:
                    binaryWriter.Write((long)value);
                    break;
                default:
                    throw new FormatterException("Attempt made to write unknown blob type.");
            }
            return output.ToArray();
        }

        public SerializationBinder Binder
        {
            get => this._Binder;
            set => this._Binder = value;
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

        public MapVecFormatter()
        {
            this.ResetContext();
            this.TypeNameToType[(object)MapVecFormatter.Array_Type_Name] = (object)MapVecFormatter.Array_Type;
        }

        private void ResetContext()
        {
            VersioningBinder binder;
            VersioningSelector vs;
            FormatterSetup.BuildContextBinderAndSelector(out this._Context, out binder, out vs);
            vs.ForAllTypes = false;
            this.SurrogateSelector = (ISurrogateSelector)vs;
            this.Binder = (SerializationBinder)binder;
        }

        [Obsolete("MapVecFormatter always uses fully qualified type names; call the parameterless constructor.")]
        public MapVecFormatter(bool useFullyQualifiedTypeNames)
          : this()
        {
        }

        public static IDictionary MakeMapCompatibleDictionary() => (IDictionary)new MapVecFormatter.MapDictionary(5);

        public static MapVecFormatter Formatter
        {
            get
            {
                if (MapVecFormatter._Formatter == null)
                    MapVecFormatter._Formatter = new MapVecFormatter();
                return MapVecFormatter._Formatter;
            }
        }

        public static object MakeDeepCopy(object from) => from == null ? (object)null : MapVecFormatter.ReadHandler.DeserializeFromGraph(MapVecFormatter.Formatter, MapVecFormatter.WriteHandler.ConvertToMapsAndLists(MapVecFormatter.Formatter, from, (IDictionary)new ListDictionary()));

        public static object MakeDeepCopy(object from, params object[] skips)
        {
            if (from == null)
                return (object)null;
            Hashtable objectsToSkip = new Hashtable();
            foreach (object skip in skips)
                objectsToSkip[skip] = (object)objectsToSkip;
            return MapVecFormatter.ReadHandler.DeserializeFromGraph(MapVecFormatter.Formatter, MapVecFormatter.WriteHandler.ConvertToMapsAndLists(MapVecFormatter.Formatter, from, (IDictionary)objectsToSkip));
        }

        private static void AddClips(StreamingContext context, object[] clippings)
        {
            int num = 0;
            foreach (object clipping in clippings)
            {
                string restoreKey = num++.ToString();
                ClipAndRestore.AddClip(context, clipping, restoreKey);
            }
        }

        private static void AddRestores(StreamingContext context, object[] clippings)
        {
            int num = 0;
            foreach (object clipping in clippings)
            {
                string restoreKey = num++.ToString();
                ClipAndRestore.AddRestore(context, restoreKey, clipping);
            }
        }

        public static object MakeDeepCopyWithRestores(object from, params object[] clippings)
        {
            if (from == null)
                return (object)null;
            MapVecFormatter.AddClips(MapVecFormatter.Formatter.Context, clippings);
            object mapsAndLists = MapVecFormatter.WriteHandler.ConvertToMapsAndLists(MapVecFormatter.Formatter, from, (IDictionary)null);
            MapVecFormatter.AddRestores(MapVecFormatter.Formatter.Context, clippings);
            return MapVecFormatter.ReadHandler.DeserializeFromGraph(MapVecFormatter.Formatter, mapsAndLists);
        }

        public static bool StreamedItemsMatch(object x, object y)
        {
            MapVecFormatter formatter = MapVecFormatter.Formatter;
            MemoryStream memoryStream1 = new MemoryStream();
            formatter.Serialize((Stream)memoryStream1, x);
            MemoryStream memoryStream2 = new MemoryStream();
            formatter.Serialize((Stream)memoryStream2, y);
            return Streaming.ContainSameData((Stream)memoryStream1, (Stream)memoryStream2);
        }

        public static void ReleaseFileLock(FileStream fs) => fs.Unlock(0L, (long)uint.MaxValue);

        public static bool GetFileLock(FileStream fs)
        {
            bool fileLock = false;
            for (int index = 0; index < 1000; ++index)
            {
                try
                {
                    fs.Lock(0L, (long)uint.MaxValue);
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

        public object Deserialize(string file)
        {
            using (MapVecFormatter.LockedFileStream fromStream = new MapVecFormatter.LockedFileStream(file))
                return this.Deserialize((Stream)fromStream);
        }

        public object Deserialize(Stream fromStream) => MapVecFormatter.ReadHandler.Deserialize(this, fromStream);

        public object DeserializeFromGraph(object graph) => MapVecFormatter.ReadHandler.DeserializeFromGraph(this, graph);

        public object DeserializeMapsAndVecs(string file)
        {
            using (MapVecFormatter.LockedFileStream lockedFileStream = new MapVecFormatter.LockedFileStream(file))
                return this.DeserializeMapsAndVecs((Stream)lockedFileStream);
        }

        public object DeserializeMapsAndVecs(Stream stream) => MapVecFormatter.ReadHandler.DeserializeMapsAndLists(MapVecFormatter.Formatter, stream);

        public void Serialize(Stream serializationStream, object graph, IDictionary objectsToSkip) => MapVecFormatter.WriteHandler.Serialize(this, serializationStream, graph, objectsToSkip);

        public void Serialize(Stream serializationStream, object graph) => MapVecFormatter.WriteHandler.Serialize(this, serializationStream, graph, (IDictionary)null);

        public void Serialize(string file, object graph, IDictionary objectsToSkip) => MapVecFormatter.WriteHandler.Serialize(this, file, graph, objectsToSkip);

        public void Serialize(string file, object graph) => MapVecFormatter.WriteHandler.Serialize(this, file, graph, (IDictionary)null);

        public object SerializeToGraph(object graph, IDictionary objectsToSkip) => MapVecFormatter.WriteHandler.ConvertToMapsAndLists(this, graph, objectsToSkip);

        private class TypedArray
        {
            public static readonly Type Type = typeof(MapVecFormatter.TypedArray);
        }

        private interface IMapVec
        {
            object NewObject { get; set; }
        }

        private interface IReadingMap : IDictionary, ICollection, IEnumerable, MapVecFormatter.IMapVec
        {
            Type DotType(MapVecFormatter formatter);

            object GetKey(int index);

            object GetValue(int index);
        }

        private class SortedMap :
          SortedList,
          MapVecFormatter.IReadingMap,
          IDictionary,
          ICollection,
          IEnumerable,
          MapVecFormatter.IMapVec
        {
            private static readonly MapVecFormatter.SortedMap.WorkspaceKeyComparer Sorter = new MapVecFormatter.SortedMap.WorkspaceKeyComparer();
            private Type _DotType = (Type)null;
            private object _NewObject;

            public SortedMap()
              : base((IComparer)MapVecFormatter.SortedMap.Sorter)
            {
            }

            public SortedMap(int len)
              : base((IComparer)MapVecFormatter.SortedMap.Sorter, len)
            {
            }

            public Type DotType
            {
                get => this._DotType;
                set => this._DotType = value;
            }

            //Type MapVecFormatter.IReadingMap.Sagian.Serialization.MapVec.MapVecFormatter IReadingMap.DotType(
            //  MapVecFormatter formatter)
            //{
            //  return this._DotType;
            //}


            Type IReadingMap.DotType(MapVecFormatter formatter)
            {
                return this._DotType;
            }


            public object NewObject
            {
                get => this._NewObject;
                set => this._NewObject = value;
            }

            public object GetValue(int index) => this.GetByIndex(index);

            public MapVecFormatter.MapDictionary ToMapDictionary()
            {
                MapVecFormatter.MapDictionary mapDictionary = new MapVecFormatter.MapDictionary(this.Count);
                for (int index = 0; index < this.Count; ++index)
                    mapDictionary.AddUnique((string)this.GetKey(index), this.GetValue(index));
                return mapDictionary;
            }



            private class WorkspaceKeyComparer : IComparer
            {
                public int Compare(object x, object y) => string.CompareOrdinal((string)x, (string)y);
            }
        }

        public class ArrayListDictionary : IDictionary, ICollection, IEnumerable
        {
            private ArrayList KeysAndValues;

            public ArrayListDictionary(int count) => this.KeysAndValues = new ArrayList(count * 2);

            public object GetValue(int index) => this.KeysAndValues[index * 2 + 1];

            public object GetKey(int index) => this.KeysAndValues[index * 2];

            public bool IsReadOnly => false;

            public IDictionaryEnumerator GetEnumerator() => (IDictionaryEnumerator)new MapVecFormatter.ArrayListDictionary.Enumer(this.KeysAndValues);

            private int IndexOf(object key)
            {
                for (int index = 0; index < this.KeysAndValues.Count; index += 2)
                {
                    if (string.Compare((string)this.KeysAndValues[index], (string)key, true) == 0)
                        return index;
                }
                return -1;
            }

            public object this[object key]
            {
                get
                {
                    int num = this.IndexOf(key);
                    return num == -1 ? (object)null : this.KeysAndValues[num + 1];
                }
                set
                {
                    int num = this.IndexOf(key);
                    if (num == -1)
                        this.Add(key, value);
                    else
                        this.KeysAndValues[num + 1] = value;
                }
            }

            public void Remove(object key)
            {
                int index = this.IndexOf(key);
                if (index == -1)
                    return;
                this.KeysAndValues.RemoveRange(index, 2);
            }

            public bool Contains(object key) => this.IndexOf(key) != -1;

            public void Clear() => this.KeysAndValues.Clear();

            public ICollection Values
            {
                get
                {
                    ArrayList values = new ArrayList();
                    for (int index = 0; index < this.KeysAndValues.Count; index += 2)
                        values.Add(this.KeysAndValues[index + 1]);
                    return (ICollection)values;
                }
            }

            public void Add(object key, object value)
            {
                this.KeysAndValues.Add(key);
                this.KeysAndValues.Add(value);
            }

            public ICollection Keys
            {
                get
                {
                    ArrayList keys = new ArrayList();
                    for (int index = 0; index < this.KeysAndValues.Count; index += 2)
                        keys.Add(this.KeysAndValues[index]);
                    return (ICollection)keys;
                }
            }

            public bool IsFixedSize => false;

            public bool IsSynchronized => false;

            public int Count => this.KeysAndValues.Count / 2;

            public void CopyTo(Array array, int index) => throw new NotImplementedException();

            public object SyncRoot => (object)this;

            IEnumerator IEnumerable.GetEnumerator() => (IEnumerator)this.GetEnumerator();

            private class Enumer : IDictionaryEnumerator, IEnumerator
            {
                private int Cur = -2;
                private ArrayList Pairs;

                public Enumer(ArrayList pairs) => this.Pairs = pairs;

                public object Key => this.Pairs[this.Cur];

                public object Value => this.Pairs[this.Cur + 1];

                public DictionaryEntry Entry => new DictionaryEntry(this.Key, this.Value);

                public void Reset() => this.Cur = -2;

                object IEnumerator.Current => (object)this.Entry;

                public bool MoveNext()
                {
                    this.Cur += 2;
                    return this.Cur < this.Pairs.Count;
                }
            }
        }

        [Serializable]
        public class MapDictionary :
          MapVecFormatter.ArrayListDictionary,
          MapVecFormatter.IReadingMap,
          IDictionary,
          ICollection,
          IEnumerable,
          MapVecFormatter.IMapVec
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

            public void AddUnique(string key, object value) => this.Add((object)key, value);

            public object NewObject
            {
                get => this._NewObject;
                set => this._NewObject = value;
            }

            public Type DotType(MapVecFormatter formatter) => this._RawDotType == null ? (Type)null : MapVecFormatter.ReadHandler.GetWorkspaceObjectType(formatter, this._RawDotType);
        }

        public class Vector : MapVecFormatter.IMapVec, IList, ICollection, IEnumerable
        {
            private ArrayList InnerList;
            private bool Visited;

            public object NewObject
            {
                get => !this.Visited ? (object)null : (object)this.InnerList;
                set => this.Visited = true;
            }

            public Vector()
              : this(5)
            {
            }

            public Vector(int size) => this.InnerList = new ArrayList();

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
        }

        private class ZLib
        {
            private const int Z_STREAM_END = 1;
            private const int Z_FINISH = 4;
            private const int Z_NO_FLUSH = 0;
            private const string Zlib_Version_String = "1.2.3";

            [DllImport("zlib1.dll")]
            private static extern int inflateInit_(
              [In, Out] ref MapVecFormatter.ZLib.ZStreamRec strm,
              [MarshalAs(UnmanagedType.LPStr)] string version,
              int stream_size);

            [DllImport("zlib1.dll")]
            private static extern int deflateInit_(
              [In, Out] ref MapVecFormatter.ZLib.ZStreamRec strm,
              int level,
              [MarshalAs(UnmanagedType.LPStr)] string version,
              int stream_size);

            [DllImport("zlib1.dll")]
            private static extern int inflate([In, Out] ref MapVecFormatter.ZLib.ZStreamRec strm, int flush);

            [DllImport("zlib1.dll")]
            private static extern int deflate([In, Out] ref MapVecFormatter.ZLib.ZStreamRec strm, int flush);

            [DllImport("zlib1.dll")]
            private static extern int deflateEnd([In, Out] ref MapVecFormatter.ZLib.ZStreamRec strm);

            [DllImport("zlib1.dll")]
            private static extern int inflateEnd([In, Out] ref MapVecFormatter.ZLib.ZStreamRec strm);

            private static int RCCheck(int result) => result >= 0 ? result : throw new Exception(string.Format("ZLib failed with code {0}!", (object)result));

            public static MemoryStream CompressData(
              byte[] uncompressedData,
              int uncompressedDataLength,
              int compression_Level)
            {
                if (uncompressedDataLength > uncompressedData.Length)
                    throw new IndexOutOfRangeException("Error in ZLib.CompressData: uncompressedDataLength too large.");
                if (uncompressedDataLength == 0)
                    return new MemoryStream();
                MemoryStream memoryStream = new MemoryStream(Math.Min(uncompressedDataLength, 4000));
                GCHandle gcHandle1 = GCHandle.Alloc((object)uncompressedData, GCHandleType.Pinned);
                try
                {
                    MapVecFormatter.ZLib.ZStreamRec strm = new MapVecFormatter.ZLib.ZStreamRec();
                    strm.next_in = Marshal.UnsafeAddrOfPinnedArrayElement((Array)uncompressedData, 0);
                    strm.avail_in = uncompressedDataLength;
                    MapVecFormatter.ZLib.RCCheck(MapVecFormatter.ZLib.deflateInit_(ref strm, compression_Level, "1.2.3", Marshal.SizeOf(typeof(MapVecFormatter.ZLib.ZStreamRec))));
                    try
                    {
                        while (true)
                        {
                            memoryStream.SetLength((long)memoryStream.Capacity);
                            GCHandle gcHandle2 = GCHandle.Alloc((object)memoryStream.GetBuffer(), GCHandleType.Pinned);
                            try
                            {
                                strm.next_out = Marshal.UnsafeAddrOfPinnedArrayElement((Array)memoryStream.GetBuffer(), (int)memoryStream.Position);
                                strm.avail_out = (int)(memoryStream.Length - memoryStream.Position);
                                bool flag = 1 == MapVecFormatter.ZLib.RCCheck(MapVecFormatter.ZLib.deflate(ref strm, strm.avail_in == 0 ? 4 : 0));
                                memoryStream.Position = strm.next_out.ToInt64() - Marshal.UnsafeAddrOfPinnedArrayElement((Array)memoryStream.GetBuffer(), 0).ToInt64();
                                if (flag)
                                {
                                    memoryStream.SetLength(memoryStream.Position);
                                    return memoryStream;
                                }
                                if (strm.avail_out == 0)
                                    memoryStream.Capacity *= 2;
                            }
                            finally
                            {
                                gcHandle2.Free();
                            }
                        }
                    }
                    finally
                    {
                        MapVecFormatter.ZLib.RCCheck(MapVecFormatter.ZLib.deflateEnd(ref strm));
                    }
                }
                finally
                {
                    gcHandle1.Free();
                }
            }

            public static MemoryStream UncompressData(BinaryReader br, int dataLength)
            {
                byte[] arr = br.ReadBytes(dataLength);
                if (arr.Length == 0)
                    return new MemoryStream();
                MemoryStream memoryStream = new MemoryStream(arr.Length);
                GCHandle gcHandle1 = GCHandle.Alloc((object)arr, GCHandleType.Pinned);
                try
                {
                    MapVecFormatter.ZLib.ZStreamRec strm = new MapVecFormatter.ZLib.ZStreamRec();
                    strm.next_in = Marshal.UnsafeAddrOfPinnedArrayElement((Array)arr, 0);
                    strm.avail_in = arr.Length;
                    MapVecFormatter.ZLib.RCCheck(MapVecFormatter.ZLib.inflateInit_(ref strm, "1.2.3", Marshal.SizeOf(typeof(MapVecFormatter.ZLib.ZStreamRec))));
                    try
                    {
                        while (true)
                        {
                            memoryStream.SetLength((long)memoryStream.Capacity);
                            GCHandle gcHandle2 = GCHandle.Alloc((object)memoryStream.GetBuffer(), GCHandleType.Pinned);
                            try
                            {
                                strm.next_out = Marshal.UnsafeAddrOfPinnedArrayElement((Array)memoryStream.GetBuffer(), (int)memoryStream.Position);
                                strm.avail_out = (int)(memoryStream.Length - memoryStream.Position);
                                bool flag = 1 == MapVecFormatter.ZLib.RCCheck(MapVecFormatter.ZLib.inflate(ref strm, 0));
                                memoryStream.Position = strm.next_out.ToInt64() - Marshal.UnsafeAddrOfPinnedArrayElement((Array)memoryStream.GetBuffer(), 0).ToInt64();
                                if (flag)
                                {
                                    memoryStream.SetLength(memoryStream.Position);
                                    return memoryStream;
                                }
                                if (strm.avail_out == 0)
                                    memoryStream.Capacity *= 2;
                            }
                            finally
                            {
                                gcHandle2.Free();
                            }
                        }
                    }
                    finally
                    {
                        MapVecFormatter.ZLib.RCCheck(MapVecFormatter.ZLib.inflateEnd(ref strm));
                    }
                }
                finally
                {
                    gcHandle1.Free();
                }
            }

            private struct ZStreamRec
            {
                public IntPtr next_in;
                public int avail_in;
                public int total_in;
                public IntPtr next_out;
                public int avail_out;
                public int total_out;
                public IntPtr msg;
                public int internalValue;
                public IntPtr zalloc;
                public IntPtr zfree;
                public IntPtr AppData;
                public int data_type;
                public int adler;
                public int reserved;
            }
        }

        private class LockedFileStream : FileStream
        {
            private bool hasLock;

            public LockedFileStream(string file)
              : base(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
            {
                if (!MapVecFormatter.GetFileLock((FileStream)this))
                {
                    base.Close();
                    throw new FormatterException(string.Format("Unable to obtain file lock on {0}.", (object)file));
                }
                this.hasLock = true;
            }

            public override void Close()
            {
                if (this.hasLock)
                {
                    this.hasLock = false;
                    MapVecFormatter.ReleaseFileLock((FileStream)this);
                }
                base.Close();
            }
        }

        private class ReadHandler
        {
            private MapVecFormatter Formatter;
            private ArrayList ObjectList;
            private ArrayList ValueTypeFixups;
            private ArrayList ObjectRefFixups;
            private bool HandleErrors;

            private ReadHandler(MapVecFormatter formatter)
            {
                this.Formatter = formatter;
                this.Init();
            }

            private void Init()
            {
                this.ObjectList = new ArrayList();
                this.ValueTypeFixups = new ArrayList();
                this.ObjectRefFixups = new ArrayList();
            }

            public static object Deserialize(MapVecFormatter formatter, Stream fromStream) => new MapVecFormatter.ReadHandler(formatter).Deserialize(fromStream);

            public static object DeserializeFromGraph(MapVecFormatter formatter, object graph) => new MapVecFormatter.ReadHandler(formatter).InternalDeserializeFromGraph(graph);

            public static object DeserializeMapsAndLists(MapVecFormatter formatter, Stream fromStream) => new MapVecFormatter.ReadHandler(formatter).DeserializeMapsAndLists(fromStream);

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
                if (str != MapVecFormatter.Current_Format_String)
                    throw new FormatException("Incorrect file format detected: " + str);
                return (int)reader.ReadUInt32();
            }

            private Stream ReadHeaderAndUncompress(Stream fromStream)
            {
                fromStream.Seek(0L, SeekOrigin.Begin);
                BinaryReader binaryReader = new BinaryReader((Stream)new NonClosingStreamAdapter(fromStream));
                MemoryStream memoryStream = MapVecFormatter.ZLib.UncompressData(binaryReader, this.ReadHeader(binaryReader));
                memoryStream.Seek(0L, SeekOrigin.Begin);
                return (Stream)memoryStream;
            }

            private object GetMapsAndListsFromUncompressedStream(Stream s)
            {
                Stream stream = (Stream)new NonClosingStreamAdapter(s);
                stream.Seek(0L, SeekOrigin.Begin);
                return MapVecFormatter.ReadHandler.MapListReader.Read(new BinaryReader(stream), stream, this.Formatter);
            }

            private object DeserializeMapsAndLists(Stream fromStream) => this.GetMapsAndListsFromUncompressedStream(this.ReadHeaderAndUncompress(fromStream));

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
                object obj1 = this.DeserializeInternal(fromRoot, MapVecFormatter.ReadHandler.LivesInInfo.Root, "", 0);
                object obj2 = this.CompleteValueTypes();
                if (obj2 != null)
                    obj1 = obj2;
                string str = "";
                try
                {
                    foreach (MapVecFormatter.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
                    {
                        if (!objectRecord.Delay && !(objectRecord.Obj is IObjectReference))
                        {
                            str = objectRecord.Path;
                            this.CompleteObject(objectRecord.Obj, objectRecord.Info);
                        }
                    }
                    foreach (MapVecFormatter.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
                    {
                        if (!objectRecord.Delay && objectRecord.Obj is IObjectReference)
                        {
                            str = objectRecord.Path;
                            this.CompleteObject(objectRecord.Obj, objectRecord.Info);
                            object realObject = (objectRecord.Obj as IObjectReference).GetRealObject(this.Formatter._Context);
                            ((MapVecFormatter.IMapVec)objectRecord.CameFrom).NewObject = realObject;
                        }
                    }
                    str = "Object Reference Fixups";
                    object obj3 = this.DoObjectRefFixups();
                    if (obj3 != null)
                        obj1 = obj3;
                    foreach (MapVecFormatter.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
                    {
                        if (objectRecord.Delay)
                        {
                            str = objectRecord.Path;
                            this.CompleteObject(objectRecord.Obj, objectRecord.Info);
                        }
                    }
                    foreach (MapVecFormatter.ReadHandler.ObjectRecord objectRecord in this.ObjectList)
                    {
                        if (objectRecord.Obj is IDeserializationCallback)
                        {
                            str = objectRecord.Path;
                            (objectRecord.Obj as IDeserializationCallback).OnDeserialization((object)null);
                        }
                    }
                    return obj1;
                }
                catch (Exception ex)
                {
                    throw new FormatterException(string.Format("Error at {0}: {1}", (object)str.TrimStart('.'), (object)ex.Message));
                }
            }

            private Type GetWorkspaceObjectType(object workspaceObject)
            {
                switch (workspaceObject)
                {
                    case MapVecFormatter.IReadingMap readingMap:
                        return readingMap.DotType(this.Formatter) ?? MapVecFormatter.MapDictionary_Type;
                    case MapVecFormatter.Vector _:
                        return MapVecFormatter.Vector_Type;
                    default:
                        throw new FormatException("An object that was not a map or vector was found in the workspace!");
                }
            }

            internal static Type GetWorkspaceObjectType(
              MapVecFormatter formatter,
              string fullyQualifiedName)
            {
                if (fullyQualifiedName == MapVecFormatter.Array_Type_Name)
                    return MapVecFormatter.TypedArray.Type;
                Type type = (Type)formatter.TypeNameToType[(object)fullyQualifiedName];
                if (type == null)
                {
                    int length = fullyQualifiedName.IndexOf(',');
                    if (length == -1)
                        throw new FormatterException("A bad .Net class name was found: " + fullyQualifiedName);
                    type = formatter.Binder.BindToType(fullyQualifiedName.Substring(length + 1).Trim(), fullyQualifiedName.Substring(0, length));
                    formatter.TypeNameToType[(object)fullyQualifiedName] = (object)type;
                }
                return type;
            }

            private static SerializationInfo DictToSInfo(object obj, IDictionary info)
            {
                SerializationInfo sinfo = new SerializationInfo(obj.GetType(), (IFormatterConverter)MapVecFormatter.Converter);
                foreach (DictionaryEntry dictionaryEntry in info)
                    sinfo.AddValue((string)dictionaryEntry.Key, dictionaryEntry.Value);
                return sinfo;
            }

            private void CompleteObject(object newObject, IDictionary info)
            {
                if (this.Formatter.SurrogateSelector == null)
                {
                    VersionableObjectSupport.Construct(newObject, info, this.Formatter.Context);
                }
                else
                {
                    ISurrogateSelector selector;
                    ISerializationSurrogate surrogate = this.Formatter.SurrogateSelector.GetSurrogate(newObject.GetType(), this.Formatter.Context, out selector);
                    if (surrogate == null)
                        VersionableObjectSupport.Construct(newObject, info, this.Formatter.Context);
                    else
                        surrogate.SetObjectData(newObject, MapVecFormatter.ReadHandler.DictToSInfo(newObject, info), this.Formatter.Context, selector);
                }
            }

            private static bool IsPrimitive(Type type) => type.IsPrimitive || type == MapVecFormatter.Decimal_Type || type == MapVecFormatter.String_Type || type == MapVecFormatter.DBNull_Type || type == MapVecFormatter.DateTime_Type;

            private string AppendToPath(string p1, string p2) => this.HandleErrors ? p1 + "." + p2 : "";

            private string AppendToPath(string p1, object p2) => this.HandleErrors ? this.AppendToPath(p1, p2.ToString()) : "";

            private string AppendToPath(string p1, int p2) => this.HandleErrors ? this.AppendToPath(p1, p2.ToString()) : "";

            private object DeserializeInternal(
              object toVisit,
              MapVecFormatter.ReadHandler.LivesInInfo livesIn,
              string fullPath,
              int depth)
            {
                ++depth;
                try
                {
                    object obj;
                    switch (toVisit)
                    {
                        case MapVecFormatter.IReadingMap map:
                            Type type = map.DotType(this.Formatter);
                            obj = type == null ? this.DeserializeDictionary(toVisit, map, fullPath, depth) : (type != MapVecFormatter.TypedArray.Type ? this.DeserializeObject(toVisit, livesIn, map, fullPath, depth) : this.DeserializeTypedArray(toVisit, map, fullPath, depth));
                            break;
                        case MapVecFormatter.Vector _:
                            obj = this.DeserializeList(toVisit, fullPath, depth);
                            break;
                        default:
                            throw new FormatterException("An object that was not a map or vector was found in the workspace!");
                    }
                    if (obj is IObjectReference)
                        this.ObjectRefFixups.Add((object)new MapVecFormatter.ReadHandler.ObjectRefFixup(livesIn, toVisit));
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

            private bool NeedsDelayedAssignment(object value) => value is MapVecFormatter.ReadHandler.ValueTypeFixup || value is IObjectReference;

            private object GetInterpretedValue(object value, out bool isObject, out bool changed)
            {
                switch (value)
                {
                    case MapVecFormatter.IMapVec _:
                        isObject = true;
                        changed = false;
                        break;
                    case byte[] _:
                        isObject = false;
                        value = MapVecFormatter.ReadBlob(value);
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
              MapVecFormatter.IReadingMap map,
              string path,
              int depth)
            {
                string str = (string)map[(object)MapVecFormatter.Array_Type_Key];
                int length = str.IndexOf(',');
                if (length == -1)
                    throw new FormatterException("A bad .Net class name was found: " + str);
                Type type = this.Formatter.Binder.BindToType(str.Substring(length + 1).Trim(), str.Substring(0, length));
                MapVecFormatter.Vector vector = (MapVecFormatter.Vector)map[(object)MapVecFormatter.Array_Data_Key];
                Array instance = Array.CreateInstance(type, vector.Count);
                ((MapVecFormatter.IMapVec)toVisit).NewObject = (object)instance;
                for (int index = 0; index < vector.Count; ++index)
                {
                    bool delayAssignment;
                    object obj = this.GetValue(vector[index], new MapVecFormatter.ReadHandler.LivesInInfo((object)instance, index), this.AppendToPath(path, index), depth, out delayAssignment, out bool _);
                    if (!delayAssignment)
                        instance.SetValue(obj, index);
                }
                return (object)instance;
            }

            private void GetNewObject(
              object toVisit,
              MapVecFormatter.ReadHandler.LivesInInfo livesIn,
              string fullPath,
              int depth,
              out object newObject,
              out Type newObjectType,
              out MapVecFormatter.ReadHandler.ObjectRecord objRecord,
              out IDictionary info)
            {
                newObjectType = this.GetWorkspaceObjectType(toVisit);
                info = toVisit as IDictionary;
                objRecord = (MapVecFormatter.ReadHandler.ObjectRecord)null;
                if (newObjectType.IsValueType)
                {
                    MapVecFormatter.ReadHandler.ValueTypeFixup valueTypeFixup = new MapVecFormatter.ReadHandler.ValueTypeFixup(info, livesIn, fullPath, depth, newObjectType);
                    this.ValueTypeFixups.Add((object)valueTypeFixup);
                    newObject = (object)valueTypeFixup;
                }
                else
                {
                    newObject = FormatterServices.GetUninitializedObject(newObjectType);
                    objRecord = new MapVecFormatter.ReadHandler.ObjectRecord(newObject, info, fullPath, toVisit);
                    this.ObjectList.Add((object)objRecord);
                }
              ((MapVecFormatter.IMapVec)toVisit).NewObject = newObject;
            }

            private object DeserializeObject(
              object toVisit,
              MapVecFormatter.ReadHandler.LivesInInfo livesIn,
              MapVecFormatter.IReadingMap map,
              string fullPath,
              int depth)
            {
                object newObject;
                Type newObjectType;
                MapVecFormatter.ReadHandler.ObjectRecord objRecord;
                IDictionary info;
                this.GetNewObject(toVisit, livesIn, fullPath, depth, out newObject, out newObjectType, out objRecord, out info);
                object livesIn1 = newObjectType == MapVecFormatter.MapDictionary_Type ? newObject : (object)info;
                ArrayList arrayList = new ArrayList();
                foreach (DictionaryEntry dictionaryEntry in (IDictionary)map)
                    arrayList.Add((object)dictionaryEntry);
                foreach (DictionaryEntry dictionaryEntry in arrayList)
                {
                    string key = (string)dictionaryEntry.Key;
                    bool delayAssignment;
                    bool changed;
                    object obj = this.GetValue(dictionaryEntry.Value, new MapVecFormatter.ReadHandler.LivesInInfo(livesIn1, key), this.AppendToPath(fullPath, key), depth, out delayAssignment, out changed);
                    if (delayAssignment)
                    {
                        if (obj is IObjectReference && objRecord != null)
                            objRecord.Delay = true;
                    }
                    else if (changed)
                        info[(object)key] = obj;
                }
                return newObject;
            }

            private object DeserializeDictionary(
              object toVisit,
              MapVecFormatter.IReadingMap map,
              string fullPath,
              int depth)
            {
                IDictionary livesIn = map is MapVecFormatter.MapDictionary ? (IDictionary)map : (IDictionary)((MapVecFormatter.SortedMap)map).ToMapDictionary();
                ((MapVecFormatter.IMapVec)toVisit).NewObject = (object)livesIn;
                for (int index = 0; index < map.Count; ++index)
                {
                    string key = (string)map.GetKey(index);
                    bool delayAssignment;
                    bool changed;
                    object obj = this.GetValue(map.GetValue(index), new MapVecFormatter.ReadHandler.LivesInInfo((object)livesIn, key), this.AppendToPath(fullPath, key), depth, out delayAssignment, out changed);
                    if (!delayAssignment && changed)
                        livesIn[(object)key] = obj;
                }
                return (object)livesIn;
            }

            private object DeserializeList(object toVisit, string fullPath, int depth)
            {
                MapVecFormatter.Vector vector = (MapVecFormatter.Vector)toVisit;
                int count = vector.Count;
                ArrayList innerList = vector.GetInnerList();
                vector.NewObject = (object)innerList;
                for (int index = 0; index < count; ++index)
                {
                    bool delayAssignment;
                    bool changed;
                    object obj = this.GetValue(vector[index], new MapVecFormatter.ReadHandler.LivesInInfo((object)innerList, index), this.AppendToPath(fullPath, index), depth, out delayAssignment, out changed);
                    if (changed && !delayAssignment)
                        innerList[index] = obj;
                }
                return (object)innerList;
            }

            private object GetValue(
              object inputValue,
              MapVecFormatter.ReadHandler.LivesInInfo livesIn,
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
                    object obj = ((MapVecFormatter.IMapVec)interpretedValue).NewObject ?? this.DeserializeInternal(interpretedValue, livesIn, path, depth);
                    delayAssignment = this.NeedsDelayedAssignment(obj);
                    return obj;
                }
                delayAssignment = false;
                return interpretedValue;
            }

            private object CompleteValueTypes()
            {
                object obj = (object)null;
                this.ValueTypeFixups.Sort();
                foreach (MapVecFormatter.ReadHandler.ValueTypeFixup valueTypeFixup in this.ValueTypeFixups)
                {
                    object uninitializedObject = FormatterServices.GetUninitializedObject(valueTypeFixup.Type);
                    try
                    {
                        this.CompleteObject(uninitializedObject, valueTypeFixup.Info);
                    }
                    catch (Exception ex)
                    {
                        throw new FormatterException(string.Format("Error at {0}: {1}", (object)valueTypeFixup.Path.TrimStart('.'), (object)ex.Message));
                    }
                    if (valueTypeFixup.DoFixup(uninitializedObject))
                        obj = uninitializedObject;
                }
                return obj;
            }

            private object DoObjectRefFixups()
            {
                object obj = (object)null;
                foreach (MapVecFormatter.ReadHandler.ObjectRefFixup objectRefFixup in this.ObjectRefFixups)
                {
                    object newObject = ((MapVecFormatter.IMapVec)objectRefFixup.CameFrom).NewObject;
                    if (objectRefFixup.DoFixup(newObject))
                        obj = newObject;
                }
                return obj;
            }

            public class MapListReader
            {
                private const int Boxed_Int_Count = 255;
                private ArrayList ReferencesList = new ArrayList();
                private BinaryReader Reader;
                private Stream ReaderStream;
                private MapVecFormatter Formatter;
                private static object FalseBox = (object)false;
                private static object TrueBox = (object)true;
                private static object[] BoxedInts = new object[(int)byte.MaxValue];

                public static object Read(
                  BinaryReader reader,
                  Stream readerStream,
                  MapVecFormatter formatter)
                {
                    return new MapVecFormatter.ReadHandler.MapListReader(reader, readerStream, formatter).Read();
                }

                private MapListReader(BinaryReader reader, Stream readerStream, MapVecFormatter formatter)
                {
                    this.Reader = reader;
                    this.ReaderStream = readerStream;
                    this.Formatter = formatter;
                }

                static MapListReader()
                {
                    for (int index = 0; index < (int)byte.MaxValue; ++index)
                        MapVecFormatter.ReadHandler.MapListReader.BoxedInts[index] = (object)index;
                }

                private static object BoxInt(int i) => i >= 0 && i < (int)byte.MaxValue ? MapVecFormatter.ReadHandler.MapListReader.BoxedInts[i] : (object)i;

                private object Read()
                {
                    byte num = (byte)this.ReaderStream.ReadByte();
                    switch ((char)num)
                    {
                        case ' ':
                            return (object)null;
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
                            this.ReferencesList.Add((object)str);
                            return (object)str;
                        case '+':
                            return MapVecFormatter.ReadHandler.MapListReader.BoxInt(this.Read7BitEncodedInt());
                        case '-':
                            return MapVecFormatter.ReadHandler.MapListReader.BoxInt(-this.Read7BitEncodedInt());
                        case '=':
                            return this.ReferencesList[this.Read7BitEncodedInt()];
                        case 'b':
                            return (object)this.Reader.ReadBytes(this.Read7BitEncodedInt());
                        case 'c':
                            return (object)this.Reader.ReadByte();
                        case 'd':
                            return (object)this.Reader.ReadDouble();
                        case 'f':
                            return MapVecFormatter.ReadHandler.MapListReader.FalseBox;
                        case 'm':
                            int count = this.Read7BitEncodedInt();
                            MapVecFormatter.MapDictionary map = new MapVecFormatter.MapDictionary(count);
                            this.ReferencesList.Add((object)map);
                            for (int index = 0; index < count; ++index)
                            {
                                string key = (string)this.Read();
                                if (key.Length > 0 && key[0] == '.')
                                {
                                    if (key.Length > 1 && key[1] == '.')
                                    {
                                        key = key.Substring(1, key.Length - 1);
                                    }
                                    else
                                    {
                                        if (key == MapVecFormatter.Class_Name_Key)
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
                            return (object)map;
                        case 't':
                            return MapVecFormatter.ReadHandler.MapListReader.TrueBox;
                        case 'v':
                            int size = this.Read7BitEncodedInt();
                            MapVecFormatter.Vector vector = new MapVecFormatter.Vector(size);
                            this.ReferencesList.Add((object)vector);
                            for (int index = 0; index < size; ++index)
                                vector.Add(this.Read());
                            return (object)vector;
                        default:
                            throw new Exception(string.Format("Unrecognized character in the input stream: {0}", (object)num));
                    }
                }

                private void ReadDotType(MapVecFormatter.MapDictionary map)
                {
                    char ch = (char)this.ReaderStream.ReadByte();
                    switch (ch)
                    {
                        case '"':
                            string str = new string(Encoding.UTF8.GetChars(this.Reader.ReadBytes(this.Read7BitEncodedInt())));
                            this.ReferencesList.Add((object)str);
                            map.RawDotType = str;
                            break;
                        case '=':
                            map.RawDotType = (string)this.ReferencesList[this.Read7BitEncodedInt()];
                            break;
                        default:
                            throw new Exception(string.Format("Unexpected character in the input stream for the value of a .Type: {0}", (object)ch));
                    }
                }

                private int Read7BitEncodedInt()
                {
                    byte num1 = (byte)this.ReaderStream.ReadByte();
                    int num2 = (int)num1 & (int)sbyte.MaxValue;
                    while (num1 >= (byte)128)
                    {
                        num1 = (byte)this.ReaderStream.ReadByte();
                        num2 = num2 << 7 | (int)num1 & (int)sbyte.MaxValue;
                    }
                    return num2;
                }
            }

            private abstract class Fixup
            {
                public abstract bool DoFixup(object completedValue);

                public static MapVecFormatter.ReadHandler.Fixup Make(
                  MapVecFormatter.ReadHandler.LivesInInfo where)
                {
                    if (where.LivesIn is MapVecFormatter.ReadHandler.ValueTypeFixup)
                        return (MapVecFormatter.ReadHandler.Fixup)new MapVecFormatter.ReadHandler.LivesInValueType(where.LivesIn as MapVecFormatter.ReadHandler.ValueTypeFixup, where.LivesInField);
                    if (where.LivesIn is Array)
                        return (MapVecFormatter.ReadHandler.Fixup)new MapVecFormatter.ReadHandler.LivesInArray(where.LivesIn as Array, where.LivesInIndex);
                    if (where.LivesIn is ArrayList)
                        return (MapVecFormatter.ReadHandler.Fixup)new MapVecFormatter.ReadHandler.LivesInArrayList(where.LivesIn as ArrayList, where.LivesInIndex);
                    if (where.LivesIn == null)
                        return (MapVecFormatter.ReadHandler.Fixup)new MapVecFormatter.ReadHandler.LivesAtRoot();
                    if (where.LivesIn is MapVecFormatter.IReadingMap)
                        return (MapVecFormatter.ReadHandler.Fixup)new MapVecFormatter.ReadHandler.LivesInObject((MapVecFormatter.IReadingMap)where.LivesIn, where.LivesInField);
                    if (where.LivesIn.GetType() == MapVecFormatter.MapDictionary_Type)
                        return (MapVecFormatter.ReadHandler.Fixup)new MapVecFormatter.ReadHandler.LivesInMapDictionary(where.LivesIn as IDictionary, where.LivesInField);
                    throw new Exception("Internal formatter error;  bad LivesInInfo.");
                }
            }

            private class LivesInValueType : MapVecFormatter.ReadHandler.Fixup
            {
                private MapVecFormatter.ReadHandler.ValueTypeFixup LivesIn;
                private string LivesInField;

                public LivesInValueType(
                  MapVecFormatter.ReadHandler.ValueTypeFixup livesIn,
                  string livesInField)
                {
                    this.LivesIn = livesIn;
                    this.LivesInField = livesInField;
                }

                public override bool DoFixup(object completedValue)
                {
                    this.LivesIn.Info[(object)this.LivesInField] = completedValue;
                    return false;
                }
            }

            private class LivesInArray : MapVecFormatter.ReadHandler.Fixup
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

            private class LivesInArrayList : MapVecFormatter.ReadHandler.Fixup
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

            private class LivesAtRoot : MapVecFormatter.ReadHandler.Fixup
            {
                public override bool DoFixup(object completedValue) => true;
            }

            private class LivesInMapDictionary : MapVecFormatter.ReadHandler.Fixup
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
                    this.LivesIn[(object)this.LivesInField] = completedValue;
                    return false;
                }
            }

            private class LivesInObject : MapVecFormatter.ReadHandler.Fixup
            {
                private MapVecFormatter.IReadingMap Info;
                private string LivesInField;

                public LivesInObject(MapVecFormatter.IReadingMap info, string livesInField)
                {
                    this.Info = info;
                    this.LivesInField = livesInField;
                }

                public override bool DoFixup(object completedValue)
                {
                    this.Info[(object)this.LivesInField] = completedValue;
                    return false;
                }
            }

            private class ValueTypeFixup : IComparable
            {
                public int Depth;
                public string Path;
                public IDictionary Info;
                public Type Type;
                private MapVecFormatter.ReadHandler.Fixup Fixup;

                public int CompareTo(object obj) => ((MapVecFormatter.ReadHandler.ValueTypeFixup)obj).Depth - this.Depth;

                public ValueTypeFixup(
                  IDictionary info,
                  MapVecFormatter.ReadHandler.LivesInInfo livesIn,
                  string path,
                  int depth,
                  Type type)
                {
                    this.Fixup = MapVecFormatter.ReadHandler.Fixup.Make(livesIn);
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
                private MapVecFormatter.ReadHandler.Fixup Fixup;

                public ObjectRefFixup(MapVecFormatter.ReadHandler.LivesInInfo livesIn, object cameFrom)
                {
                    this.Fixup = MapVecFormatter.ReadHandler.Fixup.Make(livesIn);
                    this.CameFrom = cameFrom;
                }

                public bool DoFixup(object completedValue) => this.Fixup != null && this.Fixup.DoFixup(completedValue);
            }

            private class ObjectRecord
            {
                public bool Delay = false;
                public object CameFrom;
                public object Obj;
                public IDictionary Info;
                public string Path;

                public ObjectRecord(object obj, IDictionary info, string path, object cameFrom)
                {
                    this.Info = info;
                    this.Obj = obj;
                    this.Path = path;
                    this.CameFrom = cameFrom;
                }
            }

            private struct LivesInInfo
            {
                public object LivesIn;
                public string LivesInField;
                public int LivesInIndex;
                public static MapVecFormatter.ReadHandler.LivesInInfo Root = new MapVecFormatter.ReadHandler.LivesInInfo((object)null, "", -1);

                public LivesInInfo(object livesIn, string livesInField)
                  : this(livesIn, livesInField, -1)
                {
                }

                public LivesInInfo(object livesIn, int livesInIndex)
                  : this(livesIn, (string)null, livesInIndex)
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

        private class WriteHandler
        {
            private MapVecFormatter Formatter;
            private ArrayList FixupRefs = new ArrayList();
            private Hashtable ObjectIDToWorkspaceObject = new Hashtable();
            private Hashtable ObjectToRef = new Hashtable((IHashCodeProvider)null, (IComparer)new RefEqualComparer());
            private Hashtable TypeToSurrogate = new Hashtable();
            private MapVecFormatter.WriteHandler.ObjectQueue ObjectScheduler = new MapVecFormatter.WriteHandler.ObjectQueue();

            private static void NullCheck(object graph)
            {
                if (graph == null)
                    throw new Exception("The \"graph\" parameter cannot be null.");
            }

            public static void Serialize(
              MapVecFormatter formatter,
              Stream serializationStream,
              object graph,
              IDictionary objectsToSkip)
            {
                MapVecFormatter.WriteHandler.NullCheck(graph);
                MapVecFormatter.WriteHandler writeHandler = new MapVecFormatter.WriteHandler(formatter);
                writeHandler.WriteMapVecStream(serializationStream, writeHandler.CompressGraph(graph, objectsToSkip));
            }

            public static void Serialize(
              MapVecFormatter formatter,
              string file,
              object graph,
              IDictionary objectsToSkip)
            {
                MapVecFormatter.WriteHandler.NullCheck(graph);
                MapVecFormatter.WriteHandler writeHandler = new MapVecFormatter.WriteHandler(formatter);
                writeHandler.WriteWorkspaceFile(file, writeHandler.CompressGraph(graph, objectsToSkip));
            }

            public static object ConvertToMapsAndLists(
              MapVecFormatter formatter,
              object graph,
              IDictionary objectsToSkip)
            {
                return new MapVecFormatter.WriteHandler(formatter).ConvertToMapsAndLists(graph, objectsToSkip);
            }

            private WriteHandler(MapVecFormatter formatter) => this.Formatter = formatter;

            private void WriteWorkspaceFile(string fileName, MemoryStream compressedData)
            {
                using (FileStream fileStream = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read))
                {
                    if (!MapVecFormatter.GetFileLock(fileStream))
                        throw new FormatterException(string.Format("Unable to obtain file lock on {0}.", (object)fileName));
                    try
                    {
                        fileStream.SetLength(0L);
                        this.WriteMapVecStream((Stream)fileStream, compressedData);
                    }
                    finally
                    {
                        MapVecFormatter.ReleaseFileLock(fileStream);
                    }
                }
            }

            private void WriteMapVecStream(Stream dest, MemoryStream compressedData)
            {
                BinaryWriter binaryWriter = new BinaryWriter((Stream)new NonClosingStreamAdapter(dest));
                binaryWriter.Write(MapVecFormatter.Current_Format_String.ToCharArray());
                binaryWriter.Write((uint)compressedData.Length);
                binaryWriter.Write(compressedData.GetBuffer(), 0, (int)compressedData.Length);
            }

            private MemoryStream CompressGraph(object graph, IDictionary objectsToSkip)
            {
                MemoryStream output = new MemoryStream();
                using (BinaryWriter wr = new BinaryWriter((Stream)output))
                {
                    this.WriteGraph(wr, graph, objectsToSkip);
                    return MapVecFormatter.ZLib.CompressData(output.GetBuffer(), (int)output.Position, MapVecFormatter.Compression_Level);
                }
            }

            private void WriteGraph(BinaryWriter wr, object graph, IDictionary objectsToSkip) => MapVecFormatter.WriteHandler.MapListWriter.Write(this.ConvertToMapsAndLists(graph, objectsToSkip), wr, this);

            private string GetPath(object from, object toObject)
            {
                string str = "";
                do
                {
                    MapVecFormatter.WriteHandler.ObjRef objRef = (MapVecFormatter.WriteHandler.ObjRef)this.ObjectToRef[toObject];
                    if (objRef != null)
                    {
                        str = "." + objRef.Key + str;
                        toObject = objRef.OriginalFrom;
                    }
                    else
                        break;
                }
                while (toObject != null && toObject != from);
                return "Root" + str;
            }

            private string GetObjectTypeName(Type t)
            {
                object objectTypeName = this.Formatter.TypeToTypeName[(object)t];
                if (objectTypeName != null)
                    return (string)objectTypeName;
                string assemblyQualifiedName = t.AssemblyQualifiedName;
                this.Formatter.TypeToTypeName[(object)t] = (object)t.AssemblyQualifiedName;
                return assemblyQualifiedName;
            }

            private Type GetContainedType(SerializationInfo info) => Type.GetType(info.FullTypeName + "," + info.AssemblyName);

            private void ConvertArray(Array arr, long currentObjectID)
            {
                MapVecFormatter.Vector vec = new MapVecFormatter.Vector();
                MapVecFormatter.WriteHandler.GraphLocation currentLocation = (MapVecFormatter.WriteHandler.GraphLocation)new MapVecFormatter.WriteHandler.VecLocation((object)arr, vec);
                MapVecFormatter.SortedMap sortedMap = new MapVecFormatter.SortedMap(3);
                sortedMap.DotType = MapVecFormatter.TypedArray.Type;
                sortedMap[(object)MapVecFormatter.Array_Type_Key] = (object)arr.GetType().GetElementType().AssemblyQualifiedName;
                sortedMap[(object)MapVecFormatter.Array_Data_Key] = (object)vec;
                this.ObjectIDToWorkspaceObject[(object)currentObjectID] = (object)sortedMap;
                for (int lowerBound = arr.GetLowerBound(0); lowerBound <= arr.GetUpperBound(0); ++lowerBound)
                    this.AddMember("", arr.GetValue(lowerBound), currentLocation);
            }

            private void ConvertArrayList(ArrayList arr, long currentObjectID)
            {
                MapVecFormatter.Vector vec = new MapVecFormatter.Vector();
                MapVecFormatter.WriteHandler.GraphLocation currentLocation = (MapVecFormatter.WriteHandler.GraphLocation)new MapVecFormatter.WriteHandler.VecLocation((object)arr, vec);
                this.ObjectIDToWorkspaceObject[(object)currentObjectID] = (object)vec;
                for (int index = 0; index < arr.Count; ++index)
                    this.AddMember("", arr[index], currentLocation);
            }

            private void ConvertDictionary(IDictionary dict, long currentObjectID)
            {
                MapVecFormatter.SortedMap map = new MapVecFormatter.SortedMap(dict.Count);
                MapVecFormatter.WriteHandler.GraphLocation currentLocation = (MapVecFormatter.WriteHandler.GraphLocation)new MapVecFormatter.WriteHandler.MapLocation((object)dict, map);
                this.ObjectIDToWorkspaceObject[(object)currentObjectID] = (object)map;
                foreach (DictionaryEntry dictionaryEntry in dict)
                    this.AddMember((string)dictionaryEntry.Key, dictionaryEntry.Value, currentLocation);
            }

            private ISerializationSurrogate GetSurrogate(Type objectType)
            {
                ISerializationSurrogate surrogate = (ISerializationSurrogate)this.TypeToSurrogate[(object)objectType];
                if (surrogate == null)
                {
                    surrogate = this.Formatter.SurrogateSelector == null ? (ISerializationSurrogate)null : this.Formatter.SurrogateSelector.GetSurrogate(objectType, this.Formatter.Context, out ISurrogateSelector _);
                    this.TypeToSurrogate[(object)objectType] = (object)surrogate;
                }
                return surrogate;
            }

            private void ConvertObject(object obj, long currentObjectID, Type objectType)
            {
                ISerializationSurrogate surrogate = this.GetSurrogate(objectType);
                SerializationInfo info = new SerializationInfo(objectType, (IFormatterConverter)MapVecFormatter.Converter);
                if (surrogate == null)
                    VersionableObjectSupport.GetObjectData(obj, info, this.Formatter.Context);
                else
                    surrogate.GetObjectData(obj, info, this.Formatter.Context);
                MapVecFormatter.SortedMap map = new MapVecFormatter.SortedMap(info.MemberCount);
                MapVecFormatter.WriteHandler.GraphLocation currentLocation = (MapVecFormatter.WriteHandler.GraphLocation)new MapVecFormatter.WriteHandler.MapLocation(obj, map);
                this.ObjectIDToWorkspaceObject[(object)currentObjectID] = (object)map;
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
                    return this.ObjectIDToWorkspaceObject[(object)key];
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
                            this.ConvertArray((Array)next, ID);
                        else if (next is ArrayList)
                            this.ConvertArrayList((ArrayList)next, ID);
                        else if (type == MapVecFormatter.MapDictionary_Type)
                            this.ConvertDictionary((IDictionary)next, ID);
                        else if (type != MapVecFormatter.String_Type)
                            this.ConvertObject(next, ID, type);
                    }
                    catch (Exception ex)
                    {
                        throw new FormatterException(string.Format("Serialization failed at {0}:\r\n{1}", (object)this.GetPath(graph, next), (object)ex.Message));
                    }
                }
            }

            private void DoFixups()
            {
                foreach (MapVecFormatter.WriteHandler.ObjRef fixupRef in this.FixupRefs)
                    fixupRef.Apply((IDictionary)this.ObjectIDToWorkspaceObject);
            }

            private void AddObjectRef(
              object obj,
              string name,
              MapVecFormatter.WriteHandler.GraphLocation currentLocation)
            {
                this.AddFixup(obj, currentLocation.MakeRef(name, this.ObjectScheduler.Schedule(obj)));
            }

            private void AddFixup(object refTo, MapVecFormatter.WriteHandler.ObjRef oref)
            {
                if (this.ObjectToRef[refTo] == null)
                    this.ObjectToRef[refTo] = (object)oref;
                this.FixupRefs.Add((object)oref);
            }

            private void AddMember(
              string memberName,
              object data,
              MapVecFormatter.WriteHandler.GraphLocation currentLocation)
            {
                if (data == null)
                {
                    currentLocation.AddValue((object)null, memberName);
                }
                else
                {
                    Type type = data.GetType();
                    if (type.IsEnum)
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
                                if (type == MapVecFormatter.TimeSpan_Type)
                                {
                                    currentLocation.AddValue((object)data.ToString(), memberName);
                                    return;
                                }
                                data = VersionableObjectSupport.InterceptValue(data, this.Formatter.Context);
                                if (data != null)
                                {
                                    this.AddObjectRef(data, memberName, currentLocation);
                                    return;
                                }
                                currentLocation.AddValue((object)null, memberName);
                                return;
                            case TypeCode.DBNull:
                                obj = (object)null;
                                break;
                            case TypeCode.Char:
                                obj = (object)(byte)(char)data;
                                break;
                            case TypeCode.SByte:
                                obj = (object)(int)(sbyte)data;
                                break;
                            case TypeCode.Int16:
                                obj = (object)(int)(short)data;
                                break;
                            case TypeCode.UInt16:
                                obj = (object)(int)(ushort)data;
                                break;
                            case TypeCode.UInt32:
                                obj = (object)MapVecFormatter.MakeBlob((object)(ulong)(uint)data, MapVecFormatter.BlobType.UInt64);
                                break;
                            case TypeCode.Int64:
                                obj = (object)MapVecFormatter.MakeBlob(data, MapVecFormatter.BlobType.Int64);
                                break;
                            case TypeCode.UInt64:
                                obj = (object)MapVecFormatter.MakeBlob(data, MapVecFormatter.BlobType.UInt64);
                                break;
                            case TypeCode.Single:
                                obj = (object)(double)(float)data;
                                break;
                            case TypeCode.Decimal:
                                obj = (object)(double)(Decimal)data;
                                break;
                            case TypeCode.DateTime:
                                obj = (object)((DateTime)data).ToString("MM/dd/yyyy HH:mm:ss.fffffff");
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
              MapVecFormatter.WriteHandler.GraphLocation currentLocation)
            {
                Array array = (Array)obj;
                if (array.Rank != 1)
                    throw new FormatterException("Arrays with a rank greater than 1 are not allowed.");
                if (array.GetType().GetElementType() == MapVecFormatter.Byte_Type)
                    currentLocation.AddValue((object)MapVecFormatter.MakeBlob((object)array, MapVecFormatter.BlobType.ByteArray), name);
                else
                    this.AddObjectRef(obj, name, currentLocation);
            }

            private class ObjectQueue
            {
                private Queue ToVisit = new Queue();
                private Hashtable Seen = new Hashtable((IHashCodeProvider)null, (IComparer)new RefEqualComparer());
                private long CurrentID = 0;

                public long Schedule(object obj)
                {
                    if (this.Seen.Contains(obj))
                        return (long)this.Seen[obj];
                    this.Seen[obj] = (object)this.CurrentID;
                    this.ToVisit.Enqueue(obj);
                    return this.CurrentID++;
                }

                public object GetNext(out long ID)
                {
                    if (this.ToVisit.Count == 0)
                    {
                        ID = 0L;
                        return (object)null;
                    }
                    object key = this.ToVisit.Dequeue();
                    ID = (long)this.Seen[key];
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

                public abstract void Apply(IDictionary objectIDToWorkspaceObject);

                protected object Resolve(IDictionary objectIDToWorkspaceObject) => objectIDToWorkspaceObject[(object)this.RefTo] ?? throw new FormatterException("Internal error: an object to be fixed up was not in the new object table.");

                public abstract string Key { get; }
            }

            private class MapRef : MapVecFormatter.WriteHandler.ObjRef
            {
                private MapVecFormatter.SortedMap From;
                private string RefName;

                public MapRef(
                  object originalFrom,
                  MapVecFormatter.SortedMap from,
                  string refName,
                  long refTo)
                  : base(refTo, originalFrom)
                {
                    this.From = from;
                    this.RefName = refName;
                }

                public override void Apply(IDictionary objectIDToWorkspaceObject) => this.From[(object)this.RefName] = this.Resolve(objectIDToWorkspaceObject);

                public override string Key => this.RefName;
            }

            private class VecRef : MapVecFormatter.WriteHandler.ObjRef
            {
                private MapVecFormatter.Vector From;
                private int Index;

                public VecRef(object originalFrom, MapVecFormatter.Vector from, int index, long refTo)
                  : base(refTo, originalFrom)
                {
                    this.From = from;
                    this.Index = index;
                }

                public override void Apply(IDictionary objectIDToWorkspaceObject) => this.From[this.Index] = this.Resolve(objectIDToWorkspaceObject);

                public override string Key => Convert.ToString(this.Index);
            }

            private abstract class GraphLocation
            {
                protected object ComesFrom;

                protected GraphLocation(object comesFrom) => this.ComesFrom = comesFrom;

                public abstract void AddValue(object value, string memberName);

                public abstract MapVecFormatter.WriteHandler.ObjRef MakeRef(
                  string refName,
                  long refTo);
            }

            private class MapLocation : MapVecFormatter.WriteHandler.GraphLocation
            {
                private MapVecFormatter.SortedMap Map;

                public MapLocation(object comesFrom, MapVecFormatter.SortedMap map)
                  : base(comesFrom)
                {
                    this.Map = map;
                }

                public override void AddValue(object value, string memberName) => this.Map[(object)memberName] = value;

                public override MapVecFormatter.WriteHandler.ObjRef MakeRef(
                  string refName,
                  long refTo)
                {
                    return (MapVecFormatter.WriteHandler.ObjRef)new MapVecFormatter.WriteHandler.MapRef(this.ComesFrom, this.Map, refName, refTo);
                }
            }

            private class VecLocation : MapVecFormatter.WriteHandler.GraphLocation
            {
                private MapVecFormatter.Vector Vec;

                public VecLocation(object comesFrom, MapVecFormatter.Vector vec)
                  : base(comesFrom)
                {
                    this.Vec = vec;
                }

                public override void AddValue(object value, string memberName) => this.Vec.Add(value);

                public override MapVecFormatter.WriteHandler.ObjRef MakeRef(
                  string refName,
                  long refTo)
                {
                    this.Vec.Add((object)null);
                    return (MapVecFormatter.WriteHandler.ObjRef)new MapVecFormatter.WriteHandler.VecRef(this.ComesFrom, this.Vec, this.Vec.Count - 1, refTo);
                }
            }

            private class MapListWriter
            {
                private BinaryWriter OutputWriter;
                private Hashtable StringTable = new Hashtable();
                private Hashtable References = new Hashtable((IHashCodeProvider)null, (IComparer)new RefEqualComparer());
                private int CurrentObjectIDDuringWrite = 0;
                private MapVecFormatter.WriteHandler WriteHandler;
                private WriteMetaKeyHandler MetaKeyWriter;

                public static void Write(
                  object mapListRoot,
                  BinaryWriter output,
                  MapVecFormatter.WriteHandler writeHandler)
                {
                    new MapVecFormatter.WriteHandler.MapListWriter(output, writeHandler).Write(mapListRoot);
                }

                private MapListWriter(BinaryWriter outputWriter, MapVecFormatter.WriteHandler writeHandler)
                {
                    this.OutputWriter = outputWriter;
                    this.WriteHandler = writeHandler;
                    this.MetaKeyWriter = new WriteMetaKeyHandler(this.WriteMetaKey);
                }

                private void WriteUint(int v) => this.WriteUint((uint)v);

                private void WriteUint(uint v)
                {
                    if (v < 128U)
                    {
                        this.OutputWriter.Write((byte)v);
                    }
                    else
                    {
                        uint num = v >> 7;
                        if (num < 128U)
                        {
                            this.OutputWriter.Write((byte)(num + 128U));
                        }
                        else
                        {
                            this.WriteUintRec(num >> 7);
                            this.OutputWriter.Write((byte)(((int)num & (int)sbyte.MaxValue) + 128));
                        }
                        this.OutputWriter.Write((byte)(v & (uint)sbyte.MaxValue));
                    }
                }

                private void WriteUintRec(uint v)
                {
                    if (v < 128U)
                    {
                        this.OutputWriter.Write((byte)(v + 128U));
                    }
                    else
                    {
                        this.WriteUintRec(v >> 7);
                        this.OutputWriter.Write((byte)(((int)v & (int)sbyte.MaxValue) + 128));
                    }
                }

                private void WriteMetaKey(string key, object value)
                {
                    this.Write((object)key);
                    this.Write(value is Type ? (object)this.WriteHandler.GetObjectTypeName((Type)value) : value);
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
                        if (type == MapVecFormatter.Bool_Type)
                            this.OutputWriter.Write((bool)val ? 't' : 'f');
                        else if (type == MapVecFormatter.Byte_Type)
                        {
                            this.OutputWriter.Write('c');
                            this.OutputWriter.Write((byte)val);
                        }
                        else if (type == MapVecFormatter.Int_Type)
                        {
                            int num = (int)val;
                            bool flag = num >= 0;
                            this.OutputWriter.Write(flag ? '+' : '-');
                            this.WriteUint(flag ? num : -num);
                        }
                        else if (type == MapVecFormatter.Double_Type)
                        {
                            this.OutputWriter.Write('d');
                            this.OutputWriter.Write((double)val);
                        }
                        else if (type == MapVecFormatter.Byte_Array_Type)
                        {
                            byte[] buffer = (byte[])val;
                            this.OutputWriter.Write('b');
                            this.WriteUint(buffer.Length);
                            this.OutputWriter.Write(buffer);
                        }
                        else if (type == MapVecFormatter.String_Type)
                        {
                            object v = MapVecFormatter.Commonize_Strings ? this.StringTable[val] : (object)null;
                            if (v != null)
                            {
                                this.OutputWriter.Write('=');
                                this.WriteUint((int)v);
                            }
                            else
                            {
                                string str = (string)val;
                                object obj = (object)this.CurrentObjectIDDuringWrite++;
                                this.StringTable[(object)str] = obj;
                                this.OutputWriter.Write('"');
                                byte[] bytes = Encoding.UTF8.GetBytes(str);
                                this.WriteUint(bytes.Length);
                                this.OutputWriter.Write(bytes);
                            }
                        }
                        else
                        {
                            object reference = this.References[val];
                            if (reference != null)
                            {
                                this.OutputWriter.Write('=');
                                this.WriteUint((int)reference);
                            }
                            else
                            {
                                object obj = (object)this.CurrentObjectIDDuringWrite++;
                                this.References[val] = obj;
                                if (type == MapVecFormatter.SortedMap_Type)
                                {
                                    MapVecFormatter.SortedMap sortedMap = (MapVecFormatter.SortedMap)val;
                                    bool flag = sortedMap.DotType == null || sortedMap.DotType == MapVecFormatter.MapDictionary_Type;
                                    int num = flag ? 0 : 1 + MetaKeyAttribute.GetMetaKeyCount(sortedMap.DotType);
                                    this.OutputWriter.Write('m');
                                    this.WriteUint(sortedMap.Count + num);
                                    if (!flag)
                                    {
                                        this.Write((object)MapVecFormatter.Class_Name_Key);
                                        this.Write((object)this.WriteHandler.GetObjectTypeName(sortedMap.DotType));
                                        if (num > 1)
                                            MetaKeyAttribute.WriteOutMetaKeys(this.MetaKeyWriter, sortedMap.DotType);
                                    }
                                    int count = sortedMap.Count;
                                    for (int index = 0; index < count; ++index)
                                    {
                                        string val1 = (string)sortedMap.GetKey(index);
                                        if (val1.Length > 0 && val1[0] == '.')
                                            val1 = '.'.ToString() + val1;
                                        this.Write((object)val1);
                                        this.Write(sortedMap.GetByIndex(index));
                                    }
                                }
                                else
                                {
                                    if (type != MapVecFormatter.Vector_Type)
                                        throw new FormatterException(string.Format("Unacceptable type in the data being streamed: {0}", (object)type.FullName));
                                    MapVecFormatter.Vector vector = (MapVecFormatter.Vector)val;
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
