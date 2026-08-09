using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.ApplicationManager.Messages;
using System.ComponentModel.Composition;

namespace BioFoundry.LayoutModule.ViewModels
{
    public class LayoutPropertiesViewModel : BindableBase , IPartImportsSatisfiedNotification
    {
        private SelectionManager SelectionManager = BootStrapper.GetInstance<SelectionManager>();
        private IMessagingService MessagingService = BootStrapper.GetInstance<IMessagingService>();

        private WorkcellItem SelectedItemPrivate;


        public WorkcellItem SelectedItem
        {
            get
            {
                return SelectedItemPrivate;
            }
            set
            {
                if (SelectedItemPrivate != value)
                {
                    SelectedItemPrivate = value;
                    RaisePropertyChanged("SelectedItem");
                }
            }
        }
        public LayoutPropertiesViewModel()
        {
            MessagingService.Subscribe<SelectedItemChangedMessage>(delegate
            {
                UpdateSelection();
            });
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe<SelectedItemChangedMessage>(delegate
            {
                UpdateSelection();
            });
        }


        private void UpdateSelection()
        {
            SelectedItem = SelectionManager.CurrentlySelectedItems.Where((object i) => i is WorkcellItem).Cast<WorkcellItem>().FirstOrDefault();
            //Instrument instrument = SelectedItem as Instrument;
            //if (instrument != null)
            //{
            //    //ContextualHelpManager instance = BootStrapper.GetInstance<ContextualHelpManager>();
            //    //ShowHelp = instance.HelpExisits(instrument);
            //}
        }

    }
}
