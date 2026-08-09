using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x02000063 RID: 99
	public class SampleTouch : AddressedMessage
	{
		// Token: 0x0600031B RID: 795 RVA: 0x0000AAB3 File Offset: 0x00009AB3
		public  static explicit operator SampleTouch(SILASMessage msg)
		{
			return (SampleTouch)StructuredMessage.LoadFrom(msg, typeof(SampleTouch));
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000AACA File Offset: 0x00009ACA
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0000AAD2 File Offset: 0x00009AD2
		public string TransportID
		{
			get
			{
				return this._TransportID;
			}
			set
			{
				this._TransportID = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000AADB File Offset: 0x00009ADB
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0000AAE3 File Offset: 0x00009AE3
		public Command Command
		{
			get
			{
				return this._Command;
			}
			set
			{
				this._Command = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000AAEC File Offset: 0x00009AEC
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0000AB11 File Offset: 0x00009B11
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000AB26 File Offset: 0x00009B26
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0000AB34 File Offset: 0x00009B34
		public int Well
		{
			get
			{
				return StructuredMessage.StrToIntDef(this._Well, 1);
			}
			set
			{
				this._Well = value.ToString();
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000AB43 File Offset: 0x00009B43
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000AB4B File Offset: 0x00009B4B
		public string SampleID
		{
			get
			{
				return this._SampleID;
			}
			set
			{
				this._SampleID = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000AB54 File Offset: 0x00009B54
		public virtual IDictionary Properties
		{
			get
			{
				return ((IStructuredMessage)this._Properties).Values;
			}
		}

		// Token: 0x04000132 RID: 306
		public const string MessageType = "Sample Touch";

		// Token: 0x04000133 RID: 307
		[StructuredMessage.KeyNameAttribute("Transport")]
		private string _TransportID = "";

		// Token: 0x04000134 RID: 308
		[StructuredMessage.KeyNameAttribute("Command")]
		private Command _Command;

		// Token: 0x04000135 RID: 309
		[StructuredMessage.KeyNameAttribute("Time Stamp")]
		private string _TimeStamp = "";

		// Token: 0x04000136 RID: 310
		[StructuredMessage.KeyNameAttribute("Well")]
		protected string _Well = "";

		// Token: 0x04000137 RID: 311
		[StructuredMessage.KeyNameAttribute("ID")]
		private string _SampleID = "";

		// Token: 0x04000138 RID: 312
		[StructuredMessage.KeyNameAttribute("Properties")]
		protected StructuredMessage _Properties = new StructuredMessage();
	}
}
