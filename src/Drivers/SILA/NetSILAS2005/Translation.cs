using Sagian.Stable.Communications;
using System;
using System.Collections;
using System.Reflection;
namespace Sagian.SILAS2005
{
	// Token: 0x020000BF RID: 191
	public class Translation : IRcvMessages
	{
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0000EB06 File Offset: 0x0000DB06
		public bool Requested
		{
			get
			{
				this.CheckValid();
				return this._Requested;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0000EB14 File Offset: 0x0000DB14
		public string FromName
		{
			get
			{
				return this._FromName;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0000EB1C File Offset: 0x0000DB1C
		public string ToName
		{
			get
			{
				return this._ToName;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0000EB24 File Offset: 0x0000DB24
		public string MsgType
		{
			get
			{
				return this._MsgType;
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000553 RID: 1363 RVA: 0x0000EB2C File Offset: 0x0000DB2C
		// (remove) Token: 0x06000554 RID: 1364 RVA: 0x0000EB64 File Offset: 0x0000DB64
		public event MessageEventHandler OnReceive;

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0000EB99 File Offset: 0x0000DB99
		public string Name
		{
			get
			{
				return this._Name;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000EBA1 File Offset: 0x0000DBA1
		//private SyncWindow Sync
		//{
		//	get
		//	{
		//		return this.Portal.Sync;
		//	}
		//}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000EBAE File Offset: 0x0000DBAE
		internal Translation(string translation, string toName, string fromName, string msgType, SILASPortal portal)
		{
			this._Name = translation;
			this._FromName = fromName;
			this._ToName = toName;
			this._MsgType = msgType;
			this.Portal = portal;
			this.Valid = true;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0000EBF0 File Offset: 0x0000DBF0
		private MethodInfo FindInstanceMethod(string method, object o)
		{
			MethodInfo method2 = o.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 == null)
			{
				throw new ArgumentException(string.Format("Unable to find the method {0} in {1}", method, o.GetType().FullName), "method");
			}
			return method2;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0000EC34 File Offset: 0x0000DC34
		private MethodInfo FindStaticMethod(string method, Type t)
		{
			MethodInfo method2 = t.GetMethod(method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 == null)
			{
				throw new ArgumentException(string.Format("Unable to find the method {0} in {1}", method, t.FullName), "method");
			}
			return method2;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0000EC6B File Offset: 0x0000DC6B
		public void AddTypedHandler(string method, object o)
		{
			this.AddTypedHandler(this.FindInstanceMethod(method, o), o);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0000EC7C File Offset: 0x0000DC7C
		public void AddTypedHandler(string method, Type onType)
		{
			this.AddTypedHandler(this.FindStaticMethod(method, onType), null);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0000EC8D File Offset: 0x0000DC8D
		public void AddTypedHandler(MethodInfo m, object o)
		{
			this.CheckValid();
			this.TypedHandlers.Add(new Translation.ObjAndInfo(o, m));
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0000ECA8 File Offset: 0x0000DCA8
		public void RemoveTypedHandler(string method, object o)
		{
			this.RemoveTypedHandler(this.FindInstanceMethod(method, o), o);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0000ECB9 File Offset: 0x0000DCB9
		public void RemoveTypedHandler(string method, Type onType)
		{
			this.RemoveTypedHandler(this.FindStaticMethod(method, onType), null);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0000ECCA File Offset: 0x0000DCCA
		public void RemoveTypedHandler(MethodInfo m, object o)
		{
			this.CheckValid();
			this.TypedHandlers.Remove(new Translation.ObjAndInfo(o, m));
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0000ECE4 File Offset: 0x0000DCE4
		public void Remove()
		{
			this.Close();
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0000ECEC File Offset: 0x0000DCEC
		public void Close()
		{
			this.CheckValid();
			this.DisconnectAllEvents();
			this.CancelRequest();
			this.Valid = false;
			this.Portal.Translations.Remove(this.Name);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0000ED1D File Offset: 0x0000DD1D
		public void DisconnectAllEvents()
		{
			this.CheckValid();
			this.TypedHandlers.Clear();
			this.OnReceive = null;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0000ED37 File Offset: 0x0000DD37
		internal void CheckValid()
		{
			if (!this.Valid)
			{
				throw new Exception(string.Format("Translation ({0}) has been removed; you must re-obtain it from the translation collection.", this.Name));
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0000ED57 File Offset: 0x0000DD57
		public void Request()
		{
			this.CheckValid();
			if (!this.Requested)
			{
				this.Portal.Request(this, this.ToName, this.FromName, this.MsgType);
				this._Requested = true;
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0000ED8C File Offset: 0x0000DD8C
		public void CancelRequest()
		{
			this.CheckValid();
			if (this.Requested)
			{
				this.Portal.CancelRequest(this, this.ToName, this.FromName, this.MsgType);
				this._Requested = false;
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0000EDC1 File Offset: 0x0000DDC1
		public void Send(SILASMessage message)
		{
			this.CheckValid();
			this.Portal.SendMessage(this, message);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0000EDD6 File Offset: 0x0000DDD6
		public void SendTo(SILASMessage message, string to)
		{
			this.CheckValid();
			this.Portal.SendMessageTo(this, message, to);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0000EDEC File Offset: 0x0000DDEC
		public void SendReply(SILASMessage message, SILASMessage replyTo)
		{
			this.CheckValid();
			this.Portal.SendReplyMessage(this, message, replyTo);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0000EE02 File Offset: 0x0000DE02
		public SILASMessage SendExpect(SILASMessage toSend, Translation waitFor, int timeoutInMs)
		{
			this.CheckValid();
			return this.SendExpect(toSend, null, waitFor, timeoutInMs);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0000EE14 File Offset: 0x0000DE14
		public SILASMessage SendExpect(SILASMessage toSend, string to, Translation waitFor, int timeoutInMs)
		{
			this.CheckValid();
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
				if (to == null)
				{
					this.Send(toSend);
				}
				else
				{
					this.SendTo(toSend, to);
				}
				result = MessageWaiter.Wait(waitFor, (uint)timeoutInMs);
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

		// Token: 0x0600056B RID: 1387 RVA: 0x0000EE90 File Offset: 0x0000DE90
		private void InvokeTypedHandlers(SILASMessage msg)
		{
			foreach (object obj in this.TypedHandlers)
			{
				Translation.ObjAndInfo oi = (Translation.ObjAndInfo)obj;
				this.InvokeObjAndInfo(msg, oi);
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000EEEC File Offset: 0x0000DEEC
		private void InvokeObjAndInfo(SILASMessage msg, Translation.ObjAndInfo oi)
		{
			try
			{
				oi.Method.Invoke(oi.Object, MessageHandlerInvocation.MakeInvokeParams(oi.Method, msg, this, this.Name));
			}
			catch (TargetInvocationException ex)
			{
				throw new MessageHandlerException(ex.InnerException.Message, ex);
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000EF44 File Offset: 0x0000DF44
		void IRcvMessages.OnMsg(SILASMessage msg)
		{
			//if (this.Sync.InvokeRequired)
			//{
				//this.Sync.BeginInvoke(new Translation.SILASMessageHandler(this.OnSameThreadSILASMessage), new object[]
				//{
				//	msg.Clone()
				//});
			//	return;
			//}
			this.OnSameThreadSILASMessage(msg);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0000EF90 File Offset: 0x0000DF90
		private void OnSameThreadSILASMessage(SILASMessage msg)
		{
			try
			{
				if (this.Valid && this.Requested)
				{
					if (this.OnReceive != null)
					{
						this.OnReceive(this, new MessageEventArgs(msg));
					}
					this.InvokeTypedHandlers(msg);
				}
			}
			catch (Exception x)
			{
				if (!this.Portal.InvokeMessageEventErrorHandler(msg, x))
				{
					throw;
				}
			}
		}

		// Token: 0x04000227 RID: 551
		private bool _Requested;

		// Token: 0x04000228 RID: 552
		private string _FromName;

		// Token: 0x04000229 RID: 553
		private string _ToName;

		// Token: 0x0400022A RID: 554
		private string _MsgType;

		// Token: 0x0400022C RID: 556
		private string _Name;

		// Token: 0x0400022D RID: 557
		private bool Valid;

		// Token: 0x0400022E RID: 558
		internal SILASPortal Portal;

		// Token: 0x0400022F RID: 559
		private ArrayList TypedHandlers = new ArrayList();

		// Token: 0x020000C0 RID: 192
		private class ObjAndInfo
		{
			// Token: 0x0600056F RID: 1391 RVA: 0x0000EFF4 File Offset: 0x0000DFF4
			public ObjAndInfo(object o, MethodInfo m)
			{
				this.Object = o;
				this.Method = m;
			}

			// Token: 0x06000570 RID: 1392 RVA: 0x0000F00C File Offset: 0x0000E00C
			public override bool Equals(object obj)
			{
				if (obj == null || !(obj is Translation.ObjAndInfo))
				{
					return false;
				}
				Translation.ObjAndInfo objAndInfo = (Translation.ObjAndInfo)obj;
				return objAndInfo.Method == this.Method && objAndInfo.Object == this.Object;
			}

			// Token: 0x06000571 RID: 1393 RVA: 0x0000F04B File Offset: 0x0000E04B
			public override int GetHashCode()
			{
				return this.Object.GetHashCode();
			}

			// Token: 0x04000230 RID: 560
			public object Object;

			// Token: 0x04000231 RID: 561
			public MethodInfo Method;
		}

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x06000573 RID: 1395
		private delegate void SILASMessageHandler(SILASMessage m);
	}
}
