using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x0200009B RID: 155
	public interface IExecutableProtocolAction
	{
		// Token: 0x0600047E RID: 1150
		void UpdateList();

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600047F RID: 1151
		string CommandName { get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000480 RID: 1152
		ISupportProtocolList UIControl { get; }

		// Token: 0x06000481 RID: 1153
		TimeSpan GetTimeEstimate(string protocolName);

		// Token: 0x06000482 RID: 1154
		bool SetTimeEstimate(string protocolName, TimeSpan newTimeEstimate);
	}
}
