using System;
using System.Threading;


namespace Sagian.SILAS2005
{
	// Token: 0x02000024 RID: 36
	public class LoadableModule
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00006843 File Offset: 0x00005843
		public SILASPortal Portal
		{
			get
			{
				return this._Portal;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000684B File Offset: 0x0000584B
		public Translation ExistenceQueryReplyTrans
		{
			get
			{
				return this._ExistenceQueryReplyTrans;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00006853 File Offset: 0x00005853
		public Translation UnloadReplyTrans
		{
			get
			{
				return this._UnloadReplyTrans;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000685B File Offset: 0x0000585B
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00006863 File Offset: 0x00005863
		public bool RegistrationComplete
		{
			get
			{
				return this._RegistrationComplete;
			}
			set
			{
				this._RegistrationComplete = value;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006880 File Offset: 0x00005880
		public static LoadableModule StartOnNewThread(Type loadableModuleType)
		{
			LoadableModule.Loader loader = new LoadableModule.Loader(loadableModuleType);
			Thread thread = new Thread(new ThreadStart(loader.Run));
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			loader.Started.WaitOne();
			if (loader.Failure != null)
			{
				throw loader.Failure;
			}
			return loader.Module;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000068D4 File Offset: 0x000058D4
		public bool Start()
		{
			return this.Start(true);
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000068DD File Offset: 0x000058DD
		protected virtual bool RetrieveTranslations
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000068E0 File Offset: 0x000058E0
		protected virtual string DefaultModuleName
		{
			get
			{
				return "";
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000068E8 File Offset: 0x000058E8
		private bool GetModuleName(out string moduleName)
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (commandLineArgs.Length < 2)
			{
				if (this.DefaultModuleName == "")
				{
					moduleName = "";
					return false;
				}
				moduleName = this.DefaultModuleName;
			}
			else
			{
				moduleName = commandLineArgs[1];
			}
			return true;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000692C File Offset: 0x0000592C
		public bool Start(bool runMessageLoop)
		{
			//Application.EnableVisualStyles();
			string text;
			if (!this.GetModuleName(out text))
			{
				return false;
			}
			try
			{
				if (!this.Portal.Register(text, this.RetrieveTranslations, true))
				{
					return false;
				}
				this.AfterRegistered();
				this.RegistrationComplete = true;
			}
			catch (Exception ex)
			{
				//MessageBox.Show(string.Format("The \"{0}\" module was unable to start: {1}", text, ex.GetBaseException().Message));
				return false;
			}
			if (runMessageLoop)
			{
				//Application.Run();
			}
			return true;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000069B0 File Offset: 0x000059B0
		public virtual void SetupTranslations()
		{
			TranslationBinder.PermanentBind(this, this.Portal);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000069BE File Offset: 0x000059BE
		public virtual void AfterRegistered()
		{
			this.SetupTranslations();
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000069C6 File Offset: 0x000059C6
		protected virtual bool AdmitExistence
		{
			get
			{
				return this.RegistrationComplete;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000069CE File Offset: 0x000059CE
		[SILASInput("EQ", true)]
		protected virtual void ExistenceQueryMessage(ExistenceQuery msg)
		{
			if (this.AdmitExistence)
			{
				this.ExistenceQueryReplyTrans.SendReply(new ExistenceQueryReply(), msg);
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000069F3 File Offset: 0x000059F3
		[SILASInput("Unload", true)]
		protected virtual void UnloadMessage(Unload msg)
		{
			this.UnloadReplyTrans.SendReply(new UnloadReply(), msg);
			//Application.Exit();
		}

		// Token: 0x0400006F RID: 111
		private SILASPortal _Portal = new SILASPortal();

		// Token: 0x04000070 RID: 112
		[SILASOutput("EQ Reply")]
		private Translation _ExistenceQueryReplyTrans;

		// Token: 0x04000071 RID: 113
		[SILASOutput("Unload Reply")]
		private Translation _UnloadReplyTrans;

		// Token: 0x04000072 RID: 114
		private bool _RegistrationComplete;

		// Token: 0x02000025 RID: 37
		private class Loader
		{
			// Token: 0x0600015D RID: 349 RVA: 0x00006A15 File Offset: 0x00005A15
			public Loader(Type type)
			{
				this.Type = type;
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00006A30 File Offset: 0x00005A30
			public void Run()
			{
				try
				{
					this.Module = (LoadableModule)Activator.CreateInstance(this.Type, true);
					if (!this.Module.Start(false))
					{
						throw new UnableToRegisterException("Registration failed;  a module with this name may already be registered.");
					}
				}
				catch (Exception failure)
				{
					this.Failure = failure;
					this.Started.Set();
					return;
				}
				this.Started.Set();
				//Application.Run();
			}

			// Token: 0x04000073 RID: 115
			private Type Type;

			// Token: 0x04000074 RID: 116
			public ManualResetEvent Started = new ManualResetEvent(false);

			// Token: 0x04000075 RID: 117
			public Exception Failure;

			// Token: 0x04000076 RID: 118
			public LoadableModule Module;
		}
	}
}
