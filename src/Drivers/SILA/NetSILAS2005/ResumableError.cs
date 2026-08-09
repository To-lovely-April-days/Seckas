using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200006F RID: 111
	public class ResumableError : AddressedMessage
	{
		// Token: 0x0600035F RID: 863 RVA: 0x0000B030 File Offset: 0x0000A030
		public  static explicit operator ResumableError(SILASMessage msg)
		{
			return (ResumableError)StructuredMessage.LoadFrom(msg, typeof(ResumableError));
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000B047 File Offset: 0x0000A047
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000B04F File Offset: 0x0000A04F
		public DeviceError Error
		{
			get
			{
				return this._Error;
			}
			set
			{
				this._Error = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000B058 File Offset: 0x0000A058
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000B060 File Offset: 0x0000A060
		public string Responses
		{
			get
			{
				return this._Responses;
			}
			set
			{
				this._Responses = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000B069 File Offset: 0x0000A069
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000B071 File Offset: 0x0000A071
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000B07A File Offset: 0x0000A07A
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000B082 File Offset: 0x0000A082
		public string ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000B08B File Offset: 0x0000A08B
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000B09D File Offset: 0x0000A09D
		public bool SoundAlarm
		{
			get
			{
				return this._SoundAlarm == "True";
			}
			set
			{
				this._SoundAlarm = (value ? "True" : "False");
			}
		}

		// Token: 0x04000161 RID: 353
		public const string MessageType = "Resumable Error";

		// Token: 0x04000162 RID: 354
		[StructuredMessage.KeyNameAttribute("Error")]
		private DeviceError _Error;

		// Token: 0x04000163 RID: 355
		[StructuredMessage.KeyNameAttribute("Responses")]
		private string _Responses = "";

		// Token: 0x04000164 RID: 356
		[StructuredMessage.KeyNameAttribute("Command")]
		private Command _Command;

		// Token: 0x04000165 RID: 357
		[StructuredMessage.KeyNameAttribute("ID")]
		private string _id = "";

		// Token: 0x04000166 RID: 358
		[StructuredMessage.KeyNameAttribute("Sound Alarm?")]
		private string _SoundAlarm = "True";
	}
}
