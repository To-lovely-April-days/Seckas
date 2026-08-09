using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000062 RID: 98
	public class DeviceData : AddressedMessage
	{
		// Token: 0x06000307 RID: 775 RVA: 0x0000A919 File Offset: 0x00009919
		public  static explicit operator DeviceData(SILASMessage msg)
		{
			return (DeviceData)StructuredMessage.LoadFrom(msg, typeof(DeviceData));
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000A930 File Offset: 0x00009930
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000A938 File Offset: 0x00009938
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

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000A941 File Offset: 0x00009941
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000A949 File Offset: 0x00009949
		public string Dataset
		{
			get
			{
				return this._Dataset;
			}
			set
			{
				this._Dataset = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000A952 File Offset: 0x00009952
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0000A974 File Offset: 0x00009974
		public DeviceDataType DataType
		{
			get
			{
				return (DeviceDataType)StructuredMessage.Helpers.EnumGet(typeof(DeviceDataType), DeviceDataType.Unknown, this._DataType);
			}
			set
			{
				this._DataType = EnumLabel.Get(value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000A987 File Offset: 0x00009987
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000A9A9 File Offset: 0x000099A9
		public DeviceDataFormat DataFormat
		{
			get
			{
				return (DeviceDataFormat)StructuredMessage.Helpers.EnumGet(typeof(DeviceDataFormat), DeviceDataFormat.Unknown, this._DataFormat);
			}
			set
			{
				this._DataFormat = EnumLabel.Get(value);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000A9BC File Offset: 0x000099BC
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0000A9E1 File Offset: 0x000099E1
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000A9F6 File Offset: 0x000099F6
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0000AA04 File Offset: 0x00009A04
		public int Count
		{
			get
			{
				return StructuredMessage.StrToIntDef(this._Count, 0);
			}
			set
			{
				this._Count = value.ToString();
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000AA13 File Offset: 0x00009A13
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0000AA1B File Offset: 0x00009A1B
		public StructuredMessage Description
		{
			get
			{
				return this._DeviceDataDescription;
			}
			set
			{
				this._DeviceDataDescription = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000AA24 File Offset: 0x00009A24
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0000AA2C File Offset: 0x00009A2C
		public string StringData
		{
			get
			{
				return this._StringData;
			}
			set
			{
				this._StringData = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0000AA35 File Offset: 0x00009A35
		// (set) Token: 0x06000319 RID: 793 RVA: 0x0000AA3D File Offset: 0x00009A3D
		public virtual OneBasedValueList Data
		{
			get
			{
				return this._Data;
			}
			set
			{
				this._Data = value;
			}
		}

		// Token: 0x04000128 RID: 296
		public const string MessageType = "Device Data";

		// Token: 0x04000129 RID: 297
		[StructuredMessage.KeyNameAttribute("Transport")]
		private string _TransportID = "";

		// Token: 0x0400012A RID: 298
		[StructuredMessage.KeyNameAttribute("Dataset")]
		private string _Dataset = "";

		// Token: 0x0400012B RID: 299
		[StructuredMessage.KeyNameAttribute("Data Type")]
		protected string _DataType = "";

		// Token: 0x0400012C RID: 300
		[StructuredMessage.KeyNameAttribute("Data Format")]
		protected string _DataFormat;

		// Token: 0x0400012D RID: 301
		[StructuredMessage.KeyNameAttribute("Time Stamp")]
		protected string _TimeStamp = "";

		// Token: 0x0400012E RID: 302
		[StructuredMessage.KeyNameAttribute("Count")]
		protected string _Count = "0";

		// Token: 0x0400012F RID: 303
		[StructuredMessage.KeyNameAttribute("Description")]
		private StructuredMessage _DeviceDataDescription = new StructuredMessage();

		// Token: 0x04000130 RID: 304
		[StructuredMessage.KeyNameAttribute("Data")]
		private string _StringData = "";

		// Token: 0x04000131 RID: 305
		[StructuredMessage.KeyNameAttribute("Data")]
		private OneBasedValueList _Data = new OneBasedValueList();
	}
}
