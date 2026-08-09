using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using Sagian.Stable.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x02000016 RID: 22
	public class StructuredMessage : IStructuredMessage
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00004F41 File Offset: 0x00003F41
		public  static explicit operator StructuredMessage(SILASMessage msg)
		{
			return StructuredMessage.LoadFrom(msg, typeof(StructuredMessage));
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004F53 File Offset: 0x00003F53
		public StructuredMessage()
		{
			this.Values = new Hashtable();
			this.Messages = new Hashtable();
			this.ValuesDict = new StructuredMessage.StructuredMessageDict(this, true);
			this.MessagesDict = new StructuredMessage.StructuredMessageDict(this, false);
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004F8B File Offset: 0x00003F8B
		IDictionary IStructuredMessage.Values
		{
			get
			{
				return this.ValuesDict;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004F93 File Offset: 0x00003F93
		IDictionary IStructuredMessage.Messages
		{
			get
			{
				return this.MessagesDict;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004F9C File Offset: 0x00003F9C
		protected static int StrToIntDef(string s, int def)
		{
			double num;
			if (double.TryParse(s, NumberStyles.Integer, null, out num))
			{
				return (int)num;
			}
			return def;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004FBC File Offset: 0x00003FBC
		private void Put(string key, object value)
		{
			IDictionary dictionary;
			bool values;
			if (value == null || value is StructuredMessage)
			{
				dictionary = this.Messages;
				values = false;
			}
			else
			{
				if (!(value is string))
				{
					throw new Exception("Structured messages can only contain strings and other structured messages.");
				}
				dictionary = this.Values;
				values = true;
			}
			if (dictionary.Contains(key))
			{
				dictionary[key] = value;
				return;
			}
			ArrayList reflectionInfo = StructuredMessage.GetReflectionInfo(base.GetType(), key, values);
			if (reflectionInfo == null)
			{
				dictionary[key] = value;
				return;
			}
			foreach (object obj in reflectionInfo)
			{
				FieldInfo info = (FieldInfo)obj;
				StructuredMessage.PutViaInfo(this, info, value);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005078 File Offset: 0x00004078
		bool IStructuredMessage.CanRemoveValue(string key)
		{
			return this.Values.Contains(key) || StructuredMessage.GetReflectionInfo(base.GetType(), key, true) == null;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000509A File Offset: 0x0000409A
		bool IStructuredMessage.CanRemoveMessage(string key)
		{
			return this.Values.Contains(key) || StructuredMessage.GetReflectionInfo(base.GetType(), key, false) == null;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000050BC File Offset: 0x000040BC
		public static StructuredMessage LoadFrom(SILASMessage msg)
		{
			return StructuredMessage.LoadFrom(msg, typeof(StructuredMessage));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000050CE File Offset: 0x000040CE
		public static StructuredMessage LoadFrom(StructuredMessage msg, Type rootType)
		{
			return StructuredMessage.LoadFrom(msg, rootType);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000050DC File Offset: 0x000040DC
		public static StructuredMessage LoadFrom(SILASMessage msg, Type rootType)
		{
			return StructuredMessage.LoadFrom(msg, rootType, null);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000050E8 File Offset: 0x000040E8
		public static StructuredMessage LoadFrom(SILASMessage msg, Type rootType, Type subType)
		{
			if (msg == null)
			{
				return null;
			}
			StructuredMessage structuredMessage = (StructuredMessage)Activator.CreateInstance(rootType);
			StructuredMessage.Load(structuredMessage, msg, subType);
			return structuredMessage;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005110 File Offset: 0x00004110
		public static void Load(StructuredMessage loadInto, SILASMessage msg, Type subType)
		{
			Type type = loadInto.GetType();
			foreach (object obj in msg.Values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				loadInto.Put((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
			StructuredMessage.TypeInfo typeInfo = StructuredMessage.GetTypeInfo(type);
			if (subType == null)
			{
				subType = typeInfo.SubmessagesAre;
			}
			IDictionary messageFieldToFieldInfo = typeInfo.MessageFieldToFieldInfo;
			foreach (object obj2 in msg.Messages)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				string key = (string)dictionaryEntry2.Key;
				SILASMessage msg2 = (SILASMessage)dictionaryEntry2.Value;
				ArrayList arrayList = (ArrayList)messageFieldToFieldInfo[key];
				if (arrayList != null)
				{
					//using (IEnumerator enumerator3 = arrayList.GetEnumerator())
					//{
					//	while (enumerator3.MoveNext())
					//	{
					//		object obj3 = enumerator3.Current;
					//		FieldInfo fieldInfo = (FieldInfo)obj3;
					//		Type subType2 = (Type)typeInfo.MessageFieldToSubmessageType[key];
					//		StructuredMessage.PutViaInfo(loadInto, fieldInfo, StructuredMessage.LoadFrom(msg2, fieldInfo.FieldType, subType2));
					//	}
					//	continue;
					//}
				}
				loadInto.Put(key, StructuredMessage.LoadFrom(msg2, (subType == null) ? typeof(StructuredMessage) : subType));
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000052B0 File Offset: 0x000042B0
		SILASMessage IStructuredMessage.ToSILASMessage()
		{
			SILASMessage silasmessage = new SILASMessage();
			((IStructuredMessage)this).ToSILASMessage(silasmessage);
			return silasmessage;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000052CC File Offset: 0x000042CC
		void IStructuredMessage.ToSILASMessage(SILASMessage loadInto)
		{
			foreach (object obj in this.Values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string key = (string)dictionaryEntry.Key;
				object value = dictionaryEntry.Value;
				if (value != null)
				{
					loadInto[key] = (string)value;
				}
			}
			foreach (object obj2 in this.Messages)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				string key2 = (string)dictionaryEntry2.Key;
				StructuredMessage structuredMessage = (StructuredMessage)dictionaryEntry2.Value;
				loadInto.SetMessage(key2, ((IStructuredMessage)structuredMessage).ToSILASMessage());
			}
			StructuredMessage.TypeInfo typeInfo = StructuredMessage.GetTypeInfo(base.GetType());
			foreach (object obj3 in typeInfo.ValueFieldToFieldInfo)
			{
				DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj3;
				ArrayList arrayList = (ArrayList)dictionaryEntry3.Value;
				for (int i = arrayList.Count - 1; i >= 0; i--)
				{
					FieldInfo fieldInfo = (FieldInfo)arrayList[i];
					string key3 = (string)dictionaryEntry3.Key;
					string text = (string)fieldInfo.GetValue(this);
					if (text != null && (text != "" || fieldInfo.IsDefined(typeof(StructuredMessage.IncludeWhenBlankAttribute), true)))
					{
						loadInto[key3] = text;
					}
					else
					{
						loadInto.RemoveValue(key3);
					}
				}
			}
			foreach (object obj4 in typeInfo.MessageFieldToFieldInfo)
			{
				DictionaryEntry dictionaryEntry4 = (DictionaryEntry)obj4;
				ArrayList arrayList2 = (ArrayList)dictionaryEntry4.Value;
				for (int j = arrayList2.Count - 1; j >= 0; j--)
				{
					FieldInfo fieldInfo2 = (FieldInfo)arrayList2[j];
					string key4 = (string)dictionaryEntry4.Key;
					StructuredMessage structuredMessage2 = (StructuredMessage)fieldInfo2.GetValue(this);
					if (structuredMessage2 == null)
					{
						loadInto.RemoveMessage(key4);
					}
					else
					{
						loadInto.SetMessage(key4, ((IStructuredMessage)structuredMessage2).ToSILASMessage());
					}
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00005564 File Offset: 0x00004564
		public static implicit operator SILASMessage(StructuredMessage d)
		{
			if (d == null)
			{
				return null;
			}
			return ((IStructuredMessage)d).ToSILASMessage();
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00005571 File Offset: 0x00004571
		private static IDictionary TypeToTypeInfo
		{
			get
			{
				if (StructuredMessage._TypeToTypeInfo == null)
				{
					StructuredMessage._TypeToTypeInfo = new Hashtable(30);
				}
				return StructuredMessage._TypeToTypeInfo;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000558C File Offset: 0x0000458C
		private static ArrayList LazyAddList(IDictionary addTo, object key)
		{
			ArrayList arrayList = (ArrayList)addTo[key];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				addTo[key] = arrayList;
			}
			return arrayList;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000055B8 File Offset: 0x000045B8
		private static StructuredMessage.TypeInfo GetTypeInfo(Type theClass)
		{
			StructuredMessage.TypeInfo typeInfo = (StructuredMessage.TypeInfo)StructuredMessage.TypeToTypeInfo[theClass];
			if (typeInfo == null)
			{
				typeInfo = new StructuredMessage.TypeInfo();
				StructuredMessage.TypeToTypeInfo[theClass] = typeInfo;
				typeInfo.SubmessagesAre = SubmessagesAreAttribute.Get(theClass);
				FieldInfo[] array = StructuredMessage.DeepGetFields(theClass, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in array)
				{
					if (!fieldInfo.IsNotSerialized && !fieldInfo.DeclaringType.Equals(typeof(StructuredMessage)))
					{
						string name = StructuredMessage.KeyNameAttribute.GetName(fieldInfo);
						if (typeof(StructuredMessage).IsAssignableFrom(fieldInfo.FieldType))
						{
							StructuredMessage.LazyAddList(typeInfo.MessageFieldToFieldInfo, name).Add(fieldInfo);
						}
						else
						{
							if (fieldInfo.FieldType != typeof(string))
							{
								throw new Exception(string.Format("Field {0}.{1} is not a string;  all fields in a structured message must be strings or derived from StructuredMessage.", theClass.FullName, fieldInfo.Name));
							}
							StructuredMessage.LazyAddList(typeInfo.ValueFieldToFieldInfo, name).Add(fieldInfo);
						}
						typeInfo.MessageFieldToSubmessageType[name] = SubmessagesAreAttribute.Get(fieldInfo);
					}
				}
			}
			return typeInfo;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000056D3 File Offset: 0x000046D3
		private static IDictionary GetFieldToFieldInfoDict(Type theClass, bool values)
		{
			if (!values)
			{
				return StructuredMessage.GetTypeInfo(theClass).MessageFieldToFieldInfo;
			}
			return StructuredMessage.GetTypeInfo(theClass).ValueFieldToFieldInfo;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000056F0 File Offset: 0x000046F0
		private static FieldInfo[] DeepGetFields(Type on, BindingFlags flags)
		{
			flags |= BindingFlags.DeclaredOnly;
			ArrayList arrayList = new ArrayList();
			while (on != typeof(object))
			{
				arrayList.AddRange(on.GetFields(flags));
				on = on.BaseType;
			}
			FieldInfo[] array = new FieldInfo[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005740 File Offset: 0x00004740
		private static ArrayList GetReflectionInfo(Type theClass, string key, bool values)
		{
			if (values)
			{
				return (ArrayList)StructuredMessage.GetTypeInfo(theClass).ValueFieldToFieldInfo[key];
			}
			return (ArrayList)StructuredMessage.GetTypeInfo(theClass).MessageFieldToFieldInfo[key];
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005772 File Offset: 0x00004772
		private object GetFromInfo(FieldInfo info)
		{
			return info.GetValue(this);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000577C File Offset: 0x0000477C
		private object Get(string key, object defaultValue, bool failOnNotFound, bool values)
		{
			IDictionary dictionary = values ? this.Values : this.Messages;
			if (dictionary.Contains(key))
			{
				return dictionary[key];
			}
			ArrayList reflectionInfo = StructuredMessage.GetReflectionInfo(base.GetType(), key, values);
			if (reflectionInfo != null)
			{
				return this.GetFromInfo((FieldInfo)reflectionInfo[0]);
			}
			if (failOnNotFound)
			{
				throw new ArgumentException(string.Format("Key \"{0}\" not found.", key));
			}
			return defaultValue;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000057E8 File Offset: 0x000047E8
		private static void PutViaInfo(object obj, FieldInfo info, object value)
		{
			if (info.IsInitOnly)
			{
				throw new CannotSetReadonlyFieldException(string.Format("Unable to set field {0} in class {1} because it is read-only.", info.Name, obj.GetType().FullName));
			}
			try
			{
				if (info.FieldType.IsEnum && value is string)
				{
					value = Enum.Parse(info.FieldType, (string)value, true);
				}
				if (value != null && (info.FieldType.IsPrimitive || info.FieldType == StructuredMessage.String_Type))
				{
					info.SetValue(obj, Convert.ChangeType(value, info.FieldType));
				}
				else
				{
					try
					{
						info.SetValue(obj, value);
					}
					catch
					{
						info.SetValue(obj, Convert.ChangeType(value, info.FieldType));
					}
				}
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(string.Format("Unable to set field {0} in class {1} because the data is of type {2} and the field is of type {3}.", new object[]
				{
					info.Name,
					obj.GetType().FullName,
					value.GetType().Name,
					info.FieldType.Name
				}));
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Unable to set field {0} in class {1}: {2}", info.Name, obj.GetType().FullName, ex.Message));
			}
		}

		// Token: 0x0400004E RID: 78
		private const string ERR_FIELD_NOT_A_STRING = "Field {0}.{1} is not a string;  all fields in a structured message must be strings or derived from StructuredMessage.";

		// Token: 0x0400004F RID: 79
		[NonSerialized]
		protected IDictionary Values;

		// Token: 0x04000050 RID: 80
		[NonSerialized]
		protected IDictionary Messages;

		// Token: 0x04000051 RID: 81
		private StructuredMessage.StructuredMessageDict ValuesDict;

		// Token: 0x04000052 RID: 82
		private StructuredMessage.StructuredMessageDict MessagesDict;

		// Token: 0x04000053 RID: 83
		[ThreadStatic]
		private static IDictionary _TypeToTypeInfo;

		// Token: 0x04000054 RID: 84
		private static readonly Type String_Type = typeof(string);

		// Token: 0x02000017 RID: 23
		private class TypeInfo
		{
			// Token: 0x04000055 RID: 85
			public IDictionary MessageFieldToFieldInfo = new Hashtable();

			// Token: 0x04000056 RID: 86
			public IDictionary ValueFieldToFieldInfo = new Hashtable();

			// Token: 0x04000057 RID: 87
			public IDictionary MessageFieldToSubmessageType = new Hashtable();

			// Token: 0x04000058 RID: 88
			public Type SubmessagesAre;
		}

		// Token: 0x02000018 RID: 24
		protected class Helpers
		{
			// Token: 0x06000103 RID: 259 RVA: 0x00005976 File Offset: 0x00004976
			private Helpers()
			{
			}

			// Token: 0x06000104 RID: 260 RVA: 0x00005980 File Offset: 0x00004980
			public static object EnumGet(Type enumType, Enum unknownVal, string from)
			{
				object obj = EnumLabel.LabelToEnum(enumType, from);
				if (obj == null)
				{
					return unknownVal;
				}
				return obj;
			}

			// Token: 0x06000105 RID: 261 RVA: 0x0000599C File Offset: 0x0000499C
			public static StructuredMessage MakeAllStringsEmpty(StructuredMessage msg)
			{
				StructuredMessage.TypeInfo typeInfo = StructuredMessage.GetTypeInfo(msg.GetType());
				foreach (object obj in typeInfo.ValueFieldToFieldInfo)
				{
					foreach (object obj2 in ((ArrayList)((DictionaryEntry)obj).Value))
					{
						FieldInfo fieldInfo = (FieldInfo)obj2;
						fieldInfo.SetValue(msg, "");
					}
				}
				foreach (object obj3 in typeInfo.MessageFieldToFieldInfo)
				{
					foreach (object obj4 in ((ArrayList)((DictionaryEntry)obj3).Value))
					{
						FieldInfo fieldInfo2 = (FieldInfo)obj4;
						StructuredMessage structuredMessage = (StructuredMessage)fieldInfo2.GetValue(msg);
						if (structuredMessage != null)
						{
							StructuredMessage.Helpers.MakeAllStringsEmpty(structuredMessage);
						}
					}
				}
				return msg;
			}
		}

		// Token: 0x02000019 RID: 25
		private class StructuredMessageDict : IDictionary, ICollection, IEnumerable
		{
			// Token: 0x06000106 RID: 262 RVA: 0x00005B10 File Offset: 0x00004B10
			public StructuredMessageDict(StructuredMessage outerMessage, bool values)
			{
				this.OuterMessage = outerMessage;
				this.BasedOn = (values ? outerMessage.Values : outerMessage.Messages);
				this.ContainsStrings = values;
			}

			// Token: 0x06000107 RID: 263 RVA: 0x00005B40 File Offset: 0x00004B40
			private string MustBeStringKey(object key)
			{
				if (!(key is string))
				{
					throw new ArgumentException("Structured message keys must be strings.");
				}
				string text = (string)key;
				if (text.IndexOf('|') != -1)
				{
					throw new ArgumentException("Structured message keys cannot contain a bar (|).");
				}
				return (string)key;
			}

			// Token: 0x06000108 RID: 264 RVA: 0x00005B83 File Offset: 0x00004B83
			private IDictionary GetFieldToFieldInfoDict()
			{
				return StructuredMessage.GetFieldToFieldInfoDict(this.OuterMessage.GetType(), this.ContainsStrings);
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000109 RID: 265 RVA: 0x00005B9B File Offset: 0x00004B9B
			public int Count
			{
				get
				{
					return this.BasedOn.Count + this.GetFieldToFieldInfoDict().Count;
				}
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00005BB4 File Offset: 0x00004BB4
			bool IDictionary.Contains(object key)
			{
				string key2 = this.MustBeStringKey(key);
				return this.BasedOn.Contains(key) || StructuredMessage.GetReflectionInfo(this.OuterMessage.GetType(), key2, this.ContainsStrings) != null;
			}

			// Token: 0x0600010B RID: 267 RVA: 0x00005BF6 File Offset: 0x00004BF6
			void IDictionary.Add(object key, object value)
			{
				this.MustBeStringKey(key);
				this.OuterMessage.Put((string)key, value);
			}

			// Token: 0x0600010C RID: 268 RVA: 0x00005C12 File Offset: 0x00004C12
			void IDictionary.Clear()
			{
				this.BasedOn.Clear();
			}

			// Token: 0x0600010D RID: 269 RVA: 0x00005C1F File Offset: 0x00004C1F
			IDictionaryEnumerator IDictionary.GetEnumerator()
			{
				return new StructuredMessage.StructuredMessageDict.StructuredMessageEnumerator(this);
			}

			// Token: 0x0600010E RID: 270 RVA: 0x00005C28 File Offset: 0x00004C28
			void IDictionary.Remove(object key)
			{
				this.MustBeStringKey(key);
				if (this.BasedOn.Contains(key))
				{
					this.BasedOn.Remove(key);
					return;
				}
				if (StructuredMessage.GetReflectionInfo(base.GetType(), (string)key, this.ContainsStrings) != null)
				{
					throw new Exception(string.Format("Key \"{0}\" is a field and cannot be removed.", key));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x0600010F RID: 271 RVA: 0x00005C82 File Offset: 0x00004C82
			bool IDictionary.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x06000110 RID: 272 RVA: 0x00005C85 File Offset: 0x00004C85
			bool IDictionary.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x06000111 RID: 273 RVA: 0x00005C88 File Offset: 0x00004C88
			ICollection IDictionary.Values
			{
				get
				{
					IDictionary fieldToFieldInfoDict = this.GetFieldToFieldInfoDict();
					ArrayList arrayList = new ArrayList(fieldToFieldInfoDict.Count + this.BasedOn.Count);
					foreach (object obj in fieldToFieldInfoDict)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						arrayList.Add(this.OuterMessage.GetFromInfo((FieldInfo)((ArrayList)dictionaryEntry.Value)[0]));
					}
					foreach (object obj2 in this.BasedOn)
					{
						arrayList.Add(((DictionaryEntry)obj2).Value);
					}
					return arrayList;
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000112 RID: 274 RVA: 0x00005D7C File Offset: 0x00004D7C
			ICollection IDictionary.Keys
			{
				get
				{
					IDictionary fieldToFieldInfoDict = this.GetFieldToFieldInfoDict();
					ArrayList arrayList = new ArrayList(fieldToFieldInfoDict.Count + this.BasedOn.Count);
					foreach (object obj in fieldToFieldInfoDict)
					{
						arrayList.Add(((FieldInfo)((ArrayList)((DictionaryEntry)obj).Value)[0]).Name);
					}
					foreach (object obj2 in this.BasedOn)
					{
						arrayList.Add(((DictionaryEntry)obj2).Key);
					}
					return arrayList;
				}
			}

			// Token: 0x06000113 RID: 275 RVA: 0x00005E6C File Offset: 0x00004E6C
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IDictionary)this).GetEnumerator();
			}

			// Token: 0x06000114 RID: 276 RVA: 0x00005E74 File Offset: 0x00004E74
			void ICollection.CopyTo(Array array, int index)
			{
				throw new NotSupportedException("This class cannot be copied to an array because it has keys and values.");
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000115 RID: 277 RVA: 0x00005E80 File Offset: 0x00004E80
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x06000116 RID: 278 RVA: 0x00005E83 File Offset: 0x00004E83
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700003A RID: 58
			object IDictionary.this[object key]
			{
				get
				{
					return this.OuterMessage.Get(this.MustBeStringKey(key), null, false, this.ContainsStrings);
				}
				set
				{
					this.OuterMessage.Put(this.MustBeStringKey(key), value);
				}
			}

			// Token: 0x04000059 RID: 89
			private StructuredMessage OuterMessage;

			// Token: 0x0400005A RID: 90
			private IDictionary BasedOn;

			// Token: 0x0400005B RID: 91
			private bool ContainsStrings;

			// Token: 0x0200001A RID: 26
			private class StructuredMessageEnumerator : IDictionaryEnumerator, IEnumerator
			{
				// Token: 0x1700003B RID: 59
				// (get) Token: 0x06000119 RID: 281 RVA: 0x00005EB7 File Offset: 0x00004EB7
				public DictionaryEntry Entry
				{
					get
					{
						if (this.InFields)
						{
							return new DictionaryEntry(this.Key, this.Value);
						}
						return this.CurrentEnum.Entry;
					}
				}

				// Token: 0x1700003C RID: 60
				// (get) Token: 0x0600011A RID: 282 RVA: 0x00005EE0 File Offset: 0x00004EE0
				public object Value
				{
					get
					{
						if (this.InFields)
						{
							return this.EnumThis.OuterMessage.GetFromInfo((FieldInfo)((ArrayList)this.CurrentEnum.Entry.Value)[0]);
						}
						return this.CurrentEnum.Entry.Value;
					}
				}

				// Token: 0x1700003D RID: 61
				// (get) Token: 0x0600011B RID: 283 RVA: 0x00005F3C File Offset: 0x00004F3C
				public object Key
				{
					get
					{
						return this.CurrentEnum.Key;
					}
				}

				// Token: 0x0600011C RID: 284 RVA: 0x00005F49 File Offset: 0x00004F49
				public StructuredMessageEnumerator(StructuredMessage.StructuredMessageDict objectToEnumerate)
				{
					this.EnumThis = objectToEnumerate;
					this.Reset();
				}

				// Token: 0x0600011D RID: 285 RVA: 0x00005F5E File Offset: 0x00004F5E
				public void Reset()
				{
					this.InFields = true;
					this.CurrentEnum = this.EnumThis.GetFieldToFieldInfoDict().GetEnumerator();
				}

				// Token: 0x0600011E RID: 286 RVA: 0x00005F80 File Offset: 0x00004F80
				public bool MoveNext()
				{
					bool flag = this.CurrentEnum.MoveNext();
					if (!flag && this.InFields)
					{
						this.InFields = false;
						this.CurrentEnum = this.EnumThis.BasedOn.GetEnumerator();
						flag = this.CurrentEnum.MoveNext();
					}
					return flag;
				}

				// Token: 0x1700003E RID: 62
				// (get) Token: 0x0600011F RID: 287 RVA: 0x00005FCE File Offset: 0x00004FCE
				public DictionaryEntry Current
				{
					get
					{
						return this.Entry;
					}
				}

				// Token: 0x1700003F RID: 63
				// (get) Token: 0x06000120 RID: 288 RVA: 0x00005FD6 File Offset: 0x00004FD6
				object IEnumerator.Current
				{
					get
					{
						return this.Entry;
					}
				}

				// Token: 0x0400005C RID: 92
				private bool InFields;

				// Token: 0x0400005D RID: 93
				private StructuredMessage.StructuredMessageDict EnumThis;

				// Token: 0x0400005E RID: 94
				private IDictionaryEnumerator CurrentEnum;
			}
		}

		// Token: 0x0200001B RID: 27
		[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
		public class KeyNameAttribute : Attribute
		{
			// Token: 0x17000040 RID: 64
			// (get) Token: 0x06000121 RID: 289 RVA: 0x00005FE3 File Offset: 0x00004FE3
			// (set) Token: 0x06000122 RID: 290 RVA: 0x00005FEB File Offset: 0x00004FEB
			public string Name
			{
				get
				{
					return this._Name;
				}
				set
				{
					this._Name = value;
				}
			}

			// Token: 0x06000123 RID: 291 RVA: 0x00005FF4 File Offset: 0x00004FF4
			public KeyNameAttribute(string name)
			{
				this._Name = name;
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00006003 File Offset: 0x00005003
			internal static string GetName(FieldInfo field)
			{
				if (field.IsDefined(typeof(StructuredMessage.KeyNameAttribute), false))
				{
					return ((StructuredMessage.KeyNameAttribute)Attribute.GetCustomAttribute(field, typeof(StructuredMessage.KeyNameAttribute))).Name;
				}
				return field.Name;
			}

			// Token: 0x0400005F RID: 95
			private string _Name;
		}

		// Token: 0x0200001C RID: 28
		[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
		public class IncludeWhenBlankAttribute : Attribute
		{
		}
	}
}
