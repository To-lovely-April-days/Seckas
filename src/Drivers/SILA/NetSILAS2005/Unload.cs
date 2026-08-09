using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000045 RID: 69
	public class Unload : AddressedMessage
	{
		// Token: 0x06000271 RID: 625 RVA: 0x00009E3C File Offset: 0x00008E3C
		public  static explicit operator Unload(SILASMessage msg)
		{
			return (Unload)StructuredMessage.LoadFrom(msg, typeof(Unload));
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00009E53 File Offset: 0x00008E53
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00009E5B File Offset: 0x00008E5B
		public string Prejudice
		{
			get
			{
				return this._Prejudice;
			}
			set
			{
				this._Prejudice = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00009E64 File Offset: 0x00008E64
		// (set) Token: 0x06000275 RID: 629 RVA: 0x00009E6C File Offset: 0x00008E6C
		public string ReasonText
		{
			get
			{
				return this._ReasonText;
			}
			set
			{
				this._ReasonText = value;
			}
		}

		// Token: 0x040000C6 RID: 198
		public const string MessageType = "Unload";

		// Token: 0x040000C7 RID: 199
		[StructuredMessage.KeyNameAttribute("Prejudice")]
		private string _Prejudice = "";

		// Token: 0x040000C8 RID: 200
		[StructuredMessage.KeyNameAttribute("Reason Text")]
		private string _ReasonText = "";
	}
}
