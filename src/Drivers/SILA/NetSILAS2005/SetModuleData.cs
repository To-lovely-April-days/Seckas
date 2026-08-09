using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200007B RID: 123
	public class SetModuleData : AddressedMessage
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x0000B58E File Offset: 0x0000A58E
		public  static explicit operator SetModuleData(SILASMessage msg)
		{
			return (SetModuleData)StructuredMessage.LoadFrom(msg, typeof(SetModuleData));
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000B5A5 File Offset: 0x0000A5A5
		public SetModuleData()
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000B5C3 File Offset: 0x0000A5C3
		public SetModuleData(string path, string value)
		{
			this._Path = path;
			this._StringData = value;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000B5EF File Offset: 0x0000A5EF
		public SetModuleData(string path, StructuredMessage value)
		{
			this._Path = path;
			this._MessageData = value;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000B61B File Offset: 0x0000A61B
		// (set) Token: 0x060003BC RID: 956 RVA: 0x0000B623 File Offset: 0x0000A623
		public string Path
		{
			get
			{
				return this._Path;
			}
			set
			{
				this._Path = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000B62C File Offset: 0x0000A62C
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0000B634 File Offset: 0x0000A634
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

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0000B63D File Offset: 0x0000A63D
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x0000B645 File Offset: 0x0000A645
		public StructuredMessage MessageData
		{
			get
			{
				return this._MessageData;
			}
			set
			{
				this._MessageData = value;
			}
		}

		// Token: 0x0400018C RID: 396
		public const string MessageType = "Set Module Data";

		// Token: 0x0400018D RID: 397
		[StructuredMessage.KeyNameAttribute("Path")]
		private string _Path = "";

		// Token: 0x0400018E RID: 398
		[StructuredMessage.KeyNameAttribute("Data")]
		private string _StringData = "";

		// Token: 0x0400018F RID: 399
		[StructuredMessage.KeyNameAttribute("Data")]
		private StructuredMessage _MessageData;
	}
}
