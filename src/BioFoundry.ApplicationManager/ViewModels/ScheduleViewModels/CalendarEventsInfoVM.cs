using ScheduleLib.UISupport;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using Prism.Mvvm;
using System.Diagnostics;
using BioFoundry.ApplicationManager.Converts;

namespace BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels
{
    public class CalendarEventsInfoVM : BindableBase
    {
        private bool _showWorklistName;

        private bool _showBatches;

        private bool _showCycle;

        private XRelayCommand _shiftCalendarEvents;

        private XRelayCommand _deleteCalendarEvents;

        private XRelayCommand _cancelCalendarEvents;

        private XRelayCommand _editCalendarEvents;

        private XRelayCommand _recoverCalendarEvents;

        private XRelayCommand _changeModuleCalendar;

        private XRelayCommand _extraCommandDelegate1;

        private XRelayCommand _extraCommandDelegate2;

        private XRelayCommand _extraCommandDelegate3;

        private string _shiftCalendarEventsReason;

        private ObservableCollection<ListboxFormatConverter.ListboxFormat> _batchesItemList;

        private ListboxFormatConverter.ListboxFormat _selectedBatchItem;

        private ObservableCollection<ListBoxItem> _cycleItemList;

        private ListboxFormatConverter.ListboxFormat _selectedCycleItem;

        private const bool TRACE = true;

        private string _tag;

        public XRelayCommand ShiftCalendarEvents { get; private set; }

        public XRelayCommand DeleteCalendarEvents { get; private set; }

        public XRelayCommand CancelCalendarEvents { get; private set; }

        public XRelayCommand EditCalendarEvents { get; private set; }

        public XRelayCommand RecoverCalendarEvents { get; private set; }

        public XRelayCommand ChangeModuleCalendar { get; private set; }

        public XRelayCommand ExtraCommandDelegate1 { get; private set; }

        public XRelayCommand ExtraCommandDelegate2 { get; private set; }

        public XRelayCommand ExtraCommandDelegate3 { get; private set; }

        public string ShiftCalendarEventsReason
        {
            get
            {
                return _shiftCalendarEventsReason;
            }
            set
            {
              SetProperty(ref _shiftCalendarEventsReason, value);
            }
        }

        public Visibility BatchesVisibility
        {
            get
            {
                if (!_showBatches)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        }

        public Visibility CycleVisibility
        {
            get
            {
                if (!_showCycle)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        }

        public ObservableCollection<ListboxFormatConverter.ListboxFormat> BatchesItemList
        {
            get
            {
                return _batchesItemList;
            }
            set
            {
               SetProperty(ref _batchesItemList, value);
            }
        }

        public ListboxFormatConverter.ListboxFormat SelectedBatchItem
        {
            get
            {
                return _selectedBatchItem;
            }
            set
            {
                if (_selectedBatchItem != value)
                {
                    SetProperty(ref _selectedBatchItem, value);
                    if (this.OnSelectedBatchItemChanged != null)
                    {
                        this.OnSelectedBatchItemChanged(this, _selectedBatchItem);
                    }
                }
            }
        }

        public ObservableCollection<ListBoxItem> CycleItemList
        {
            get
            {
                return _cycleItemList;
            }
            set
            {
               SetProperty(ref _cycleItemList, value);
            }
        }

        public ListboxFormatConverter.ListboxFormat SelectedCycleItem
        {
            get
            {
                return _selectedCycleItem;
            }
            set
            {
                if (_selectedCycleItem != value)
                {
                    SetProperty(ref _selectedCycleItem, value);
                    if (this.OnSelectedCycleItemChanged != null)
                    {
                        this.OnSelectedCycleItemChanged(this, _selectedCycleItem);
                    }
                }
            }
        }

        public event EventHandler<ListboxFormatConverter.ListboxFormat> OnSelectedBatchItemChanged;

        public event EventHandler<ListboxFormatConverter.ListboxFormat> OnSelectedCycleItemChanged;

        public void RaiseCanExecuteChanged()
        {
            if (_shiftCalendarEvents != null)
            {
                _shiftCalendarEvents.RaiseCanExecuteChanged();
            }
            if (_deleteCalendarEvents != null)
            {
                _deleteCalendarEvents.RaiseCanExecuteChanged();
            }
            if (_cancelCalendarEvents != null)
            {
                _cancelCalendarEvents.RaiseCanExecuteChanged();
            }
            if (_editCalendarEvents != null)
            {
                _editCalendarEvents.RaiseCanExecuteChanged();
            }
            if (_recoverCalendarEvents != null)
            {
                _recoverCalendarEvents.RaiseCanExecuteChanged();
            }
            if (_changeModuleCalendar != null)
            {
                _changeModuleCalendar.RaiseCanExecuteChanged();
            }
            if (_extraCommandDelegate1 != null)
            {
                _extraCommandDelegate1.RaiseCanExecuteChanged();
            }
            if (_extraCommandDelegate2 != null)
            {
                _extraCommandDelegate2.RaiseCanExecuteChanged();
            }
            if (_extraCommandDelegate3 != null)
            {
                _extraCommandDelegate3.RaiseCanExecuteChanged();
            }
        }

        public CalendarEventsInfoVM(bool showWorklistName, bool showBatches, bool showCycle, XRelayCommand shiftCalendarEvents, XRelayCommand deleteCalendarEvents, XRelayCommand cancelCalendarEvents, XRelayCommand editCalendarEvents, XRelayCommand recoverCalendarEvents, XRelayCommand changeModuleCalendar, XRelayCommand extraCommandDelegate1, XRelayCommand extraCommandDelegate2, XRelayCommand extraCommandDelegate3, string tag)
        {
            _showWorklistName = showWorklistName;
            _showBatches = showBatches;
            _showCycle = showCycle;
            _shiftCalendarEvents = shiftCalendarEvents;
            _deleteCalendarEvents = deleteCalendarEvents;
            _cancelCalendarEvents = cancelCalendarEvents;
            _editCalendarEvents = editCalendarEvents;
            _recoverCalendarEvents = recoverCalendarEvents;
            _changeModuleCalendar = changeModuleCalendar;
            _extraCommandDelegate1 = extraCommandDelegate1;
            _extraCommandDelegate2 = extraCommandDelegate2;
            _extraCommandDelegate3 = extraCommandDelegate3;
            _tag = "CalendarEventsInfoVM (" + tag + "): ";
            ShiftCalendarEvents = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "ShiftCalendarEvents");
                _shiftCalendarEvents?.Execute();
            }, () => _shiftCalendarEvents != null && _shiftCalendarEvents.CanExecute());
            DeleteCalendarEvents = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "DeleteCalendarEvents");
                _deleteCalendarEvents?.Execute();
            }, () => _deleteCalendarEvents != null && _deleteCalendarEvents.CanExecute());
            CancelCalendarEvents = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "CancelCalendarEvents");
                _cancelCalendarEvents?.Execute();
            }, () => _cancelCalendarEvents != null && _cancelCalendarEvents.CanExecute());
            EditCalendarEvents = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "EditCalendarEvents");
                _editCalendarEvents?.Execute();
            }, () => _editCalendarEvents != null && _editCalendarEvents.CanExecute());
            RecoverCalendarEvents = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "RecoverCalendarEvents");
                _recoverCalendarEvents?.Execute();
            }, () => _recoverCalendarEvents != null && _recoverCalendarEvents.CanExecute());
            ChangeModuleCalendar = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "ChangeModuleCalendar");
                _changeModuleCalendar?.Execute();
            }, () => _changeModuleCalendar != null && _changeModuleCalendar.CanExecute());
            ExtraCommandDelegate1 = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "ExtraCommandDelegate1");
                _extraCommandDelegate1?.Execute();
            }, () => _extraCommandDelegate1 != null && _extraCommandDelegate1.CanExecute());
            ExtraCommandDelegate2 = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "ExtraCommandDelegate2");
                _extraCommandDelegate2?.Execute();
            }, () => _extraCommandDelegate2 != null && _extraCommandDelegate2.CanExecute());
            ExtraCommandDelegate3 = new XRelayCommand(delegate
            {
                Trace.WriteLineIf(condition: true, _tag + "ExtraCommandDelegate3");
                _extraCommandDelegate3?.Execute();
            }, () => _extraCommandDelegate3 != null && _extraCommandDelegate3.CanExecute());
        }

        public CalendarEventsInfoVM(bool showWorklistName, bool showBatches, bool showCycle, XRelayCommand shiftCalendarEvents, XRelayCommand deleteCalendarEvents, XRelayCommand cancelCalendarEvents, XRelayCommand editCalendarEvents, XRelayCommand recoverCalendarEvents, XRelayCommand changeModuleCalendar, string tag)
            : this(showWorklistName, showBatches, showCycle, shiftCalendarEvents, deleteCalendarEvents, cancelCalendarEvents, editCalendarEvents, recoverCalendarEvents, changeModuleCalendar, null, null, null, tag)
        {
        }
    }
}
