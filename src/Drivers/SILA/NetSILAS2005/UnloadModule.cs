using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000073 RID: 115
	public class UnloadModule : AddressedMessage
	{
		// Token: 0x06000381 RID: 897 RVA: 0x0000B233 File Offset: 0x0000A233
		public  static explicit operator UnloadModule(SILASMessage msg)
		{
			return (UnloadModule)StructuredMessage.LoadFrom(msg, typeof(UnloadModule));
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0000B24A File Offset: 0x0000A24A
		// (set) Token: 0x06000383 RID: 899 RVA: 0x0000B252 File Offset: 0x0000A252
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

		// Token: 0x04000172 RID: 370
		public const string MessageType = "Unload Module";

		// Token: 0x04000173 RID: 371
		[StructuredMessage.KeyNameAttribute("Instance Name")]
		private string _InstanceName = "";
	}
}
