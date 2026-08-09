using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000039 RID: 57
	public class Exceptions
	{
		// Token: 0x0600020B RID: 523 RVA: 0x000089D8 File Offset: 0x000079D8
		private Exceptions()
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000089E0 File Offset: 0x000079E0
		public static string FullStrackTrace(Exception x)
		{
			string text = "";
			do
			{
				if (text != "")
				{
					text = "\r\n---------- inner exception -----------\r\n" + text;
				}
				text = string.Format("{0}:  {1}\r\n{2}", x.GetType().FullName, x.Message, x.StackTrace) + text;
				x = x.InnerException;
			}
			while (x != null);
			return text.Trim();
		}
	}
}
