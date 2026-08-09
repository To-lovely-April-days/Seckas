using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x0200009C RID: 156
	public interface IQueryCommandAction
	{
		// Token: 0x06000483 RID: 1155
		void UpdateList();

		// Token: 0x06000484 RID: 1156
		bool Go(Command cmd, bool showDialog, CommandReply cr);
	}
}
