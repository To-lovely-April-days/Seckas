using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Processes;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Loggers
{
    public class AssayDataProgressLog : BindableBase
    {
        [Flags]
        public enum ProgressTypeEnum
        {
            InTableAtStartup = 0x0,
            General = 0x1,
            Scheduled = 0x2,
            Run = 0x3,
            Deleted = 0x4,
            Edited = 0x5,
            AssayStarted = 0x6,
            AssayCompleted = 0x7,
            CanNotStartAssay = 0x8,
            FailedAssayInitialize = 0x9,
            FailedAssayStart = 0xA,
            FailedConfirmAssayStarted = 0xB,
            FailedAssayPause = 0xC,
            FailedAssayResume = 0xD,
            FailedAssayRun = 0xE
        }

        public class AssayDataProgressLogEntry
        {
            private Exception _exception;

            public string RunId { get; set; }

            public string WorkcellProcessName { get; set; }

            public ProgressTypeEnum ProgressType { get; set; }

            public string SchedulerCategory { get; set; }

            public string ScheduledBy { get; set; }

            public string Info { get; set; }

            public string ParentRunId { get; set; }

            public DateTime Timestamp { get; set; }

            public string Exception
            {
                get
                {
                    if (_exception == null)
                    {
                        return "";
                    }
                    string text = ((_exception.InnerException == null) ? "" : (" (Inner exception: " + _exception.InnerException.Message + ")"));
                    return _exception.Message + text;
                }
            }

            public void SetException(Exception exception)
            {
                _exception = exception;
            }

            public string ToClipboardText()
            {
                string text = "RunID: " + RunId + Environment.NewLine + "WCP Name: " + WorkcellProcessName + Environment.NewLine + "Progress: " + ProgressType.ToString() + Environment.NewLine + "Module: " + SchedulerCategory + Environment.NewLine + "User: " + ScheduledBy + Environment.NewLine + "Info: " + Info + Environment.NewLine + "Parent Run Id: " + ParentRunId + Environment.NewLine + "When: " + Timestamp.ToString() + Environment.NewLine;
                string text2 = "";
                if (_exception != null)
                {
                    text2 = "Exception: " + _exception.Message + Environment.NewLine + _exception.StackTrace;
                    if (_exception.InnerException != null)
                    {
                        text2 = text2 + Environment.NewLine + "Inner Exception: " + Environment.NewLine + _exception.InnerException.Message + Environment.NewLine + _exception.InnerException.StackTrace;
                    }
                }
                return text + text2;
            }
        }

        public static ProgressTypeEnum AllFilters = ProgressTypeEnum.AssayCompleted | ProgressTypeEnum.CanNotStartAssay;

        private ProgressTypeEnum _progressTypeFilters = AllFilters;

        private ObservableCollection<AssayDataProgressLogEntry> _entries = new ObservableCollection<AssayDataProgressLogEntry>();

        public ProgressTypeEnum ProgressTypeFilters
        {
            get
            {
                return _progressTypeFilters;
            }
            set
            {
                if (_progressTypeFilters != value)
                {
                    _progressTypeFilters = value;
                    UpdateEntries();
                }
            }
        }

        public ObservableCollection<AssayDataProgressLogEntry> Entries
        {
            get
            {
                return _entries;
            }
            set
            {
               SetProperty(ref _entries, value);
            }
        }

        public Dictionary<ProgressTypeEnum, int> NumEntries { get; private set; } = new Dictionary<ProgressTypeEnum, int>();


        public AssayDataProgressLog()
        {
            Clear();
        }

        private void Log(AssayDataProgressLogEntry entry, ProgressTypeEnum progressType)
        {
            NumEntries[progressType]++;
            entry.ProgressType = progressType;
            Application.Current.Dispatcher.Invoke(delegate
            {
                Entries.Add(entry);
            });
        }

        protected void Log(IAssayData assayData, ProgressTypeEnum progressType, string info, Exception exception)
        {
            AssayDataProgressLogEntry assayDataProgressLogEntry = new AssayDataProgressLogEntry
            {
                WorkcellProcessName = assayData.AssayName,
                RunId = assayData.RunId,
                ProgressType = progressType,
                ScheduledBy = assayData.ScheduledBy,
                Info = info,
                Timestamp = DateTime.Now
            };
            assayDataProgressLogEntry.SetException(exception);
            JobData jobData = assayData as JobData;
            if (jobData != null)
            {
                assayDataProgressLogEntry.SchedulerCategory = jobData.Category;
                assayDataProgressLogEntry.ParentRunId = jobData.ParentId;
            }
            Log(assayDataProgressLogEntry, progressType);
        }

        protected void Log(WorkcellProcess wcp, ProgressTypeEnum progressType, string category, string scheduledBy, string info, Exception exception)
        {
            AssayDataProgressLogEntry assayDataProgressLogEntry = new AssayDataProgressLogEntry
            {
                WorkcellProcessName = ((wcp != null) ? wcp.Name : "<null>"),
                ProgressType = progressType,
                ScheduledBy = scheduledBy,
                Info = info,
                Timestamp = DateTime.Now,
                SchedulerCategory = category
            };
            assayDataProgressLogEntry.SetException(exception);
            Log(assayDataProgressLogEntry, progressType);
        }

        protected void UpdateEntries()
        {
            Entries = new ObservableCollection<AssayDataProgressLogEntry>(Entries.Where((AssayDataProgressLogEntry e) => (ProgressTypeFilters & e.ProgressType) != 0));
        }

        public void Clear()
        {
            Entries.Clear();
            ProgressTypeEnum[] array = (ProgressTypeEnum[])Enum.GetValues(typeof(ProgressTypeEnum));
            foreach (ProgressTypeEnum key in array)
            {
                NumEntries[key] = 0;
            }
        }

        public void Initialize(ScheduleDataTableAccess scheduleDataTableAccess)
        {
            Clear();
            foreach (IAssayData item in scheduleDataTableAccess.GetFromTable())
            {
                Log(item, ProgressTypeEnum.InTableAtStartup, "Status: " + item.Status, null);
            }
        }

        public void LogGeneral(string assayRunId, string info, Exception exception = null)
        {
            AssayDataProgressLogEntry assayDataProgressLogEntry = new AssayDataProgressLogEntry
            {
                WorkcellProcessName = "<unknown>",
                RunId = assayRunId,
                ScheduledBy = "<unknown>",
                Info = info,
                Timestamp = DateTime.Now
            };
            assayDataProgressLogEntry.SetException(exception);
            Log(assayDataProgressLogEntry, ProgressTypeEnum.General);
        }

        public void LogGeneral(IAssayData assayData, string info, Exception exception = null)
        {
            AssayDataProgressLogEntry assayDataProgressLogEntry = new AssayDataProgressLogEntry
            {
                WorkcellProcessName = assayData.AssayName,
                RunId = assayData.RunId,
                ScheduledBy = assayData.ScheduledBy,
                Info = info,
                Timestamp = DateTime.Now
            };
            assayDataProgressLogEntry.SetException(exception);
            Log(assayDataProgressLogEntry, ProgressTypeEnum.General);
        }

        public void LogScheduled(IAssayData assayData, string info)
        {
            Log(assayData, ProgressTypeEnum.Scheduled, info, null);
        }

        public void LogRun(IAssayData assayData, string info)
        {
            Log(assayData, ProgressTypeEnum.Run, info, null);
        }

        public void LogDeleted(IAssayData assayData, string info)
        {
            Log(assayData, ProgressTypeEnum.Deleted, info, null);
        }

        public void LogEdited(IAssayData assayData, string info)
        {
            Log(assayData, ProgressTypeEnum.Edited, info, null);
        }

        public void LogAssayStarted(IAssayData assayData, string info)
        {
            Log(assayData, ProgressTypeEnum.AssayStarted, info, null);
        }

        public void LogAssayCompleted(IAssayData assayData, string info)
        {
            Log(assayData, ProgressTypeEnum.AssayCompleted, info, null);
        }

        public void LogCanNotStartAssay(IAssayData assayData, string info, bool ignoreIfAlreadyPosted)
        {
            if (!ignoreIfAlreadyPosted || _entries.FirstOrDefault((AssayDataProgressLogEntry e) => e.ProgressType == ProgressTypeEnum.CanNotStartAssay && e.RunId == assayData.RunId && e.WorkcellProcessName == assayData.AssayName && e.ScheduledBy == assayData.ScheduledBy && e.Info == info) == null)
            {
                Log(assayData, ProgressTypeEnum.CanNotStartAssay, info, null);
            }
        }

        public void LogFailedAssayInitialize(IAssayData assayData, string info, Exception exception = null)
        {
            Log(assayData, ProgressTypeEnum.FailedAssayInitialize, info, exception);
        }

        public void LogFailedAssayStart(IAssayData assayData, string info, Exception exception = null)
        {
            Log(assayData, ProgressTypeEnum.FailedAssayStart, info, exception);
        }

        public void LogFailedConfirmAssayStarted(IAssayData assayData, string info, Exception exception = null)
        {
            Log(assayData, ProgressTypeEnum.FailedConfirmAssayStarted, info, exception);
        }

        public void LogFailedAssayPause(WorkcellProcess wcp, string category, string scheduledBy, string info, Exception exception = null)
        {
            Log(wcp, ProgressTypeEnum.FailedAssayPause, category, scheduledBy, info, exception);
        }

        public void LogFailedAssayResume(WorkcellProcess wcp, string category, string scheduledBy, string info, Exception exception = null)
        {
            Log(wcp, ProgressTypeEnum.FailedAssayResume, category, scheduledBy, info, exception);
        }

        public void LogFailedAssayRun(WorkcellProcess wcp, string category, string scheduledBy, string info, Exception exception = null)
        {
            Log(wcp, ProgressTypeEnum.FailedAssayRun, category, scheduledBy, info, exception);
        }
    }
}
