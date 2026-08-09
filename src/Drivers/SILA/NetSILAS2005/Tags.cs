using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000081 RID: 129
	public class Tags : StructuredMessage
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000B9E0 File Offset: 0x0000A9E0
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000B9E8 File Offset: 0x0000A9E8
		public string Controller
		{
			get
			{
				return this._Controller;
			}
			set
			{
				this._Controller = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000B9F1 File Offset: 0x0000A9F1
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0000B9F9 File Offset: 0x0000A9F9
		public SAMI4ExecutiveTags Executive
		{
			get
			{
				return this._Executive;
			}
			set
			{
				this._Executive = value;
			}
		}

		// Token: 0x0400019D RID: 413
		[StructuredMessage.KeyNameAttribute("Controller")]
		private string _Controller = "";

		// Token: 0x0400019E RID: 414
		[StructuredMessage.KeyNameAttribute("Executive")]
		private SAMI4ExecutiveTags _Executive = new SAMI4ExecutiveTags();
	}
}
