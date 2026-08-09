using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000031 RID: 49
	public class DialogCompleteArgs : EventArgs
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00007F72 File Offset: 0x00006F72
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00007F7A File Offset: 0x00006F7A
		public DialogReplyMessage Reply
		{
			get
			{
				return this._Reply;
			}
			set
			{
				this._Reply = value;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007F83 File Offset: 0x00006F83
		public DialogCompleteArgs(DialogReplyMessage reply)
		{
			this._Reply = reply;
		}

		// Token: 0x040000A3 RID: 163
		private DialogReplyMessage _Reply;
	}
}
