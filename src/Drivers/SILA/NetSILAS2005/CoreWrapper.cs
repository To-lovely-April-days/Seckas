//using Interop.SILASMessages;
using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

namespace Sagian.SILAS2005
{
	// Token: 0x02000028 RID: 40
	internal class CoreWrapper
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00007174 File Offset: 0x00006174
		public CoreWrapper(IRcvMessages messageHandler)
		{
			this.MessageHandler = messageHandler;
			this.Funnel = new CoreWrapper.EventFunnel(this);
			this.Core = new Interop.SILASMessages.SILASCoreClass();
			this.Core.RetrieveTranslations = false;
			this._CreatedOn = Thread.CurrentThread;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000071C7 File Offset: 0x000061C7
		private Interop.SILASMessages.SILASMessageNode MessageNode
		{
			get
			{
				return this.Core.MessageNode;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000071D4 File Offset: 0x000061D4
		public bool Registered
		{
			get
			{
				bool registered;
				lock (this)
				{
					registered = this._Registered;
				}
				return registered;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000720C File Offset: 0x0000620C
		public Thread CreatedOn
		{
			get
			{
				return this._CreatedOn;
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007214 File Offset: 0x00006214
		public bool WeakRegister(string name)
		{
			bool result;
			lock (this)
			{
				bool flag = this.Core.WeakRegister(name);
				if (flag)
				{
					this.RegDone();
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000725C File Offset: 0x0000625C
		public void RegisterModule(string name)
		{
			lock (this)
			{
				this.Core.RegisterModule(name, "Module");
				this.RegDone();
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000072A4 File Offset: 0x000062A4
		public void RegisterUnique(string baseName)
		{
			lock (this)
			{
				this.Core.RegisterUnique(baseName);
				this.RegDone();
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000072E4 File Offset: 0x000062E4
		public string ModuleName
		{
			get
			{
				string moduleName;
				lock (this)
				{
					moduleName = this.Core.ModuleName;
				}
				return moduleName;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00007320 File Offset: 0x00006320
		public void Unregister()
		{
			lock (this)
			{
				if (this.Registered)
				{
					this.Core.UnregisterModule();
				}
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007364 File Offset: 0x00006364
		public int Open()
		{
			int result;
			lock (this)
			{
				this.OpenCount++;
				result = this.UniquePortals++;
			}
			return result;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000073B4 File Offset: 0x000063B4
		public void Close()
		{
			lock (this)
			{
				this.OpenCount--;
				if (this.OpenCount == 0)
				{
					this.Dispose();
				}
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007400 File Offset: 0x00006400
		public void SendPure(byte[] msg)
		{
			lock (this)
			{
				this.MessageNode.SendMessagePure(this.MessageNode.LoadMessage(msg));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00007448 File Offset: 0x00006448
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00007484 File Offset: 0x00006484
		public bool AutoConfirm
		{
			get
			{
				bool autoConfirm;
				lock (this)
				{
					autoConfirm = this.Core.AutoConfirm;
				}
				return autoConfirm;
			}
			set
			{
				lock (this)
				{
					this.Core.AutoConfirm = value;
				}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000074C0 File Offset: 0x000064C0
		public void Request(IRcvMessages requestor, string toName, string fromName, string msgType)
		{
			lock (this)
			{
				this.GetAddress(toName, fromName, msgType).Request(requestor);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00007500 File Offset: 0x00006500
		public void CancelRequest(IRcvMessages requestor, string toName, string fromName, string msgType)
		{
			lock (this)
			{
				this.GetAddress(toName, fromName, msgType).CancelRequest(requestor);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00007540 File Offset: 0x00006540
		private CoreWrapper.Address GetAddress(string toName, string fromName, string msgType)
		{
			string key = CoreWrapper.Address.GetKey(toName, fromName, msgType);
			CoreWrapper.Address address = (CoreWrapper.Address)this.AddressByString[key];
			if (address == null)
			{
				address = new CoreWrapper.Address(this, toName, fromName, msgType);
				this.AddressByString[key] = address;
			}
			return address;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007584 File Offset: 0x00006584
		private void MessageFromSILAS(Interop.SILASMessages.SILASMessage oldMsg)
		{
			ArrayList arrayList = new ArrayList();
			SILASMessage silasmessage = SILASMessage.FromOldMsg((byte[])this.MessageNode.SaveMessage(oldMsg));
			SILASMessage silasmessage2 = silasmessage.AddMessage("%Address");
			string toName = silasmessage2["ToName"];
			string fromName = silasmessage2["FromName"];
			string msgType = silasmessage2["MsgType"];
			lock (this)
			{
				foreach (object obj in this.AddressByString.Values)
				{
					CoreWrapper.Address address = (CoreWrapper.Address)obj;
					arrayList.AddRange(address.GetDispatchList(silasmessage, toName, fromName, msgType));
				}
			}
			this.MessageHandler.OnMsg(silasmessage);
			foreach (object obj2 in arrayList)
			{
				IRcvMessages rcvMessages = (IRcvMessages)obj2;
				rcvMessages.OnMsg(silasmessage);
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000076BC File Offset: 0x000066BC
		private void RegDone()
		{
			this._Registered = true;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000076C8 File Offset: 0x000066C8
		private void Dispose()
		{
			if (this.Core != null)
			{
				int num = 100;
				while (num-- > 0 && Marshal.ReleaseComObject(this.Core) > 0)
				{
				}
				this.Core = null;
			}
		}

		// Token: 0x04000083 RID: 131
		private IRcvMessages MessageHandler;

		// Token: 0x04000084 RID: 132
		private CoreWrapper.EventFunnel Funnel;

		// Token: 0x04000085 RID: 133
		private Interop.SILASMessages.SILASCore Core;

		// Token: 0x04000086 RID: 134
		private bool _Registered;

		// Token: 0x04000087 RID: 135
		private Thread _CreatedOn;

		// Token: 0x04000088 RID: 136
		private int UniquePortals;

		// Token: 0x04000089 RID: 137
		private int OpenCount;

		// Token: 0x0400008A RID: 138
		private Hashtable AddressByString = new Hashtable();

		// Token: 0x02000029 RID: 41
		private class Address
		{
			// Token: 0x06000194 RID: 404 RVA: 0x000076FD File Offset: 0x000066FD
			public Address(CoreWrapper wrapper, string toName, string fromName, string msgType)
			{
				this.Wrapper = wrapper;
				this.FromName = fromName;
				this.ToName = toName;
				this.MsgType = msgType;
			}

			// Token: 0x06000195 RID: 405 RVA: 0x0000772D File Offset: 0x0000672D
			public static string GetKey(string toName, string fromName, string msgType)
			{
				return string.Format("{0}:{1}:{2}", toName, fromName, msgType);
			}

			// Token: 0x06000196 RID: 406 RVA: 0x0000773C File Offset: 0x0000673C
			public void Request(IRcvMessages requestor)
			{
				if (this.CoreName == null)
				{
					this.CoreName = Guid.NewGuid().ToString();
					this.Wrapper.MessageNode.AddTranslation(this.CoreName, this.ToName, "*", this.FromName, "*", this.MsgType);
				}
				if (this.RequestCount == 0)
				{
					this.Wrapper.MessageNode.RequestMessage(this.CoreName);
					this.Wrapper.MessageNode.Events.AddListener(this.CoreName, "OnMsg", this.Wrapper.Funnel);
				}
				this.RequestCount++;
				this.Requestors.Add(requestor);
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00007804 File Offset: 0x00006804
			public void CancelRequest(IRcvMessages requestor)
			{
				int num = this.Requestors.IndexOf(requestor);
				if (num >= 0)
				{
					this.Requestors.RemoveAt(num);
					this.RequestCount--;
					if (this.RequestCount == 0)
					{
						this.Wrapper.MessageNode.IgnoreMessage(this.CoreName);
						int index = this.Wrapper.MessageNode.Events.IndexOf(this.CoreName, "OnMsg", this.Wrapper.Funnel);
						this.Wrapper.MessageNode.Events.RemoveListener(index);
					}
				}
			}

			// Token: 0x06000198 RID: 408 RVA: 0x0000789C File Offset: 0x0000689C
			public ArrayList GetDispatchList(SILASMessage msg, string toName, string fromName, string msgType)
			{
				if (this.RequestCount <= 0)
				{
					return new ArrayList();
				}
				if ((this.ToName != "*" && this.ToName != toName) || (this.FromName != "*" && this.FromName != fromName) || (this.MsgType != "*" && this.MsgType != msgType))
				{
					return new ArrayList();
				}
				return this.Requestors;
			}

			// Token: 0x0400008B RID: 139
			private CoreWrapper Wrapper;

			// Token: 0x0400008C RID: 140
			private string CoreName;

			// Token: 0x0400008D RID: 141
			private string ToName;

			// Token: 0x0400008E RID: 142
			private string FromName;

			// Token: 0x0400008F RID: 143
			private string MsgType;

			// Token: 0x04000090 RID: 144
			private int RequestCount;

			// Token: 0x04000091 RID: 145
			private ArrayList Requestors = new ArrayList();
		}

		// Token: 0x0200002A RID: 42
		private class EventFunnel : IReflect
		{
			// Token: 0x06000199 RID: 409 RVA: 0x00007925 File Offset: 0x00006925
			public EventFunnel(CoreWrapper target)
			{
				this.Target = new WeakReference(target);
			}

			// Token: 0x0600019A RID: 410 RVA: 0x0000793C File Offset: 0x0000693C
			public void OnMsg(Interop.SILASMessages.SILASMessage message)
			{
				CoreWrapper coreWrapper = (CoreWrapper)this.Target.Target;
				if (coreWrapper != null)
				{
					coreWrapper.MessageFromSILAS(message);
				}
				Marshal.ReleaseComObject(message);
			}

			// Token: 0x0600019B RID: 411 RVA: 0x0000796B File Offset: 0x0000696B
			public object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
			{
				this.OnMsg((Interop.SILASMessages.SILASMessage)args[0]);
				return null;
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00007980 File Offset: 0x00006980
			public MethodInfo[] GetMethods(BindingFlags bindingAttr)
			{
				return new MethodInfo[]
				{
					typeof(CoreWrapper.EventFunnel).GetMethod("OnMsg")
				};
			}

			// Token: 0x0600019D RID: 413 RVA: 0x000079AC File Offset: 0x000069AC
			public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
			{
				return null;
			}

			// Token: 0x0600019E RID: 414 RVA: 0x000079AF File Offset: 0x000069AF
			PropertyInfo IReflect.GetProperty(string name, BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x0600019F RID: 415 RVA: 0x000079B2 File Offset: 0x000069B2
			public FieldInfo[] GetFields(BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x060001A0 RID: 416 RVA: 0x000079B5 File Offset: 0x000069B5
			public FieldInfo GetField(string name, BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x060001A1 RID: 417 RVA: 0x000079B8 File Offset: 0x000069B8
			public MemberInfo[] GetMembers(BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x060001A2 RID: 418 RVA: 0x000079BB File Offset: 0x000069BB
			public PropertyInfo[] GetProperties(BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x060001A3 RID: 419 RVA: 0x000079BE File Offset: 0x000069BE
			public MethodInfo GetMethod(string name, BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x060001A4 RID: 420 RVA: 0x000079C1 File Offset: 0x000069C1
			MethodInfo IReflect.GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
			{
				return null;
			}

			// Token: 0x060001A5 RID: 421 RVA: 0x000079C4 File Offset: 0x000069C4
			public MemberInfo[] GetMember(string name, BindingFlags bindingAttr)
			{
				return null;
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060001A6 RID: 422 RVA: 0x000079C7 File Offset: 0x000069C7
			public Type UnderlyingSystemType
			{
				get
				{
					return null;
				}
			}

			// Token: 0x04000092 RID: 146
			private WeakReference Target;
		}
	}
}
