using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Instruments;
using System.Threading;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.RemoteExecution;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class AdvancedInstrumentOptionsViewModel : BindableBase
    {
        private ObservableCollection<InstrumentCommand> CommandsPrivate;

        private InstrumentCommand SelectedCommandPrivate;

        private double InitializeOpacityPrivate = 1.0;

        private double ShutdownOpacityPrivate = 1.0;

        private bool IsExecutingPrivate;

        private object ContentPrivate;

        private string LogTextPrivate;

        private Action updateOpacity;

        private IDisposable LogSubscription;

        private List<string> LogCollection = new List<string>();

        private object Locker = new object();

        protected ViewProvider ViewProvider { get; set; }

        public string Title { get; set; }

        public Instrument Instrument { get; set; }

        public ObservableCollection<InstrumentCommand> Commands
        {
            get
            {
                return CommandsPrivate;
            }
            set
            {
                SetProperty(ref CommandsPrivate, value);
            }
        }

        public InstrumentCommand SelectedCommand
        {
            get
            {
                return SelectedCommandPrivate;
            }
            set
            {
                if (SelectedCommandPrivate != value)
                {
                    SetProperty(ref SelectedCommandPrivate, value);
                    Update();
                }
            }
        }

        public double InitializeOpacity
        {
            get
            {
                return InitializeOpacityPrivate;
            }
            set
            {
                SetProperty(ref InitializeOpacityPrivate, value);
            }
        }

        public double ShutdownOpacity
        {
            get
            {
                return ShutdownOpacityPrivate;
            }
            set
            {
                SetProperty(ref ShutdownOpacityPrivate, value);
            }
        }

        public bool IsExecuting
        {
            get
            {
                return IsExecutingPrivate;
            }
            set
            {
                SetProperty(ref IsExecutingPrivate, value);
            }
        }

        public object Content
        {
            get
            {
                return ContentPrivate;
            }
            set
            { 
                if (ContentPrivate != value)
                {
                    if (ContentPrivate != null && value != null)
                    {
                        ContentPrivate = null;
                        RaisePropertyChanged("Content");
                    }
                    if (value is FrameworkElement)
                    {
                        _ = (value as FrameworkElement).Parent;
                    }
                    SetProperty(ref ContentPrivate, value);
                    if (ContentPrivate is string)
                    {
                        string text = ContentPrivate as string;
                        Content = new TextBlock
                        {
                            Text = text,
                            TextWrapping = TextWrapping.Wrap
                        };
                    }
                }
            }
        }

        public XRelayCommand Initialize { get; set; }

        public XRelayCommand ShutDown { get; set; }

        public XRelayCommand Execute { get; set; }

        public string LogText
        {
            get
            {
                return LogTextPrivate;
            }
            set
            {
                SetProperty(ref LogTextPrivate, value);
            }
        }

        public AdvancedInstrumentOptionsViewModel(Instrument instrument)
        { 
            AdvancedInstrumentOptionsViewModel advancedInstrumentOptionsViewModel = this;
            Instrument = instrument;
            updateOpacity = delegate
            {
                if (!instrument.HasBeenInitialized)
                {
                    advancedInstrumentOptionsViewModel.InitializeOpacity = 1.0;
                    advancedInstrumentOptionsViewModel.ShutdownOpacity = 0.5;
                }
                else
                {
                    advancedInstrumentOptionsViewModel.InitializeOpacity = 0.5;
                    advancedInstrumentOptionsViewModel.ShutdownOpacity = 1.0;
                }
            };
            updateOpacity();
            instrument.PropertyChanged += Instrument_PropertyChanged;
            Title = Instrument.InstanceName;
            Commands = new ObservableCollection<InstrumentCommand>();
            foreach (InstrumentCommand command in Instrument.Commands)
            {
                Commands.Add(command.CreateNewInstance() as InstrumentCommand);
            }
            LogSubscription = BootStrapCache.MessagingService.Subscribe(delegate (EventLogMessage m)
            {
                advancedInstrumentOptionsViewModel.Log(m.LogEvent);
            });
            Initialize = new XRelayCommand(delegate
            {
                try
                {
                    if (instrument.IsRemote)
                    {
                        BootStrapper.GetInstance<RemoteExecutionManager>().Initialize(advancedInstrumentOptionsViewModel.Instrument);
                        instrument.LocalInitializeIfRunningRemote();
                    }
                    else
                    {
                        advancedInstrumentOptionsViewModel.Instrument.Initialize();
                    }
                    advancedInstrumentOptionsViewModel.Instrument.HasBeenInitialized = true;
                }
                catch (Exception ex3)
                {
                    System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The instrument failed to initialize:") + ex3.Message);
                }
            });
            ShutDown = new XRelayCommand(delegate
            {
                try
                {
                    if (advancedInstrumentOptionsViewModel.Instrument.IsRemote)
                    {
                        BootStrapper.GetInstance<RemoteExecutionManager>().Shutdown(advancedInstrumentOptionsViewModel.Instrument);
                    }
                    else
                    {
                        advancedInstrumentOptionsViewModel.Instrument.ProtectedShutdown();
                    }
                    advancedInstrumentOptionsViewModel.Instrument.HasBeenInitialized = false;
                }
                catch (Exception ex2)
                {
                    System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The instrument failed to shut down:") + ex2.Message);
                }
            });
            Execute = new XRelayCommand(delegate
            {
                advancedInstrumentOptionsViewModel.IsExecuting = true;
                new Thread((ThreadStart)delegate
                {
                    bool flag = false;
                    try
                    {
                        Parameters parameters = BootStrapCache.ProgramManager.CurrentProgram.Parameters;
                        Parameters parameters2 = advancedInstrumentOptionsViewModel.SelectedCommand.InputParameters.Clone();
                        if (advancedInstrumentOptionsViewModel.SelectedCommand.IsAsyncronous)
                        {
                            advancedInstrumentOptionsViewModel.SelectedCommand.IsAsyncronous = false;
                            flag = true;
                        }
                        advancedInstrumentOptionsViewModel.SelectedCommand.Execute(parameters2, parameters);
                        parameters2.DisposeOfEventSubscriptions();
                        advancedInstrumentOptionsViewModel.SelectedCommand.MapOutputParametersToGlobalParameters(BootStrapCache.ProgramManager.CurrentProgram.Parameters);
                        advancedInstrumentOptionsViewModel.IsExecuting = false;
                    }
                    catch (Exception ex)
                    {
                        advancedInstrumentOptionsViewModel.IsExecuting = false;
                        if (!advancedInstrumentOptionsViewModel.Instrument.HasBeenInitialized)
                        {
                            UserInteraction.ShowError(LanguageManager.Instance.GetLangValue("The command failed to execute. It may be that you have not yet connected to the instrument.  Please press the 'connect' button.  Error =") + ex.Message, "Error");
                        }
                        else
                        {
                            UserInteraction.ShowError("The command failed to execute: " + ex.Message, "Error");
                        }
                    }
                    finally
                    {
                        if (advancedInstrumentOptionsViewModel.SelectedCommand != null && flag)
                        {
                            try
                            {
                                advancedInstrumentOptionsViewModel.SelectedCommand.IsAsyncronous = true;
                            }
                            catch (Exception exception)
                            {
                                //Log.LogException(exception, "Advanced View Model, IsAsync set to back to true.");
                            }
                        }
                    }
                }).Start();
            }, () => advancedInstrumentOptionsViewModel.SelectedCommand != null);
        }

        private void Instrument_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            updateOpacity();
        }

        public void EndLogging()
        {
            if (Instrument != null)
            {
                Instrument.PropertyChanged -= Instrument_PropertyChanged;
            }
            if (LogSubscription != null)
            {
                LogSubscription.Dispose();
            }
        }

        public void Log(LogEvent logEvent)
        {
            lock (Locker)
            {
                string text = logEvent.ToString();
                LogCollection.Add(text.Trim());
                while (LogCollection.Count > 300)
                {
                    LogCollection.RemoveAt(0);
                }
                string fullText = string.Join(Environment.NewLine, LogCollection);
                UIHelper.QueueOnGuiThread(delegate
                {
                    LogText = fullText;
                });
            }
        }

        public void Update()
        {
            if (SelectedCommand != null && SelectedCommand is IViewable)
            {
                Content = (SelectedCommand as IViewable).GetView(ViewContext.Properties);
            }
            if (ViewProvider == null)
            {
                ViewProvider = BootStrapper.GetInstance<ViewProvider>();
            }
            if (ViewProvider.HasView(SelectedCommand.GetType()))
            {
                Content = ViewProvider.GetView(SelectedCommand.GetType(), SelectedCommand, ViewContext.Properties);
            }
            if (!string.IsNullOrEmpty(SelectedCommand.ViewKey))
            {
                object obj = null;
                obj = ViewProvider.GetView(SelectedCommand.ViewKey, SelectedCommand, ViewContext.Properties);
                if (obj != null)
                {
                    Content = obj;
                }
            }
            else
            {
                Content = ViewProvider.GetView(typeof(Command), SelectedCommand, ViewContext.Properties);
            }
            if (Content is CommandPropertiesTabControlView)
            {
                (Content as CommandPropertiesTabControlView).CollapseAdvancedAndSimulationTabs();
            }
            Execute.RaiseCanExecuteChanged();
        }
    }
}
