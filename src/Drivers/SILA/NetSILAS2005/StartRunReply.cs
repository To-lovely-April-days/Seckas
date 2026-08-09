using Sagian.Stable.Reflection;
using System;
namespace Sagian.SILAS2005
{
	// Token: 0x02000055 RID: 85
	public class StartRunReply : AddressedMessage
	{
		// Token: 0x060002BE RID: 702 RVA: 0x0000A3A7 File Offset: 0x000093A7
		public  static explicit operator StartRunReply(SILASMessage msg)
		{
			return (StartRunReply)StructuredMessage.LoadFrom(msg, typeof(StartRunReply));
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000A3BE File Offset: 0x000093BE
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x0000A3D0 File Offset: 0x000093D0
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000A3E7 File Offset: 0x000093E7
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000A3EF File Offset: 0x000093EF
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000A3F8 File Offset: 0x000093F8
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x0000A400 File Offset: 0x00009400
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000A409 File Offset: 0x00009409
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000A42B File Offset: 0x0000942B
		public StartRunErrorReason ErrorReason
		{
			get
			{
				return (StartRunErrorReason)StructuredMessage.Helpers.EnumGet(typeof(StartRunErrorReason), StartRunErrorReason.Unknown, this._ErrorReason);
			}
			set
			{
				this._ErrorReason = EnumLabel.Get(value);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000A43E File Offset: 0x0000943E
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000A446 File Offset: 0x00009446
		public virtual StructuredMessage RunParameters
		{
			get
			{
				return this._RunParameters;
			}
			set
			{
				this._RunParameters = value;
			}
		}

		// Token: 0x040000F3 RID: 243
		public const string MessageType = "Start Run Reply";

		// Token: 0x040000F4 RID: 244
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x040000F5 RID: 245
		[StructuredMessage.KeyNameAttribute("Error Text")]
		private string _ErrorText = "";

		// Token: 0x040000F6 RID: 246
		[StructuredMessage.KeyNameAttribute("Stack Trace")]
		private StructuredStackTrace _StackTrace;

		// Token: 0x040000F7 RID: 247
		[StructuredMessage.KeyNameAttribute("Error Reason")]
		private string _ErrorReason = "";

		// Token: 0x040000F8 RID: 248
		[StructuredMessage.KeyNameAttribute("Run Parameters")]
		private StructuredMessage _RunParameters;
	}
}
