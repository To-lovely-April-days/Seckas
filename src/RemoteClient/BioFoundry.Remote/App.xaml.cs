
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace BioFoundry.Remote
{ 
    public partial class App : Application
    {
        private bool ExceptionHasBeenLogged;

        public App()
        {
            UIContext.Initialize();
            base.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (!ExceptionHasBeenLogged && e.ExceptionObject is Exception)
            {
                HandleException(e.ExceptionObject as Exception);
            }
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            if (!ExceptionHasBeenLogged)
            {
                HandleException(e.Exception);
                e.Handled = true;
            }
        }

        private void HandleException(Exception exception)
        {
            ExceptionHasBeenLogged = true;
            Log(exception);
        }

        private void Log(Exception exception)
        {
            string contents = exception.FormatException();
            string text = "c:\\BioFoundry remote error.txt";
            File.AppendAllText(text, contents);
            Process.Start("Notepad.exe", text);
        }
    }
}
