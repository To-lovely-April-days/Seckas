using System;
using Sagian.Stable.Reflection;
namespace Sagian.SILAS2005
{
	// Token: 0x02000059 RID: 89
	public class DialogMessage : AddressedMessage
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x0000A557 File Offset: 0x00009557
		public DialogMessage()
		{
			this._Location = EnumLabel.Get(DialogLocation.Centered);
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000A586 File Offset: 0x00009586
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000A5A8 File Offset: 0x000095A8
		public DialogLocation Location
		{
			get
			{
				return (DialogLocation)StructuredMessage.Helpers.EnumGet(typeof(DialogLocation), DialogLocation.Centered, this._Location);
			}
			set
			{
				this._Location = EnumLabel.Get(value);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000A5BB File Offset: 0x000095BB
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000A5C3 File Offset: 0x000095C3
		public virtual UpperLeft UpperLeft
		{
			get
			{
				return this._UpperLeft;
			}
			set
			{
				this._UpperLeft = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000A5CC File Offset: 0x000095CC
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000A5DE File Offset: 0x000095DE
		public bool BringToFront
		{
			get
			{
				return this._BringToFront == "True";
			}
			set
			{
				this._BringToFront = (value ? "True" : "False");
			}
		}

		// Token: 0x04000103 RID: 259
		[StructuredMessage.KeyNameAttribute("Location")]
		private string _Location;

		// Token: 0x04000104 RID: 260
		[StructuredMessage.KeyNameAttribute("Location")]
		private UpperLeft _UpperLeft = new UpperLeft();

		// Token: 0x04000105 RID: 261
		[StructuredMessage.KeyNameAttribute("Bring To Front")]
		private string _BringToFront = "";
	}
}
