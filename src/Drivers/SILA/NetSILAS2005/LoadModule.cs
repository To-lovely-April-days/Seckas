using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000071 RID: 113
	public class LoadModule : AddressedMessage
	{
		// Token: 0x06000371 RID: 881 RVA: 0x0000B129 File Offset: 0x0000A129
		public  static explicit operator LoadModule(SILASMessage msg)
		{
			return (LoadModule)StructuredMessage.LoadFrom(msg, typeof(LoadModule));
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000B140 File Offset: 0x0000A140
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000B148 File Offset: 0x0000A148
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

		// Token: 0x0400016A RID: 362
		public const string MessageType = "Load Module";

		// Token: 0x0400016B RID: 363
		[StructuredMessage.KeyNameAttribute("Instance Name")]
		private string _InstanceName = "";
	}
}
