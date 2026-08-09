using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x020000A4 RID: 164
	public class DeleteProtocolQueryCommandAction : QueryCommandActionBase
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x0000D300 File Offset: 0x0000C300
		public DeleteProtocolQueryCommandAction(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList, string[] pathInCommandReplyToDeletedProtocol) : base(uiControl, portal, protocolType, commandName, pathInKeeperToList)
		{
			this._PathInCommandReplyToDeletedProtocol = pathInCommandReplyToDeletedProtocol;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000D317 File Offset: 0x0000C317
		protected string[] PathInCommandReplyToDeletedProtocol
		{
			get
			{
				return this._PathInCommandReplyToDeletedProtocol;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000D320 File Offset: 0x0000C320
		protected override bool CustomGo(Command cmd, bool showDialog, CommandReply cr)
		{
            //SILASMessage message = cr.GetMessage(this.PathInCommandReplyToDeletedProtocol);
            SILASMessage message = ((SILASMessage)(StructuredMessage)cr).GetMessage(this.PathInCommandReplyToDeletedProtocol);
            if (message == null)
			{
				return false;
			}
			string name = message[ProtocolListConstants.ProtocolName, ""];
			SILASMessage protocolList = base.GetProtocolList();
			int num;
			if (base.GetNamedProtocol(protocolList, name, out num) == null)
			{
				return false;
			}
			protocolList.RemoveMessage(num.ToString());
			num++;
			string key = num.ToString();
			while (protocolList.ContainsMessage(key))
			{
				SILASMessage msg = protocolList.Message(key);
				protocolList.RemoveMessage(key);
				protocolList.SetMessage((num - 1).ToString(), msg);
				num++;
				key = num.ToString();
			}
			base.SetProtocolList(protocolList);
			OneBasedMessageList oneBasedListFromSilasMessage = base.GetOneBasedListFromSilasMessage(protocolList, base.ProtocolType);
			base.UpdateListNow(oneBasedListFromSilasMessage);
			return true;
		}

		// Token: 0x040001F4 RID: 500
		private string[] _PathInCommandReplyToDeletedProtocol;
	}
}
