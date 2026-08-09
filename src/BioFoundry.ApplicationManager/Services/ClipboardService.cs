using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    [Export]
    public class ClipboardService : BindableBase
    {
        private ClipboardWorkflow Collection;

        public ObservableCollection<WorkFlow> Items => Collection.Sequence;

        public XRelayCommand ClearCommand { get; private set; }

        public XRelayCommand SelectAllCommand { get; private set; }

        public List<WorkFlow> LastAddedItems { get; private set; }

        public ClipboardService()
        {
            LastAddedItems = new List<WorkFlow>();
            Collection = new ClipboardWorkflow();
            Collection.Sequence.CollectionChanged += delegate
            {
                RaisePropertyChanged("Items");
            };
            ClearCommand = new XRelayCommand(delegate
            {
                Clear();
            });
            SelectAllCommand = new XRelayCommand(delegate
            {
                SelectAll();
            });
        }

        public void Clear()
        {
            LastAddedItems.Clear();
            WorkFlow[] array = Items.ToArray();
            for (int i = 0; i < array.Length; i++)
            {
                array[i].Delete();
            }
            RaisePropertyChanged("Items");
        }

        public void AddItems(IEnumerable<WorkFlow> items)
        {
            LastAddedItems.Clear();
            LastAddedItems.AddRange(items);
            foreach (WorkFlow item in items)
            {
                Items.Add(item);
            }
            RaisePropertyChanged("Items");
        }

        public void SelectAll()
        {
            IEnumerable<WorkFlow> source = Items.Concat(Items.SelectMany((WorkFlow i) => i.GetChildrenRecursive()));
            SelectionManager manager = BootStrapper.GetInstance<SelectionManager>();
            manager.ClearSelecedItems();
            source.ForEach(delegate (WorkFlow i)
            {
                manager.AddToSelection(this, i);
            });
        }
    }
}
