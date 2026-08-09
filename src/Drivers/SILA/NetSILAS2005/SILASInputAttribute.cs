using System;
using System.Collections;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x020000BC RID: 188
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class SILASInputAttribute : Attribute, IComparable
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x0000E4D8 File Offset: 0x0000D4D8
		public static bool TranslationRequestedBy(Type type, string translation)
		{
			foreach (object obj in SILASInputAttribute.GetInputs(type))
			{
				SILASInputAttribute.AttInfo attInfo = (SILASInputAttribute.AttInfo)obj;
				if (attInfo.Att.TranslationName == translation && attInfo.Att.InitiallyRequested)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000E554 File Offset: 0x0000D554
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0000E55C File Offset: 0x0000D55C
		public double Order
		{
			get
			{
				return this._Order;
			}
			set
			{
				this._Order = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000E565 File Offset: 0x0000D565
		public string TranslationName
		{
			get
			{
				return this._TranslationName;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000E56D File Offset: 0x0000D56D
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0000E575 File Offset: 0x0000D575
		public bool InitiallyRequested
		{
			get
			{
				return this._InitiallyRequested;
			}
			set
			{
				this._InitiallyRequested = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0000E57E File Offset: 0x0000D57E
		public string From
		{
			get
			{
				return this._From;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000E586 File Offset: 0x0000D586
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0000E58E File Offset: 0x0000D58E
		public string To
		{
			get
			{
				return this._To;
			}
			set
			{
				this._To = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0000E597 File Offset: 0x0000D597
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0000E59F File Offset: 0x0000D59F
		public string Type
		{
			get
			{
				return this._Type;
			}
			set
			{
				this._Type = value;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0000E5A8 File Offset: 0x0000D5A8
		public SILASInputAttribute(string translationName, bool initiallyRequested)
		{
			this._TranslationName = translationName;
			this._InitiallyRequested = initiallyRequested;
			this._NewTranslation = false;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0000E5C8 File Offset: 0x0000D5C8
		public SILASInputAttribute(string to, string from, string type)
		{
			this._From = from;
			this._To = to;
			this._Type = type;
			this._NewTranslation = true;
			this._TranslationName = Guid.NewGuid().ToString();
			this._InitiallyRequested = true;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0000E617 File Offset: 0x0000D617
		public SILASInputAttribute(string translationName, string to, string from, string type, bool initiallyRequested)
		{
			this._From = from;
			this._To = to;
			this._Type = type;
			this._TranslationName = translationName;
			this._InitiallyRequested = initiallyRequested;
			this._NewTranslation = true;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0000E64B File Offset: 0x0000D64B
		internal Translation MakeTranslation(SILASPortal portal)
		{
			if (this._NewTranslation)
			{
				return portal.Translations.Add(this.TranslationName, this.To, this.From, this.Type);
			}
			return portal.Translations[this.TranslationName];
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0000E68C File Offset: 0x0000D68C
		int IComparable.CompareTo(object obj)
		{
			SILASInputAttribute silasinputAttribute = (SILASInputAttribute)obj;
			if (silasinputAttribute.Order > this.Order)
			{
				return -1;
			}
			if (silasinputAttribute.Order < this.Order)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0000E6C4 File Offset: 0x0000D6C4
		internal static ArrayList GetInputs(Type targetType)
		{
			ArrayList arrayList = new ArrayList();
			Hashtable hashtable = new Hashtable();
			Type type = targetType;
			while (type != typeof(object))
			{
				Hashtable hashtable2 = new Hashtable();
				foreach (object obj in SILASInputAttribute.GetSortedDeclaredInputs(type))
				{
					SILASInputAttribute.AttInfo attInfo = (SILASInputAttribute.AttInfo)obj;
					if (!hashtable.ContainsKey(attInfo.Att.TranslationName))
					{
						arrayList.Add(attInfo);
						hashtable2[attInfo.Att.TranslationName] = null;
					}
				}
				type = type.BaseType;
				foreach (object obj2 in hashtable2)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					hashtable[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
			return arrayList;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0000E7D8 File Offset: 0x0000D7D8
		private static ArrayList GetSortedDeclaredInputs(Type type)
		{
			ArrayList arrayList = new ArrayList();
			foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				foreach (SILASInputAttribute att in (SILASInputAttribute[])Attribute.GetCustomAttributes(methodInfo, typeof(SILASInputAttribute)))
				{
					arrayList.Add(new SILASInputAttribute.AttInfo(methodInfo, att));
				}
			}
			arrayList.Sort();
			return arrayList;
		}

		// Token: 0x0400021B RID: 539
		private const BindingFlags AllDeclared = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x0400021C RID: 540
		private double _Order;

		// Token: 0x0400021D RID: 541
		private bool _NewTranslation;

		// Token: 0x0400021E RID: 542
		private string _TranslationName;

		// Token: 0x0400021F RID: 543
		private bool _InitiallyRequested;

		// Token: 0x04000220 RID: 544
		private string _From;

		// Token: 0x04000221 RID: 545
		private string _To;

		// Token: 0x04000222 RID: 546
		private string _Type;

		// Token: 0x020000BD RID: 189
		internal class AttInfo : IComparable
		{
			// Token: 0x06000541 RID: 1345 RVA: 0x0000E850 File Offset: 0x0000D850
			public AttInfo(MethodInfo method, SILASInputAttribute att)
			{
				this.Method = method;
				this.Att = att;
			}

			// Token: 0x06000542 RID: 1346 RVA: 0x0000E868 File Offset: 0x0000D868
			public int CompareTo(object obj)
			{
				SILASInputAttribute.AttInfo attInfo = (SILASInputAttribute.AttInfo)obj;
				return ((IComparable)this.Att).CompareTo(attInfo.Att);
			}

			// Token: 0x04000223 RID: 547
			public MethodInfo Method;

			// Token: 0x04000224 RID: 548
			public SILASInputAttribute Att;
		}
	}
}
