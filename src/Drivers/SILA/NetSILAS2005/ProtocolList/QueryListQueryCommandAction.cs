using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x020000A2 RID: 162
	public class QueryListQueryCommandAction : QueryCommandActionBase
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x0000D19B File Offset: 0x0000C19B
		public QueryListQueryCommandAction(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList, string[] pathInCommandReplyToList) : base(uiControl, portal, protocolType, commandName, pathInKeeperToList)
		{
			this._PathInCommandReplyToList = pathInCommandReplyToList;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000D1B2 File Offset: 0x0000C1B2
		protected string[] PathInCommandReplyToList
		{
			get
			{
				return this._PathInCommandReplyToList;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000D1BC File Offset: 0x0000C1BC
		protected override bool CustomGo(Command cmd, bool showDialog, CommandReply cr)
		{
			OneBasedMessageList oneBasedListFromSilasMessage = base.GetOneBasedListFromSilasMessage(((SILASMessage)(StructuredMessage)cr).GetMessage(this.PathInCommandReplyToList));
            //SILASMessage message = ((SILASMessage)(StructuredMessage)cr).GetMessage(this.PathInCommandReplyToDeletedProtocol);

            OneBasedMessageList oneBasedListFromSilasMessage2 = base.GetOneBasedListFromSilasMessage(base.GetProtocolList());
			OneBasedMessageList oneBasedMessageList = new OneBasedMessageList();
			for (int i = 1; i <= oneBasedListFromSilasMessage.Count; i++)
			{
				SILASMessage silasmessage = oneBasedListFromSilasMessage[i];
				string name = silasmessage[ProtocolListConstants.ProtocolName, ""];
				int num;
				SILASMessage namedProtocol = base.GetNamedProtocol(oneBasedListFromSilasMessage2, name, out num);
				if (namedProtocol != null)
				{
					silasmessage = namedProtocol;
				}
				oneBasedMessageList.Add((StructuredMessage)silasmessage);
			}
			base.SetProtocolList(oneBasedMessageList);
			OneBasedMessageList oneBasedListFromSilasMessage3 = base.GetOneBasedListFromSilasMessage(oneBasedMessageList, base.ProtocolType);
			base.UpdateListNow(oneBasedListFromSilasMessage3);
			return true;
		}

		// Token: 0x040001F2 RID: 498
		private string[] _PathInCommandReplyToList;
	}
}
