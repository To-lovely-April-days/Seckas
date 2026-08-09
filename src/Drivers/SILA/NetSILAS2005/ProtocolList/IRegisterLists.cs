using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x0200009A RID: 154
	public interface IRegisterLists
	{
		// Token: 0x0600047C RID: 1148
		void RegisterExecutableList(IExecutableProtocolAction executeCommandAction);

		// Token: 0x0600047D RID: 1149
		void RegisterQueryCommand(IQueryCommandAction queryCommandAction);
	}
}
