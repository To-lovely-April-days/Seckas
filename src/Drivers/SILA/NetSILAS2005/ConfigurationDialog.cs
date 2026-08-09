using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000067 RID: 103
	public class ConfigurationDialog : DialogMessage
	{
		// Token: 0x0600032F RID: 815 RVA: 0x0000AC47 File Offset: 0x00009C47
		public  static explicit operator ConfigurationDialog(SILASMessage msg)
		{
			return (ConfigurationDialog)StructuredMessage.LoadFrom(msg, typeof(ConfigurationDialog));
		}

		// Token: 0x0400013F RID: 319
		public const string MessageType = "Configuration Dialog";
	}
}
