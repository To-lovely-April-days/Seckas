using Sagian.Stable.Reflection;
using System;


namespace Sagian.SILAS2005
{
	// Token: 0x0200006E RID: 110
	public class DeviceError : AddressedMessage
	{
		// Token: 0x0600034D RID: 845 RVA: 0x0000AEC8 File Offset: 0x00009EC8
		public static DeviceError NewFatalSoftwareFailure(string errorText, StructuredMessage dueToMsg)
		{
			return new DeviceError
			{
				ErrorLevel = ErrorLevel.Fatal,
				ErrorType = ErrorType.SoftwareFailure,
				ErrorText = errorText,
				TimeStamp = DateTime.Now,
				DueToMsg = dueToMsg
			};
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000AF03 File Offset: 0x00009F03
		public  static explicit operator DeviceError(SILASMessage msg)
		{
			return (DeviceError)StructuredMessage.LoadFrom(msg, typeof(DeviceError));
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000AF1C File Offset: 0x00009F1C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000AF4A File Offset: 0x00009F4A
		public ErrorLevel ErrorLevel
		{
			get
			{
				object obj = EnumLabel.LabelToEnum(typeof(ErrorLevel), this._ErrorLevel);
				if (obj == null)
				{
					return ErrorLevel.Unknown;
				}
				return (ErrorLevel)obj;
			}
			set
			{
				this._ErrorLevel = EnumLabel.Get(value);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000AF60 File Offset: 0x00009F60
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000AF8E File Offset: 0x00009F8E
		public ErrorType ErrorType
		{
			get
			{
				object obj = EnumLabel.LabelToEnum(typeof(ErrorType), this._ErrorType);
				if (obj == null)
				{
					return ErrorType.SoftwareFailure;
				}
				return (ErrorType)obj;
			}
			set
			{
				this._ErrorType = EnumLabel.Get(value);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000AFA1 File Offset: 0x00009FA1
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000AFA9 File Offset: 0x00009FA9
		public string Recovery
		{
			get
			{
				return this._Recovery;
			}
			set
			{
				this._Recovery = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000AFB2 File Offset: 0x00009FB2
		// (set) Token: 0x06000356 RID: 854 RVA: 0x0000AFBA File Offset: 0x00009FBA
		public string ErrorText
		{
			get
			{
				return this._ErrorText;
			}
			set
			{
				this._ErrorText = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000AFC3 File Offset: 0x00009FC3
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0000AFCB File Offset: 0x00009FCB
		public StructuredStackTrace StackTrace
		{
			get
			{
				return this._StackTrace;
			}
			set
			{
				this._StackTrace = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000AFD4 File Offset: 0x00009FD4
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000AFDC File Offset: 0x00009FDC
		public string Picture
		{
			get
			{
				return this._picture;
			}
			set
			{
				this._picture = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000AFE5 File Offset: 0x00009FE5
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0000B00A File Offset: 0x0000A00A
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

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000B01F File Offset: 0x0000A01F
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0000B027 File Offset: 0x0000A027
		public virtual StructuredMessage DueToMsg
		{
			get
			{
				return this._DueToMsg;
			}
			set
			{
				this._DueToMsg = value;
			}
		}

		// Token: 0x04000158 RID: 344
		public const string MessageType = "Device Error";

		// Token: 0x04000159 RID: 345
		[StructuredMessage.KeyNameAttribute("Error Level")]
		protected string _ErrorLevel = "Fatal";

		// Token: 0x0400015A RID: 346
		[StructuredMessage.KeyNameAttribute("Error Type")]
		protected string _ErrorType = "Software Failure";

		// Token: 0x0400015B RID: 347
		[StructuredMessage.KeyNameAttribute("Recovery")]
		private string _Recovery = "User Intervention";

		// Token: 0x0400015C RID: 348
		[StructuredMessage.KeyNameAttribute("Error Text")]
		private string _ErrorText = "";

		// Token: 0x0400015D RID: 349
		[StructuredMessage.KeyNameAttribute("Stack Trace")]
		private StructuredStackTrace _StackTrace;

		// Token: 0x0400015E RID: 350
		[StructuredMessage.KeyNameAttribute("Picture")]
		private string _picture;

		// Token: 0x0400015F RID: 351
		[StructuredMessage.KeyNameAttribute("Time Stamp")]
		private string _TimeStamp = "";

		// Token: 0x04000160 RID: 352
		[StructuredMessage.KeyNameAttribute("Due To Msg")]
		private StructuredMessage _DueToMsg;
	}
}
