using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000058 RID: 88
	public class EndRunReply : StructuredMessage
	{
		// Token: 0x060002CC RID: 716 RVA: 0x0000A497 File Offset: 0x00009497
		public  static explicit operator EndRunReply(SILASMessage msg)
		{
			return (EndRunReply)StructuredMessage.LoadFrom(msg, typeof(EndRunReply));
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000A4AE File Offset: 0x000094AE
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000A4C0 File Offset: 0x000094C0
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000A4D7 File Offset: 0x000094D7
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000A4DF File Offset: 0x000094DF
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000A4E8 File Offset: 0x000094E8
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000A4F0 File Offset: 0x000094F0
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000A4F9 File Offset: 0x000094F9
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000A51B File Offset: 0x0000951B
		public EndRunErrorReason ErrorReason
		{
			get
			{
				return (EndRunErrorReason)StructuredMessage.Helpers.EnumGet(typeof(EndRunErrorReason), EndRunErrorReason.Unknown, this._ErrorReason);
			}
			set
			{
				this._ErrorReason = EnumLabel.Get(value);
			}
		}

		// Token: 0x040000FE RID: 254
		public const string MessageType = "End Run Reply";

		// Token: 0x040000FF RID: 255
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x04000100 RID: 256
		[StructuredMessage.KeyNameAttribute("Error Text")]
		private string _ErrorText = "";

		// Token: 0x04000101 RID: 257
		[StructuredMessage.KeyNameAttribute("Stack Trace")]
		private StructuredStackTrace _StackTrace;

		// Token: 0x04000102 RID: 258
		[StructuredMessage.KeyNameAttribute("Error Reason")]
		private string _ErrorReason = "";
	}
}
