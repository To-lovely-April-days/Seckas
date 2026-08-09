using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows;

namespace BioFoundry.ApplicationManager.UI
{
    public class MouseUtilities
    {
        private struct Win32Point
        {
            public int X;

            public int Y;
        }

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(ref Win32Point pt);

        [DllImport("user32.dll")]
        private static extern bool ScreenToClient(IntPtr hwnd, ref Win32Point pt);

        public static Point GetMousePosition(Visual relativeTo)
        {
            Win32Point pt = default(Win32Point);
            GetCursorPos(ref pt);
            HwndSource hwndSource = (HwndSource)PresentationSource.FromVisual(relativeTo);
            ScreenToClient(hwndSource.Handle, ref pt);
            Point point = relativeTo.TransformToAncestor(hwndSource.RootVisual).Transform(new Point(0.0, 0.0));
            return RealPixelsToWpf(p: new Point((double)pt.X - point.X, (double)pt.Y - point.Y), w: Application.Current.MainWindow);
        }

        private static Point RealPixelsToWpf(Window w, Point p)
        {
            return PresentationSource.FromVisual(w).CompositionTarget.TransformFromDevice.Transform(p);
        }
    }
}
