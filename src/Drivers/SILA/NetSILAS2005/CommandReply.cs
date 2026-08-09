using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200004C RID: 76
	public class CommandReply : AddressedMessage
	{
		// Token: 0x06000296 RID: 662 RVA: 0x0000A120 File Offset: 0x00009120
		public static explicit operator CommandReply(SILASMessage msg)
		{
			return (CommandReply)StructuredMessage.LoadFrom(msg, typeof(CommandReply));
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000A137 File Offset: 0x00009137
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000A149 File Offset: 0x00009149
		public bool Success
		{
			get
			{
				return this._Success == "True";
			}
			set
			{
				this._Success = (value ? "True" : "False");
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000A160 File Offset: 0x00009160
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000A168 File Offset: 0x00009168
		public string SuccessStringValue
		{
			get
			{
				return this._Success;
			}
			set
			{
				this._Success = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000A171 File Offset: 0x00009171
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000A179 File Offset: 0x00009179
		public virtual Command Command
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000A182 File Offset: 0x00009182
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000A18A File Offset: 0x0000918A
		public string ReturnValue
		{
			get
			{
				return this._ReturnValue;
			}
			set
			{
				this._ReturnValue = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000A193 File Offset: 0x00009193
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000A19B File Offset: 0x0000919B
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

		// Token: 0x040000DC RID: 220
		public const string MessageType = "Command Reply";

		// Token: 0x040000DD RID: 221
		[StructuredMessage.KeyNameAttribute("Success?")]
		private string _Success = "";

		// Token: 0x040000DE RID: 222
		[StructuredMessage.KeyNameAttribute("Command")]
		private Command _Command = new Command();

		// Token: 0x040000DF RID: 223
		[StructuredMessage.KeyNameAttribute("Return Value")]
		private string _ReturnValue = "";

		// Token: 0x040000E0 RID: 224
		[StructuredMessage.KeyNameAttribute("Error")]
		private DeviceError _Error;
	}
}
