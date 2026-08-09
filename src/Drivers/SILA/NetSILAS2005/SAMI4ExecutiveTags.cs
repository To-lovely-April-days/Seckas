using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000082 RID: 130
	public class SAMI4ExecutiveTags : StructuredMessage
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000BA20 File Offset: 0x0000AA20
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000BA2D File Offset: 0x0000AA2D
		public int Family
		{
			get
			{
				return int.Parse(this._Family);
			}
			set
			{
				this._Family = value.ToString();
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000BA3C File Offset: 0x0000AA3C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000BA44 File Offset: 0x0000AA44
		public string Description
		{
			get
			{
				return this._Description;
			}
			set
			{
				this._Description = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000BA4D File Offset: 0x0000AA4D
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000BA5A File Offset: 0x0000AA5A
		public int ActionID
		{
			get
			{
				return int.Parse(this._ActionID);
			}
			set
			{
				this._ActionID = value.ToString();
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000BA69 File Offset: 0x0000AA69
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0000BA76 File Offset: 0x0000AA76
		public int NodeID
		{
			get
			{
				return int.Parse(this._NodeID);
			}
			set
			{
				this._NodeID = value.ToString();
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000BA85 File Offset: 0x0000AA85
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0000BA8D File Offset: 0x0000AA8D
		public string RunID
		{
			get
			{
				return this._RunID;
			}
			set
			{
				this._RunID = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000BA96 File Offset: 0x0000AA96
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0000BA9E File Offset: 0x0000AA9E
		public string UID
		{
			get
			{
				return this._UID;
			}
			set
			{
				this._UID = value;
			}
		}

		// Token: 0x0400019F RID: 415
		[StructuredMessage.KeyNameAttribute("Family")]
		private string _Family = "0";

		// Token: 0x040001A0 RID: 416
		[StructuredMessage.KeyNameAttribute("Action Description")]
		private string _Description = "";

		// Token: 0x040001A1 RID: 417
		[StructuredMessage.KeyNameAttribute("Action ID")]
		private string _ActionID;

		// Token: 0x040001A2 RID: 418
		[StructuredMessage.KeyNameAttribute("Node ID")]
		private string _NodeID;

		// Token: 0x040001A3 RID: 419
		[StructuredMessage.KeyNameAttribute("Run ID")]
		private string _RunID;

		// Token: 0x040001A4 RID: 420
		[StructuredMessage.KeyNameAttribute("UID")]
		private string _UID;
	}
}
