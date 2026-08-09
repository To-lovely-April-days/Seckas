using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x020000A3 RID: 163
	public class AddProtocolQueryCommandAction : QueryCommandActionBase
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x0000D27B File Offset: 0x0000C27B
		public AddProtocolQueryCommandAction(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList, string[] pathInCommandReplyToNewProtocol) : base(uiControl, portal, protocolType, commandName, pathInKeeperToList)
		{
			this._PathInCommandReplyToNewProtocol = pathInCommandReplyToNewProtocol;
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0000D292 File Offset: 0x0000C292
		protected string[] PathInCommandReplyToNewProtocol
		{
			get
			{
				return this._PathInCommandReplyToNewProtocol;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0000D29C File Offset: 0x0000C29C
		protected override bool CustomGo(Command cmd, bool showDialog, CommandReply cr)
		{
			//SILASMessage message = cr.GetMessage(this.PathInCommandReplyToNewProtocol);
            SILASMessage message = ((SILASMessage)(StructuredMessage)cr).GetMessage(this.PathInCommandReplyToNewProtocol);
            if (message == null)
			{
				return false;
			}
			OneBasedMessageList oneBasedListFromSilasMessage = base.GetOneBasedListFromSilasMessage(base.GetProtocolList());
			oneBasedListFromSilasMessage.Add((StructuredMessage)message);
			base.SetProtocolList(oneBasedListFromSilasMessage);
			OneBasedMessageList oneBasedListFromSilasMessage2 = base.GetOneBasedListFromSilasMessage(oneBasedListFromSilasMessage, base.ProtocolType);
			base.UpdateListNow(oneBasedListFromSilasMessage2);
			return true;
		}

		// Token: 0x040001F3 RID: 499
		private string[] _PathInCommandReplyToNewProtocol;
	}
}
