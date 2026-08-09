using System;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x020000A5 RID: 165
	public class EditProtocolQueryCommandAction : QueryCommandActionBase
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x0000D3E2 File Offset: 0x0000C3E2
		public EditProtocolQueryCommandAction(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList, string[] pathInCommandReplyToEditProtocol) : base(uiControl, portal, protocolType, commandName, pathInKeeperToList)
		{
			this._PathInCommandReplyToEditProtocol = pathInCommandReplyToEditProtocol;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0000D3F9 File Offset: 0x0000C3F9
		protected string[] PathInCommandReplyToEditProtocol
		{
			get
			{
				return this._PathInCommandReplyToEditProtocol;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000D404 File Offset: 0x0000C404
		protected override bool CustomGo(Command cmd, bool showDialog, CommandReply cr)
		{
			//SILASMessage message = cr.GetMessage(this.PathInCommandReplyToEditProtocol);
            SILASMessage message = ((SILASMessage)(StructuredMessage)cr).GetMessage(this.PathInCommandReplyToEditProtocol);
            if (message == null)
			{
				return false;
			}
			string name = message[ProtocolListConstants.ProtocolName, ""];
			SILASMessage protocolList = base.GetProtocolList();
			int num;
			SILASMessage namedProtocol = base.GetNamedProtocol(protocolList, name, out num);
			if (namedProtocol == null)
			{
				return false;
			}
			message[ProtocolListConstants.TimeEstimateInMs] = namedProtocol[ProtocolListConstants.TimeEstimateInMs, "0"];
			protocolList.SetMessage(num.ToString(), message);
			base.SetProtocolList(protocolList);
			OneBasedMessageList oneBasedListFromSilasMessage = base.GetOneBasedListFromSilasMessage(protocolList, base.ProtocolType);
			base.UpdateListNow(oneBasedListFromSilasMessage);
			return true;
		}

		// Token: 0x040001F5 RID: 501
		private string[] _PathInCommandReplyToEditProtocol;
	}
}
