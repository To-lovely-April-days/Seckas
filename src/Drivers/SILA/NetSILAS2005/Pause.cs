using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200004F RID: 79
	public class Pause : AddressedMessage
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0000A25B File Offset: 0x0000925B
		public  static explicit operator Pause(SILASMessage msg)
		{
			return (Pause)StructuredMessage.LoadFrom(msg, typeof(Pause));
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000A272 File Offset: 0x00009272
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000A27A File Offset: 0x0000927A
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

		// Token: 0x040000E5 RID: 229
		public const string MessageType = "Pause";

		// Token: 0x040000E6 RID: 230
		[StructuredMessage.KeyNameAttribute("Index")]
		private string _Index = "";
	}
}
