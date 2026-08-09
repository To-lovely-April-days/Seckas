using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BioFoundry.ApplicationManager.Variables;
using Prism.Commands;
using System.IO;
using BioFoundry.ApplicationManager.RemoteExecution;
using System.Net;
using Prism.Mvvm;

namespace BioFoundry.Remote
{
    [Export]
    public class RemoteViewModel : BindableBase, IPartImportsSatisfiedNotification, ILogger, IDisposable
    {
        private ConfigurationManager ConfigurationManager;

        [ImportMany(typeof(Instrument))]
        private List<Instrument> InstrumentImports;

        private int PortPrivate;

        private bool LogMessagesPrivate;

        private string LogTextPrivate;

        private List<string> LogList = new List<string>();

        private Server Server;

        private Dictionary<string, Instrument> ActiveInstrumentsPrivate = new Dictionary<string, Instrument>();

        private Dictionary<string, string> LastErrors = new Dictionary<string, string>();

        private Dictionary<string, InstrumentStatus> Statuses = new Dictionary<string, InstrumentStatus>();

        private Dictionary<string, Parameters> Outputs = new Dictionary<string, Parameters>();

        private ProgramManager ProgramManagerPrivate = new ProgramManager();

        private string LogFile;

        private bool IsEnabledPrivate = true;

        private List<EventType> EventTypesPrivate = new List<EventType>(Enum.GetValues(typeof(EventType)).Cast<EventType>());

        public Dictionary<string, Instrument> ActiveInstruments => ActiveInstrumentsPrivate;


        public int Port
        {
            get
            {
                return PortPrivate;
            }
            set
            {
                if (PortPrivate != value)
                {
                    if (Initialize != null)
                    {
                        Initialize.RaiseCanExecuteChanged();// .OnCanExecuteChanged();
                    }
                    SetProperty(ref PortPrivate, value);
                }
            }
        }

        public bool LogMessages
        {
            get
            {
                return LogMessagesPrivate;
            }
            set
            {
                SetProperty(ref LogMessagesPrivate, value);
            }
        }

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

        public DelegateCommand Initialize { get; private set; }

        public DelegateCommand Clear { get; private set; }

        [Export]
        public ProgramManager ProgramManager
        {
            get
            {
                return ProgramManagerPrivate;
            }
            set { SetProperty(ref ProgramManagerPrivate, value); }
        }

        public bool IsEnabled
        {
            get
            {
                return IsEnabledPrivate;
            }
            set
            {
                SetProperty(ref IsEnabledPrivate, value);
            }
        }

        public List<EventType> EventTypes
        {
            get
            {
                return EventTypesPrivate;
            }
            set
            {
                EventTypesPrivate = value;
            }
        }

        public RemoteViewModel()
        {
            try
            {
                ConfigurationManager = ConfigurationManager.BuildConfigurationManager();
                LogFile = ConfigurationManager.GetOrDefault("LogFileLocation", ConfigurationManager.AppDataFolder + $"\\{DateTime.Now.ToString("yyyy-MM-dd")}_Log.txt");
                Port = ConfigurationManager.GetOrDefault("Port", 5432);
                if (!ConfigurationManager.ContainsKey("LogLines"))
                {
                    ConfigurationManager.Set("LogLines", 300);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create configuration manager: " + ex.Message);
            }
            Initialize = new DelegateCommand(delegate
            {
                InitializeServer();
            }, () => Port != 0);
            Clear = new DelegateCommand(delegate
            {
                ClearLog();
            });
            if (Port != 0)
            {
                try
                {
                    InitializeServer();
                }
                catch (Exception ex2)
                {
                    MessageBox.Show("Could not initialize server: " + ex2.Message);
                }
            }
        
            try
            {
                BioFoundry.ApplicationManager.Loggers.Log.RegisterLogger(this);
                BioFoundry.ApplicationManager.Loggers.Log.LogTraceEvents = true;
            }
            catch (Exception ex3)
            {
                MessageBox.Show("Could not create register logger: " + ex3.Message);
            }
        }

     
        private void InitializeServer()
        {
            try
            {
                if (Server != null)
                {
                    Server.Dispose();
                }
                Log("Initializing Server on port " + Port);
                Server = new Server(IPAddress.Any, Port, (string m) => LogAndProcessMessage(m));
                Server.EndOfMessage = "<EndOfBioFoundryMessage>";
                if (!ConfigurationManager.ContainsKey("Port"))
                {
                    ConfigurationManager.Create("Port", Port);
                }
                else
                {
                    ConfigurationManager.Set("Port", Port);
                }
            }
            catch (Exception ex)
            {
                Log("Initialization Error: " + ex.Message);
            }
        }

        private string LogAndProcessMessage(string message)
        {
            if (LogMessages)
            {
                Log("Received Message: " + message);
                string text = ProcessMessage(message);
                Log("Response To Message: " + text);
                return text;
            }
            return ProcessMessage(message);
        }

        private string ProcessMessage(string message)
        {
            string text = processInternal(message);
            if (string.IsNullOrEmpty(text))
            {
                Log("Error - response is null or empty to " + message);
                text = "Error";
            }
            return text;
        }

        private string processInternal(string message)
        {
            if (message.StartsWith("Initialize "))
            {
                return InitializeInstrument(message.Substring(11));
            }
            if (message.StartsWith("Get Status "))
            {
                return GetStatus(message.Substring(11).Trim()).ToString();
            }
            if (message.StartsWith("Run "))
            {
                return Run(message.Substring(4).Trim());
            }
            if (message.StartsWith("Continue "))
            {
                return Continue(message.Substring(9).Trim());
            }
            if (message.StartsWith("SetAdditionalProperties "))
            {
                return SetAdditionalProperties(message.Substring(24).Trim());
            }
            if (message.StartsWith("Get Last Error "))
            {
                return GetLastError(message.Substring(15).Trim());
            }
            if (message.StartsWith("Shutdown "))
            {
                return Shutdown(message.Substring(9).Trim());
            }
            if (message.StartsWith("Get Last Output "))
            {
                return GetLastOutput(message.Substring(15).Trim());
            }
            Log("Error: Could not parse message: " + message);
            return "Error: could not parse message.";
        }

        public void Log(string text)
        {
            string text2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ": " + text;
            if (!text2.EndsWith(Environment.NewLine))
            {
                text2 += Environment.NewLine;
            }
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    File.AppendAllText(LogFile, text2);
                }
                catch (Exception)
                {
                    Thread.Sleep(100);
                    continue;
                }
                break;
            }
            LogList.Add(text2);
            while (LogList.Count > ConfigurationManager.Get<int>("LogLines"))
            {
                LogList.RemoveAt(0);
            }
            LogText = string.Join(Environment.NewLine, LogList);
        }

        private string GetLastOutput(string instanceName)
        {
            if (Outputs.Keys.Contains(instanceName))
            {
                return Serializer.SerializeToXmlString(Outputs[instanceName]);
            }
            return Serializer.SerializeToXmlString(Parameters.Empty());
        }

        public void ShutdownAll()
        {
            foreach (string key in ActiveInstrumentsPrivate.Keys)
            {
                Shutdown(key);
            }
        }

        private string Shutdown(string instanceName)
        {
            if (ActiveInstrumentsPrivate.ContainsKey(instanceName.Trim()))
            {
                try
                {
                    ActiveInstrumentsPrivate[instanceName.Trim()].ProtectedShutdown();
                }
                catch (Exception ex)
                {
                    Log("Error shutting down " + instanceName + ": " + ex.Message);
                }
            }
            return "Okay";
        }

        private string GetLastError(string instanceName)
        {
            string text = LastErrors[instanceName.Trim()];
            if (!string.IsNullOrEmpty(text))
            {
                return text;
            }
            return "None";
        }

        private string Run(string commandXml)
        {
            try
            {
                InstrumentCommand prototypeCommand = Serializer.DeserializeFromXmlString<InstrumentCommand>(commandXml);
                Instrument instrument = ActiveInstrumentsPrivate[prototypeCommand.InstrumentInstanceName];
                if (instrument.Commands.FirstOrDefault((InstrumentCommand c) => c.Name == prototypeCommand.Name) == null)
                {
                    LastErrors[instrument.InstanceName] = "Could not find command named " + prototypeCommand.Name + " on " + instrument.InstanceName;
                    Log("Error:" + LastErrors[instrument.InstanceName]);
                    Statuses[instrument.InstanceName] = InstrumentStatus.Error;
                    return "Error";
                }
                Statuses[instrument.InstanceName] = InstrumentStatus.Busy;
                prototypeCommand.Instrument = instrument;
                CancellationToken cancellationToken = default(CancellationToken);
                Task.Factory.StartNew(delegate
                {
                    prototypeCommand.Execute();
                    Statuses[instrument.InstanceName] = InstrumentStatus.Ready;
                }, cancellationToken, TaskCreationOptions.None, UIContext.Current).ContinueWith(delegate (Task t)
                {
                    if (t.IsFaulted)
                    {
                        foreach (Exception innerException in t.Exception.Flatten().InnerExceptions)
                        {
                            Log(innerException.Message);
                        }
                        Outputs[instrument.InstanceName] = Parameters.Empty();
                        LastErrors[instrument.InstanceName] = instrument.ErrorText;
                        Statuses[instrument.InstanceName] = InstrumentStatus.Error;
                        Log("Error executing command " + prototypeCommand.Name + ": " + instrument.ErrorText);
                    }
                    else
                    {
                        Outputs[instrument.InstanceName] = prototypeCommand.OutputParameters;
                        LastErrors[instrument.InstanceName] = string.Empty;
                        Statuses[instrument.InstanceName] = InstrumentStatus.Ready;
                    }
                });
                Thread.Sleep(500);
                return "Okay";
            }
            catch (Exception ex)
            {
                Log("Error executing command: " + Environment.NewLine + commandXml + Environment.NewLine + ex.Message);
                return "Error";
            }
        }

        private string SetAdditionalProperties(string data)
        {
            try
            {
                List<string> list = data.Split("*".ToArray(), StringSplitOptions.RemoveEmptyEntries).ToList();
                if (list.Count < 1)
                {
                    throw new InvalidOperationException("Remote client - set additional properties - could not identify instrument as data split produced an empty list. Data: " + data);
                }
                string text = list[0].Trim();
                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new InvalidOperationException("Remote client - set additional properties - could not identify instrument as instance name was blank. Data: " + data);
                }
                Instrument obj = ActiveInstrumentsPrivate[text] ?? throw new InvalidOperationException("Remote client - set additional properties - could not identify instrument by name. Name sought: '" + text + "' Data: " + data);
                int startIndex = text.Length + 1;
                string orSetPropertiesInRemoteClient = obj.GetOrSetPropertiesInRemoteClient(data.Substring(startIndex));
                Thread.Sleep(500);
                return orSetPropertiesInRemoteClient;
            }
            catch (Exception ex)
            {
                Log("Error setting additional properties: " + Environment.NewLine + data + Environment.NewLine + ex.Message);
                return "Error";
            }
        }

        private string Continue(string commandXml)
        {
            try
            {
                InstrumentCommand prototypeCommand = Serializer.DeserializeFromXmlString<InstrumentCommand>(commandXml);
                Instrument instrument = ActiveInstrumentsPrivate[prototypeCommand.InstrumentInstanceName];
                if (instrument.Commands.FirstOrDefault((InstrumentCommand c) => c.Name == prototypeCommand.Name) == null)
                {
                    LastErrors[instrument.InstanceName] = "Could not find command named " + prototypeCommand.Name + " on " + instrument.InstanceName;
                    Log("Error:" + LastErrors[instrument.InstanceName]);
                    Statuses[instrument.InstanceName] = InstrumentStatus.Error;
                    return "Error";
                }
                Statuses[instrument.InstanceName] = InstrumentStatus.Busy;
                prototypeCommand.Instrument = instrument;
                CancellationToken cancellationToken = default(CancellationToken);
                Task.Factory.StartNew(delegate
                {
                    prototypeCommand.Continue();
                    Statuses[instrument.InstanceName] = InstrumentStatus.Ready;
                }, cancellationToken, TaskCreationOptions.None, UIContext.Current).ContinueWith(delegate (Task t)
                {
                    if (t.IsFaulted)
                    {
                        Outputs[instrument.InstanceName] = Parameters.Empty();
                        LastErrors[instrument.InstanceName] = instrument.ErrorText;
                        Statuses[instrument.InstanceName] = InstrumentStatus.Error;
                        Log("Error executing command " + prototypeCommand.Name + ": " + instrument.ErrorText);
                    }
                    else
                    {
                        Outputs[instrument.InstanceName] = prototypeCommand.OutputParameters;
                        LastErrors[instrument.InstanceName] = string.Empty;
                        Statuses[instrument.InstanceName] = InstrumentStatus.Ready;
                    }
                });
                Thread.Sleep(500);
                return "Okay";
            }
            catch (Exception ex)
            {
                Log("Error executing command: " + Environment.NewLine + commandXml + Environment.NewLine + ex.Message);
                return "Error";
            }
        }

        private InstrumentStatus GetStatus(string instanceName)
        {
            string key = instanceName.Trim();
            if (Statuses.ContainsKey(key))
            {
                return Statuses[key];
            }
            return InstrumentStatus.Ready;
        }

        private string InitializeInstrument(string instrumentXml)
        {
            InstrumentInstance instance = null;
            try
            {
                instance = Serializer.DeserializeFromXmlString<InstrumentInstance>(instrumentXml);
                Log("Beginning initialization for " + instance.InstanceName + ".");
                if (!LastErrors.ContainsKey(instance.InstanceName))
                {
                    LastErrors.Add(instance.InstanceName, string.Empty);
                }
                Log("Clearing errors.");
                LastErrors[instance.InstanceName] = string.Empty;
                if (!Statuses.ContainsKey(instance.InstanceName))
                {
                    Statuses.Add(instance.InstanceName, InstrumentStatus.Ready);
                }
                Log("Resetting status.");
                Statuses[instance.InstanceName] = InstrumentStatus.Ready;
                Instrument instrument = InstrumentImports.FirstOrDefault((Instrument i) => i.Name == instance.InstrumentName);
                if (instrument == null)
                {
                    string text = "Remote Client could not find driver for an instrument named " + instance.InstrumentName + ". Please make sure the driver is installed.";
                    LastErrors[instance.InstanceName] = text;
                    Log("Error: " + text);
                    Statuses[instance.InstanceName] = InstrumentStatus.Error;
                }
                else
                {
                    if (ActiveInstrumentsPrivate.ContainsKey(instance.InstanceName))
                    {
                        Log("Resetting " + instance.InstanceName);
                        ActiveInstrumentsPrivate[instance.InstanceName].ProtectedShutdown();
                        ActiveInstrumentsPrivate.Remove(instance.InstanceName);
                    }
                    Log("Initializing " + instance.InstanceName);
                    ActiveInstrumentsPrivate.Add(instance.InstanceName, instrument.CreateNewInstance(instance, loadDefaultValues: false));
                    ActiveInstrumentsPrivate[instance.InstanceName].Initialize();
                    Statuses[instance.InstanceName] = InstrumentStatus.Ready;
                }
            }
            catch (Exception exception)
            {
                if (instance != null)
                {
                    Log("Error initializing instrument " + instance.InstanceName + ".");
                    LastErrors[instance.InstanceName] = "Error initializing instrument " + instance.InstanceName + ".";
                    Statuses[instance.InstanceName] = InstrumentStatus.Error;
                }
                Log("Could not initialize instrument: " + Environment.NewLine + instrumentXml + Environment.NewLine + exception.FormatException());
                return "Error";
            }
            return "Okay";
        }

        private void ClearLog()
        {
            LogList.Clear();
            LogText = string.Empty;
        }

        public void OnImportsSatisfied()
        {
            foreach (Instrument instrumentImport in InstrumentImports)
            {
                Log("Loaded " + instrumentImport.Name);
            }
        }

        public void Log(LogEvent logEvent)
        {
            Log(logEvent.Text);
        }

        public void Dispose()
        {
            Server.Dispose();
        }
    }
}
