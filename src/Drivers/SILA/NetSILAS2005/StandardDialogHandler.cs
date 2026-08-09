using System;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x02000033 RID: 51
	public class StandardDialogHandler
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x00007F92 File Offset: 0x00006F92
		public StandardDialogHandler(Type dialogType, Type replyType, Translation replyTranslation, SILASPortal portal)
		{
			this.DialogType = dialogType;
			this.ReplyType = replyType;
			this.ReplyTranslation = replyTranslation;
			this.Portal = portal;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00007FB7 File Offset: 0x00006FB7
		//protected bool Showing
		//{
		//	get
		//	{
		//		return this._CurrentDialog != null;
		//	}
		//}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00007FC5 File Offset: 0x00006FC5
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00007FCD File Offset: 0x00006FCD
		//protected StandardDialogBase CurrentDialog
		//{
		//	get
		//	{
		//		return this._CurrentDialog;
		//	}
		//	set
		//	{
		//		this._CurrentDialog = value;
		//	}
		//}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007FD8 File Offset: 0x00006FD8
		//protected virtual StandardDialogBase GetDialog()
		//{
		//	Assembly entryAssembly = Assembly.GetEntryAssembly();
		//	if (entryAssembly == null)
		//	{
		//		throw new Exception("Unable to find entry assembly!");
		//	}
		//	StandardDialogBase standardDialogBase = null;
		//	foreach (Type type in entryAssembly.GetTypes())
		//	{
		//		if (this.DialogType.IsAssignableFrom(type))
		//		{
		//			if (standardDialogBase != null)
		//			{
		//				throw new Exception(string.Format("There are too many {0}-derived dialogs;  the module must override GetDialog to choose one to use.", this.DialogType.Name));
		//			}
		//			standardDialogBase = (StandardDialogBase)Activator.CreateInstance(type);
		//		}
		//	}
		//	if (standardDialogBase == null)
		//	{
		//		return (StandardDialogBase)Activator.CreateInstance(this.DialogType);
		//	}
		//	return standardDialogBase;
		//}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00008066 File Offset: 0x00007066
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000806E File Offset: 0x0000706E
		protected DialogEnvironment DialogEnvironment
		{
			get
			{
				return this._DialogEnvironment;
			}
			set
			{
				this._DialogEnvironment = value;
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00008077 File Offset: 0x00007077
		public virtual void ShowNewDialog(DialogMessage dialogMessage, BasicModuleSettings moduleSettings)
		{
			//this.CurrentDialog = this.GetDialog();
			this._DialogEnvironment = new DialogEnvironment(this.Portal, moduleSettings, new DialogCompleteHandler(this.DialogComplete), dialogMessage);
			//this.CurrentDialog.Configure(this.DialogEnvironment);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000080B8 File Offset: 0x000070B8
		public virtual void DialogComplete(object sender, DialogCompleteArgs args)
		{
			if (args.Reply == null)
			{
				this.SendDialogCancel(this.DialogEnvironment.DialogMessage);
			}
			else
			{
				this.SendDialogSuccess(args.Reply, this.DialogEnvironment.DialogMessage);
			}
			try
			{
				//this.CurrentDialog.Dispose();
			}
			finally
			{
				//this.CurrentDialog = null;
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000811C File Offset: 0x0000711C
		public virtual void OnMessage(DialogMessage dialogMessage, BasicModuleSettings moduleSettings)
		{
			try
			{
				if (dialogMessage.BringToFront)
				{
					//if (this.CurrentDialog != null)
					//{
					//	this.CurrentDialog.BringToFront();
					//	this.CurrentDialog.Activate();
					//}
				}
				//else if (this.CurrentDialog != null)
				//{
				//	this.SendDialogFailure("The dialog is already being shown.", null, dialogMessage);
				//}
				else
				{
					this.ShowNewDialog(dialogMessage, moduleSettings);
				}
			}
			catch (Exception ex)
			{
				//this.CurrentDialog = null;
				this.SendDialogFailure(ex.Message, ex, dialogMessage);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000819C File Offset: 0x0000719C
		protected virtual DialogReplyMessage MakeReply()
		{
			return (DialogReplyMessage)Activator.CreateInstance(this.ReplyType);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000081B0 File Offset: 0x000071B0
		protected virtual void SendDialogCancel(DialogMessage replyTo)
		{
			DialogReplyMessage dialogReplyMessage = this.MakeReply();
			dialogReplyMessage.Success = true;
			dialogReplyMessage.Changed = false;
			this.ReplyTranslation.SendReply(dialogReplyMessage, replyTo);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000081E9 File Offset: 0x000071E9
		protected virtual void SendDialogSuccess(DialogReplyMessage reply, DialogMessage replyTo)
		{
			reply.Success = true;
			reply.Changed = true;
			this.ReplyTranslation.SendReply(reply, replyTo);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00008210 File Offset: 0x00007210
		protected virtual void SendDialogFailure(string errorText, Exception dueTo, DialogMessage replyTo)
		{
			DialogReplyMessage dialogReplyMessage = this.MakeReply();
			dialogReplyMessage.Success = false;
			dialogReplyMessage.ErrorText = errorText;
			dialogReplyMessage.StackTrace = new StructuredStackTrace(dueTo);
			this.ReplyTranslation.SendReply(dialogReplyMessage, replyTo);
		}

		// Token: 0x040000A4 RID: 164
		protected const string ERR_TOO_MANY_DIALOGS = "There are too many {0}-derived dialogs;  the module must override GetDialog to choose one to use.";

		// Token: 0x040000A5 RID: 165
		private Type DialogType;

		// Token: 0x040000A6 RID: 166
		private Type ReplyType;

		// Token: 0x040000A7 RID: 167
		private Translation ReplyTranslation;

		// Token: 0x040000A8 RID: 168
		private SILASPortal Portal;

		// Token: 0x040000A9 RID: 169
		//private StandardDialogBase _CurrentDialog;

		// Token: 0x040000AA RID: 170
		private DialogEnvironment _DialogEnvironment;
	}
}
