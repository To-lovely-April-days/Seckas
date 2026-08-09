using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x0200005F RID: 95
	public class RunTouch : AddressedMessage
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0000A881 File Offset: 0x00009881
		public  static explicit operator RunTouch(SILASMessage msg)
		{
			return (RunTouch)StructuredMessage.LoadFrom(msg, typeof(RunTouch));
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000A898 File Offset: 0x00009898
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000A8BD File Offset: 0x000098BD
		public DateTime TimeStamp
		{
			get
			{
				if (!(this._TimeStamp == ""))
				{
					return DateTime.Parse(this._TimeStamp);
				}
				return DateTime.Now;
			}
			set
			{
				this._TimeStamp = value.ToString();
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000A8D2 File Offset: 0x000098D2
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000A8DA File Offset: 0x000098DA
		public string TouchType
		{
			get
			{
				return this._TouchType;
			}
			set
			{
				this._TouchType = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000A8E3 File Offset: 0x000098E3
		public virtual IDictionary Properties
		{
			get
			{
				return ((IStructuredMessage)this._Properties).Values;
			}
		}

		// Token: 0x0400011B RID: 283
		public const string MessageType = "Run Touch";

		// Token: 0x0400011C RID: 284
		[StructuredMessage.KeyNameAttribute("Time Stamp")]
		private string _TimeStamp = "";

		// Token: 0x0400011D RID: 285
		[StructuredMessage.KeyNameAttribute("Touch Type")]
		private string _TouchType = "";

		// Token: 0x0400011E RID: 286
		[StructuredMessage.KeyNameAttribute("Properties")]
		protected StructuredMessage _Properties = new StructuredMessage();
	}
}
