using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200008E RID: 142
	public class MessageEventArgs : EventArgs
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000BFB9 File Offset: 0x0000AFB9
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000BFC1 File Offset: 0x0000AFC1
		public SILASMessage Message
		{
			get
			{
				return this._Message;
			}
			set
			{
				this._Message = value;
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000BFCA File Offset: 0x0000AFCA
		public MessageEventArgs(SILASMessage msg)
		{
			this._Message = msg;
		}

		// Token: 0x040001C2 RID: 450
		private SILASMessage _Message;
	}
}
