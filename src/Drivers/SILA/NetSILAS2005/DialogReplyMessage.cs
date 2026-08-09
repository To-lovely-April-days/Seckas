using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200005C RID: 92
	public class DialogReplyMessage : AddressedMessage
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000A630 File Offset: 0x00009630
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000A642 File Offset: 0x00009642
		public bool Success
		{
			get
			{
				return this._Success == "True";
			}
			set
			{
				this._Success = (value ? "True" : "False");
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000A659 File Offset: 0x00009659
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000A66B File Offset: 0x0000966B
		public bool Changed
		{
			get
			{
				return this._Changed == "True";
			}
			set
			{
				this._Changed = (value ? "True" : "False");
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000A682 File Offset: 0x00009682
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000A68A File Offset: 0x0000968A
		public string ErrorText
		{
			get
			{
				return this._ErrorText;
			}
			set
			{
				this._ErrorText = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000A693 File Offset: 0x00009693
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000A69B File Offset: 0x0000969B
		public StructuredStackTrace StackTrace
		{
			get
			{
				return this._StackTrace;
			}
			set
			{
				this._StackTrace = value;
			}
		}

		// Token: 0x0400010C RID: 268
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x0400010D RID: 269
		[StructuredMessage.KeyNameAttribute("Changed?")]
		private string _Changed = "";

		// Token: 0x0400010E RID: 270
		[StructuredMessage.KeyNameAttribute("Error Text")]
		private string _ErrorText = "";

		// Token: 0x0400010F RID: 271
		[StructuredMessage.KeyNameAttribute("Stack Trace")]
		private StructuredStackTrace _StackTrace;
	}
}
