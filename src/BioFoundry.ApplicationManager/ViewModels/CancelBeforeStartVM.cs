using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class CancelBeforeStartVM : BindableBase
    {
        public class SelectedAssay
        {
            public string _runId;

            public string Label { get; set; }

            public bool IsCanceled { get; set; }
        }

        private ObservableCollection<SelectedAssay> _pendingItems;

        private string _checkboxHeader = "Cancel";

        private string _itemHeader = "Pending Assay";

        public ObservableCollection<SelectedAssay> PendingItems
        {
            get
            {
                return _pendingItems;
            }
            set
            {
              SetProperty(ref _pendingItems, value);
            }
        }

        public string Title { get; private set; }

        public IEnumerable<string> CancelRunIds => from p in PendingItems
                                                   where p.IsCanceled
                                                   select p into s
                                                   select s._runId;

        public string CheckboxHeader
        {
            get
            {
                return _checkboxHeader;
            }
            set
            {
                SetProperty(ref _checkboxHeader, value);
            }
        }

        public string ItemHeader
        {
            get
            {
                return _itemHeader;
            }
            set
            {
               SetProperty(ref _itemHeader, value);
            }
        }

        public CancelBeforeStartVM(string title, Dictionary<string, string> runIdAndPrompts)
        {
            Title = title;
            _pendingItems = new ObservableCollection<SelectedAssay>();
            foreach (KeyValuePair<string, string> runIdAndPrompt in runIdAndPrompts)
            {
                _pendingItems.Add(new SelectedAssay
                {
                    _runId = runIdAndPrompt.Key,
                    Label = runIdAndPrompt.Value,
                    IsCanceled = false
                });
            }
        }
    }
}
