using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x0200009E RID: 158
	public abstract class QueryCommandActionBase : ProtocolListCommandActionBase, IQueryCommandAction
	{
		// Token: 0x06000494 RID: 1172 RVA: 0x0000CBA4 File Offset: 0x0000BBA4
		public QueryCommandActionBase(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList) : base(uiControl, portal, protocolType, commandName, pathInKeeperToList)
		{
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000CBB3 File Offset: 0x0000BBB3
		protected virtual bool OkToRunThisQueryAction(Command cmd, bool showDialog, CommandReply cr)
		{
			return !(cr.Command.CommandName != base.CommandName) && cr.Success;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000CBDA File Offset: 0x0000BBDA
		void IQueryCommandAction.UpdateList()
		{
			base.UpdateListNow();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0000CBE2 File Offset: 0x0000BBE2
		bool IQueryCommandAction.Go(Command cmd, bool showDialog, CommandReply cr)
		{
			return this.OkToRunThisQueryAction(cmd, showDialog, cr) && this.CustomGo(cmd, showDialog, cr);
		}

		// Token: 0x06000498 RID: 1176
		protected abstract bool CustomGo(Command cmd, bool showDialog, CommandReply cr);
	}
}
