using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200008D RID: 141
	public class MessageEventErrorArgs : EventArgs
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000BF99 File Offset: 0x0000AF99
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0000BFA1 File Offset: 0x0000AFA1
		public Exception Error
		{
			get
			{
				return this._Error;
			}
			set
			{
				this._Error = value;
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000BFAA File Offset: 0x0000AFAA
		public MessageEventErrorArgs(Exception error)
		{
			this._Error = error;
		}

		// Token: 0x040001C1 RID: 449
		private Exception _Error;
	}
}
