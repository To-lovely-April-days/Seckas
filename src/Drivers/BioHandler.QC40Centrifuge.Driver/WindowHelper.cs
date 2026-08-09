using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace BioHandler.QC40Centrifuge.Driver
{
	public static class WindowHelper
	{
		public struct Rect
		{
			public int Left { get; set; }

			public int Top { get; set; }

			public int Right { get; set; }

			public int Bottom { get; set; }
		}

		public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

		public const int SW_SHOWNORMAL = 1;

		public const int SW_SHOWMINIMIZED = 2;

		public const int SW_SHOWMAXIMIZED = 3;

		public const short SWP_NOMOVE = 2;

		public const short SWP_NOSIZE = 1;

		public const short SWP_NOZORDER = 4;

		public const int SWP_SHOWWINDOW = 64;

		[DllImport("user32.dll")]
		public static extern IntPtr SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);

		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		public static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);

		[DllImport("user32.dll")]
		public static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetWindowText(IntPtr hWnd, StringBuilder strText, int maxCount);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetWindowTextLength(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

		[DllImport("user32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool EnumChildWindows(IntPtr window, EnumWindowsProc callback, IntPtr lParam);

		public static string GetWindowText(IntPtr hWnd)
		{
			int windowTextLength = GetWindowTextLength(hWnd);
			if (windowTextLength > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(windowTextLength + 1);
				GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity);
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		public static IEnumerable<IntPtr> FindWindows(EnumWindowsProc filter)
		{
			_ = IntPtr.Zero;
			List<IntPtr> windows = new List<IntPtr>();
			EnumWindows(delegate(IntPtr wnd, IntPtr param)
			{
				if (filter(wnd, param))
				{
					windows.Add(wnd);
				}
				return true;
			}, IntPtr.Zero);
			return windows;
		}

		public static IEnumerable<IntPtr> FindWindowsWithText(string titleText)
		{
			return FindWindows((IntPtr wnd, IntPtr param) => GetWindowText(wnd).Contains(titleText));
		}

		public static List<IntPtr> GetAllChildHandles(IntPtr handle)
		{
			List<IntPtr> list = new List<IntPtr>();
			GCHandle value = GCHandle.Alloc(list);
			IntPtr lParam = GCHandle.ToIntPtr(value);
			try
			{
				EnumWindowsProc callback = EnumWindow;
				EnumChildWindows(handle, callback, lParam);
				return list;
			}
			finally
			{
				value.Free();
			}
		}

		private static bool EnumWindow(IntPtr hWnd, IntPtr lParam)
		{
			GCHandle gCHandle = GCHandle.FromIntPtr(lParam);
			if (gCHandle.Target == null)
			{
				return false;
			}
			(gCHandle.Target as List<IntPtr>).Add(hWnd);
			return true;
		}
	}
}
