using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000046 RID: 70
	public class UnloadReply : AddressedMessage
	{
		// Token: 0x06000277 RID: 631 RVA: 0x00009E93 File Offset: 0x00008E93
		public  static explicit operator UnloadReply(SILASMessage msg)
		{
			return (UnloadReply)StructuredMessage.LoadFrom(msg, typeof(UnloadReply));
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00009EAA File Offset: 0x00008EAA
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00009EBC File Offset: 0x00008EBC
		public bool Unloading
		{
			get
			{
				return this._Unloading == "True";
			}
			set
			{
				this._Unloading = (value ? "True" : "False");
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00009ED3 File Offset: 0x00008ED3
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00009EDB File Offset: 0x00008EDB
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

		// Token: 0x040000C9 RID: 201
		public const string MessageType = "Unload Reply";

		// Token: 0x040000CA RID: 202
		[StructuredMessage.KeyNameAttribute("Unloading?")]
		private string _Unloading = "True";

		// Token: 0x040000CB RID: 203
		[StructuredMessage.KeyNameAttribute("Reason Text")]
		private string _ReasonText = "";
	}
}
