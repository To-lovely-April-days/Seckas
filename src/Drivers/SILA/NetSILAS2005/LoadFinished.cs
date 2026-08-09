using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000072 RID: 114
	public class LoadFinished : AddressedMessage
	{
		// Token: 0x06000375 RID: 885 RVA: 0x0000B164 File Offset: 0x0000A164
		public  static explicit operator LoadFinished(SILASMessage msg)
		{
			return (LoadFinished)StructuredMessage.LoadFrom(msg, typeof(LoadFinished));
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000B17B File Offset: 0x0000A17B
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000B183 File Offset: 0x0000A183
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000B18C File Offset: 0x0000A18C
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0000B19E File Offset: 0x0000A19E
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000B1B5 File Offset: 0x0000A1B5
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0000B1BD File Offset: 0x0000A1BD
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0000B1C6 File Offset: 0x0000A1C6
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0000B1CE File Offset: 0x0000A1CE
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

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0000B1D7 File Offset: 0x0000A1D7
		// (set) Token: 0x0600037F RID: 895 RVA: 0x0000B1E5 File Offset: 0x0000A1E5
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

		// Token: 0x0400016C RID: 364
		public const string MessageType = "Load Finished";

		// Token: 0x0400016D RID: 365
		[StructuredMessage.KeyNameAttribute("Instance Name")]
		private string _InstanceName = "";

		// Token: 0x0400016E RID: 366
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x0400016F RID: 367
		[StructuredMessage.KeyNameAttribute("Reason")]
		private string _Reason = "";

		// Token: 0x04000170 RID: 368
		[StructuredMessage.KeyNameAttribute("Error Text")]
		private string _ErrorText = "";

		// Token: 0x04000171 RID: 369
		[StructuredMessage.KeyNameAttribute("Reference Count")]
		private string _ReferenceCount = "";
	}
}
