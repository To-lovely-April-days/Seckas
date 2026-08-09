using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using ScheduleLib.UISupport;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels
{
    [Export]
    public class SchedulePlusViewModel : BindableBase, IPartImportsSatisfiedNotification
    {
        private IMessagingService _messagingService;

        private bool _IsScheduleMenuItemsVisible;

        private ObservableCollection<IScheduleTabMenuItem> _ScheduleMenuItems;

        private IScheduleTabMenuItem _SelectedScheduleMenuItem;

        private const bool SINGLE_EVENT_PROVIDER = false;

        private List<IScheduleTabMenuItem> _tabMenuItems;

        private IMessagingService MessagingService
        {
            get
            {
                if (_messagingService == null)
                {
                    _messagingService = BootStrapper.GetInstance<IMessagingService>();
                }
                return _messagingService;
            }
        }

        public ContentControl ContentControl { get; set; }

        public bool IsScheduleMenuItemsVisible
        {
            get
            {
                return _IsScheduleMenuItemsVisible;
            }
            set
            {
                SetProperty(ref _IsScheduleMenuItemsVisible, value);
            }
        }

        public ObservableCollection<IScheduleTabMenuItem> ScheduleMenuItems
        {
            get
            {
                return _ScheduleMenuItems;
            }
            set
            {
               SetProperty(ref _ScheduleMenuItems, value);
            }
        }

        public IScheduleTabMenuItem SelectedScheduleMenuItem
        {
            get
            {
                return _SelectedScheduleMenuItem;
            }
            set
            {
                if (_SelectedScheduleMenuItem != null)
                {
                    ContentControl.Content = _SelectedScheduleMenuItem.MainView;
                }
                SetProperty(ref _SelectedScheduleMenuItem, value);
                MessagingService.SafePublish(new ScheduleTabViewChangedMessage(this, _SelectedScheduleMenuItem));
            }
        }

        public void Initialize()
        {
            _tabMenuItems = BootStrapper.GetInstances<IScheduleTabMenuItem>().ToList();
            if (_tabMenuItems == null || !_tabMenuItems.Any())
            {
                IsScheduleMenuItemsVisible = false;
                return;
            }
            _tabMenuItems.ForEach(delegate (IScheduleTabMenuItem tmi)
            {
                tmi.Initialize();
            });
            _tabMenuItems.ForEach(delegate (IScheduleTabMenuItem tmi)
            {
                _ = tmi.ZipResource;
            });
        }

        public void MarshalScheduleMenuItems(bool isUsingJobScheduleTable)
        {
            IEnumerable<IScheduleTabMenuItem> enumerable;
            if (!isUsingJobScheduleTable)
            {
                enumerable = _tabMenuItems.Where((IScheduleTabMenuItem t) => !t.RequiresJobScheduleTable);
            }
            else
            {
                IEnumerable<IScheduleTabMenuItem> tabMenuItems = _tabMenuItems;
                enumerable = tabMenuItems;
            }
            IEnumerable<IScheduleTabMenuItem> source = enumerable;
            ScheduleMenuItems = new ObservableCollection<IScheduleTabMenuItem>(source.OrderBy((IScheduleTabMenuItem tbi) => tbi.DisplayOrderNumber));
            if (source.Any())
            {
                SelectedScheduleMenuItem = ScheduleMenuItems.First();
                IsScheduleMenuItemsVisible = true;
            }
            else
            {
                IsScheduleMenuItemsVisible = false;
            }
        }

        public void OnImportsSatisfied()
        {
        }

        void IPartImportsSatisfiedNotification.OnImportsSatisfied()
        {
        }

        public IScheduleTabMenuItem GetTabByCategory(string category)
        {
            return ScheduleMenuItems.FirstOrDefault((IScheduleTabMenuItem i) => i.AllCategories.Contains(category));
        }
    }
}
