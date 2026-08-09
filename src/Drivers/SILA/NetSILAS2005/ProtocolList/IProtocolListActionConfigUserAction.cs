using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x02000099 RID: 153
	public interface IProtocolListActionConfigUserAction
	{
		// Token: 0x06000473 RID: 1139
		void HookTimingEvents();

		// Token: 0x06000474 RID: 1140
		void SetPortal(SILASPortal portal);

		// Token: 0x06000475 RID: 1141
		void UpdateAllLists();

		// Token: 0x06000476 RID: 1142
		void SelectedCommandChanged(string newCommand);

		// Token: 0x06000477 RID: 1143
		void OKClickSuccess(ActionConfigReply reply);

		// Token: 0x06000478 RID: 1144
		void AfterExecuteQueryCommand(Command cmd, bool showDialog, CommandReply cr);

		// Token: 0x06000479 RID: 1145
		void ExecuteCommandSuccess(CommandReply reply, TimeSpan newTime);

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600047A RID: 1146
		// (remove) Token: 0x0600047B RID: 1147
		event UpdateTimeEstimateHandler UpdateTimeEstimateHandler;
	}
}
