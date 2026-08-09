using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class ScheduleWorkcellProcessVM : ScheduleIAssayDataVM
    {
        private string _errors;

        private int _priority;

        private AssayStatus _selectedAssayStatus;

        private string _notes;

        private ObservableCollection<StartupVariableSetting> _parameters;

        private bool _isDirty;

        public string Errors
        {
            get
            {
                return _errors;
            }
            set
            {
                SetProperty(ref _errors, value);
            }
        }

        public int Priority
        {
            get
            {
                return _priority;
            }
            set
            {
                if (_priority != value)
                {
                    SetProperty(ref _priority, value);
                    IsDirty = true;
                }
            }
        }

        public AssayStatus SelectedAssayStatus
        {
            get
            {
                return _selectedAssayStatus;
            }
            set
            {
             SetProperty(ref _selectedAssayStatus, value);
            }
        }

        public bool IsEditEnabled { get; private set; }

        public bool IsEditPriorityEnabled { get; private set; }

        public string Title { get; private set; }

        public new string Notes
        {
            get
            {
                return _notes;
            }
            set
            {
                if (_notes != value)
                {
                  SetProperty(ref _notes, value);
                    IsDirty = true;
                }
            }
        }

        public string Category { get; private set; } = "unknown";


        public Visibility CategoryVisibility { get; private set; } = Visibility.Collapsed;


        public XRelayCommand ParametersCommand { get; set; }

        public bool IsDirty
        {
            get
            {
                return _isDirty;
            }
            set
            {
                _isDirty = value;
            }
        }

        protected override void OnBarcodesChanged()
        {
        }

        public ScheduleWorkcellProcessVM(string title, bool isNewPrompt, Dictionary<string, TimeBlock> runAfterAssayNames, TimeSequence<TimeBlock> allTimeSequence, IAssayData assayData, DateTime earliestAllowed, Action<TimeSequence<TimeBlock>, List<string>, bool> calendarUpdateAction)
            : base(runAfterAssayNames, allTimeSequence, assayData, (assayData.Status == AssayStatus.Scheduled) ? earliestAllowed : assayData.StartTime.Value, (assayData.Status == AssayStatus.Scheduled) ? calendarUpdateAction : null, null, null, assayData.Status == AssayStatus.Scheduled)
        {
            Title = title;
            _addToScheduleAction = Save;
            _parameters = new ObservableCollection<StartupVariableSetting>(base.IAssayData.Parameters);
            if (_canEditStartTime)
            {
                IsEditPriorityEnabled = true;
                IsEditEnabled = true;
                base.AssayExecutionTimeMinutesIsEnabled = true;
            }
            else
            {
                base.AssayExecutionTimeMinutesIsEnabled = false;
                IsEditPriorityEnabled = false;
                IsEditEnabled = false;
            }
            if (base.JobData != null)
            {
                CategoryVisibility = Visibility.Visible;
                Category = base.JobData.Category;
                if (base.JobData.Category != "PS")
                {
                    base.AssayExecutionTimeMinutesIsEnabled = false;
                    base.SelectedRunAfterAssayIDVisibility = Visibility.Collapsed;
                }
            }
            else
            {
                CategoryVisibility = Visibility.Collapsed;
            }
            SelectedAssayStatus = assayData.Status;
            Priority = (int)base.IAssayData.Priority;
            base.ExecutionTimeMinutes = base.IAssayData.Duration.TotalMinutes;
            base.IAssayDataStartDate = base.IAssayData.StartTime.Value;
            Notes = base.IAssayData.Notes;
            ParametersCommand = new XRelayCommand(delegate
            {
                ShowParameters();
            });
            IsDirty = isNewPrompt;
            base.ConfirmOkToClose = () => base.IsScheduleEnabled || MessageBoxEx.Show("The proposed schedule has conflicts. Are you sure you want to schedule this at the specified time?", "Schedule With Conflict", MessageBoxButton.YesNo) == MessageBoxResult.Yes;
            base.OkToClose = false;
        }

        protected override TimeBlock GetTimeBlockByRunId(string assayId)
        {
            if (!string.IsNullOrEmpty(assayId) && _runAfterAssayNames != null && _runAfterAssayNames.ContainsKey(assayId))
            {
                return _runAfterAssayNames[assayId];
            }
            return null;
        }

        protected virtual void Save()
        {
            base.IAssayData.StartTime = base.IAssayDataStartDate;
            base.IAssayData.Notes = Notes;
            base.IAssayData.Parameters = _parameters;
            base.IAssayData.RunAfter = base.RunAfter;
            base.IAssayData.Duration = TimeSpan.FromMinutes(base.ExecutionTimeMinutes);
            base.IAssayData.Priority = Priority;
            base.IAssayData.Status = SelectedAssayStatus;
        }

        protected void ShowParameters()
        {
            if (BootStrapper.GetInstance<IStartupVariableManager>().EditStartupVariables(_parameters))
            {
                IsDirty = true;
            }
            else
            {
                _parameters = new ObservableCollection<StartupVariableSetting>(base.IAssayData.Parameters);
            }
        }

        protected override void UpdateSchedulingEnableOrErrors()
        {
            if (_canEditStartTime)
            {
                base.UpdateSchedulingEnableOrErrors();
            }
            else
            {
                base.IsScheduleEnabled = false;
            }
        }

        protected static ObservableCollection<StartupVariableSetting> ParametersToVariableSettings(string parameters)
        {
            ObservableCollection<StartupVariableSetting> observableCollection = new ObservableCollection<StartupVariableSetting>();
            if (string.IsNullOrWhiteSpace(parameters))
            {
                return null;
            }
            observableCollection.Clear();
            foreach (string[] item2 in from p in parameters.Split('|')
                                       select p.Split('='))
            {
                StartupVariableSetting item = new StartupVariableSetting
                {
                    VariableName = item2[0].Replace("<comma>", ",").Replace("<ap>", "'"),
                    Value = item2[1].Replace("<comma>", ",").Replace("<ap>", "'")
                };
                observableCollection.Add(item);
            }
            return observableCollection;
        }

        protected static string VariableSettingsToParameters(ObservableCollection<StartupVariableSetting> startupVariableSettings)
        {
            if (startupVariableSettings != null)
            {
                return string.Join("|", startupVariableSettings.Select((StartupVariableSetting s) => s.VariableName + "=" + s.Value)).Replace(",", "<comma>").Replace("'", "<ap>");
            }
            return string.Empty;
        }
    }
}
