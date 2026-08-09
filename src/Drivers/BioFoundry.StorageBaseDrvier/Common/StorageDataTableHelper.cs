using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.StorageBaseDrvier.Views; 
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;

namespace BioFoundry.StorageBaseDrvier
{
    public class StorageDataTableHelper : BindableBase
    {
        private IMessagingService MessagingServicePrivate;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ProgramManager ProgramManagerPrivate;

        private RuntimeConfigurationManager RuntimeConfigurationManagerPrivate;

        private LabwareManager LabwareManagerPrivate;

        private StorageTypes TypeOfStorageShowingInUIPrivate;

        private HardwareStorageType HardwareTypePrivate;

        private StorageTypeVisibility StorageTypeVisibilityOverridePrivate = StorageTypeVisibility.Auto;

        private string ZonePrivate = "Zone 1";

        private string LabwarePrivate;

        private bool IsLiddedPrivate;

        private bool IsSealedPrivate;

        private bool StackPlatesSealedPrivate;

        private bool StackPlatesLiddedPrivate;

        private string SequenceTextPrivate = "Plate ";

        private Instrument Instrument;

        private ObservableCollection<ShelfRow> WorkingShelfCollectionPrivate;

        private ObservableCollection<StackContentRow> WorkingStackCollectionPrivate;

        private ShelfRow SelectedShelfRowPrivate;

        public Action BasicContentEditorUpdate { get; set; }

        public IMessagingService MessagingService
        {
            get
            {
                if (MessagingServicePrivate == null)
                {
                    MessagingServicePrivate = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServicePrivate;
            }
        }

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public RuntimeConfigurationManager RuntimeConfigurationManager
        {
            get
            {
                if (RuntimeConfigurationManagerPrivate == null)
                {
                    RuntimeConfigurationManagerPrivate = BootStrapper.GetInstance<RuntimeConfigurationManager>();
                    if (ProgramManager.CurrentProgram != null)
                    {
                        RuntimeConfigurationManagerPrivate.BuildDataTable();
                    }
                }
                return RuntimeConfigurationManagerPrivate;
            }
        }

        public LabwareManager LabwareManager
        {
            get
            {
                if (LabwareManagerPrivate == null)
                {
                    LabwareManagerPrivate = BootStrapper.GetInstance<LabwareManager>();
                }
                return LabwareManagerPrivate;
            }
        }

        public StorageManager StorageManager => (Instrument as UniversalStorageInstrument).StorageManager;

        public UIElement DataView
        {
            get
            {
                if (TypeOfStorageShowingInUI == StorageTypes.Stacks)
                {
                    return new  LIFODataGrid();
                }
                if (TypeOfStorageShowingInUI == StorageTypes.Hotels)
                {
                    return new  RandomAccessDataGrid();
                }
                return null;
            }
        }

        public ObservableCollection<string> StorageTypeList => new ObservableCollection<string> { "Stacks", "Hotels" };

        public string StorageTypeSetter
        {
            get
            {
                return TypeOfStorageShowingInUI.ToString();
            }
            set
            {
                TypeOfStorageShowingInUI = (StorageTypes)Enum.Parse(typeof(StorageTypes), value);
            }
        }

        public StorageTypes TypeOfStorageShowingInUI
        {
            get
            {
                if (StorageTypeVisibilityOverride == StorageTypeVisibility.Auto)
                {
                    return TypeOfStorageShowingInUIPrivate;
                }
                if (StorageTypeVisibilityOverride == StorageTypeVisibility.Hotels)
                {
                    return StorageTypes.Hotels;
                }
                return StorageTypes.Stacks;
            }
            set
            {
                if (TypeOfStorageShowingInUIPrivate != value)
                {
                    TypeOfStorageShowingInUIPrivate = value;
                    RaisePropertyChanged("TypeOfStorageShowingInUI");
                    RaisePropertyChanged("DataView");
                }
            }
        }

        public HardwareStorageType HardwareType
        {
            get
            {
                return HardwareTypePrivate;
            }
            set
            {
                SetProperty(ref HardwareTypePrivate, value);
            }
        }

        public Visibility TypeSelectorVisibility
        {
            get
            {
                if (HardwareType == HardwareStorageType.StacksAndHotels && StorageTypeVisibilityOverride == StorageTypeVisibility.Auto)
                {
                    return Visibility.Visible;
                }
                return Visibility.Hidden;
            }
        }

        public StorageTypeVisibility StorageTypeVisibilityOverride
        {
            get
            {
                return StorageTypeVisibilityOverridePrivate;
            }
            set
            {
                SetProperty(ref StorageTypeVisibilityOverridePrivate, value);
            }
        }

        public Visibility ShowStackTools
        {
            get
            {
                if (TypeOfStorageShowingInUI == StorageTypes.Stacks || StorageTypeVisibilityOverride == StorageTypeVisibility.Stacks)
                {
                    return Visibility.Visible;
                }
                return Visibility.Hidden;
            }
        }

        public Visibility ShowHotelTools
        {
            get
            {
                if (TypeOfStorageShowingInUI == StorageTypes.Hotels || StorageTypeVisibilityOverride == StorageTypeVisibility.Hotels)
                {
                    return Visibility.Visible;
                }
                return Visibility.Hidden;
            }
        }

        public string StackTableName
        {
            get
            {
                if (StorageManager.SelectedStorageConfiguration == null)
                {
                    throw new InvalidOperationException("Selected Configuration is null on instrument " + Instrument.Name);
                }
                return RuntimeDataManager.CleanName(Instrument.InstanceName + "_Stacks");
            }
        }

        public string HotelTableName
        {
            get
            {
                if (StorageManager.SelectedStorageConfiguration == null)
                {
                    throw new InvalidOperationException("Selected Configuration is null on instrument " + Instrument.Name);
                }
                return RuntimeDataManager.CleanName(Instrument.InstanceName + "_Hotels");
            }
        }

        public string ArchiveTableName => RuntimeDataManager.CleanName(Instrument.InstanceName + "_Archive");

        public string Zone
        {
            get
            {
                return ZonePrivate;
            }
            set
            {
                SetProperty(ref ZonePrivate, value);
            }
        }

        public string Labware
        {
            get
            {
                return LabwarePrivate;
            }
            set
            {
                SetProperty(ref LabwarePrivate, value);
            }
        }

        public bool IsLidded
        {
            get
            {
                return IsLiddedPrivate;
            }
            set
            {
                SetProperty(ref IsLiddedPrivate, value);
            }
        }

        public bool IsSealed
        {
            get
            {
                return IsSealedPrivate;
            }
            set
            { 
                SetProperty(ref IsSealedPrivate, value);
            }
        }

        public bool StackPlatesSealed
        {
            get
            {
                return StackPlatesSealedPrivate;
            }
            set
            {
                SetProperty(ref StackPlatesSealedPrivate, value);
            }
        }

        public bool StackPlatesLidded
        {
            get
            {
                return StackPlatesLiddedPrivate;
            }
            set
            {
                SetProperty(ref StackPlatesLiddedPrivate, value);
            }
        }

        public string SequenceText
        {
            get
            {
                return SequenceTextPrivate;
            }
            set
            {
                SetProperty(ref SequenceTextPrivate, value);
            }
        }

        public XRelayCommand ImportDataFromFile { get; private set; }

        public XRelayCommand ExportDataToFile { get; private set; }

        public XRelayCommand SaveData { get; private set; }

        public XRelayCommand ClearData { get; private set; }

        public XRelayCommand ClearAllRows { get; private set; }

        public XRelayCommand ClearRow { get; private set; }

        public XRelayCommand SetZone { get; private set; }

        public XRelayCommand SetLabware { get; private set; }

        public XRelayCommand SetLIFOZone { get; private set; }

        public XRelayCommand SetLIFOLabware { get; private set; }

        public XRelayCommand SetIsLidded { get; private set; }

        public XRelayCommand SetIsSealed { get; private set; }

        public XRelayCommand SetStackPlatesSealed { get; private set; }

        public XRelayCommand SetStackPlatesLidded { get; private set; }

        public XRelayCommand GenerateBarcodeSequence { get; private set; }

        public XRelayCommand ResetLifo { get; private set; }

        public ObservableCollection<ShelfRow> AllShelves
        {
            get
            {
                if (!RuntimeDataManager.ContainsTable(HotelTableName))
                {
                    return null;
                }
                return RuntimeDataManager.LoadCollectionFromTable<ShelfRow>(HotelTableName);
            }
        }

        public ObservableCollection<ShelfRow> WorkingShelfCollection
        {
            get
            {
                return WorkingShelfCollectionPrivate;
            }
            set
            {
                SetProperty(ref WorkingShelfCollectionPrivate,value);
            }
        }

        public ObservableCollection<StackContentRow> WorkingStackCollection
        {
            get
            {
                return WorkingStackCollectionPrivate;
            }
            set
            {
                SetProperty(ref WorkingStackCollectionPrivate, value);
            } 
        }

        public ObservableCollection<StackContentRow> AllStackContents
        {
            get
            {
                if (!RuntimeDataManager.ContainsTable(StackTableName))
                {
                    return null;
                }
                return RuntimeDataManager.LoadCollectionFromTable<StackContentRow>(StackTableName);
            }
        }

        public ShelfRow SelectedShelfRow
        {
            get
            {
                return SelectedShelfRowPrivate;
            }
            set
            {
                SetProperty(ref SelectedShelfRowPrivate, value);
            }
        }

        public StackContentRow SelectedStackContentRow { get; set; }

        public StorageDataTableHelper(Instrument instrument, HardwareStorageType hardwareType, bool takesRandomAccess = true) 
        {
            Instrument = instrument;
            HardwareType = hardwareType;
            ClearAllRows = new XRelayCommand(delegate
            {
                if (TypeOfStorageShowingInUI == StorageTypes.Hotels)
                {
                    foreach (ShelfRow item in WorkingShelfCollection)
                    {
                        item.Clear();
                    }
                }
                else
                {
                    foreach (StackContentRow item2 in WorkingStackCollection)
                    {
                        item2.Clear();
                    }
                }
            });
            ClearRow = new XRelayCommand(delegate
            {
                if (TypeOfStorageShowingInUI == StorageTypes.Hotels)
                {
                    foreach (ShelfRow item3 in WorkingShelfCollection)
                    {
                        if (item3.IsSelected)
                        {
                            item3.Clear();
                        }
                    }
                }
                else
                {
                    foreach (StackContentRow item4 in WorkingStackCollection)
                    {
                        if (item4.IsSelected)
                        {
                            item4.Clear();
                        }
                    }
                }
            });
            SetZone = new XRelayCommand(delegate
            {
                if (SelectedShelfRow != null)
                {
                    SelectedShelfRow.Zone = Zone;
                }
                foreach (ShelfRow item5 in WorkingShelfCollection)
                {
                    if (item5.IsSelected)
                    {
                        item5.Zone = Zone;
                    }
                }
            });
            SetLIFOZone = new XRelayCommand(delegate
            {
                if (SelectedStackContentRow != null)
                {
                    SelectedStackContentRow.Zone = Zone;
                }
                foreach (StackContentRow item6 in WorkingStackCollection)
                {
                    if (item6.IsSelected)
                    {
                        item6.Zone = Zone;
                    }
                }
            });
            GenerateBarcodeSequence = new XRelayCommand(delegate
            {
                if (!string.IsNullOrEmpty(SequenceText))
                {
                    List<char> list = new List<char>();
                    List<char> list2 = new List<char>();
                    foreach (char item7 in SequenceText.Reverse())
                    {
                        if (list2.Count == 0 && char.IsDigit(item7))
                        {
                            list.Insert(0, item7);
                        }
                        else
                        {
                            list2.Insert(0, item7);
                        }
                    }
                    string text = new string(list2.ToArray());
                    int num = 1;
                    if (list.Count > 0)
                    {
                        num = int.Parse(new string(list.ToArray()));
                    }
                    foreach (ShelfRow item8 in WorkingShelfCollection)
                    {
                        if (item8.IsSelected)
                        {
                            item8.Barcode = text + num;
                            num++;
                        }
                    }
                }
            });
            SetLabware = new XRelayCommand(delegate
            {
                if (SelectedShelfRow != null)
                {
                    SelectedShelfRow.Labware = Labware;
                }
                foreach (ShelfRow item9 in WorkingShelfCollection)
                {
                    if (item9.IsSelected)
                    {
                        item9.Labware = Labware;
                    }
                }
            });
            SetLIFOLabware = new XRelayCommand(delegate
            {
                if (SelectedStackContentRow != null)
                {
                    SelectedStackContentRow.Labware = Labware;
                }
                foreach (StackContentRow item10 in WorkingStackCollection)
                {
                    if (item10.IsSelected)
                    {
                        item10.Labware = Labware;
                    }
                }
            });
            SetIsLidded = new XRelayCommand(delegate
            {
                if (SelectedShelfRow != null)
                {
                    SelectedShelfRow.Is_Lidded = IsLidded;
                }
                foreach (ShelfRow item11 in WorkingShelfCollection)
                {
                    if (item11.IsSelected)
                    {
                        item11.Is_Lidded = IsLidded;
                    }
                }
            });
            SetIsSealed = new XRelayCommand(delegate
            {
                if (SelectedShelfRow != null)
                {
                    SelectedShelfRow.Is_Sealed = IsSealed;
                }
                foreach (ShelfRow item12 in WorkingShelfCollection)
                {
                    if (item12.IsSelected)
                    {
                        item12.Is_Sealed = IsSealed;
                    }
                }
            });
            SetStackPlatesSealed = new XRelayCommand(delegate
            {
                if (SelectedStackContentRow != null)
                {
                    SelectedStackContentRow.Plates_Sealed = StackPlatesSealed;
                }
                foreach (StackContentRow item13 in WorkingStackCollection)
                {
                    if (item13.IsSelected)
                    {
                        item13.Plates_Sealed = StackPlatesSealed;
                    }
                }
            });
            SetStackPlatesLidded = new XRelayCommand(delegate
            {
                if (SelectedStackContentRow != null)
                {
                    SelectedStackContentRow.Plates_Lidded = StackPlatesLidded;
                }
                foreach (StackContentRow item14 in WorkingStackCollection)
                {
                    if (item14.IsSelected)
                    {
                        item14.Plates_Lidded = StackPlatesLidded;
                    }
                }
            });
            ResetLifo = new XRelayCommand(delegate
            {
                ResetLifoStacks();
            });
            ImportDataFromFile = new XRelayCommand(delegate
            {
                try
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog
                    {
                        Filter = "Data Files (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*"
                    };
                    bool? flag2 = openFileDialog.ShowDialog();
                    if (flag2.HasValue && flag2.Value)
                    {
                        if (TypeOfStorageShowingInUI == StorageTypes.Hotels)
                        {
                            StorageDataImportFileProcessor.Process(openFileDialog.FileName, StorageManager, promptOnUnknownLabware: true);
                        }
                        else
                        {
                            StorageDataImportFileProcessor.ProcessForLIFO(openFileDialog.FileName, StorageManager);
                        }
                    }
                    WorkingShelfCollection = AllShelves;
                    BasicContentEditorUpdate?.Invoke();
                }
                catch (Exception ex2)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error importing storage file. Message:") + ex2.Message);
                }
            });
            ExportDataToFile = new XRelayCommand(delegate
            {
                try
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "Data Files (*.csv)|*.csv|All Files (*.*)|*.*"
                    };
                    bool? flag = saveFileDialog.ShowDialog();
                    if (flag.HasValue && flag.Value)
                    {
                        if (TypeOfStorageShowingInUI == StorageTypes.Hotels)
                        {
                            StorageDataImportFileProcessor.WriteRandomAccessStorageToFile(saveFileDialog.FileName, StorageManager);
                        }
                        else
                        {
                            StorageDataImportFileProcessor.WriteLIFOStorageToFile(saveFileDialog.FileName, StorageManager);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error importing storage file. Message:") + ex.Message);
                }
            });
            SaveData = new XRelayCommand(delegate
            {
                lock (RuntimeDataManager.TransactionLocker)
                {
                    using (RuntimeDataManager.BeginTransaction())
                    {
                        BuildDataTables();
                    }
                }
            });
        }

        public void ClearRandomAccessHotels()
        {
            foreach (ShelfRow allShelf in AllShelves)
            {
                allShelf.Clear();
            }
        }

        public void ClearLIFOStacks()
        {
            foreach (StackContentRow allStackContent in AllStackContents)
            {
                allStackContent.Clear();
            }
        }

        public void RenameDataTables(string oldName, string newName)
        {
            Program currentProgram = ProgramManager.CurrentProgram;
            foreach (string table in new List<string>
            {
                RuntimeDataManager.CleanName(oldName + "_Stacks"),
                RuntimeDataManager.CleanName(oldName + "_Hotels"),
                RuntimeDataManager.CleanName(oldName + "_Archive")
            })
            {
                try
                {
                    if (((IEnumerable<DataTableDescription>)currentProgram.DataTables).Any((DataTableDescription dt) => dt.Name == table))
                    {
                        ((Collection<DataTableDescription>)(object)currentProgram.DataTables).Remove(((IEnumerable<DataTableDescription>)currentProgram.DataTables).First((DataTableDescription dt) => dt.Name == table));
                        RuntimeDataManager.DeleteTable(table);
                    }
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("deleting data table:") + table);
                }
            }
            BuildDataTables();
        }

        public void BuildDataTables()
        {
            Program currentProgram = ProgramManager.CurrentProgram;
            if (!((IEnumerable<DataTableDescription>)currentProgram.DataTables).Any((DataTableDescription dt) => dt.Name == StackTableName))
            {
                List<string> source = new List<string> { "Stack", "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed", "Stack_Height", "Stack_Physical_Position" };
                ((Collection<DataTableDescription>)(object)currentProgram.DataTables).Add(new DataTableDescription
                {
                    Name = StackTableName,
                    ClearAtBeginningOfRun = false,
                    ColumnInfos = new List<ColumnInfo>(source.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
            }
            if (!((IEnumerable<DataTableDescription>)currentProgram.DataTables).Any((DataTableDescription dt) => dt.Name == HotelTableName))
            {
                List<string> source2 = new List<string>
                {
                    "Hotel", "Shelf", "Barcode", "Previous_Barcode", "Incubation_Start", "Incubation_Duration", "Zone", "Labware", "Has_Been_Run", "Is_Lidded",
                    "Is_Sealed", "Placed_By_Process", "Hotel_Physical_Position"
                };
                ((Collection<DataTableDescription>)(object)currentProgram.DataTables).Add(new DataTableDescription
                {
                    Name = HotelTableName,
                    ClearAtBeginningOfRun = false,
                    ColumnInfos = new List<ColumnInfo>(source2.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
            }
        }

        public void ResetLifoStacks()
        {
            foreach (StackContentRow allStackContent in AllStackContents)
            {
                allStackContent.Plates_In_Stack = 0;
                allStackContent.DirectionEnum = LIFODirection.Input;
            }
            StackContentRow stackContentRow = AllStackContents.LastOrDefault();
            if (stackContentRow != null)
            {
                stackContentRow.DirectionEnum = LIFODirection.Output;
            }
        }

        public void CreateShelfAndStackRows()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            ObservableCollection<ShelfRow> observableCollection = AllShelves;
            ObservableCollection<StackContentRow> observableCollection2 = AllStackContents;
            if (observableCollection == null)
            {
                observableCollection = new ObservableCollection<ShelfRow>();
            }
            if (observableCollection2 == null)
            {
                observableCollection2 = new ObservableCollection<StackContentRow>();
            }
            ObservableCollection<ShelfRow> source = new ObservableCollection<ShelfRow>(observableCollection);
            ObservableCollection<StackContentRow> source2 = new ObservableCollection<StackContentRow>(observableCollection2);
            while (observableCollection.Count > 0)
            {
                observableCollection.RemoveAt(0);
            }
            while (observableCollection2.Count > 0)
            {
                observableCollection2.RemoveAt(0);
            }
            StorageConfiguration selectedStorageConfiguration = Instrument.SelectedStorageConfiguration;
            foreach (PlateSource plateSource in selectedStorageConfiguration.PlateSources)
            {
                int num = selectedStorageConfiguration.PlateSources.IndexOf(plateSource) + 1;
                if (plateSource is RandomAccessHotel)
                {
                    RandomAccessHotel hotel = plateSource as RandomAccessHotel;
                    int x;
                    for (x = 1; x <= hotel.Shelves; x++)
                    {
                        ShelfRow shelfRow = source.Where((ShelfRow s) => s.Hotel == hotel.Name && s.Shelf == x).FirstOrDefault();
                        if (shelfRow != null)
                        {
                            observableCollection.Add(shelfRow);
                            continue;
                        }
                        observableCollection.Add(new ShelfRow
                        {
                            Hotel = hotel.Name,
                            Shelf = x,
                            Hotel_Physical_Position = num,
                            Is_Lidded = false,
                            Is_Sealed = false,
                            Has_Been_Run = false,
                            Zone = "Zone 1"
                        });
                    }
                }
                else if (plateSource is LIFOStack)
                {
                    LIFOStack stack = plateSource as LIFOStack;
                    StackContentRow stackContentRow = source2.Where((StackContentRow s) => s.Stack == stack.Name).FirstOrDefault();
                    if (stackContentRow != null)
                    {
                        stackContentRow.Sync = false;
                        stackContentRow.Stack_Height = stack.Height;
                        stackContentRow.Stack_Physical_Position = num;
                        stackContentRow.Sync = true;
                        observableCollection2.Add(stackContentRow);
                    }
                    else
                    {
                        observableCollection2.Add(new StackContentRow
                        {
                            Stack = stack.Name,
                            Stack_Height = stack.Height,
                            Stack_Physical_Position = num,
                            DirectionEnum = LIFODirection.Input,
                            Plates_Lidded = false,
                            Plates_Sealed = false,
                            Plates_In_Stack = 0,
                            Zone = "Zone 1"
                        });
                    }
                }
            }
            stopwatch.Stop();
        }

        public void FireOnPropertyChanged(string property)
        {
            RaisePropertyChanged(property);
        }
    }
}
