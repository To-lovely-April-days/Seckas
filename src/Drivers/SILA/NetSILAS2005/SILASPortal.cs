using Sagian.Stable.Communications;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Sagian.SILAS2005
{
	// Token: 0x0200008F RID: 143
	public class SILASPortal : IDisposable, IRcvMessages
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000BFD9 File Offset: 0x0000AFD9
		public string ModuleName
		{
			get
			{
				return this.CoreWrapper.ModuleName;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000BFE6 File Offset: 0x0000AFE6
		public int CooperativePortalID
		{
			get
			{
				return this._CooperativePortalID;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000BFF0 File Offset: 0x0000AFF0
		public string UniqueModuleName
		{
			get
			{
				if (this.CooperativePortalID != 0)
				{
					return this.ModuleName + "(" + this.CooperativePortalID.ToString() + ")";
				}
				return this.ModuleName;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0000C02F File Offset: 0x0000B02F
		public bool Registered
		{
			get
			{
				return this.CoreWrapper.Registered;
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000C03C File Offset: 0x0000B03C
		public SILASPortal()
		{
			this.Init();
			this.CoreWrapper = new CoreWrapper(this);
			this._CooperativePortalID = this.CoreWrapper.Open();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000C078 File Offset: 0x0000B078
		public SILASPortal(SILASPortal cooperateWith)
		{
			this.Init();
			this.CoreWrapper = cooperateWith.CoreWrapper;
			this._CooperativePortalID = this.CoreWrapper.Open();
			cooperateWith.Translations.CopyTo(this.Translations);
			this.RegDone();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000C0D3 File Offset: 0x0000B0D3
		private void Init()
		{
			this._TranslationIndexer = new TranslationCollection(this);
			//this.Sync = new SyncWindow();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000C0EC File Offset: 0x0000B0EC
		public void Register(string moduleName)
		{
			this.Register(moduleName, true);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000C0F6 File Offset: 0x0000B0F6
		public void Register(string moduleName, bool needTranslations)
		{
			this.Register(moduleName, needTranslations, false);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000C102 File Offset: 0x0000B102
		public bool Register(string moduleName, bool needTranslations, bool weak)
		{
			if (weak)
			{
				if (!this.CoreWrapper.WeakRegister(moduleName))
				{
					return false;
				}
			}
			else
			{
				this.CoreWrapper.RegisterModule(moduleName);
			}
			if (needTranslations)
			{
				this.GetTranslations();
			}
			this.RegDone();
			return true;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000C133 File Offset: 0x0000B133
		public void RegisterUnique(string moduleName)
		{
			this.CoreWrapper.RegisterUnique(moduleName);
			this.RegDone();
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000C147 File Offset: 0x0000B147
		private void RegDone()
		{
			this._ModuleName = this.CoreWrapper.ModuleName;
			this._Incidents = new IncidentReporter(this._ModuleName);
		}

		// Token: 0x06000434 RID: 1076
		[DllImport("kernel32.dll")]
		private static extern bool SetProcessShutdownParameters(uint dwLevel, uint dwFlags);

		// Token: 0x06000435 RID: 1077 RVA: 0x0000C16C File Offset: 0x0000B16C
		private void GetTranslations()
		{
			Translation translation = this.Translations.Add("Keeper", "%MN", "Get Module Data");
			try
			{
				Translation translation2 = this.Translations.Add("%MN", "Keeper", "Module Data Reply");
				try
				{
					SILASMessage silasmessage = this.SendExpect(translation, new SILASMessage(), translation2, 15000);
					if (silasmessage == null)
					{
						throw new Exception(string.Format("The keeper did not reply to the request for translations from {0}.", this.CoreWrapper.ModuleName));
					}
					if (silasmessage.ContainsValue("Loading?") && silasmessage["Loading?"] == "True")
					{
						SILASPortal.SetProcessShutdownParameters(592U, 0U);
					}
					else
					{
						SILASPortal.SetProcessShutdownParameters(640U, 0U);
					}
					if (silasmessage.ContainsValue("Data"))
					{
						this.AddTranslations(silasmessage["Data"]);
					}
				}
				finally
				{
					translation2.Remove();
				}
			}
			finally
			{
				translation.Remove();
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000C26C File Offset: 0x0000B26C
		public void AddTranslations(string translations)
		{
			string[] array = translations.Split(new char[]
			{
				'\r',
				'\n'
			});
			foreach (string text in array)
			{
				if (text.Length != 0 && text[0] != '#')
				{
					string[] array3 = text.Split(new char[]
					{
						'='
					});
					if (array3.Length != 2)
					{
						throw new Exception("An invalid translation was found (missing or extra equal sign): " + text);
					}
					string[] array4 = array3[1].Split(new char[]
					{
						':'
					});
					if (array4.Length != 5)
					{
						throw new Exception("An invalid translation was found (doesn't have 5 parts): " + text);
					}
					this.Translations.Add(array3[0], array4[0], array4[2], array4[4]);
				}
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000C344 File Offset: 0x0000B344
		public void Unregister()
		{
			if (this.Registered)
			{
				this.CoreWrapper.Unregister();
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000C359 File Offset: 0x0000B359
		public void Dispose()
		{
			this.CoreWrapper.Close();
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000C366 File Offset: 0x0000B366
		public TranslationCollection Translations
		{
			get
			{
				return this._TranslationIndexer;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000C36E File Offset: 0x0000B36E
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0000C37B File Offset: 0x0000B37B
		public bool AutoConfirm
		{
			get
			{
				return this.CoreWrapper.AutoConfirm;
			}
			set
			{
				this.CoreWrapper.AutoConfirm = value;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600043C RID: 1084 RVA: 0x0000C38C File Offset: 0x0000B38C
		// (remove) Token: 0x0600043D RID: 1085 RVA: 0x0000C3C4 File Offset: 0x0000B3C4
		public event MessageEventHandler OnMessage;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600043E RID: 1086 RVA: 0x0000C3FC File Offset: 0x0000B3FC
		// (remove) Token: 0x0600043F RID: 1087 RVA: 0x0000C434 File Offset: 0x0000B434
		public event MessageEventErrorHandler OnMessageHandlerError;

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000C469 File Offset: 0x0000B469
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0000C471 File Offset: 0x0000B471
		public bool ReportMessageHandlerFailures
		{
			get
			{
				return this._ReportMessageHandlerFailures;
			}
			set
			{
				this._ReportMessageHandlerFailures = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0000C47A File Offset: 0x0000B47A
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0000C482 File Offset: 0x0000B482
		public bool HandleAllMessageHandlerFailures
		{
			get
			{
				return this._HandleAllMessageHandlerFailures;
			}
			set
			{
				this._HandleAllMessageHandlerFailures = value;
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000C48C File Offset: 0x0000B48C
		public bool InvokeMessageEventErrorHandler(SILASMessage duringMessage, Exception x)
		{
			if (this.ReportMessageHandlerFailures)
			{
				DeviceError deviceError = new DeviceError();
				deviceError.Address.Set(this.ModuleName, "*", "Device Error");
				deviceError.ErrorLevel = ErrorLevel.Fatal;
				deviceError.ErrorText = x.Message;
				deviceError.StackTrace = new StructuredStackTrace(x);
				deviceError.TimeStamp = DateTime.Now;
				deviceError.DueToMsg = StructuredMessage.LoadFrom(duringMessage);
				this.CoreWrapper.SendPure(SILASMessage.ToOldMsg(this.AddTimeStamp(deviceError)));
				this.Incidents.WriteExceptionIncident(x);
			}
			bool flag = false;
			if (this.OnMessageHandlerError != null)
			{
				flag = this.OnMessageHandlerError(this, new MessageEventErrorArgs(x));
			}
			return this.HandleAllMessageHandlerFailures || flag;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000C548 File Offset: 0x0000B548
		void IRcvMessages.OnMsg(SILASMessage msg)
		{
			//if (this.Sync.InvokeRequired)
			//{
				//this.Sync.BeginInvoke(new SILASPortal.SILASMessageHandler(this.OnSameThreadSILASMessage), new object[]
				//{
				//	msg.Clone()
				//});
			//	return;
			//}
			this.OnSameThreadSILASMessage(msg);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000C594 File Offset: 0x0000B594
		private void OnSameThreadSILASMessage(SILASMessage message)
		{
			try
			{
				if (this.OnMessage != null)
				{
					this.OnMessage(this, new MessageEventArgs(message));
				}
			}
			catch (Exception x)
			{
				if (!this.InvokeMessageEventErrorHandler(message, x))
				{
					throw;
				}
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000C5DC File Offset: 0x0000B5DC
		internal void Request(IRcvMessages requestor, string toName, string fromName, string msgType)
		{
			this.CoreWrapper.Request(requestor, toName, fromName, msgType);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000C5EE File Offset: 0x0000B5EE
		internal void CancelRequest(IRcvMessages requestor, string toName, string fromName, string msgType)
		{
			this.CoreWrapper.CancelRequest(requestor, toName, fromName, msgType);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000C600 File Offset: 0x0000B600
		private void AddAddressAndTimeStamp(SILASMessage msg, string toName, string fromName, string msgType)
		{
			SILASMessage silasmessage = msg.AddMessage("%Address");
			silasmessage["FromName"] = fromName;
			silasmessage["FromType"] = "*";
			silasmessage["ToName"] = toName;
			silasmessage["ToType"] = "*";
			silasmessage["MsgType"] = msgType;
			this.AddTimeStamp(msg);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000C668 File Offset: 0x0000B668
		private SILASMessage AddTimeStamp(SILASMessage msg)
		{
			msg["%Time Stamp"] = DateTime.Now.ToOADate().ToString("R");
			return msg;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000C69B File Offset: 0x0000B69B
		internal void SendMessage(Translation translation, SILASMessage message)
		{
			this.AddAddressAndTimeStamp(message, translation.ToName, translation.FromName, translation.MsgType);
			this.CoreWrapper.SendPure(SILASMessage.ToOldMsg(message));
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000C6C7 File Offset: 0x0000B6C7
		internal void SendMessageTo(Translation translation, SILASMessage message, string to)
		{
			this.AddAddressAndTimeStamp(message, to, translation.FromName, translation.MsgType);
			this.CoreWrapper.SendPure(SILASMessage.ToOldMsg(message));
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000C6F0 File Offset: 0x0000B6F0
		internal void SendReplyMessage(Translation translation, SILASMessage message, SILASMessage replyTo)
		{
			string toName = (translation.ToName == "%RN") ? replyTo.AddMessage("%Address")["FromName"] : translation.ToName;
			this.AddAddressAndTimeStamp(message, toName, translation.FromName, translation.MsgType);
			this.CoreWrapper.SendPure(SILASMessage.ToOldMsg(message));
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000C754 File Offset: 0x0000B754
		private SILASMessage SendExpect(Translation sendOn, SILASMessage toSend, Translation waitFor, int timeoutInMs)
		{
			sendOn.CheckValid();
			waitFor.CheckValid();
			if (timeoutInMs < 0)
			{
				throw new Exception(string.Format("The timeout for SendExpect must be positive;  %d was passed in.", timeoutInMs));
			}
			bool requested = waitFor.Requested;
			waitFor.Request();
			SILASMessage result;
			try
			{
				this.SendMessage(sendOn, toSend);
				result = SILASPortal.MessageWaiter.Wait(waitFor, (uint)timeoutInMs);
			}
			finally
			{
				if (!requested)
				{
					waitFor.CancelRequest();
				}
			}
			return result;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000C7C4 File Offset: 0x0000B7C4
		internal bool CallerIsOnCoreThread
		{
			get
			{
				return Thread.CurrentThread == this.CoreWrapper.CreatedOn;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000C7D8 File Offset: 0x0000B7D8
		public IncidentReporter Incidents
		{
			get
			{
				return this._Incidents;
			}
		}

		// Token: 0x040001C3 RID: 451
		private const int INITIALIZATION_TIMEOUT = 15000;

		// Token: 0x040001C4 RID: 452
		private const string MSG_GET_MODULE_DATA = "Get Module Data";

		// Token: 0x040001C5 RID: 453
		private const string MSG_MODULE_DATA_REPLY = "Module Data Reply";

		// Token: 0x040001C6 RID: 454
		private const string KEY_LOADING = "Loading?";

		// Token: 0x040001C7 RID: 455
		private const string KEY_DATA = "Data";

		// Token: 0x040001C8 RID: 456
		private CoreWrapper CoreWrapper;

		// Token: 0x040001C9 RID: 457
		//internal SyncWindow Sync;

		// Token: 0x040001CA RID: 458
		private string _ModuleName;

		// Token: 0x040001CB RID: 459
		private int _CooperativePortalID;

		// Token: 0x040001CC RID: 460
		private TranslationCollection _TranslationIndexer;

		// Token: 0x040001CF RID: 463
		private bool _ReportMessageHandlerFailures = true;

		// Token: 0x040001D0 RID: 464
		private bool _HandleAllMessageHandlerFailures = true;

		// Token: 0x040001D1 RID: 465
		protected IncidentReporter _Incidents;

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x06000452 RID: 1106
		private delegate void SILASMessageHandler(SILASMessage m);

		// Token: 0x02000091 RID: 145
		private class MessageWaiter
		{
			// Token: 0x06000455 RID: 1109
			[DllImport("user32.dll")]
			public static extern int MsgWaitForMultipleObjects(int nCount, IntPtr pHandles, bool bWaitAll, uint dwMilliseconds, int dwWakeMask);

			// Token: 0x06000456 RID: 1110 RVA: 0x0000C7E0 File Offset: 0x0000B7E0
			private MessageWaiter()
			{
			}

			// Token: 0x06000457 RID: 1111 RVA: 0x0000C7E8 File Offset: 0x0000B7E8
			public static SILASMessage Wait(Translation waitOn, uint timeoutInMs)
			{
				SILASPortal.MessageWaiter messageWaiter = new SILASPortal.MessageWaiter();
				MessageEventHandler value = new MessageEventHandler(messageWaiter.OnReceive);
				waitOn.OnReceive += value;
				try
				{
					//messageWaiter.RunMessageLoop(new SILASPortal.MessageWaiter.TimeToEndModalLoopHandler(messageWaiter.HaveResult), timeoutInMs);
				}
				finally
				{
					waitOn.OnReceive -= value;
				}
				return messageWaiter.Result;
			}

			// Token: 0x06000458 RID: 1112 RVA: 0x0000C844 File Offset: 0x0000B844
			//private bool RunMessageLoop(SILASPortal.MessageWaiter.TimeToEndModalLoopHandler timeToQuit, uint timeoutInMs)
			//{
			//	bool result;
			//	using (System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer())
			//	{
			//		if (timeoutInMs > 0U)
			//		{
			//			timer.Interval = (int)timeoutInMs;
			//			timer.Tick += this.Timer_Tick;
			//			timer.Enabled = true;
			//		}
			//		this.TimedOut = false;
			//		while (!timeToQuit())
			//		{
			//			SILASPortal.MessageWaiter.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 1279);
			//			Application.DoEvents();
			//		}
			//		result = !this.TimedOut;
			//	}
			//	return result;
			//}

			// Token: 0x06000459 RID: 1113 RVA: 0x0000C8CC File Offset: 0x0000B8CC
			//private void Timer_Tick(object sender, EventArgs e)
			//{
			//	((System.Windows.Forms.Timer)sender).Enabled = false;
			//	this.TimedOut = true;
			//}

			// Token: 0x0600045A RID: 1114 RVA: 0x0000C8E1 File Offset: 0x0000B8E1
			private void OnReceive(object sender, MessageEventArgs args)
			{
				this.Result = args.Message;
			}

			// Token: 0x0600045B RID: 1115 RVA: 0x0000C8EF File Offset: 0x0000B8EF
			private bool HaveResult()
			{
				return this.Result != null;
			}

			// Token: 0x040001D2 RID: 466
			public const int QS_KEY = 1;

			// Token: 0x040001D3 RID: 467
			public const int QS_MOUSEMOVE = 2;

			// Token: 0x040001D4 RID: 468
			public const int QS_MOUSEBUTTON = 4;

			// Token: 0x040001D5 RID: 469
			public const int QS_POSTMESSAGE = 8;

			// Token: 0x040001D6 RID: 470
			public const int QS_TIMER = 16;

			// Token: 0x040001D7 RID: 471
			public const int QS_PAINT = 32;

			// Token: 0x040001D8 RID: 472
			public const int QS_SENDMESSAGE = 64;

			// Token: 0x040001D9 RID: 473
			public const int QS_HOTKEY = 128;

			// Token: 0x040001DA RID: 474
			public const int QS_ALLPOSTMESSAGE = 256;

			// Token: 0x040001DB RID: 475
			public const int QS_RAWINPUT = 1024;

			// Token: 0x040001DC RID: 476
			public const int QS_MOUSE = 6;

			// Token: 0x040001DD RID: 477
			public const int QS_INPUT = 1031;

			// Token: 0x040001DE RID: 478
			public const int QS_ALLEVENTS = 1215;

			// Token: 0x040001DF RID: 479
			public const int QS_ALLINPUT = 1279;

			// Token: 0x040001E0 RID: 480
			public const int WAIT_OBJECT_0 = 0;

			// Token: 0x040001E1 RID: 481
			public const uint INFINITE = 4294967295U;

			// Token: 0x040001E2 RID: 482
			private SILASMessage Result;

			// Token: 0x040001E3 RID: 483
			private bool TimedOut;

			// Token: 0x02000092 RID: 146
			// (Invoke) Token: 0x0600045D RID: 1117
			private delegate bool TimeToEndModalLoopHandler();
		}
	}
}
