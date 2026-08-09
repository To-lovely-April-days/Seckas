using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class ErrorRecord : INotifyPropertyChanged
    {
        private string InstrumentNamePrivate;

        private string CommandNamePrivate;

        private string ManufacturerPrivate;

        private string ErrorPrivate;

        private ObservableCollection<DateTime> OccurrencesPrivate;

        private string UserNotesPrivate;

        private ErrorRule RulePrivate;

        public string InstrumentName
        {
            get
            {
                return InstrumentNamePrivate;
            }
            set
            {
                if (InstrumentNamePrivate != value)
                {
                    InstrumentNamePrivate = value;
                    OnPropertyChanged("InstrumentName");
                }
            }
        }

        public string CommandName
        {
            get
            {
                return CommandNamePrivate;
            }
            set
            {
                if (CommandNamePrivate != value)
                {
                    CommandNamePrivate = value;
                    OnPropertyChanged("CommandName");
                }
            }
        }

        public string Manufacturer
        {
            get
            {
                return ManufacturerPrivate;
            }
            set
            {
                if (ManufacturerPrivate != value)
                {
                    ManufacturerPrivate = value;
                    OnPropertyChanged("Manufacturer");
                }
            }
        }

        public string ErrorText
        {
            get
            {
                return ErrorPrivate;
            }
            set
            {
                if (ErrorPrivate != value)
                {
                    ErrorPrivate = value;
                    OnPropertyChanged("ErrorText");
                }
            }
        }

        public ObservableCollection<DateTime> Occurrences
        {
            get
            {
                return OccurrencesPrivate;
            }
            set
            {
                if (OccurrencesPrivate != value)
                {
                    OccurrencesPrivate = value;
                    OnPropertyChanged("Occurrences");
                    Occurrences.CollectionChanged -= Occurrences_CollectionChanged;
                    Occurrences.CollectionChanged += Occurrences_CollectionChanged;
                }
            }
        }

        public string UserNotes
        {
            get
            {
                return UserNotesPrivate;
            }
            set
            {
                if (UserNotesPrivate != value)
                {
                    UserNotesPrivate = value;
                    OnPropertyChanged("UserNotes");
                }
            }
        }

        public ErrorRule Rule
        {
            get
            {
                return RulePrivate;
            }
            set
            {
                if (RulePrivate != value)
                {
                    RulePrivate = value;
                    OnPropertyChanged("Rule");
                    RulePrivate.PropertyChanged -= RulePrivate_PropertyChanged;
                    RulePrivate.PropertyChanged += RulePrivate_PropertyChanged;
                }
            }
        }

        public int Count => Occurrences.Count;

        public event PropertyChangedEventHandler PropertyChanged;

        private void Occurrences_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("Occurrences.Count");
        }

        private void RulePrivate_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged("Rule." + e.PropertyName);
        }

        public bool Matches(ErrorRecord record)
        {
            if (InstrumentName == record.InstrumentName && CommandName == record.CommandName && Manufacturer == record.Manufacturer)
            {
                return ErrorText == record.ErrorText;
            }
            return false;
        }

        public ErrorRecord()
        {
            Occurrences = new ObservableCollection<DateTime>();
            Rule = new ErrorRule
            {
                Action = ErrorAction.AlertUser
            };
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
