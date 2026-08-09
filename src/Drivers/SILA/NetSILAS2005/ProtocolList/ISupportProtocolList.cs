using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x02000095 RID: 149
	public interface ISupportProtocolList
	{
		// Token: 0x06000469 RID: 1129
		void UpdateList(OneBasedMessageList protocolList);

		// Token: 0x0600046A RID: 1130
		string GetCurrentProtocol();

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600046B RID: 1131
		// (remove) Token: 0x0600046C RID: 1132
		event NewProtocolSelected NewProtocolSelected;
	}
}
