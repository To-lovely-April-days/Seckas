using BioFoundry.ApplicationManager.Commands;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Instruments;
using System.IO;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Services
{
    [Export]
    public class ErrorDirectory : INotifyPropertyChanged
    {
        private string RecordsFile = ConfigurationManager.AppDataFolder + "\\ErrorDirectory.xml";

        private bool SyncChanges = true;

        private ObservableCollection<ErrorRecord> RecordsPrivate;

        private ErrorRecord SelectedRecordPrivate;

        public ObservableCollection<ErrorRecord> Records
        {
            get
            {
                return RecordsPrivate;
            }
            set
            {
                if (RecordsPrivate != value)
                {
                    RecordsPrivate = value;
                    OnPropertyChanged("Records");
                }
            }
        }

        public ErrorRecord SelectedRecord
        {
            get
            {
                return SelectedRecordPrivate;
            }
            set
            {
                if (SelectedRecordPrivate != value)
                {
                    SelectedRecordPrivate = value;
                    OnPropertyChanged("SelectedRecord");
                }
            }
        }

        public XRelayCommand DeleteRecord { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public ErrorDirectory()
        {
            LoadRecords();
            Records.CollectionChanged += Records_CollectionChanged;
            foreach (ErrorRecord record in Records)
            {
                record.PropertyChanged += record_PropertyChanged;
            }
            DeleteRecord = new XRelayCommand(delegate
            {
                try
                {
                    Records.Remove(SelectedRecord);
                }
                catch
                {
                }
            }, () => SelectedRecord != null);
        }

        private void record_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveRecords();
        }

        private void Records_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (ErrorRecord item in e.NewItems.Cast<ErrorRecord>())
                {
                    item.PropertyChanged += record_PropertyChanged;
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (ErrorRecord item2 in e.OldItems.Cast<ErrorRecord>())
                {
                    item2.PropertyChanged -= record_PropertyChanged;
                }
            }
            SaveRecords();
        }

        public ErrorRule RecordErrorAndGetRule(Instrument instrument, Command command, string error)
        {
            ErrorRule rule = null;
            Application.Current.Dispatcher.Invoke(delegate
            {
                ErrorRecord record = new ErrorRecord
                {
                    Manufacturer = instrument.Manufacturer,
                    InstrumentName = instrument.InstanceName,
                    CommandName = command.Name,
                    ErrorText = error,
                    Rule = new ErrorRule
                    {
                        Action = ErrorAction.AlertUser
                    }
                };
                ErrorRecord errorRecord = Records.FirstOrDefault((ErrorRecord r) => r.Matches(record));
                if (errorRecord == null)
                {
                    errorRecord = record;
                    Records.Add(errorRecord);
                }
                SelectedRecord = errorRecord;
                errorRecord.Occurrences.Add(DateTime.Now);
                rule = errorRecord.Rule;
            });
            return rule;
        }

        private void LoadRecords()
        {
            try
            {
                if (!File.Exists(RecordsFile))
                {
                    Records = new ObservableCollection<ErrorRecord>();
                    Serializer.SerializeToXmlFile(RecordsFile, Records);
                }
                else
                {
                    Records = Serializer.DeserializeFromXmlFile<ObservableCollection<ErrorRecord>>(RecordsFile);
                }
            }
            catch (Exception ex)
            {
                if (BootStrapCache.ProgramManager.CurrentProgram != null && BootStrapCache.ProgramManager.CurrentProgram.IsRunning)
                {
                    Log.Trace("Error loading Error Records and Rules: " + ex.Message);
                    try
                    {
                        Records = new ObservableCollection<ErrorRecord>();
                        Serializer.SerializeToXmlFile(RecordsFile, Records);
                    }
                    catch (Exception ex2)
                    {
                        Log.Trace("Error overwriting file. Changes to Error Recording and Rules will not persist beyond this session: " + ex2.Message);
                    }
                }
                else if (MessageBox.Show("Error loading Error Records and Rules from " + RecordsFile + ": " + ex.Message + Environment.NewLine + "Attempt to overwrite with new file? All existing data will be lost.", "Error loading Error Records and Rules", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        Records = new ObservableCollection<ErrorRecord>();
                        Serializer.SerializeToXmlFile(RecordsFile, Records);
                    }
                    catch (Exception ex3)
                    {
                        MessageBox.Show(LanguageManager.Instance.GetLangValue("Error overwriting file. Changes to Error Recording and Rules will not persist beyond this session:") + ex3.Message);
                    }
                }
                else
                {
                    SyncChanges = false;
                    Records = new ObservableCollection<ErrorRecord>();
                }
            }
        }

        private void SaveRecords()
        {
            if (SyncChanges)
            {
                try
                {
                    Serializer.SerializeToXmlFile(RecordsFile, Records);
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, "Saving error data record.");
                }
            }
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
