using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000077 RID: 119
	public class ModuleChecksumQuery : AddressedMessage
	{
		// Token: 0x0600039C RID: 924 RVA: 0x0000B3EF File Offset: 0x0000A3EF
		public  static explicit operator ModuleChecksumQuery(SILASMessage msg)
		{
			return (ModuleChecksumQuery)StructuredMessage.LoadFrom(msg, typeof(ModuleChecksumQuery));
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000B406 File Offset: 0x0000A406
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0000B40E File Offset: 0x0000A40E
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

		// Token: 0x0400017F RID: 383
		public const string MessageType = "Module Checksum Query";

		// Token: 0x04000180 RID: 384
		[StructuredMessage.KeyNameAttribute("Path")]
		private string _Path = "";
	}
}
