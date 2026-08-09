using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000074 RID: 116
	public class UnloadFinished : AddressedMessage
	{
		// Token: 0x06000385 RID: 901 RVA: 0x0000B26E File Offset: 0x0000A26E
		public  static explicit operator UnloadFinished(SILASMessage msg)
		{
			return (UnloadFinished)StructuredMessage.LoadFrom(msg, typeof(UnloadFinished));
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0000B285 File Offset: 0x0000A285
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0000B28D File Offset: 0x0000A28D
		public string InstanceName
		{
			get
			{
				return this._InstanceName;
			}
			set
			{
				this._InstanceName = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0000B296 File Offset: 0x0000A296
		// (set) Token: 0x06000389 RID: 905 RVA: 0x0000B2A8 File Offset: 0x0000A2A8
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000B2BF File Offset: 0x0000A2BF
		// (set) Token: 0x0600038B RID: 907 RVA: 0x0000B2C7 File Offset: 0x0000A2C7
		public string Reason
		{
			get
			{
				return this._Reason;
			}
			set
			{
				this._Reason = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0000B2D0 File Offset: 0x0000A2D0
		// (set) Token: 0x0600038D RID: 909 RVA: 0x0000B2D8 File Offset: 0x0000A2D8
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

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0000B2E1 File Offset: 0x0000A2E1
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0000B2EF File Offset: 0x0000A2EF
		public int ReferenceCount
		{
			get
			{
				return StructuredMessage.StrToIntDef(this._ReferenceCount, 0);
			}
			set
			{
				this._ReferenceCount = value.ToString();
			}
		}

		// Token: 0x04000174 RID: 372
		public const string MessageType = "Unload Finished";

		// Token: 0x04000175 RID: 373
		[StructuredMessage.KeyNameAttribute("Instance Name")]
		private string _InstanceName = "";

		// Token: 0x04000176 RID: 374
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x04000177 RID: 375
		[StructuredMessage.KeyNameAttribute("Reason")]
		private string _Reason = "";

		// Token: 0x04000178 RID: 376
		[StructuredMessage.KeyNameAttribute("Error Text")]
		private string _ErrorText = "";

		// Token: 0x04000179 RID: 377
		[StructuredMessage.KeyNameAttribute("Reference Count")]
		private string _ReferenceCount = "";
	}
}
