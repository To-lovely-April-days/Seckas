using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000068 RID: 104
	public class ConfigurationDialogReply : DialogReplyMessage
	{
		// Token: 0x06000331 RID: 817 RVA: 0x0000AC66 File Offset: 0x00009C66
		public  static explicit operator ConfigurationDialogReply(SILASMessage msg)
		{
			return (ConfigurationDialogReply)StructuredMessage.LoadFrom(msg, typeof(ConfigurationDialogReply));
		}

		// Token: 0x04000140 RID: 320
		public const string MessageType = "Configuration Dialog Reply";
	}
}
