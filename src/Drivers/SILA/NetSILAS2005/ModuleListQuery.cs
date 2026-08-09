using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000075 RID: 117
	public class ModuleListQuery : AddressedMessage
	{
		// Token: 0x06000391 RID: 913 RVA: 0x0000B33D File Offset: 0x0000A33D
		public  static explicit operator ModuleListQuery(SILASMessage msg)
		{
			return (ModuleListQuery)StructuredMessage.LoadFrom(msg, typeof(ModuleListQuery));
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0000B354 File Offset: 0x0000A354
		// (set) Token: 0x06000393 RID: 915 RVA: 0x0000B35C File Offset: 0x0000A35C
		public string MatchPath
		{
			get
			{
				return this._MatchPath;
			}
			set
			{
				this._MatchPath = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0000B365 File Offset: 0x0000A365
		// (set) Token: 0x06000395 RID: 917 RVA: 0x0000B36D File Offset: 0x0000A36D
		public string LeafValue
		{
			get
			{
				return this._LeafValue;
			}
			set
			{
				this._LeafValue = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000B376 File Offset: 0x0000A376
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0000B388 File Offset: 0x0000A388
		public bool Loaded
		{
			get
			{
				return this._Loaded == "True";
			}
			set
			{
				this._Loaded = (value ? "True" : "False");
			}
		}

		// Token: 0x0400017A RID: 378
		public const string MessageType = "Module List Query";

		// Token: 0x0400017B RID: 379
		[StructuredMessage.KeyNameAttribute("Match Path")]
		private string _MatchPath = "";

		// Token: 0x0400017C RID: 380
		[StructuredMessage.KeyNameAttribute("Leaf Value")]
		private string _LeafValue = "";

		// Token: 0x0400017D RID: 381
		[StructuredMessage.KeyNameAttribute("Loaded?")]
		private string _Loaded = "";
	}
}
