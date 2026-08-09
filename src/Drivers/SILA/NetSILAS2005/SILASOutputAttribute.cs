using System;

namespace Sagian.SILAS2005
{
	// Token: 0x020000BB RID: 187
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class SILASOutputAttribute : Attribute
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0000E3DC File Offset: 0x0000D3DC
		public string TranslationName
		{
			get
			{
				return this._TranslationName;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0000E3E4 File Offset: 0x0000D3E4
		public string From
		{
			get
			{
				return this._From;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0000E3EC File Offset: 0x0000D3EC
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0000E3F4 File Offset: 0x0000D3F4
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0000E3FD File Offset: 0x0000D3FD
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0000E405 File Offset: 0x0000D405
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

		// Token: 0x0600052B RID: 1323 RVA: 0x0000E40E File Offset: 0x0000D40E
		public SILASOutputAttribute(string translationName)
		{
			this._TranslationName = translationName;
			this._NewTranslation = false;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000E424 File Offset: 0x0000D424
		public SILASOutputAttribute(string to, string from, string type)
		{
			this._From = from;
			this._To = to;
			this._Type = type;
			this._NewTranslation = true;
			this._TranslationName = Guid.NewGuid().ToString();
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0000E46C File Offset: 0x0000D46C
		public SILASOutputAttribute(string translationName, string to, string from, string type)
		{
			this._From = from;
			this._To = to;
			this._Type = type;
			this._TranslationName = translationName;
			this._NewTranslation = true;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000E498 File Offset: 0x0000D498
		internal Translation MakeTranslation(SILASPortal portal)
		{
			if (this._NewTranslation)
			{
				return portal.Translations.Add(this.TranslationName, this.To, this.From, this.Type);
			}
			return portal.Translations.NeedTranslation(this.TranslationName);
		}

		// Token: 0x04000216 RID: 534
		private bool _NewTranslation;

		// Token: 0x04000217 RID: 535
		private string _TranslationName;

		// Token: 0x04000218 RID: 536
		private string _From;

		// Token: 0x04000219 RID: 537
		private string _To;

		// Token: 0x0400021A RID: 538
		private string _Type;
	}
}
