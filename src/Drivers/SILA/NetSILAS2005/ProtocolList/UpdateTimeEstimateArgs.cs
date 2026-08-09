using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x02000097 RID: 151
	public class UpdateTimeEstimateArgs : EventArgs
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x0000C980 File Offset: 0x0000B980
		public UpdateTimeEstimateArgs(TimeSpan time)
		{
			this._Time = time;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000C98F File Offset: 0x0000B98F
		public TimeSpan Time
		{
			get
			{
				return this._Time;
			}
		}

		// Token: 0x040001E6 RID: 486
		private TimeSpan _Time;
	}
}
