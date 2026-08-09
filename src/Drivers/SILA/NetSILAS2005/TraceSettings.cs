using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200001E RID: 30
	public class TraceSettings : StructuredMessage
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000060DE File Offset: 0x000050DE
		// (set) Token: 0x0600012F RID: 303 RVA: 0x000060F0 File Offset: 0x000050F0
		public bool ShowTraceWindow
		{
			get
			{
				return this._ShowTraceWindow == "True";
			}
			set
			{
				this._ShowTraceWindow = (value ? "True" : "False");
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00006107 File Offset: 0x00005107
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00006119 File Offset: 0x00005119
		public bool TraceToDebugStrings
		{
			get
			{
				return this._TraceToDebugStrings == "True";
			}
			set
			{
				this._TraceToDebugStrings = (value ? "True" : "False");
			}
		}

		// Token: 0x04000063 RID: 99
		[StructuredMessage.KeyNameAttribute("Show Trace Window?")]
		private string _ShowTraceWindow = "False";

		// Token: 0x04000064 RID: 100
		[StructuredMessage.KeyNameAttribute("Output Trace To Debug Strings?")]
		private string _TraceToDebugStrings = "False";
	}
}
