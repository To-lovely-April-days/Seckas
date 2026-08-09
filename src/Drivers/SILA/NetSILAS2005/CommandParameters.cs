using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200004B RID: 75
	[PathInMessages(new string[]
	{
		"Parameters"
	})]
	public class CommandParameters : StructuredMessage
	{
		// Token: 0x06000291 RID: 657 RVA: 0x0000A075 File Offset: 0x00009075
		public  static explicit operator CommandParameters(SILASMessage msg)
		{
			return (CommandParameters)StructuredMessage.LoadFrom(msg, typeof(CommandParameters));
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000A08C File Offset: 0x0000908C
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000A0EC File Offset: 0x000090EC
		public int Time
		{
			get
			{
				if (this._Time == "")
				{
					return 0;
				}
				int result;
				try
				{
					result = Convert.ToInt32(this._Time);
				}
				catch (Exception ex)
				{
					throw new Exception(string.Format("Invalid time estimate: {0}\r\n{1}", this._Time, ex.Message));
				}
				return result;
			}
			set
			{
				this._Time = value.ToString();
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000A0FB File Offset: 0x000090FB
		public bool TimeIsProvided
		{
			get
			{
				return this._Time != "";
			}
		}

		// Token: 0x040000DB RID: 219
		[StructuredMessage.KeyNameAttribute("Time")]
		protected string _Time = "";
	}
}
