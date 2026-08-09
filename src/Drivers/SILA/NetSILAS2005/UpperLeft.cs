using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000066 RID: 102
	public class UpperLeft : StructuredMessage
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000ABF1 File Offset: 0x00009BF1
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000ABFE File Offset: 0x00009BFE
		public int X
		{
			get
			{
				return Convert.ToInt32(this._X);
			}
			set
			{
				this._X = value.ToString();
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000AC0D File Offset: 0x00009C0D
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000AC1A File Offset: 0x00009C1A
		public int Y
		{
			get
			{
				return Convert.ToInt32(this._Y);
			}
			set
			{
				this._Y = value.ToString();
			}
		}

		// Token: 0x0400013D RID: 317
		[StructuredMessage.KeyNameAttribute("X")]
		private string _X = "";

		// Token: 0x0400013E RID: 318
		[StructuredMessage.KeyNameAttribute("Y")]
		private string _Y = "";
	}
}
