using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200007F RID: 127
	public class MessageAddress : StructuredMessage
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x0000B7E9 File Offset: 0x0000A7E9
		public void Set(string fromName, string toName, string msgType)
		{
			this._FromName = fromName;
			this._ToName = toName;
			this._MsgType = msgType;
			this._ToType = "*";
			this._FromType = "*";
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000B816 File Offset: 0x0000A816
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000B81E File Offset: 0x0000A81E
		public string FromName
		{
			get
			{
				return this._FromName;
			}
			set
			{
				this._FromName = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000B827 File Offset: 0x0000A827
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0000B82F File Offset: 0x0000A82F
		public string ToName
		{
			get
			{
				return this._ToName;
			}
			set
			{
				this._ToName = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000B838 File Offset: 0x0000A838
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000B840 File Offset: 0x0000A840
		public string FromType
		{
			get
			{
				return this._FromType;
			}
			set
			{
				this._FromType = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000B849 File Offset: 0x0000A849
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000B851 File Offset: 0x0000A851
		public string ToType
		{
			get
			{
				return this._ToType;
			}
			set
			{
				this._ToType = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000B85A File Offset: 0x0000A85A
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000B862 File Offset: 0x0000A862
		public string MsgType
		{
			get
			{
				return this._MsgType;
			}
			set
			{
				this._MsgType = value;
			}
		}

		// Token: 0x04000197 RID: 407
		[StructuredMessage.KeyNameAttribute("FromName")]
		private string _FromName = "";

		// Token: 0x04000198 RID: 408
		[StructuredMessage.KeyNameAttribute("ToName")]
		private string _ToName = "";

		// Token: 0x04000199 RID: 409
		[StructuredMessage.KeyNameAttribute("FromType")]
		private string _FromType = "";

		// Token: 0x0400019A RID: 410
		[StructuredMessage.KeyNameAttribute("ToType")]
		private string _ToType = "";

		// Token: 0x0400019B RID: 411
		[StructuredMessage.KeyNameAttribute("MsgType")]
		private string _MsgType = "";
	}
}
