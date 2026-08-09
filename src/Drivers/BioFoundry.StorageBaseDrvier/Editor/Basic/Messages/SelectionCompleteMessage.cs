using BioFoundry.ApplicationManager.Messages;
using System;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic.Messages
{
	public class SelectionCompleteMessage : Message
	{
		public SelectionCompleteMessage(object sender) : base(sender)
		{
		}
	}
}
