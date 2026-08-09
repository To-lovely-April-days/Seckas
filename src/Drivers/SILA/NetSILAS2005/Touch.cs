using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x0200005E RID: 94
	public class Touch : AddressedMessage
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x0000A760 File Offset: 0x00009760
		public  static explicit operator Touch(SILASMessage msg)
		{
			return (Touch)StructuredMessage.LoadFrom(msg, typeof(Touch));
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000A777 File Offset: 0x00009777
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000A77F File Offset: 0x0000977F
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000A788 File Offset: 0x00009788
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000A790 File Offset: 0x00009790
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000A799 File Offset: 0x00009799
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000A7BE File Offset: 0x000097BE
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000A7D3 File Offset: 0x000097D3
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000A7DB File Offset: 0x000097DB
		public string TouchText
		{
			get
			{
				return this._TouchText;
			}
			set
			{
				this._TouchText = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000A7E4 File Offset: 0x000097E4
		// (set) Token: 0x060002FB RID: 763 RVA: 0x0000A7EC File Offset: 0x000097EC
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000A7F5 File Offset: 0x000097F5
		// (set) Token: 0x060002FD RID: 765 RVA: 0x0000A807 File Offset: 0x00009807
		public bool CompleteTouch
		{
			get
			{
				return this._CompleteTouch == "True";
			}
			set
			{
				this._CompleteTouch = (value ? "True" : "False");
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000A81E File Offset: 0x0000981E
		public virtual IDictionary Properties
		{
			get
			{
				return ((IStructuredMessage)this._Properties).Values;
			}
		}

		// Token: 0x04000113 RID: 275
		public const string MessageType = "Touch";

		// Token: 0x04000114 RID: 276
		[StructuredMessage.KeyNameAttribute("Name")]
		private string _TransportID = "";

		// Token: 0x04000115 RID: 277
		[StructuredMessage.KeyNameAttribute("Command")]
		private Command _Command;

		// Token: 0x04000116 RID: 278
		[StructuredMessage.KeyNameAttribute("Time Stamp")]
		private string _TimeStamp = "";

		// Token: 0x04000117 RID: 279
		[StructuredMessage.KeyNameAttribute("Touch Text")]
		private string _TouchText = "";

		// Token: 0x04000118 RID: 280
		[StructuredMessage.KeyNameAttribute("Touch Type")]
		private string _TouchType = "";

		// Token: 0x04000119 RID: 281
		[StructuredMessage.KeyNameAttribute("Complete Touch?")]
		private string _CompleteTouch = "True";

		// Token: 0x0400011A RID: 282
		[StructuredMessage.KeyNameAttribute("Properties")]
		protected StructuredMessage _Properties = new StructuredMessage();
	}
}
