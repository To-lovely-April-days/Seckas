using Sagian.Stable.Reflection;
using System;


namespace Sagian.SILAS2005
{
	// Token: 0x02000083 RID: 131
	public class Status : AddressedMessage
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000BAC5 File Offset: 0x0000AAC5
		public  static explicit operator Status(SILASMessage msg)
		{
			return (Status)StructuredMessage.LoadFrom(msg, typeof(Status));
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0000BADC File Offset: 0x0000AADC
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0000BAEE File Offset: 0x0000AAEE
		public bool Update
		{
			get
			{
				return this._Update == "True";
			}
			set
			{
				this._Update = (value ? "True" : "False");
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000BB05 File Offset: 0x0000AB05
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0000BB0D File Offset: 0x0000AB0D
		public DeviceError CurrentError
		{
			get
			{
				return this._CurrentError;
			}
			set
			{
				this._CurrentError = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000BB16 File Offset: 0x0000AB16
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x0000BB1E File Offset: 0x0000AB1E
		public Command CurrentCommand
		{
			get
			{
				return this._CurrentCommand;
			}
			set
			{
				this._CurrentCommand = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000BB27 File Offset: 0x0000AB27
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000BB39 File Offset: 0x0000AB39
		public bool Busy
		{
			get
			{
				return this._Busy == "True";
			}
			set
			{
				this._Busy = (value ? "True" : "False");
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000BB50 File Offset: 0x0000AB50
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x0000BB62 File Offset: 0x0000AB62
		public bool HardwareActive
		{
			get
			{
				return this._HardwareActive == "True";
			}
			set
			{
				this._HardwareActive = (value ? "True" : "False");
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000BB79 File Offset: 0x0000AB79
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000BB81 File Offset: 0x0000AB81
		public StatusProperties Properties
		{
			get
			{
				return this._Properties;
			}
			set
			{
				this._Properties = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000BB8C File Offset: 0x0000AB8C
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0000BBBA File Offset: 0x0000ABBA
		public StatusApproachType Approach
		{
			get
			{
				object obj = EnumLabel.LabelToEnum(typeof(StatusApproachType), this._Approach);
				if (obj == null)
				{
					return StatusApproachType.Unknown;
				}
				return (StatusApproachType)obj;
			}
			set
			{
				this._Approach = EnumLabel.Get(value);
			}
		}

		// Token: 0x040001A5 RID: 421
		public const string MessageType = "Status";

		// Token: 0x040001A6 RID: 422
		[StructuredMessage.KeyNameAttribute("Update?")]
		private string _Update = "";

		// Token: 0x040001A7 RID: 423
		[StructuredMessage.KeyNameAttribute("Current Error")]
		private DeviceError _CurrentError;

		// Token: 0x040001A8 RID: 424
		[StructuredMessage.KeyNameAttribute("Current Command")]
		private Command _CurrentCommand;

		// Token: 0x040001A9 RID: 425
		[StructuredMessage.KeyNameAttribute("Busy?")]
		private string _Busy = "";

		// Token: 0x040001AA RID: 426
		[StructuredMessage.KeyNameAttribute("Hardware Active?")]
		private string _HardwareActive = "";

		// Token: 0x040001AB RID: 427
		[StructuredMessage.KeyNameAttribute("<Properties>")]
		private StatusProperties _Properties = new StatusProperties();

		// Token: 0x040001AC RID: 428
		[StructuredMessage.KeyNameAttribute("Approach")]
		private string _Approach = "";
	}
}
