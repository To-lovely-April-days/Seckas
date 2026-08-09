using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using System.IO;

namespace BioFoundry.Base.Common
{
    public class Serializer
    {
        private static Dictionary<Type, XmlSerializer> SerializerCache = new Dictionary<Type, XmlSerializer>();

        private static Dictionary<string, XmlSerializer> SerializerMultiTypeCache = new Dictionary<string, XmlSerializer>();

        private static object _SerializationLock = new object();
         
        public static void SerializeToXmlFile<T>(string path, T obj)
        {
            using MemoryStream memoryStream = new MemoryStream();
            if (SerializerCache.ContainsKey(obj.GetType()))
            {
                var sc = SerializerCache[obj.GetType()];
             //   SerializerCache[obj.GetType()].Serialize(memoryStream, obj);

                if(sc is SafeXmlSerializer)
                {
                    (sc as SafeXmlSerializer).Serialize(memoryStream, obj);
                }
                else
                {
                    sc.Serialize(memoryStream, obj); 
                }
            }
            else
            {
                SafeXmlSerializer xmlSerializer = new SafeXmlSerializer(obj.GetType());
                SerializerCache.Add(obj.GetType(), xmlSerializer);
                xmlSerializer.Serialize(memoryStream, obj);
            }

            memoryStream.Position = 0L;
            string contents = new StreamReader(memoryStream).ReadToEnd();
            File.WriteAllText(path, contents);
        }

        public static void SerializeToXmlFile<T>(string path, T obj, IEnumerable<Type> knownTypes)
        {
            using MemoryStream memoryStream = new MemoryStream();
            if (SerializerCache.ContainsKey(obj.GetType()))
            {
                //SerializerCache[obj.GetType()].Serialize(memoryStream, obj);

                var sc = SerializerCache[obj.GetType()];
                //   SerializerCache[obj.GetType()].Serialize(memoryStream, obj);

                if (sc is SafeXmlSerializer)
                {
                    (sc as SafeXmlSerializer).Serialize(memoryStream, obj);
                }
                else
                {
                    sc.Serialize(memoryStream, obj);
                }
            }
            else
            {
                SafeXmlSerializer xmlSerializer = new SafeXmlSerializer(obj.GetType(), knownTypes.ToArray());
                SerializerCache.Add(obj.GetType(), xmlSerializer);
                xmlSerializer.Serialize(memoryStream, obj);
            }

            memoryStream.Position = 0L;
            string contents = new StreamReader(memoryStream).ReadToEnd();
            File.WriteAllText(path, contents);
        }

        public static void ExplicitlySerializeToXmlFile<T>(string path, T obj, IEnumerable<Type> knownTypes)
        {
            lock (_SerializationLock)
            {
                using MemoryStream memoryStream = new MemoryStream();
                new XmlSerializer(obj.GetType(), knownTypes.ToArray()).Serialize(memoryStream, obj);
                memoryStream.Position = 0L;
                string contents = new StreamReader(memoryStream).ReadToEnd();
                File.WriteAllText(path, contents);
            }
        }

        public static void ExplicitlySerializeToXmlFileCacheByTypes<T>(string path, T obj, IEnumerable<Type> knownTypes)
        {
            lock (_SerializationLock)
            {
                using MemoryStream memoryStream = new MemoryStream();
                string key = string.Join("|", from t in new Type[1] { obj.GetType() }.Concat(knownTypes)
                                              select t.ToString());
                if (SerializerMultiTypeCache.ContainsKey(key))
                {
                    SerializerMultiTypeCache[key].Serialize(memoryStream, obj);
                }
                else
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType(), knownTypes.ToArray());
                    SerializerMultiTypeCache.Add(key, xmlSerializer);
                    xmlSerializer.Serialize(memoryStream, obj);
                }

                memoryStream.Position = 0L;
                string contents = new StreamReader(memoryStream).ReadToEnd();
                File.WriteAllText(path, contents);
            }
        }

        public static T ExplicitlyDeserializeFromXmlFileCacheByTypes<T>(string path, IEnumerable<Type> knownTypes)
        {
            lock (_SerializationLock)
            {
                using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
                string key = string.Join("|", from t in new Type[1] { typeof(T) }.Concat(knownTypes)
                                              select t.ToString());
                if (SerializerMultiTypeCache.ContainsKey(key))
                {
                    return (T)SerializerMultiTypeCache[key].Deserialize(stream);
                }

                XmlSerializer xmlSerializer = new XmlSerializer(typeof(T), knownTypes.ToArray());
                try
                {
                    SerializerMultiTypeCache.Add(key, xmlSerializer);
                }
                catch
                {
                }

                return (T)xmlSerializer.Deserialize(stream);
            }
        }

        public static string SerializeToXmlString<T>(T obj)
        {
            lock (_SerializationLock)
            {
                using StringWriter stringWriter = new StringWriter();
                if (SerializerCache.ContainsKey(obj.GetType()))
                {
                    SerializerCache[obj.GetType()].Serialize(stringWriter, obj);
                    return stringWriter.ToString();
                }

                XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
                SerializerCache.Add(obj.GetType(), xmlSerializer);
                xmlSerializer.Serialize(stringWriter, obj);
                return stringWriter.ToString();
            }
        }
         

        public static T DeserializeFromXmlFile<T>(string path)
        {
            using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            if (SerializerCache.ContainsKey(typeof(T)))
            {
                return (T)SerializerCache[typeof(T)].Deserialize(stream);
            }

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            SerializerCache.Add(typeof(T), xmlSerializer);
            return (T)xmlSerializer.Deserialize(stream);
        }

        public static T DeserializeFromXmlFile<T>(string path, IEnumerable<Type> knownTypes, bool cache = true)
        {
            using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            if (cache && SerializerCache.ContainsKey(typeof(T)))
            {
                return (T)SerializerCache[typeof(T)].Deserialize(stream);
            }

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T), knownTypes.ToArray());
            try
            {
                if (cache && !SerializerCache.ContainsKey(typeof(T)))
                {
                    SerializerCache.Add(typeof(T), xmlSerializer);
                }
            }
            catch
            {
            }

            return (T)xmlSerializer.Deserialize(stream);
        }

        public static T DeserializeFromXmlString<T>(string xml)
        {
            using StringReader textReader = new StringReader(xml);
            if (SerializerCache.ContainsKey(typeof(T)))
            {
                return (T)SerializerCache[typeof(T)].Deserialize(textReader);
            }

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            SerializerCache.Add(typeof(T), xmlSerializer);
            return (T)xmlSerializer.Deserialize(textReader);
        }
         

        public static T DeserializeFromXmlString<T>(string xml, Type type)
        {
            using StringReader textReader = new StringReader(xml);
            return (T)new XmlSerializer(type).Deserialize(textReader);
        }

        public static T DataContractDeserialize<T>(string fileName)
        {
            using FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            return (T)new DataContractSerializer(typeof(T)).ReadObject(stream);
        }

        public static void DataContractSerialize<T>(T obj, string fileName)
        {
            using XmlWriter writer = XmlWriter.Create(fileName, new XmlWriterSettings
            {
                Indent = true
            });
            new DataContractSerializer(typeof(T)).WriteObject(writer, obj);
        }

        public static T DataContractDeserializeFromString<T>(string xml)
        {
            using MemoryStream stream = new MemoryStream(Encoding.Default.GetBytes(xml ?? ""));
            return (T)new DataContractSerializer(typeof(T)).ReadObject(stream);
        }

        public static string DataContractSerializeToString<T>(T obj)
        {
            DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T));
            StringWriter stringWriter = new StringWriter();
            using (XmlTextWriter writer = new XmlTextWriter(stringWriter)
            {
                Formatting = Formatting.Indented
            })
            {
                dataContractSerializer.WriteObject(writer, obj);
            }

            return stringWriter.GetStringBuilder().ToString();
        }
    }

    public class SafeXmlSerializer : XmlSerializer
    {
        public SafeXmlSerializer(Type type) : base(type) { }


        public SafeXmlSerializer(Type type, Type[]? extraTypes) : base(type, extraTypes) { }

        public new void Serialize(MemoryStream stream, object o)
        {
            XmlWriterSettings ws = new XmlWriterSettings() { Indent = true };
            //ws.NewLineHandling = NewLineHandling.Entitize;

            using (XmlWriter xmlWriter = XmlWriter.Create(stream, ws))
            {
                base.Serialize(xmlWriter, o);
            }
        }
    }
}
