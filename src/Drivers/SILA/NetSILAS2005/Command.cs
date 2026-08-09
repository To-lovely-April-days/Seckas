using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000049 RID: 73
	public class Command : AddressedMessage
	{
		// Token: 0x06000281 RID: 641 RVA: 0x00009F40 File Offset: 0x00008F40
		public  static explicit operator Command(SILASMessage msg)
		{
			return (Command)StructuredMessage.LoadFrom(msg, typeof(Command));
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00009F57 File Offset: 0x00008F57
		// (set) Token: 0x06000283 RID: 643 RVA: 0x00009F5F File Offset: 0x00008F5F
		public string CommandName
		{
			get
			{
				return this._CommandName;
			}
			set
			{
				this._CommandName = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00009F68 File Offset: 0x00008F68
		// (set) Token: 0x06000285 RID: 645 RVA: 0x00009F7A File Offset: 0x00008F7A
		public bool Verify
		{
			get
			{
				return this._Verify == "True";
			}
			set
			{
				this._Verify = (value ? "True" : "False");
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00009F91 File Offset: 0x00008F91
		// (set) Token: 0x06000287 RID: 647 RVA: 0x00009F99 File Offset: 0x00008F99
		public virtual CommandParameters Parameters
		{
			get
			{
				return this._Parameters;
			}
			set
			{
				this._Parameters = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00009FA2 File Offset: 0x00008FA2
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00009FBD File Offset: 0x00008FBD
		public virtual Command Replace
		{
			get
			{
				if (this._Replace == null)
				{
					this._Replace = new Command();
				}
				return this._Replace;
			}
			set
			{
				this._Replace = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00009FC6 File Offset: 0x00008FC6
		// (set) Token: 0x0600028B RID: 651 RVA: 0x00009FCE File Offset: 0x00008FCE
		public virtual OneBasedValueList Transports
		{
			get
			{
				return this._Transports;
			}
			set
			{
				this._Transports = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00009FD7 File Offset: 0x00008FD7
		// (set) Token: 0x0600028D RID: 653 RVA: 0x00009FF9 File Offset: 0x00008FF9
		public ResumableErrorsOption ResumableErrors
		{
			get
			{
				return (ResumableErrorsOption)StructuredMessage.Helpers.EnumGet(typeof(ResumableErrorsOption), ResumableErrorsOption.None, this._ResumableErrors);
			}
			set
			{
				this._ResumableErrors = EnumLabel.Get(value);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000A00C File Offset: 0x0000900C
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000A014 File Offset: 0x00009014
		public Tags Tags
		{
			get
			{
				return this._Tags;
			}
			set
			{
				this._Tags = value;
			}
		}

		// Token: 0x040000CE RID: 206
		public const string MessageType = "Command";

		// Token: 0x040000CF RID: 207
		[StructuredMessage.KeyNameAttribute("Command Name")]
		private string _CommandName = "";

		// Token: 0x040000D0 RID: 208
		[StructuredMessage.KeyNameAttribute("Verify?")]
		private string _Verify = "";

		// Token: 0x040000D1 RID: 209
		[StructuredMessage.KeyNameAttribute("Parameters")]
		private CommandParameters _Parameters = new CommandParameters();

		// Token: 0x040000D2 RID: 210
		[StructuredMessage.KeyNameAttribute("Replace")]
		private Command _Replace;

		// Token: 0x040000D3 RID: 211
		[StructuredMessage.KeyNameAttribute("Transports")]
		private OneBasedValueList _Transports = new OneBasedValueList();

		// Token: 0x040000D4 RID: 212
		[StructuredMessage.KeyNameAttribute("Resumable Errors")]
		private string _ResumableErrors = "";

		// Token: 0x040000D5 RID: 213
		[StructuredMessage.KeyNameAttribute("Tags")]
		private Tags _Tags = new Tags();
	}
}
