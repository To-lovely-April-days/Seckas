using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200004D RID: 77
	public class Abort : AddressedMessage
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x0000A1CD File Offset: 0x000091CD
		public  static explicit operator Abort(SILASMessage msg)
		{
			return (Abort)StructuredMessage.LoadFrom(msg, typeof(Abort));
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000A1E4 File Offset: 0x000091E4
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000A1EC File Offset: 0x000091EC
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

		// Token: 0x040000E1 RID: 225
		public const string MessageType = "Abort";

		// Token: 0x040000E2 RID: 226
		[StructuredMessage.KeyNameAttribute("Index")]
		private string _Index = "";
	}
}
