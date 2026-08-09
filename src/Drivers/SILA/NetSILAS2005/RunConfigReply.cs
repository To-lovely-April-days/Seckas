using Sagian.Stable.Reflection;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200005D RID: 93
	public class RunConfigReply : DialogReplyMessage
	{
		// Token: 0x060002EA RID: 746 RVA: 0x0000A6CD File Offset: 0x000096CD
		public RunConfigReply()
		{
			this._ErrorReason = EnumLabel.Get(RunConfigReplyErrorReason.Unknown);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000A6E6 File Offset: 0x000096E6
		public RunConfigReply(StructuredMessage runParameters, bool changed)
		{
			base.Success = true;
			base.Changed = changed;
			this.RunParameters = runParameters;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000A703 File Offset: 0x00009703
		public  static explicit operator RunConfigReply(SILASMessage msg)
		{
			return (RunConfigReply)StructuredMessage.LoadFrom(msg, typeof(RunConfigReply));
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000A71A File Offset: 0x0000971A
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000A73C File Offset: 0x0000973C
		public RunConfigReplyErrorReason ErrorReason
		{
			get
			{
				return (RunConfigReplyErrorReason)StructuredMessage.Helpers.EnumGet(typeof(RunConfigReplyErrorReason), RunConfigReplyErrorReason.Unknown, this._ErrorReason);
			}
			set
			{
				this._ErrorReason = EnumLabel.Get(value);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000A74F File Offset: 0x0000974F
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000A757 File Offset: 0x00009757
		public virtual StructuredMessage RunParameters
		{
			get
			{
				return this._RunParameters;
			}
			set
			{
				this._RunParameters = value;
			}
		}

		// Token: 0x04000110 RID: 272
		public const string MessageType = "Run Config Reply";

		// Token: 0x04000111 RID: 273
		[StructuredMessage.KeyNameAttribute("Error Reason")]
		private string _ErrorReason;

		// Token: 0x04000112 RID: 274
		[StructuredMessage.KeyNameAttribute("Run Parameters")]
		private StructuredMessage _RunParameters;
	}
}
