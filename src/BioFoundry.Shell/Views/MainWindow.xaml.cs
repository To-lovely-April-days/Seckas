using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Common;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BioFoundry.Shell.Views
{ 
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); 
        }


        #region 作废，转至MainViewModel
        //private IMessagingService MessagingService;
        //private bool ClosingEventRaisedThroughExitCommand;
        //private List<IDisposable> OnCloseDisposables = new List<IDisposable>();

        //public MainWindow(IEventAggregator ea)
        //{
        //    InitializeComponent();

        //    ea.GetEvent<WindowStatusEvent>().Subscribe(MessageReceived, ThreadOption.UIThread);

        //    if (BootStrapper.HasBeenInitialized)
        //    {
        //        MessagingService = BootStrapper.GetInstance<IMessagingService>();
        //    }

        //    InitializeExitCommandAndCancelization();
        //}

        //private void InitializeExitCommandAndCancelization()
        //{
        //    CommandBinding commandBinding = new CommandBinding(ProgramCommands.Exit);
        //    commandBinding.Executed += delegate
        //    {
        //        BeforeApplicationCloseMessage beforeApplicationCloseMessage = new BeforeApplicationCloseMessage(this);
        //        ProgramLog.LogOperation("Program Close Requested.");
        //        MessagingService.SafePublish(beforeApplicationCloseMessage);  //5
        //        if (!beforeApplicationCloseMessage.Canceled)
        //        {
        //            ProgramLog.LogOperation("Program Closing.");
        //            MessagingService.SafePublish(new ApplicationClosingMessage(this));  //6
        //        }
        //    };
        //    Application.Current.MainWindow.CommandBindings.Add(commandBinding);
        //    Application.Current.MainWindow.Closing += MainWindow_Closing;
        //    IDisposable item = MessagingService.Subscribe(delegate (ApplicationClosingMessage m)
        //    {
        //        OnClose(m);  //7
        //    });
        //    OnCloseDisposables = new List<IDisposable>
        //    {
        //        item
        //    };
        //}

        //private void MainWindow_Closing(object sender, CancelEventArgs e)
        //{
        //    if (ClosingEventRaisedThroughExitCommand) //2
        //    {
        //        //System.Environment.Exit(0);
        //        return;
        //    }
        //    e.Cancel = true;
        //    Action method = delegate
        //    {
        //        if (ProgramCommands.Exit.CanExecute(null, this))
        //        {
        //            ProgramCommands.Exit.Execute(null, this); //4
        //        }
        //    };
        //    base.Dispatcher.BeginInvoke(method);  //3
        //}

        //private void OnClose(ApplicationClosingMessage message)
        //{
        //    foreach (IDisposable onCloseDisposable in OnCloseDisposables)
        //    {
        //        onCloseDisposable.Dispose();  //8
        //    }
        //    OnCloseDisposables.Clear();
        //    ClosingEventRaisedThroughExitCommand = true;
        //    Application.Current.MainWindow.Close();  //9---->再去2
        //}
        //private void MessageReceived(string action)
        //{
        //    switch (action)
        //    {
        //        case "Close":
        //            this.Close();  //1
        //            break;

        //        case "Max":
        //            if (this.WindowState == WindowState.Maximized)
        //            {
        //                this.WindowState = WindowState.Normal;
        //            }
        //            else
        //            {
        //                this.WindowState = WindowState.Maximized;
        //            }
        //            break;

        //        case "Min":
        //            this.WindowState = WindowState.Minimized;
        //            break;
        //    }
        //} 
        #endregion
    }
}
