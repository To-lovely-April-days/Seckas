using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Threading;

namespace Sagian.SILAS2005
{
	// Token: 0x020000B4 RID: 180
	public partial class TraceWindow
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x0000DCED File Offset: 0x0000CCED
		public TraceWindow()
		{
			this.InitializeComponent();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000DE26 File Offset: 0x0000CE26
		private void TraceWindow_Activated(object sender, EventArgs e)
		{
			if (!this.HaveBeenActivated)
			{
				this.HaveBeenActivated = true;
				base.BringToFront();
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000DE3D File Offset: 0x0000CE3D
		public static void ShowTraceWindow(string title)
		{
			TraceWindow.ShowTraceWindow(null, title);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000DE48 File Offset: 0x0000CE48
		public static void ShowTraceWindow(RollingLog traceFrom, string title)
		{
			lock (TraceWindow.Lock)
			{
				if (TraceWindow.TraceThread == null)
				{
					//TraceWindow.TraceThread = new ThreadStarter(new MethodInvoker(TraceWindow.MakeTraceWindow)).StartThread();
				}
				if (traceFrom != null && !TraceWindow.TracingFrom.Contains(traceFrom))
				{
					TraceWindow.TracingFrom.Add(traceFrom, null);
					traceFrom.LineAdded += TraceWindow.AddToTrace;
				}
				//TraceWindow.TraceWin.Invoke(new TraceWindow.TextHandler(TraceWindow.TraceWin.SetTitle), new object[]
				//{
				//	title
				//});
				//TraceWindow.TraceWin.Invoke(new MethodInvoker(TraceWindow.TraceWin.Show));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000DF0C File Offset: 0x0000CF0C
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x0000DF13 File Offset: 0x0000CF13
		public static bool DelayedUpdates
		{
			get
			{
				return TraceWindow._DelayedUpdates;
			}
			set
			{
				TraceWindow._DelayedUpdates = value;
			}
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000DF1B File Offset: 0x0000CF1B
		public static void AddToTrace(string line)
		{
			TraceWindow.AddToTrace(line, null);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000DF24 File Offset: 0x0000CF24
		public static void AddToTrace(string line, object context)
		{
			lock (TraceWindow.Lock)
			{
				//if (TraceWindow.TraceWin != null && !TraceWindow.TraceWin.IsDisposed)
				//{
				//	if (TraceWindow.DelayedUpdates)
				//	{
				//		TraceWindow.TraceWin.BeginInvoke(TraceWindow.DoAddLine, new object[]
				//		{
				//			line,
				//			context
				//		});
				//	}
				//	else
				//	{
				//		TraceWindow.TraceWin.Invoke(TraceWindow.DoAddLine, new object[]
				//		{
				//			line,
				//			context
				//		});
				//	}
				//}
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000DFB4 File Offset: 0x0000CFB4
		private void SetTitle(string to)
		{
			//this.Text = to;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000DFC0 File Offset: 0x0000CFC0
		public static void StopTracing(RollingLog log)
		{
			lock (TraceWindow.Lock)
			{
				if (!TraceWindow.TracingFrom.Contains(log))
				{
					log.LineAdded -= TraceWindow.AddToTrace;
				}
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0000E014 File Offset: 0x0000D014
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0000E01B File Offset: 0x0000D01B
		public static Type TraceWindowType
		{
			get
			{
				return TraceWindow._TraceWindowType;
			}
			set
			{
				TraceWindow._TraceWindowType = value;
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0000E023 File Offset: 0x0000D023
		private static void MakeTraceWindow()
		{
			TraceWindow.TraceWin = (TraceWindow)Activator.CreateInstance(TraceWindow.TraceWindowType);
			TraceWindow.DoAddLine = new TraceWindow.AddLineHandler(TraceWindow.TraceWin.AddLine);
			//TraceWindow.TraceWin.Show();
			//Application.DoEvents();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0000E05E File Offset: 0x0000D05E
		protected virtual void AddLine(string line, object traceContext)
		{
			this.edtText.AppendText(line + "\r\n");
			base.Update();
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0000E07C File Offset: 0x0000D07C
		private void TraceWindow_Closing(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
			base.Hide();
		}

		// Token: 0x04000202 RID: 514
		private const int MAX_LENGTH = 2000;

		// Token: 0x04000205 RID: 517
		private bool HaveBeenActivated;

		// Token: 0x04000206 RID: 518
		private static Thread TraceThread;

		// Token: 0x04000207 RID: 519
		private static TraceWindow.AddLineHandler DoAddLine;

		// Token: 0x04000208 RID: 520
		private static TraceWindow TraceWin;

		// Token: 0x04000209 RID: 521
		private static object Lock = new object();

		// Token: 0x0400020A RID: 522
		private static bool _DelayedUpdates;

		// Token: 0x0400020B RID: 523
		private static Hashtable TracingFrom = new Hashtable();

		// Token: 0x0400020C RID: 524
		private static Type _TraceWindowType = typeof(TraceWindow);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x0600050F RID: 1295
		private delegate void TextHandler(string s);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x06000513 RID: 1299
		private delegate void AddLineHandler(string s, object context);
	}
}
