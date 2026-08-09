using BioFoundry.ApplicationManager.Messages;
using System;
using System.Collections.Generic;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic.Messages
{
	public class ClearAllSelectionsMessage : Message
	{
		public List<ShelfRow> Exceptions { get; private set; }

		public ClearAllSelectionsMessage(object sender, List<ShelfRow> exceptions) : base(sender)
		{
			this.Exceptions = exceptions;
		}
	}
}
