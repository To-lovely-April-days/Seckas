using System;
using System.Globalization;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x020000A1 RID: 161
	public class StandardExecutableCommandAction : ProtocolListCommandActionBase, IExecutableProtocolAction
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0000D086 File Offset: 0x0000C086
		public StandardExecutableCommandAction(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList) : base(uiControl, portal, protocolType, commandName, pathInKeeperToList)
		{
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0000D095 File Offset: 0x0000C095
		void IExecutableProtocolAction.UpdateList()
		{
			base.UpdateListNow();
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000D09D File Offset: 0x0000C09D
		string IExecutableProtocolAction.CommandName
		{
			get
			{
				return base.CommandName;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000D0A5 File Offset: 0x0000C0A5
		ISupportProtocolList IExecutableProtocolAction.UIControl
		{
			get
			{
				return base.UIControl;
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0000D0B0 File Offset: 0x0000C0B0
		TimeSpan IExecutableProtocolAction.GetTimeEstimate(string protocolName)
		{
			int num = 0;
			try
			{
				int num2;
				SILASMessage namedProtocol = base.GetNamedProtocol(base.GetProtocolList(), protocolName, out num2);
				if (namedProtocol != null)
				{
					double num3;
					if (!double.TryParse(namedProtocol[ProtocolListConstants.TimeEstimateInMs, "0"], NumberStyles.Integer, CultureInfo.InvariantCulture, out num3))
					{
						num3 = 0.0;
					}
					num = (int)num3;
				}
			}
			catch
			{
				num = 0;
			}
			num = Math.Max(0, num);
			return new TimeSpan(0, 0, 0, 0, num);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000D128 File Offset: 0x0000C128
		bool IExecutableProtocolAction.SetTimeEstimate(string protocolName, TimeSpan newTimeEstimate)
		{
			SILASMessage protocolList = base.GetProtocolList();
			int num;
			SILASMessage namedProtocol = base.GetNamedProtocol(protocolList, protocolName, out num);
			if (namedProtocol == null || num < 1)
			{
				return false;
			}
			int num2 = Math.Max(0, (int)newTimeEstimate.TotalMilliseconds);
			namedProtocol[ProtocolListConstants.TimeEstimateInMs] = num2.ToString(CultureInfo.InvariantCulture);
			OneBasedMessageList oneBasedListFromSilasMessage = base.GetOneBasedListFromSilasMessage(protocolList);
			oneBasedListFromSilasMessage[num] = (StructuredMessage)namedProtocol;
			base.SetProtocolList(oneBasedListFromSilasMessage);
			return true;
		}
	}
}
