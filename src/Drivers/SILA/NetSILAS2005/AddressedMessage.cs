using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000044 RID: 68
	public class AddressedMessage : StructuredMessage
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00009E18 File Offset: 0x00008E18
		// (set) Token: 0x0600026F RID: 623 RVA: 0x00009E20 File Offset: 0x00008E20
		public virtual MessageAddress Address
		{
			get
			{
				return this._Address;
			}
			set
			{
				this._Address = value;
			}
		}

		// Token: 0x040000C5 RID: 197
		[StructuredMessage.KeyNameAttribute("%Address")]
		private MessageAddress _Address = new MessageAddress();
	}
}
