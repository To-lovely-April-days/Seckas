using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    [Export(typeof(IService))]
    public class StartAndEndMessageManager : IPartImportsSatisfiedNotification, IService, IDisposable
    {
        public const string TimingMessageLogConfigurationKey = "TimingMessageLogDirectory";

        private ProgramManager ProgramManagerPrivate;

        public string LogPath { get; set; } = string.Empty;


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

        private string UserLog => ProgramManager.CurrentProgram.Variables.First((VariableBase v) => v.Name == "User's Log File").BaseValue;

        public List<SchedulerFiredTimingMessage> ArmGetAndPutMessages { get; set; } = new List<SchedulerFiredTimingMessage>();


        public List<TimingMessage> TimingMessages { get; set; } = new List<TimingMessage>();


        public void Dispose()
        {
        }

        public void Intitialize()
        {
        }

        public void OnImportsSatisfied()
        {
            IMessagingService instance = BootStrapper.GetInstance<IMessagingService>();
            instance.Subscribe(delegate (InstrumentStartMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (InstrumentEndMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (ProcessStartMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (ProcessEndMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (PlateGetStartMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (PlateGetEndMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (PlatePutStartMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (PlatePutEndMessage m)
            {
                LogMessage(m);
            });
            instance.Subscribe(delegate (ProgramRunMessage m)
            {
                HandleProgramRun(m);
            });
            instance.Subscribe(delegate (ProgramRunMessage m)
            {
                HandleProgramRun(m);
            });
        }

        private void HandleProgramRun(object message)
        {
            if (ProgramManager.CurrentProgram.IsPaused || ProgramManager.CurrentProgram.IsRunning)
            {
                return;
            }
            ArmGetAndPutMessages.Clear();
            TimingMessages.Clear();
            string orDefault = ProgramManager.GlobalConfigurationManager.GetOrDefault("TimingMessageLogDirectory", string.Empty);
            if (!string.IsNullOrWhiteSpace(orDefault) && Directory.Exists(orDefault))
            {
                string text = Path.Combine(orDefault, $"Process_Timing_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
                if (!File.Exists(text))
                {
                    File.Create(text);
                }
                LogPath = text;
            }
        }

        private void LogMessage(object message)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(LogPath))
                {
                    File.AppendAllText(LogPath, Environment.NewLine + message.ToString());
                }
                if (message is PlateGetStartMessage || message is PlateGetEndMessage || message is PlatePutStartMessage || message is PlatePutEndMessage)
                {
                    ArmGetAndPutMessages.Add(message as SchedulerFiredTimingMessage);
                }
                TimingMessages.Add(message as TimingMessage);
            }
            catch (Exception ex)
            {
                Log.Trace("Error logging timing message: " + message.ToString() + " Error: " + ex.Message);
            }
        }
    }
}
