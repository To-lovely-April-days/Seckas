using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Windows;
using BioFoundry.ApplicationManager.Managers;
using System.IO;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class WindowManager
    {
        private static ConfigurationManager GlobalConfigurationManagerBackingField;

        private const int WmPaint = 15;

        private static ConfigurationManager GlobalConfigurationManager
        {
            get
            {
                if (GlobalConfigurationManagerBackingField == null)
                {
                    string path = Path.Combine(ConfigurationManager.AppDataFolder, "Settings.xml");
                    GlobalConfigurationManagerBackingField = new ConfigurationManager();
                    GlobalConfigurationManagerBackingField.LoadFromFile(path, continueToSyncChangesWithFile: true);
                }

                return GlobalConfigurationManagerBackingField;
            }
        }

        public static void UseSavedState(Window window, bool saveChanges = true, bool forceRefresh = true)
        {
            if (GlobalConfigurationManager != null)
            {
                string fullName = window.GetType().FullName;
                window.Width = GlobalConfigurationManager.GetOrDefault(fullName + ".Width", window.Width);
                window.Height = GlobalConfigurationManager.GetOrDefault(fullName + ".Height", window.Height);
                WindowState result = window.WindowState;
                if (Enum.TryParse<WindowState>(GlobalConfigurationManager.GetOrDefault(fullName + ".State", window.WindowState.ToString()), out result))
                {
                    window.WindowState = result;
                }
            }

            if (saveChanges)
            {
                window.Closing += window_Closing;
            }

            if (forceRefresh)
            {
                window.Loaded += window_Loaded;
            }
        }

        private static void window_Loaded(object sender, RoutedEventArgs e)
        {
            Window obj = sender as Window;
            obj.Loaded -= window_Loaded;
            obj.DelayForcePaint(3000);
        }

        private static void window_Closing(object sender, CancelEventArgs e)
        {
            Window window = sender as Window;
            window.Closing -= window_Closing;
            if (GlobalConfigurationManager != null)
            {
                string fullName = window.GetType().FullName;
                GlobalConfigurationManager.Set(fullName + ".Width", window.Width);
                GlobalConfigurationManager.Set(fullName + ".Height", window.Height);
                GlobalConfigurationManager.Set(fullName + ".State", window.WindowState.ToString());
            }
        }

        [DllImport("User32.dll")]
        public static extern long SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        public static void ForcePaint(this Window window)
        {
            SendMessage(new WindowInteropHelper(window).Handle, 15u, IntPtr.Zero, IntPtr.Zero);
        }

        public static void DelayForcePaint(this Window window, int milliSeconds)
        {
            TaskEx.Delay(milliSeconds, CancellationToken.None).ContinueWith(delegate
            {
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    window.ForcePaint();
                });
            });
        }
    }
}
