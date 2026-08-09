using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000079 RID: 121
	public class GetModuleData : AddressedMessage
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x0000B481 File Offset: 0x0000A481
		public  static explicit operator GetModuleData(SILASMessage msg)
		{
			return (GetModuleData)StructuredMessage.LoadFrom(msg, typeof(GetModuleData));
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000B498 File Offset: 0x0000A498
		public GetModuleData()
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000B4AB File Offset: 0x0000A4AB
		public GetModuleData(string path)
		{
			this._Path = path;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000B4C5 File Offset: 0x0000A4C5
		// (set) Token: 0x060003AA RID: 938 RVA: 0x0000B4CD File Offset: 0x0000A4CD
		public string Path
		{
			get
			{
				return this._Path;
			}
			set
			{
				this._Path = value;
			}
		}

		// Token: 0x04000184 RID: 388
		public const string MessageType = "Get Module Data";

		// Token: 0x04000185 RID: 389
		[StructuredMessage.KeyNameAttribute("Path")]
		[StructuredMessage.IncludeWhenBlankAttribute]
		private string _Path = "";
	}
}
