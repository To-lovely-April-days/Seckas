using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000051 RID: 81
	public class Resume : AddressedMessage
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0000A2E9 File Offset: 0x000092E9
		public  static explicit operator Resume(SILASMessage msg)
		{
			return (Resume)StructuredMessage.LoadFrom(msg, typeof(Resume));
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000A300 File Offset: 0x00009300
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000A308 File Offset: 0x00009308
		public string Index
		{
			get
			{
				return this._Index;
			}
			set
			{
				this._Index = value;
			}
		}

		// Token: 0x040000E9 RID: 233
		public const string MessageType = "Resume";

		// Token: 0x040000EA RID: 234
		[StructuredMessage.KeyNameAttribute("Index")]
		private string _Index = "";
	}
}
