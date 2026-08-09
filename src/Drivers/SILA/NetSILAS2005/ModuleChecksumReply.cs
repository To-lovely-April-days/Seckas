using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000078 RID: 120
	public class ModuleChecksumReply : AddressedMessage
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x0000B42A File Offset: 0x0000A42A
		public  static explicit operator ModuleChecksumReply(SILASMessage msg)
		{
			return (ModuleChecksumReply)StructuredMessage.LoadFrom(msg, typeof(ModuleChecksumReply));
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000B441 File Offset: 0x0000A441
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x0000B449 File Offset: 0x0000A449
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000B452 File Offset: 0x0000A452
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0000B45A File Offset: 0x0000A45A
		public string Checksums
		{
			get
			{
				return this._Checksums;
			}
			set
			{
				this._Checksums = value;
			}
		}

		// Token: 0x04000181 RID: 385
		public const string MessageType = "Module Checksum Reply";

		// Token: 0x04000182 RID: 386
		[StructuredMessage.KeyNameAttribute("Path")]
		private string _Path = "";

		// Token: 0x04000183 RID: 387
		[StructuredMessage.KeyNameAttribute("Checksums")]
		private string _Checksums = "";
	}
}
