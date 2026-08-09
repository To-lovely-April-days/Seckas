using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace Sagian.SILAS2005
{
	// Token: 0x02000043 RID: 67
	public sealed class SILASMessage : ICloneable
	{
		// Token: 0x06000247 RID: 583 RVA: 0x0000950C File Offset: 0x0000850C
		public SILASMessage()
		{
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000952C File Offset: 0x0000852C
		public SILASMessage(params string[] keysAndValues)
		{
			if (keysAndValues.Length % 2 != 0)
			{
				throw new ArgumentException("You must pass an even number of arguments to the SILASMessage constructor.", "keysAndValues");
			}
			for (int i = 0; i < keysAndValues.Length; i += 2)
			{
				this[keysAndValues[i]] = keysAndValues[i + 1];
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00009588 File Offset: 0x00008588
		public void Clear()
		{
			this._Values.Clear();
			this._Messages.Clear();
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000095A0 File Offset: 0x000085A0
		public ICollection ValueKeys
		{
			get
			{
				return this._Values.Keys;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600024B RID: 587 RVA: 0x000095AD File Offset: 0x000085AD
		public ICollection MessageKeys
		{
			get
			{
				return this._Messages.Keys;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600024C RID: 588 RVA: 0x000095BA File Offset: 0x000085BA
		public int MessageCount
		{
			get
			{
				return this._Messages.Count;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600024D RID: 589 RVA: 0x000095C7 File Offset: 0x000085C7
		public int ValueCount
		{
			get
			{
				return this._Values.Count;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600024E RID: 590 RVA: 0x000095D4 File Offset: 0x000085D4
		public IEnumerable Values
		{
			get
			{
				return this._Values;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600024F RID: 591 RVA: 0x000095DC File Offset: 0x000085DC
		public IEnumerable Messages
		{
			get
			{
				return this._Messages;
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000095E4 File Offset: 0x000085E4
		public string Value(string key)
		{
			string text = (string)this._Values[key];
			if (text == null)
			{
				return "";
			}
			return text;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00009610 File Offset: 0x00008610
		public string Value(string key, string defaultVal)
		{
			string text = (string)this._Values[key];
			if (text == null)
			{
				return defaultVal;
			}
			return text;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00009635 File Offset: 0x00008635
		public SILASMessage Message(string key)
		{
			return (SILASMessage)this._Messages[key];
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00009648 File Offset: 0x00008648
		public bool ContainsValue(string key)
		{
			return this._Values.Contains(key);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00009656 File Offset: 0x00008656
		public bool ContainsMessage(string key)
		{
			return this._Messages.Contains(key);
		}

		// Token: 0x17000076 RID: 118
		public string this[string key]
		{
			get
			{
				return this.Value(key);
			}
			set
			{
				this._Values[key] = value;
			}
		}

		// Token: 0x17000077 RID: 119
		public string this[string key, string defaultVal]
		{
			get
			{
				return this.Value(key, defaultVal);
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00009688 File Offset: 0x00008688
		public SILASMessage AddMessage(string key)
		{
			SILASMessage silasmessage = this.Message(key);
			if (silasmessage == null)
			{
				silasmessage = new SILASMessage();
				this._Messages[key] = silasmessage;
			}
			return silasmessage;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000096B4 File Offset: 0x000086B4
		public SILASMessage AddMessage(string[] path)
		{
			if (path.Length == 0)
			{
				throw new Exception("AddMessage requires at least one element in the path.");
			}
			SILASMessage silasmessage = this;
			for (int i = 0; i < path.Length; i++)
			{
				SILASMessage silasmessage2 = silasmessage.Message(path[i]);
				if (silasmessage2 == null)
				{
					silasmessage2 = new SILASMessage();
					silasmessage.SetMessage(path[i], silasmessage2);
				}
				silasmessage = silasmessage2;
			}
			return silasmessage;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00009701 File Offset: 0x00008701
		public void SetMessage(string key, SILASMessage msg)
		{
			this._Messages[key] = msg;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00009710 File Offset: 0x00008710
		public void RemoveValue(string key)
		{
			this._Values.Remove(key);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000971E File Offset: 0x0000871E
		public void RemoveMessage(string key)
		{
			this._Messages.Remove(key);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000972C File Offset: 0x0000872C
		public string GetValue(params string[] path)
		{
			if (path.Length == 0)
			{
				throw new Exception("GetValue requires at least one element in the path.");
			}
			SILASMessage silasmessage = this;
			for (int i = 0; i < path.Length - 1; i++)
			{
				silasmessage = silasmessage.Message(path[i]);
				if (silasmessage == null)
				{
					return "";
				}
			}
			return silasmessage[path[path.Length - 1]];
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000977C File Offset: 0x0000877C
		public void SetValue(string value, string[] path)
		{
			if (path.Length == 0)
			{
				throw new Exception("SetValue requires at least one element in the path.");
			}
			SILASMessage silasmessage = this;
			for (int i = 0; i < path.Length - 1; i++)
			{
				silasmessage = silasmessage.AddMessage(path[i]);
			}
			silasmessage[path[path.Length - 1]] = value;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000097C4 File Offset: 0x000087C4
		public SILASMessage GetMessage(params string[] path)
		{
			if (path.Length == 0)
			{
				throw new Exception("GetMessage requires at least one element in the path.");
			}
			SILASMessage silasmessage = this;
			for (int i = 0; i < path.Length; i++)
			{
				silasmessage = silasmessage.Message(path[i]);
				if (silasmessage == null)
				{
					return null;
				}
			}
			return silasmessage;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00009804 File Offset: 0x00008804
		private static int ReadInt32(Stream stream)
		{
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			int num3 = stream.ReadByte();
			int num4 = stream.ReadByte();
			return num | num2 << 8 | num3 << 16 | num4 << 24;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000983C File Offset: 0x0000883C
		private static BinaryReader ReadHeader(Stream stream)
		{
			int num = SILASMessage.ReadInt32(stream);
			if (num != 8)
			{
				throw new Exception("SILAS message has an invalid header.");
			}
			int num2 = SILASMessage.ReadInt32(stream);
			if (num2 != 1)
			{
				throw new Exception("SILAS message version is not 1.");
			}
			switch (SILASMessage.ReadInt32(stream))
			{
			case 1:
				return new BinaryReader(stream, Encoding.Default);
			case 2:
				return new BinaryReader(stream, Encoding.Unicode);
			default:
				throw new Exception("SILAS message character size is invalid.");
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000098B4 File Offset: 0x000088B4
		private static string ReadNodeName(BinaryReader br)
		{
			StringBuilder stringBuilder = new StringBuilder(10);
			for (;;)
			{
				char c = br.ReadChar();
				if (c == '|')
				{
					break;
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000098E8 File Offset: 0x000088E8
		private static SILASMessage ReadNodeSansName(BinaryReader br)
		{
			SILASMessage silasmessage = new SILASMessage();
			int num = br.ReadInt32();
			int num2 = br.ReadInt32();
			int num3 = (int)br.BaseStream.Position + num2;
			while (br.BaseStream.Position != (long)num3)
			{
				string key = SILASMessage.ReadNodeName(br);
				string value = new string(br.ReadChars(br.ReadInt32()));
				silasmessage[key] = value;
			}
			for (int i = 0; i < num; i++)
			{
				string key2 = SILASMessage.ReadNodeName(br);
				silasmessage.SetMessage(key2, SILASMessage.ReadNodeSansName(br));
			}
			return silasmessage;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00009978 File Offset: 0x00008978
		public static SILASMessage FromOldMsg(byte[] flatMsg)
		{
			new SILASMessage();
			SILASMessage result;
			using (BinaryReader binaryReader = SILASMessage.ReadHeader(new MemoryStream(flatMsg, false)))
			{
				if (SILASMessage.ReadNodeName(binaryReader) != "Root")
				{
					throw new Exception("The SILAS message is invalid.");
				}
				result = SILASMessage.ReadNodeSansName(binaryReader);
			}
			return result;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x000099DC File Offset: 0x000089DC
		private static void WriteHeader(BinaryWriter bw)
		{
			bw.Write(8);
			bw.Write(1);
			int value = SILASMessage.WriteUnicode ? 2 : 1;
			bw.Write(value);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00009A0A File Offset: 0x00008A0A
		private static void WriteKey(BinaryWriter bw, string key)
		{
			if (key.IndexOf('|') != -1)
			{
				throw new Exception("SILAS message keys cannot have the bar character (|) in them.");
			}
			bw.Write(key.ToCharArray());
			bw.Write('|');
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00009A38 File Offset: 0x00008A38
		private static void WriteNode(BinaryWriter bw, SILASMessage msg)
		{
			bw.Write(msg.MessageCount);
			int num = (int)bw.BaseStream.Position;
			bw.Write(0);
			foreach (object obj in msg.Values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				SILASMessage.WriteKey(bw, (string)dictionaryEntry.Key);
				string text = (dictionaryEntry.Value == null) ? "" : ((string)dictionaryEntry.Value);
				bw.Write(text.Length);
				bw.Write(text.ToCharArray());
			}
			int num2 = (int)bw.BaseStream.Position;
			int value = num2 - num - 4;
			bw.BaseStream.Seek((long)num, SeekOrigin.Begin);
			bw.Write(value);
			bw.Seek(num2, SeekOrigin.Begin);
			foreach (object obj2 in msg.Messages)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				SILASMessage.WriteKey(bw, (string)dictionaryEntry2.Key);
				SILASMessage.WriteNode(bw, (SILASMessage)dictionaryEntry2.Value);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00009B9C File Offset: 0x00008B9C
		static SILASMessage()
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Beckman Coulter, Inc.\\SILAS", false))
			{
				SILASMessage.WriteUnicode = (registryKey != null && (int)registryKey.GetValue("VersionInt", 0) >= 401000);
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00009C04 File Offset: 0x00008C04
		public static byte[] ToOldMsg(SILASMessage msg)
		{
			MemoryStream memoryStream = new MemoryStream();
			byte[] buffer;
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, SILASMessage.WriteUnicode ? Encoding.Unicode : Encoding.Default))
			{
				SILASMessage.WriteHeader(binaryWriter);
				SILASMessage.WriteKey(binaryWriter, "Root");
				SILASMessage.WriteNode(binaryWriter, msg);
				buffer = memoryStream.GetBuffer();
			}
			return buffer;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009C70 File Offset: 0x00008C70
		public SILASMessage Clone()
		{
			SILASMessage silasmessage = new SILASMessage();
			silasmessage._Values = (Hashtable)this._Values.Clone();
			foreach (object obj in this._Messages)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				silasmessage._Messages[dictionaryEntry.Key] = ((SILASMessage)dictionaryEntry.Value).Clone();
			}
			return silasmessage;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00009D04 File Offset: 0x00008D04
		public void MergeInto(SILASMessage to)
		{
			this.MergeInto(to, true);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00009D10 File Offset: 0x00008D10
		public void MergeInto(SILASMessage to, bool mergeSubmessages)
		{
			foreach (object obj in this._Values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				to[(string)dictionaryEntry.Key] = (string)dictionaryEntry.Value;
			}
			foreach (object obj2 in this._Messages)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				string key = (string)dictionaryEntry2.Key;
				SILASMessage silasmessage = (SILASMessage)dictionaryEntry2.Value;
				SILASMessage silasmessage2 = to.Message(key);
				if (silasmessage2 == null || !mergeSubmessages)
				{
					to.SetMessage(key, silasmessage.Clone());
				}
				else
				{
					silasmessage.MergeInto(silasmessage2);
				}
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00009E10 File Offset: 0x00008E10
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x040000C2 RID: 194
		private Hashtable _Values = CollectionsUtil.CreateCaseInsensitiveHashtable();

		// Token: 0x040000C3 RID: 195
		private Hashtable _Messages = CollectionsUtil.CreateCaseInsensitiveHashtable();

		// Token: 0x040000C4 RID: 196
		private static readonly bool WriteUnicode;
	}
}
