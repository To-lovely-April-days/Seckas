using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using ScheduleLib.UISupport;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels
{
    public abstract class ScheduleIAssayDataVM : BindableBase, IUserPromptHelper
    {
        public class EditableParameter
        {
            public string Key { get; set; }

            public string Value { get; set; }
        }

        private const bool TRACE = true;

        protected TimeSequence<TimeBlock> _conflictingTimeSequence = new TimeSequence<TimeBlock>();

        protected List<string> _conflictingErrorMessages;

        protected TimeSequence<TimeBlock> _allConflictingCalendarEvents;

        protected ScheduleDataTableAccess _scheduleDataTableAccess;

        protected DateTime _earliestAllowed;

        protected DateTime _earliest;

        protected DateTime _earliestAM;

        protected DateTime _nextNonConflicting;

        private TimeBlock _runAfterTimeBlock;

        protected Action<TimeSequence<TimeBlock>, List<string>, bool> _updateCalendarAction;

        protected Dictionary<string, TimeBlock> _runAfterAssayNames;

        protected Action _addToScheduleAction;

        private Action _cancelSchedulingAction;

        protected Func<bool> _addToScheduleActionCanExecute;

        protected bool _canEditStartTime = true;

        private bool _isScheduleEnabled;

        private DateTime _iAssayDataStartDate;

        private string _userLabel;

        private bool _isUserLabelReadOnly;

        private string _schedulingErrors;

        private double _executionTimeMinutes;

        private string _notes;

        private ObservableCollection<string> _runAfterAssayIDs;

        private string _runAfter = "";

        private ObservableCollection<EditableParameter> _iAssayDataRunParametersToEdit;

        private bool _advancedExpanded;

        private bool _legacyVisibility;

        protected const string DefaultAddToScheduleText = "Add To Schedule";

        private string _addToScheduleText = "Add To Schedule";

        public IAssayData IAssayData { get; private set; }

        public JobData JobData => IAssayData as JobData;

        public bool AssayExecutionTimeMinutesIsEnabled { get; protected set; }

        public string AssayExecutionTimeMinutesToolTip { get; protected set; } = "Assay duration in minutes.";


        public string AssayExecutionTimeCalculatorToolTip { get; protected set; } = "Calculates run duration";


        public Visibility SelectedRunAfterAssayIDVisibility { get; protected set; }

        public XRelayCommand UseEarliest { get; protected set; }

        public XRelayCommand UseEarliestAM { get; protected set; }

        public XRelayCommand UseNextFreeTime { get; protected set; }

        public XRelayCommand ShowRunDurationCalculator { get; protected set; }

        public XRelayCommand AddToSchedule { get; protected set; }

        public XRelayCommand CancelScheduling { get; protected set; }

        public bool IsScheduleEnabled
        {
            get
            {
                return _isScheduleEnabled;
            }
            set
            {
               SetProperty(ref _isScheduleEnabled, value);
            }
        }

        public DateTime IAssayDataStartDate
        {
            get
            {
                return _iAssayDataStartDate;
            }
            set
            {
                if (!(_iAssayDataStartDate != value))
                {
                    return;
                }
               SetProperty(ref _iAssayDataStartDate, value);
                if (_canEditStartTime)
                {
                    if (IAssayData != null)
                    {
                        TimeSpan value2 = IAssayData.EndTime.Value - IAssayData.StartTime.Value;
                        IAssayData.StartTime = _iAssayDataStartDate;
                        IAssayData.EndTime = IAssayData.StartTime + value2;
                    }
                    UpdateSchedulingEnableOrErrors();
                }
            }
        }

        public string UserLabel
        {
            get
            {
                return _userLabel;
            }
            set
            {
                SetProperty(ref _userLabel, value);
            }
        }

        public bool IsUserLabelReadOnly
        {
            get
            {
                return _isUserLabelReadOnly;
            }
            set
            {
                SetProperty(ref _isUserLabelReadOnly, value);
            }
        }

        public string SchedulingErrors
        {
            get
            {
                return _schedulingErrors;
            }
            set
            {
               SetProperty(ref _schedulingErrors, value);
            }
        }

        public double ExecutionTimeMinutes
        {
            get
            {
                if (IAssayData != null)
                {
                    _executionTimeMinutes = (int)IAssayData.Duration.TotalMinutes;
                }
                return _executionTimeMinutes;
            }
            set
            {
                if (_executionTimeMinutes == value)
                {
                    return;
                }
               SetProperty(ref _executionTimeMinutes, value);
                if (!_canEditStartTime)
                {
                    return;
                }
                if (IAssayData != null)
                {
                    IAssayData.Duration = TimeSpan.FromMinutes(_executionTimeMinutes);
                    ComputeEarliestAllowedTimes();
                    if (IAssayDataStartDate < _earliest)
                    {
                        IAssayDataStartDate = _earliest;
                    }
                }
                UpdateSchedulingEnableOrErrors();
            }
        }

        public string Notes
        {
            get
            {
                if (IAssayData != null)
                {
                    _notes = IAssayData.Notes;
                }
                return _notes;
            }
            set
            {
                if (_notes != value)
                { 
                    if (IAssayData != null)
                    {
                        IAssayData.Notes = _notes;
                    }
                    SetProperty(ref _notes, value) ;
                }
            }
        }

        public ObservableCollection<string> RunAfterAssayIDs
        {
            get
            {
                return _runAfterAssayIDs;
            }
            set
            {
                SetProperty(ref _runAfterAssayIDs, value);
            }
        }

        public string RunAfter
        {
            get
            {
                return _runAfter;
            }
            set
            {
                if (!(_runAfter != value))
                {
                    return;
                }
                SetProperty(ref _runAfter, value);
                if (!_canEditStartTime)
                {
                    return;
                }
                if (IAssayData != null)
                {
                    IAssayData.RunAfter = _runAfter;
                    _runAfterTimeBlock = (string.IsNullOrEmpty(IAssayData.RunAfter) ? null : GetTimeBlockByRunId(IAssayData.RunAfter));
                    ComputeEarliestAllowedTimes();
                    if (IAssayDataStartDate < _earliest)
                    {
                        IAssayDataStartDate = _earliest;
                    }
                }
                UpdateSchedulingEnableOrErrors();
            }
        }

        public ObservableCollection<EditableParameter> IAssayDataRunParametersToEdit
        {
            get
            {
                return _iAssayDataRunParametersToEdit;
            }
            set
            {
              SetProperty(ref _iAssayDataRunParametersToEdit, value);   
            }
        }

        public bool IsAdvancedExpanded
        {
            get
            {
                return _advancedExpanded;
            }
            set
            {
                SetProperty(ref _advancedExpanded, value);
            }
        }

        public bool LegacyVisibility
        {
            get
            {
                return _legacyVisibility;
            }
            set
            {
              SetProperty(ref _legacyVisibility, value);
            }
        }

        public string AddToScheduleText
        {
            get
            {
                return _addToScheduleText;
            }
            set
            {
                SetProperty(ref _addToScheduleText, value);
            }
        }

        public Func<bool> ConfirmOkToClose { get; set; }

        public bool OkToClose { get; set; }

        protected ScheduleIAssayDataVM(Dictionary<string, TimeBlock> runAfterAssayNames, TimeSequence<TimeBlock> allConflictingCalendarEvents, IAssayData iAssayData, DateTime earliestAllowed, Action<TimeSequence<TimeBlock>, List<string>, bool> updateCalendarAction, Action onAddToScheduleAction = null, Action onCancelSchedulingAction = null, bool canEditUserLabel = true, bool canEditStartTime = true, Func<bool> addToScheduleActionCanExecute = null)
        {
            IAssayData = iAssayData;
            _canEditStartTime = canEditStartTime;
            IsScheduleEnabled = false;
            _conflictingTimeSequence = (_allConflictingCalendarEvents = allConflictingCalendarEvents);
            _scheduleDataTableAccess = null;
            _updateCalendarAction = updateCalendarAction;
            _earliestAllowed = earliestAllowed;
            _addToScheduleAction = onAddToScheduleAction;
            _addToScheduleActionCanExecute = addToScheduleActionCanExecute;
            _cancelSchedulingAction = onCancelSchedulingAction;
            IsUserLabelReadOnly = !canEditUserLabel;
            _runAfterAssayNames = runAfterAssayNames;
            RunAfterAssayIDs = new ObservableCollection<string>();
            RunAfter = "";
            if (IAssayData != null)
            {
                IAssayDataRunParametersToEdit = new ObservableCollection<EditableParameter>();
                foreach (StartupVariableSetting parameter in IAssayData.Parameters)
                {
                    IAssayDataRunParametersToEdit.Add(new EditableParameter
                    {
                        Key = parameter.VariableName,
                        Value = parameter.Value
                    });
                }
                if (runAfterAssayNames != null)
                {
                    RunAfterAssayIDs.Add("");
                    foreach (string item in _runAfterAssayNames.Keys.Where((string n) => n != IAssayData.RunId))
                    {
                        RunAfterAssayIDs.Add(item);
                    }
                }
                if (_canEditStartTime)
                {
                    ComputeEarliestAllowedTimes();
                    UpdateSchedulingEnableOrErrors();
                }
                RunAfter = ((string.IsNullOrEmpty(IAssayData.RunAfter) || !RunAfterAssayIDs.Contains(IAssayData.RunAfter)) ? "" : IAssayData.RunAfter);
                if (_canEditStartTime && IAssayData.StartTime.Value < _earliestAllowed)
                {
                    IAssayDataStartDate = _earliestAllowed;
                }
                else
                {
                    IAssayDataStartDate = IAssayData.StartTime.Value;
                }
            }
            else
            {
                IAssayDataStartDate = _earliestAllowed;
            }
            ConfigureEarliestAndNextButtons();
            ShowRunDurationCalculator = new XRelayCommand(delegate
            {
                IAssayData.ShowRunDurationCalculator.Execute();
                ExecutionTimeMinutes = (int)IAssayData.Duration.TotalMinutes;
            }, () => IAssayData != null && IAssayData.ShowRunDurationCalculator != null);
        
            AddToSchedule = new XRelayCommand(delegate
            {
                if (ConfirmOkToClose != null)
                {
                    if (!OkToClose)
                    {
                        return;
                    }
                }
                else if (!IsScheduleEnabled && MessageBoxEx.Show("The proposed schedule has conflicts. Are you sure you want to schedule this at the specified time?", "Schedule With Conflict", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                if (IAssayData != null)
                {
                    IEnumerable<StartupVariableSetting> parameters = IAssayData.Parameters;
                    foreach (EditableParameter ep in IAssayDataRunParametersToEdit)
                    {
                        StartupVariableSetting startupVariableSetting = parameters.FirstOrDefault((StartupVariableSetting v) => v.VariableName == ep.Key);
                        if (startupVariableSetting != null)
                        {
                            startupVariableSetting.Value = ep.Value;
                        }
                    }
                    IAssayData.Parameters = parameters;
                }
                _updateCalendarAction?.Invoke(null, null, arg3: true);
                _addToScheduleAction?.Invoke();
            }, ( ) => (_addToScheduleActionCanExecute != null) ? _addToScheduleActionCanExecute() : (IAssayData != null));
           
            CancelScheduling = new XRelayCommand(delegate
            {
                _updateCalendarAction?.Invoke(null, null, arg3: true);
                _cancelSchedulingAction?.Invoke();
            }, ( ) => true);
        }

        protected virtual void ConfigureEarliestAndNextButtons()
        {
            UseEarliest = new XRelayCommand(delegate
            {
                IAssayDataStartDate = _earliest;
            }, ( ) => IAssayDataStartDate != _earliest);
            UseEarliestAM = new XRelayCommand(delegate
            {
                IAssayDataStartDate = _earliestAM;
            }, ( ) => IAssayDataStartDate != _earliestAM);
            UseNextFreeTime = new XRelayCommand(delegate
            {
                IAssayDataStartDate = _nextNonConflicting;
            }, () => !string.IsNullOrEmpty(SchedulingErrors));
        }

        protected virtual TimeBlock GetTimeBlockByRunId(string assayId)
        {
            return null;
        }

        protected abstract void OnBarcodesChanged();

        protected virtual TimeSequence<TimeBlock> GetTestingTimeBlocks(DateTime testStart)
        {
            TimeBlock timeBlock = new TimeBlock
            {
                Start = testStart,
                End = testStart + IAssayData.Duration,
                Tag = IAssayData
            };
            TimeSequence<TimeBlock> timeSequence = new TimeSequence<TimeBlock>();
            timeSequence.Add(timeBlock);
            return timeSequence;
        }

        protected virtual void ComputeEarliestAllowedTimes()
        {
            if (_conflictingTimeSequence == null)
            {
                return;
            }
            int num = 9;
            TimeSequence<TimeBlock> testingTimeBlocks = GetTestingTimeBlocks((_runAfterTimeBlock == null) ? _earliestAllowed : (_runAfterTimeBlock.End + TimeSpan.FromSeconds(1.0)));
            if (testingTimeBlocks.Count == 0)
            {
                _earliest = _earliestAllowed;
                _earliestAM = SchedulePluginBaseVM.FindNextWorkday9AM(_earliest, num);
                return;
            }
            TimeSpan timeSpan = _conflictingTimeSequence.TestFit(testingTimeBlocks);
            _earliest = testingTimeBlocks[0].Start + timeSpan;
            _earliestAM = SchedulePluginBaseVM.FindNextWorkday9AM(_earliest, num);
            while (true)
            {
                TimeSpan offset = _earliestAM - testingTimeBlocks.Start;
                testingTimeBlocks.OffsetTimes(offset);
                timeSpan = _conflictingTimeSequence.TestFit(testingTimeBlocks);
                _earliestAM += timeSpan;
                if (_earliestAM.TimeOfDay >= TimeSpan.FromHours(num) && _earliestAM.TimeOfDay <= TimeSpan.FromHours(num + 1))
                {
                    break;
                }
                _earliestAM = SchedulePluginBaseVM.FindNextWorkday9AM(_earliestAM);
            }
            Trace.WriteLineIf(condition: true, $"Best {num}am start time is {_earliestAM}.");
        }

        protected virtual void UpdateSchedulingEnableOrErrors()
        {
            string text = null;
            TimeSequence<TimeBlock> testingTimeBlocks = GetTestingTimeBlocks(IAssayDataStartDate);
            if (testingTimeBlocks.Count != 0)
            {
                TimeBlock timeBlockByRunId = GetTimeBlockByRunId(IAssayData.RunAfter);
                TimeSpan timeSpan = _conflictingTimeSequence.TestFit(testingTimeBlocks);
                _nextNonConflicting = testingTimeBlocks.Start + timeSpan;
                if (testingTimeBlocks.Start < _earliest)
                {
                    text = $"Assay can not start before {_earliest}.";
                }
                else if (timeBlockByRunId != null && testingTimeBlocks.Start < timeBlockByRunId.End)
                {
                    text = "Assay can not start before assay " + ((IAssayData)timeBlockByRunId.Tag).RunId + ".";
                }
                else if (timeSpan != TimeSpan.Zero)
                {
                    text = $"There are scheduling conflicts, next non-conflicting time is {_nextNonConflicting}.";
                }
                bool flag2 = (IsScheduleEnabled = string.IsNullOrEmpty(text));
                SchedulingErrors = (flag2 ? "" : text);
            }
            if (UseEarliest != null)
            {
                UseEarliest.RaiseCanExecuteChanged();
            }
            if (UseEarliestAM != null)
            {
                UseEarliestAM.RaiseCanExecuteChanged();
            }
            if (UseNextFreeTime != null)
            {
                UseNextFreeTime.RaiseCanExecuteChanged();
            }
            if (_updateCalendarAction != null)
            {
                List<string> list = new List<string> { IAssayData.RunId };
                if (IAssayData is JobData)
                {
                    list.Add((IAssayData as JobData).ParentId);
                }
                _updateCalendarAction(testingTimeBlocks, list, IsScheduleEnabled);
            }
        }
    }
}
