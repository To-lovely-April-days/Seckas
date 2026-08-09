using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class InstrumentUtilizationManager : IPartImportsSatisfiedNotification
    {
        [Import]
        private Clock Clock;

        private bool LogInstrumentUtilizationInDatabase;

        private List<InstrumentUtilizationRecord> Records = new List<InstrumentUtilizationRecord>();

        private object RecordLock = new object();

        private bool NewStart;

        [Import]
        public InstrumentUtilizationDatabase Database { get; set; }

        public void RecordInstrumentUtilization(string instrumentInstanceName, DateTime start, DateTime end, string commandName, string parameters, string error)
        {
            if (!BootStrapCache.ProgramManager.CurrentProgram.IsInSimulationMode && LogInstrumentUtilizationInDatabase)
            {
                try
                {
                    Database.Insert("Instrument_Utilization", new string[6] { "Instrument", "Start", "End", "Command", "Parameters", "Error" }, new string[6]
                    {
                        instrumentInstanceName,
                        start.ToString(Clock.DateTimeFormat),
                        end.ToString(Clock.DateTimeFormat),
                        commandName,
                        parameters,
                        error
                    });
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Logging instrument utilization"));
                }
            }
            lock (RecordLock)
            {
                Records.Add(new InstrumentUtilizationRecord
                {
                    InstrumentInstance = instrumentInstanceName,
                    Start = start,
                    End = end
                });
            }
        }

        public IEnumerable<InstrumentUtilizationRecord> GetRecords()
        {
            lock (RecordLock)
            {
                return Records.ToArray();
            }
        }

        public void OnImportsSatisfied()
        {
            Database.Initialize();
            NewStart = true;
            BootStrapCache.MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                if (NewStart)
                {
                    lock (RecordLock)
                    {
                        Records.Clear();
                    }
                }
                NewStart = false;
                LogInstrumentUtilizationInDatabase = BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault("LogInstrumentUtilizationInDatabase", defaultValue: false);
            });
            BootStrapCache.MessagingService.Subscribe<ProgramStopMessage>(delegate
            {
                NewStart = true;
            });
        }
    }
}
