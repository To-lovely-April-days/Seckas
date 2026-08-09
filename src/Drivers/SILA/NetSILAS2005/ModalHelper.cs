using System;
using System.Collections;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace Sagian.SILAS2005
{
	// Token: 0x0200000F RID: 15
	public class ModalHelper
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000041BD File Offset: 0x000031BD
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000041C5 File Offset: 0x000031C5
		public bool HideTopMostWindows
		{
			get
			{
				return this._HideTopMostWindows;
			}
			set
			{
				this._HideTopMostWindows = value;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000041D0 File Offset: 0x000031D0
		private bool WindowEnum(IntPtr hwnd, int lParam)
		{
			//if (NativeMethods.IsWindowVisible(hwnd))
			//{
			//	this.DisabledWindows.Add(hwnd);
			//	if (this._HideTopMostWindows)
			//	{
			//		NativeMethods.WINDOWINFO windowinfo = default(NativeMethods.WINDOWINFO);
			//		NativeMethods.GetWindowInfo(hwnd, ref windowinfo);
			//		if ((windowinfo.dwExStyle & 8) != 0)
			//		{
			//			this.HiddenWindows.Add(hwnd);
			//		}
			//	}
			//}
			return true;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004230 File Offset: 0x00003230
		public void DisableThreadWindows()
		{
			if (this.Disabled)
			{
				throw new Exception("This ModalHelper has already disabled windows;  create a new ModalHelper for nested disabling of windows.");
			}
			this.Disabled = true;
			//NativeMethods.EnumThreadWindows(NativeMethods.GetCurrentThreadId(), new NativeMethods.EnumWindowsProc(this.WindowEnum), 0);
			//IntPtr activeWindow = NativeMethods.GetActiveWindow();
			//if (activeWindow != IntPtr.Zero)
			//{
			//	Control control = Control.FromHandle(activeWindow);
			//	if (control is Form)
			//	{
			//		this.ActiveWindow = (Form)control;
			//	}
			//}
			//foreach (object obj in this.DisabledWindows)
			//{
			//	IntPtr hWnd = (IntPtr)obj;
			//	NativeMethods.EnableWindow(hWnd, false);
			//}
			//foreach (object obj2 in this.HiddenWindows)
			//{
			//	IntPtr hWnd2 = (IntPtr)obj2;
			//	NativeMethods.ShowWindow(hWnd2, 0);
			//}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004344 File Offset: 0x00003344
		public void EnableThreadWindows()
		{
			if (!this.Disabled)
			{
				throw new Exception("You must call Disable before calling EnableThreadWindows on the ModalHelper.");
			}
			this.Disabled = false;
			foreach (object obj in this.DisabledWindows)
			{
				IntPtr hWnd = (IntPtr)obj;
				//NativeMethods.EnableWindow(hWnd, true);
			}
			this.DisabledWindows.Clear();
			foreach (object obj2 in this.HiddenWindows)
			{
				IntPtr hWnd2 = (IntPtr)obj2;
				//NativeMethods.ShowWindow(hWnd2, 8);
			}
			this.HiddenWindows.Clear();
			//if (this.ActiveWindow != null)
			//{
			//	this.ActiveWindow.BringToFront();
			//	this.ActiveWindow.Activate();
			//	this.ActiveWindow = null;
			//}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004448 File Offset: 0x00003448
		public void RunMessageLoop(TimeToEndModalLoopHandler timeToQuit)
		{
			while (!timeToQuit())
			{
				if (System.Windows.Application.Current == null)
				{
					//NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 1279);
					//System.Windows.Forms.Application.DoEvents();
				}
				else
				{
					//NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, uint.MaxValue, 256);
					//System.Windows.Forms.Application.DoEvents();
					System.Windows.Application.Current.Dispatcher.Invoke(DispatcherPriority.Background, new TimeSpan(0, 0, 0, 0, 200), new ThreadStart(delegate()
					{
					}));
				}
			}
		}

		// Token: 0x04000035 RID: 53
		private bool Disabled;

		// Token: 0x04000036 RID: 54
		private ArrayList DisabledWindows = new ArrayList();

		// Token: 0x04000037 RID: 55
		private ArrayList HiddenWindows = new ArrayList();

		// Token: 0x04000038 RID: 56
		//private Form ActiveWindow;

		// Token: 0x04000039 RID: 57
		private bool _HideTopMostWindows;
	}
}
