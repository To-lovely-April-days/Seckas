using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200001D RID: 29
	public class BasicModuleSettings : StructuredMessage
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00006041 File Offset: 0x00005041
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00006053 File Offset: 0x00005053
		public bool HardwarePresent
		{
			get
			{
				return this._HardwarePresent == "True";
			}
			set
			{
				this._HardwarePresent = (value ? "True" : "False");
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000606A File Offset: 0x0000506A
		public bool HardwarePresentSpecified
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000606D File Offset: 0x0000506D
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000607B File Offset: 0x0000507B
		public int AdditionalTimeoutInMs
		{
			get
			{
				return StructuredMessage.StrToIntDef(this._AdditionalTimeout, 0);
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("AdditionalTimeoutInMs", value, "The additional timeout must be non-negative.");
				}
				this._AdditionalTimeout = value.ToString();
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000060A4 File Offset: 0x000050A4
		// (set) Token: 0x0600012C RID: 300 RVA: 0x000060AC File Offset: 0x000050AC
		public TraceSettings TraceSettings
		{
			get
			{
				return this._TraceSettings;
			}
			set
			{
				this._TraceSettings = value;
			}
		}

		// Token: 0x04000060 RID: 96
		[StructuredMessage.KeyNameAttribute("Hardware Present?")]
		protected string _HardwarePresent = "";

		// Token: 0x04000061 RID: 97
		[StructuredMessage.KeyNameAttribute("Timeout")]
		protected string _AdditionalTimeout = "";

		// Token: 0x04000062 RID: 98
		[StructuredMessage.KeyNameAttribute("Trace Settings")]
		private TraceSettings _TraceSettings = new TraceSettings();
	}
}
