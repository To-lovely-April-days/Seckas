using System;
using System.Text;

namespace Sagian.SILAS2005.ProtocolList
{
	// Token: 0x0200009D RID: 157
	public abstract class ProtocolListCommandActionBase
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x0000C997 File Offset: 0x0000B997
		public ProtocolListCommandActionBase(ISupportProtocolList uiControl, SILASPortal portal, Type protocolType, string commandName, string[] pathInKeeperToList)
		{
			this._UIControl = uiControl;
			this._Portal = portal;
			this._ProtocolType = protocolType;
			this._CommandName = commandName;
			this._PathInKeeperToList = pathInKeeperToList;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0000C9C4 File Offset: 0x0000B9C4
		protected ISupportProtocolList UIControl
		{
			get
			{
				return this._UIControl;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000C9CC File Offset: 0x0000B9CC
		protected Type ProtocolType
		{
			get
			{
				return this._ProtocolType;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0000C9D4 File Offset: 0x0000B9D4
		protected SILASPortal Portal
		{
			get
			{
				return this._Portal;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0000C9DC File Offset: 0x0000B9DC
		protected string CommandName
		{
			get
			{
				return this._CommandName;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0000C9E4 File Offset: 0x0000B9E4
		protected string[] PathInKeeperToList
		{
			get
			{
				return this._PathInKeeperToList;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000C9EC File Offset: 0x0000B9EC
		protected string StringArrayToString(string[] array)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (array.Length > 0)
			{
				stringBuilder.Append(array[0]);
			}
			for (int i = 1; i < array.Length; i++)
			{
				stringBuilder.AppendFormat("\\{0}", this.PathInKeeperToList[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0000CA37 File Offset: 0x0000BA37
		protected string PathInKeeperToListAsString
		{
			get
			{
				return this.StringArrayToString(this.PathInKeeperToList);
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000CA48 File Offset: 0x0000BA48
		protected SILASMessage GetProtocolList()
		{
			SILASMessage result;
			try
			{
				SILASMessage silasmessage = KeeperData.GetMessage(this.Portal, this.PathInKeeperToListAsString);
				if (silasmessage == null)
				{
					silasmessage = new SILASMessage();
				}
				result = silasmessage;
			}
			catch
			{
				result = new SILASMessage();
			}
			return result;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000CA94 File Offset: 0x0000BA94
		protected void SetProtocolList(SILASMessage protocolList)
		{
			KeeperData.SetMessage(this.Portal, this.PathInKeeperToListAsString, (StructuredMessage)protocolList);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000CAB0 File Offset: 0x0000BAB0
		protected OneBasedMessageList GetOneBasedListFromSilasMessage(SILASMessage list, Type castToType)
		{
			OneBasedMessageList oneBasedMessageList = new OneBasedMessageList();
			int num = 1;
			string key = num.ToString();
			while (list.ContainsMessage(key))
			{
				StructuredMessage msg;
				if (castToType == null)
				{
					msg = (StructuredMessage)list.Message(key);
				}
				else
				{
					SILASMessage msg2 = list.Message(key);
					msg = StructuredMessage.LoadFrom(msg2, castToType);
				}
				oneBasedMessageList.Add(msg);
				num++;
				key = num.ToString();
			}
			return oneBasedMessageList;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000CB10 File Offset: 0x0000BB10
		protected OneBasedMessageList GetOneBasedListFromSilasMessage(SILASMessage list)
		{
			return this.GetOneBasedListFromSilasMessage(list, null);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000CB1A File Offset: 0x0000BB1A
		protected void UpdateListNow(OneBasedMessageList list)
		{
			this.UIControl.UpdateList(list);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000CB28 File Offset: 0x0000BB28
		protected void UpdateListNow()
		{
			OneBasedMessageList oneBasedListFromSilasMessage = this.GetOneBasedListFromSilasMessage(this.GetProtocolList(), this.ProtocolType);
			this.UpdateListNow(oneBasedListFromSilasMessage);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000CB50 File Offset: 0x0000BB50
		protected SILASMessage GetNamedProtocol(SILASMessage list, string name, out int index)
		{
			OneBasedMessageList oneBasedListFromSilasMessage = this.GetOneBasedListFromSilasMessage(list);
			for (int i = 1; i <= oneBasedListFromSilasMessage.Count; i++)
			{
				SILASMessage silasmessage = oneBasedListFromSilasMessage[i];
				if (silasmessage[ProtocolListConstants.ProtocolName, ""] == name)
				{
					index = i;
					return silasmessage;
				}
			}
			index = -1;
			return null;
		}

		// Token: 0x040001E7 RID: 487
		private ISupportProtocolList _UIControl;

		// Token: 0x040001E8 RID: 488
		private Type _ProtocolType;

		// Token: 0x040001E9 RID: 489
		private SILASPortal _Portal;

		// Token: 0x040001EA RID: 490
		private string _CommandName;

		// Token: 0x040001EB RID: 491
		private string[] _PathInKeeperToList;
	}
}
