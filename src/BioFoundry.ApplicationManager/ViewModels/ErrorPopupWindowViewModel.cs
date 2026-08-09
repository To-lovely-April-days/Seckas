using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.ViewModels
{

    public class ErrorPopupWindowViewModel : BindableBase
    {
        private bool ShowContinuePrivate;

        private bool ShowIgnorePrivate = true;

        private Visibility RetryButtonVisibilityPrivate;

        private IMessagingService MessagingServicePrivate;

        private ProgramManager ProgramManagerPrivate;

        private string ErrorPopupMessagePrivate;

        private string ErrorTextPrivate;

        private bool ShowModifyButtonPrivate;

        private Result ErrorPopupResultPrivate;

        private XRelayCommand RetryPrivate;

        private XRelayCommand ContinuePrivate;

        private XRelayCommand IgnorePrivate;

        private XRelayCommand StopPrivate;

        private ObservableCollection<ISupportUserControl> SupportUserControlsPrivate;

        public bool ShowContinue
        {
            get
            {
                return ShowContinuePrivate;
            }
            set
            {
              SetProperty(ref ShowContinuePrivate, value);
            }
        }

        public bool ShowIgnore
        {
            get
            {
                return ShowIgnorePrivate;
            }
            set
            {
              SetProperty (ref ShowIgnorePrivate, value);
            }
        }

        public Visibility RetryButtonVisibility
        {
            get
            {
                return RetryButtonVisibilityPrivate;
            }
            set
            {
             SetProperty(ref RetryButtonVisibilityPrivate, value);
            }
        }

        public IMessagingService MessagingService
        {
            get
            {
                if (MessagingServicePrivate == null)
                {
                    MessagingServicePrivate = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServicePrivate;
            }
        }

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public string ErrorPopupMessage
        {
            get
            {
                return ErrorPopupMessagePrivate;
            }
            set
            {
              SetProperty(ref ErrorPopupMessagePrivate, value);
            }
        }

        public string ErrorText
        {
            get
            {
                return ErrorTextPrivate;
            }
            set
            {
               SetProperty(ref ErrorTextPrivate, value);
            }
        }

        public bool ShowModifyButton
        {
            get
            {
                return ShowModifyButtonPrivate;
            }
            set
            {
              SetProperty(ref ShowModifyButtonPrivate, value);
            }
        }

        public Result ErrorPopupResult
        {
            get
            {
                return ErrorPopupResultPrivate;
            }
            set
            {
                SetProperty(ref ErrorPopupResultPrivate, value);
            }
        }

        public XRelayCommand Retry
        {
            get
            {
                return RetryPrivate;
            }
            set
            {
                SetProperty(ref RetryPrivate, value);
            }
        }

        public XRelayCommand Continue
        {
            get
            {
                return ContinuePrivate;
            }
            set
            {
                SetProperty(ref ContinuePrivate, value);
            }
        }

        public XRelayCommand Ignore
        {
            get
            {
                return IgnorePrivate;
            }
            set
            {
                SetProperty(ref IgnorePrivate, value);
            }
        }

        public XRelayCommand Stop
        {
            get
            {
                return StopPrivate;
            }
            set
            {
                SetProperty(ref StopPrivate, value);
            }
        }

        public XRelayCommand Modify { get; set; }

        public XRelayCommand StopSound { get; set; }

        public string IgnoreMessage { get; set; }

        public string RetryMessage { get; set; }

        public string StopMessage { get; set; }

        public string ModifyMessage { get; set; }

        public string ContinueMessage { get; set; }

        public Exception Exception { get; set; }

        public ObservableCollection<ISupportUserControl> SupportUserControls
        {
            get
            {
                return SupportUserControlsPrivate;
            }
            set
            {
                SupportUserControlsPrivate = value;
                RaisePropertyChanged("SupportUserControls");
            }
        }

        public ErrorPopupWindowViewModel(bool showModifyButton, string ignoreMessage, string retryMessage, string stopMessage, string modifyMessage, bool showContinue, string continueMessage, bool showIgnore)
        {
            RetryButtonVisibilityPrivate = Visibility.Visible;
            ShowIgnore = showIgnore;
            ShowContinue = showContinue;
            IgnoreMessage = ignoreMessage;
            ContinueMessage = continueMessage;
            RetryMessage = retryMessage;
            StopMessage = stopMessage;
            ModifyMessage = modifyMessage;
            ErrorPopupMessage = "Error while executing program.  Press '" + ignoreMessage + "' to ignore the error and continue on, '" + retryMessage + "' to retry the command, '" + stopMessage + "' to end the run, or 'Modify' to change the program.";
            Retry = new XRelayCommand(delegate
            {
                ErrorPopupResult = Result.Retry;
            });
            Continue = new XRelayCommand(delegate
            {
                ErrorPopupResult = Result.Continue;
            });
            Ignore = new XRelayCommand(delegate
            {
                ErrorPopupResult = Result.Ignore;
            });
            Stop = new XRelayCommand(delegate
            {
                ErrorPopupResult = Result.Stop;
            });
            Modify = new XRelayCommand(delegate
            {
                ErrorPopupResult = Result.Modify;
            });
            StopSound = new XRelayCommand(delegate
            {
                MessagingService.SafePublish(new StopSoundMessage(this));
            });
            ShowModifyButton = showModifyButton;
            try
            {
                FeedbackService feedbackService = BootStrapper.GetInstance<FeedbackService>();
                List<ISupportUserControl<ErrorPopupWindowViewModel>> list = BootStrapper.GetInstances<ISupportUserControl<ErrorPopupWindowViewModel>>().ToList();
                if (list == null)
                {
                    return;
                }
                list.ForEach(delegate (ISupportUserControl<ErrorPopupWindowViewModel> suc)
                {
                    suc.Context = this;
                    if (suc.IsASupportTool && !feedbackService.FeedbackIsLicensed)
                    {
                        suc.Command = new XRelayCommand(delegate
                        {
                            MessageBox.Show("This tool requires a license update to connect with the BioHanlder server. Please contact BioHanlder at 'service@BioHanlder.com' to request a license update. Once this is done, re-register the license through the BioFoundry About menu to enable the support/feedback feature suite (typically free of charge).", suc.Caption, MessageBoxButton.OK, MessageBoxImage.Asterisk);
                        });
                    }
                });
                SupportUserControls = new ObservableCollection<ISupportUserControl>(list.OrderByDescending((ISupportUserControl<ErrorPopupWindowViewModel> suc) => suc.Index));
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "Could not find export of support user control.");
            }
        }
    }
}
