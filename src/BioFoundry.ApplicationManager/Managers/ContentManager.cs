using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Managers
{
    public class ContentManager : BindableBase
    {
        private bool ContentNeedsLoading = true;

        private IMessagingService MessagingServicePrivate;

        private bool ShowRandomAccessOptionPrivate;

        private PossibleTypes PossibleTypesPrivate = PossibleTypes.Both;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ProgramManager ProgramManagerPrivate;

        private RuntimeConfigurationManager RuntimeConfigurationManagerPrivate;

        private LabwareManager LabwareManagerPrivate;

        private string SelectedTypePrivate = RandomAccessHotel.TypeNameRef;

        private ObservableCollection<LIFOContent> LIFOContentsPrivate;

        private ObservableCollection<RandomAccessContent> RandomAccessContentsPrivate;

        private RandomAccessContent SelectedShelfPrivate;

        private LIFOContent SelectedStackPrivate;

        private string ZonePrivate = "Zone 1";

        private string LabwarePrivate;

        private bool IsLiddedPrivate;

        private bool IsSealedPrivate;

        private bool StackPlatesSealedPrivate;

        private bool StackPlatesLiddedPrivate;

        private string SequenceTextPrivate;

        private Instrument Instrument;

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

        public bool ShowTypeOptions
        {
            get
            {
                return ShowRandomAccessOptionPrivate;
            }
            set
            {
              SetProperty(ref ShowRandomAccessOptionPrivate, value);
            }
        }

        public PossibleTypes PossibleTypes
        {
            get
            {
                return PossibleTypesPrivate;
            }
            set
            {
               SetProperty(ref PossibleTypesPrivate, value);
            }
        }

        public bool ShowTypeSelector => PossibleTypes == PossibleTypes.Both;

        public bool RandomAccessOptionSelected => SelectedType == RandomAccessHotel.TypeNameRef;

        public bool LIFOOptionSelected => SelectedType == LIFOStack.TypeNameRef;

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

        public StorageConfiguration SelectedConfiguration
        {
            get
            {
                return Instrument.SelectedStorageConfiguration;
            }
            set
            {
                if (Instrument.SelectedStorageConfiguration != value)
                {
                    Instrument.SelectedStorageConfiguration = value;
                    RaisePropertyChanged("SelectedConfiguration");
                    LoadContent();
                }
            }
        }

        public string SelectedType
        {
            get
            {
                return SelectedTypePrivate;
            }
            set
            {
                if (SelectedTypePrivate != value)
                {
                    SelectedTypePrivate = value;
                    RaisePropertyChanged("SelectedType");
                    RaisePropertyChanged("DataView");
                    RaisePropertyChanged("RandomAccessOptionSelected");
                    RaisePropertyChanged("LIFOOptionSelected");
                }
            }
        }

        public UIElement DataView
        {
            get
            {
                if (SelectedType == LIFOStack.TypeNameRef)
                {
                    return new LIFODataGrid();
                }
                if (SelectedType == RandomAccessHotel.TypeNameRef)
                {
                    return new RandomAccessDataGrid();
                }
                return null;
            }
        }

        public ObservableCollection<LIFOContent> LIFOContents
        {
            get
            {
                return LIFOContentsPrivate;
            }
            set
            {
              SetProperty(ref LIFOContentsPrivate, value);
            }
        }

        public ObservableCollection<RandomAccessContent> RandomAccessContents
        {
            get
            {
                return RandomAccessContentsPrivate;
            }
            set
            {
                SetProperty(ref RandomAccessContentsPrivate, value);
            }
        }

        public RandomAccessContent SelectedShelf
        {
            get
            {
                return SelectedShelfPrivate;
            }
            set
            {
                SetProperty(ref SelectedShelfPrivate, value);
            }
        }

        public LIFOContent SelectedStack
        {
            get
            {
                return SelectedStackPrivate;
            }
            set
            {
                SetProperty(ref SelectedStackPrivate, value);
            }
        }

        public string LIFOTableName
        {
            get
            {
                if (SelectedConfiguration == null)
                {
                    throw new InvalidOperationException("Selected Configuration is null on instrument " + Instrument.Name);
                }
                string oldName = RuntimeDataManager.CleanName(Instrument.InstanceName + "_" + SelectedConfiguration.Name + "_LIFODataTable");
                string newName = RuntimeDataManager.CleanName(Instrument.InstanceName + "_" + SelectedConfiguration.Name + "_Stacks");
                if (ProgramManager.CurrentProgram.DataTables.Any((DataTableDescription t) => t.Name == newName))
                {
                    return newName;
                }
                if (ProgramManager.CurrentProgram.DataTables.Any((DataTableDescription t) => t.Name == oldName))
                {
                    return oldName;
                }
                return newName;
            }
        }

        public string RandomAccessTableName
        {
            get
            {
                if (SelectedConfiguration == null)
                {
                    throw new InvalidOperationException("Selected Configuration is null on instrument " + Instrument.Name);
                }
                string oldName = RuntimeDataManager.CleanName(Instrument.InstanceName + "_" + SelectedConfiguration.Name + "_RandomAccessDataTable");
                string newName = RuntimeDataManager.CleanName(Instrument.InstanceName + "_" + SelectedConfiguration.Name + "_Hotels");
                if (ProgramManager.CurrentProgram.DataTables.Any((DataTableDescription t) => t.Name == newName))
                {
                    return newName;
                }
                if (ProgramManager.CurrentProgram.DataTables.Any((DataTableDescription t) => t.Name == oldName))
                {
                    return oldName;
                }
                return newName;
            }
        }

        public string Zone
        {
            get
            {
                return ZonePrivate;
            }
            set
            {
                if (ZonePrivate != value)
                {
                    ZonePrivate = value;
                    RaisePropertyChanged("Zone");
                }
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
                if (LabwarePrivate != value)
                {
                    LabwarePrivate = value;
                    RaisePropertyChanged("Labware");
                }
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
                if (IsLiddedPrivate != value)
                {
                    IsLiddedPrivate = value;
                    RaisePropertyChanged("IsLidded");
                }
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
                if (IsSealedPrivate != value)
                {
                    IsSealedPrivate = value;
                    RaisePropertyChanged("IsSealed");
                }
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
                if (StackPlatesSealedPrivate != value)
                {
                    StackPlatesSealedPrivate = value;
                    RaisePropertyChanged("StackPlatesSealed");
                }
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
                if (StackPlatesLiddedPrivate != value)
                {
                    StackPlatesLiddedPrivate = value;
                    RaisePropertyChanged("StackPlatesLidded");
                }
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
                if (SequenceTextPrivate != value)
                {
                    SequenceTextPrivate = value;
                    RaisePropertyChanged("SequenceText");
                }
            }
        }

        public XRelayCommand ImportDataFromFile { get; private set; }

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

        public ContentManager(Instrument instrument, bool takesRandomAccess = true)
        {
            Instrument = instrument;
            ShowTypeOptions = takesRandomAccess;
            if (!ShowTypeOptions)
            {
                SelectedType = LIFOStack.TypeNameRef;
            }
            LIFOContents = new ObservableCollection<LIFOContent>();
            RandomAccessContents = new ObservableCollection<RandomAccessContent>();
            ClearAllRows = new XRelayCommand(delegate
            {
                foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
                {
                    randomAccessContent.Clear();
                }
            });
            ClearRow = new XRelayCommand(delegate
            {
                if (SelectedShelf != null)
                {
                    SelectedShelf.Clear();
                }
                foreach (RandomAccessContent randomAccessContent2 in RandomAccessContents)
                {
                    if (randomAccessContent2.IsSelected)
                    {
                        randomAccessContent2.Clear();
                    }
                }
            });
            SetZone = new XRelayCommand(delegate
            {
                if (SelectedShelf != null)
                {
                    SelectedShelf.Zone = Zone;
                }
                foreach (RandomAccessContent randomAccessContent3 in RandomAccessContents)
                {
                    if (randomAccessContent3.IsSelected)
                    {
                        randomAccessContent3.Zone = Zone;
                    }
                }
            });
            SetLIFOZone = new XRelayCommand(delegate
            {
                if (SelectedStack != null)
                {
                    SelectedStack.Zone = Zone;
                }
                foreach (LIFOContent lIFOContent in LIFOContents)
                {
                    if (lIFOContent.IsSelected)
                    {
                        lIFOContent.Zone = Zone;
                    }
                }
            });
            GenerateBarcodeSequence = new XRelayCommand(delegate
            {
                if (!string.IsNullOrEmpty(SequenceText))
                {
                    List<char> list2 = new List<char>();
                    List<char> list3 = new List<char>();
                    foreach (char item in SequenceText.Reverse())
                    {
                        if (list3.Count == 0 && char.IsDigit(item))
                        {
                            list2.Insert(0, item);
                        }
                        else
                        {
                            list3.Insert(0, item);
                        }
                    }
                    string text = new string(list3.ToArray());
                    int num = 1;
                    if (list2.Count > 0)
                    {
                        num = int.Parse(new string(list2.ToArray()));
                    }
                    foreach (RandomAccessContent randomAccessContent4 in RandomAccessContents)
                    {
                        if (randomAccessContent4.IsSelected)
                        {
                            randomAccessContent4.Barcode = text + num;
                            num++;
                        }
                    }
                }
            });
            SetLabware = new XRelayCommand(delegate
            {
                if (SelectedShelf != null)
                {
                    SelectedShelf.Labware = Labware;
                }
                foreach (RandomAccessContent randomAccessContent5 in RandomAccessContents)
                {
                    if (randomAccessContent5.IsSelected)
                    {
                        randomAccessContent5.Labware = Labware;
                    }
                }
            });
            SetLIFOLabware = new XRelayCommand(delegate
            {
                if (SelectedStack != null)
                {
                    SelectedStack.Labware = Labware;
                }
                foreach (LIFOContent lIFOContent2 in LIFOContents)
                {
                    if (lIFOContent2.IsSelected)
                    {
                        lIFOContent2.Labware = Labware;
                    }
                }
            });
            SetIsLidded = new XRelayCommand(delegate
            {
                if (SelectedShelf != null)
                {
                    SelectedShelf.IsLidded = IsLidded;
                }
                foreach (RandomAccessContent randomAccessContent6 in RandomAccessContents)
                {
                    if (randomAccessContent6.IsSelected)
                    {
                        randomAccessContent6.IsLidded = IsLidded;
                    }
                }
            });
            SetIsSealed = new XRelayCommand(delegate
            {
                if (SelectedShelf != null)
                {
                    SelectedShelf.IsSealed = IsSealed;
                }
                foreach (RandomAccessContent randomAccessContent7 in RandomAccessContents)
                {
                    if (randomAccessContent7.IsSelected)
                    {
                        randomAccessContent7.IsSealed = IsSealed;
                    }
                }
            });
            SetStackPlatesSealed = new XRelayCommand(delegate
            {
                if (SelectedStack != null)
                {
                    SelectedStack.IsSealed = StackPlatesSealed;
                }
                foreach (LIFOContent lIFOContent3 in LIFOContents)
                {
                    if (lIFOContent3.IsSelected)
                    {
                        lIFOContent3.IsSealed = StackPlatesSealed;
                    }
                }
            });
            SetStackPlatesLidded = new XRelayCommand(delegate
            {
                if (SelectedStack != null)
                {
                    SelectedStack.IsLidded = StackPlatesLidded;
                }
                foreach (LIFOContent lIFOContent4 in LIFOContents)
                {
                    if (lIFOContent4.IsSelected)
                    {
                        lIFOContent4.IsLidded = StackPlatesLidded;
                    }
                }
            });
            ResetLifo = new XRelayCommand(delegate
            {
                ResetLifoStacks();
            });
            ImportDataFromFile = new XRelayCommand(delegate
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Data Files (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*"
                };
                bool? flag = openFileDialog.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    LoadFromFile(openFileDialog.FileName);
                }
            });
            SaveData = new XRelayCommand(delegate
            {
                lock (RuntimeDataManager.TransactionLocker)
                {
                    using (RuntimeDataManager.BeginTransaction())
                    {
                        BuildDataTables();
                        foreach (LIFOContent lIFOContent5 in LIFOContents)
                        {
                            RuntimeDataManager.InsertOrUpdate(LIFOTableName, "Stack", lIFOContent5.Name, new string[6] { "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" }, new string[6]
                            {
                                lIFOContent5.PlatesInStack.ToString(),
                                lIFOContent5.Zone,
                                lIFOContent5.Labware,
                                lIFOContent5.Direction.ToString(),
                                lIFOContent5.IsLidded.ToString(),
                                lIFOContent5.IsSealed.ToString()
                            });
                        }
                        foreach (RandomAccessContent randomAccessContent8 in RandomAccessContents)
                        {
                            List<string[]> list = RuntimeDataManager.GetAllRows(RandomAccessTableName, new string[2] { "Hotel", "Shelf" }).ToList();
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (list[i].Length < 2)
                                {
                                    throw new InvalidOperationException("Content Manager cannot save random access contents since a datatable line returned without a hotel and shelf");
                                }
                                if (list[i][0] == randomAccessContent8.Name && list[i][1] == randomAccessContent8.Shelf.ToString())
                                {
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Barcode", randomAccessContent8.Barcode);
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Previous_Barcode", randomAccessContent8.PreviousBarcode);
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Incubation_Start", randomAccessContent8.IncubationStartTime.ToString());
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Incubation_Duration", randomAccessContent8.IncubationDuration.ToString());
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Zone", randomAccessContent8.Zone);
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Labware", randomAccessContent8.Labware);
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Has_Been_Run", randomAccessContent8.HasBeenRun.ToString());
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Is_Lidded", randomAccessContent8.IsLidded.ToString());
                                    RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Is_Sealed", randomAccessContent8.IsSealed.ToString());
                                }
                            }
                        }
                    }
                }
            });
            ClearData = new XRelayCommand(delegate
            {
                foreach (RandomAccessContent randomAccessContent9 in RandomAccessContents)
                {
                    randomAccessContent9.Clear();
                }
                foreach (LIFOContent lIFOContent6 in LIFOContents)
                {
                    lIFOContent6.Clear();
                }
            });
            MessagingService.Subscribe(delegate (DataTableModifiedMessage m)
            {
                if (m.Sender == RuntimeDataManager)
                {
                    OnDataTableUpdated(m.TableName);
                }
            });
        }

        public void LoadFromFile(string fileName)
        {
            StorageDataImportFileProcessor.Process(fileName, this);
        }

        public void BuildDataTables()
        {
            Program currentProgram = ProgramManager.CurrentProgram;
            if (!currentProgram.DataTables.Any((DataTableDescription dt) => dt.Name == LIFOTableName))
            {
                List<string> source = new List<string> { "Stack", "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" };
                currentProgram.DataTables.Add(new DataTableDescription
                {
                    Name = LIFOTableName,
                    ClearAtBeginningOfRun = false,
                    ColumnInfos = new List<ColumnInfo>(source.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
            }
            else if (!RuntimeDataManager.GetColumnInfo(LIFOTableName).Any((ColumnInfo c) => c.Name == "Labware"))
            {
                RuntimeDataManager.AddColumn(LIFOTableName, "Labware", "TEXT");
            }
            if (!currentProgram.DataTables.Any((DataTableDescription dt) => dt.Name == RandomAccessTableName))
            {
                List<string> source2 = new List<string>
                {
                    "Hotel", "Shelf", "Barcode", "Previous_Barcode", "Incubation_Start", "Incubation_Duration", "Zone", "Labware", "Has_Been_Run", "Is_Lidded",
                    "Is_Sealed"
                };
                currentProgram.DataTables.Add(new DataTableDescription
                {
                    Name = RandomAccessTableName,
                    ClearAtBeginningOfRun = false,
                    ColumnInfos = new List<ColumnInfo>(source2.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
            }
            else if (!RuntimeDataManager.GetColumnInfo(RandomAccessTableName).Any((ColumnInfo c) => c.Name == "Labware"))
            {
                RuntimeDataManager.AddColumn(RandomAccessTableName, "Labware", "TEXT");
            }
            AddColumnForHasBeenRun();
            AddTableLines();
        }

        private void AddTableLines()
        {
            AddColumnForHasBeenRun();
            DataTable table = RuntimeDataManager.GetTable(LIFOTableName);
            DataTable table2 = RuntimeDataManager.GetTable(RandomAccessTableName);
            RuntimeDataManager.ClearTable(LIFOTableName);
            RuntimeDataManager.ClearTable(RandomAccessTableName);
            foreach (PlateSource source in Instrument.SelectedStorageConfiguration.PlateSources)
            {
                if (source is LIFOStack)
                {
                    DataRow dataRow = (from dr in table.AsEnumerable()
                                       where dr.ItemArray.Length != 0 && dr.ItemArray[0].ToString() == source.Name
                                       select dr).FirstOrDefault();
                    if (dataRow == null)
                    {
                        RuntimeDataManager.Insert(LIFOTableName, new string[6] { "Stack", "Plates_In_Stack", "Zone", "Direction", "Plates_Lidded", "Plates_Sealed" }, new string[6] { source.Name, "0", "Zone 1", "Input", "False", "False" });
                        continue;
                    }
                    if (dataRow.ItemArray.Length < 3)
                    {
                        throw new InvalidOperationException("Content Manager - data table row was too short for a LIFO row.");
                    }
                    RuntimeDataManager.Insert(LIFOTableName, new string[7] { "Stack", "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" }, new string[7]
                    {
                        source.Name,
                        dataRow["Plates_In_Stack"].ToString(),
                        dataRow["Zone"].ToString(),
                        dataRow["Labware"].ToString(),
                        dataRow["Direction"].ToString(),
                        dataRow["Plates_Lidded"].ToString(),
                        dataRow["Plates_Sealed"].ToString()
                    });
                    continue;
                }
                if (source is RandomAccessHotel)
                {
                    int x;
                    for (x = 1; x <= (source as RandomAccessHotel).Shelves; x++)
                    {
                        DataRow dataRow2 = (from dr in table2.AsEnumerable()
                                            where dr.ItemArray.Length > 1 && dr.ItemArray[0].ToString() == source.Name && dr.ItemArray[1].ToString() == x.ToString()
                                            select dr).FirstOrDefault();
                        if (dataRow2 == null)
                        {
                            RuntimeDataManager.Insert(RandomAccessTableName, new string[6] { "Hotel", "Shelf", "Zone", "Has_Been_Run", "Is_Lidded", "Is_Sealed" }, new string[6]
                            {
                                source.Name,
                                x.ToString(),
                                "Zone 1",
                                "False",
                                "False",
                                "False"
                            });
                            continue;
                        }
                        if (dataRow2.ItemArray.Length < 7)
                        {
                            throw new InvalidOperationException("Content Manager - data table row was too short for a random access row.");
                        }
                        RuntimeDataManager.Insert(RandomAccessTableName, new string[11]
                        {
                            "Hotel", "Shelf", "Barcode", "Previous_Barcode", "Incubation_Start", "Incubation_Duration", "Zone", "Has_Been_Run", "Labware", "Is_Lidded",
                            "Is_Sealed"
                        }, new string[11]
                        {
                            dataRow2["Hotel"].ToString(),
                            dataRow2["Shelf"].ToString(),
                            dataRow2["Barcode"].ToString(),
                            dataRow2["Previous_Barcode"].ToString(),
                            dataRow2["Incubation_Start"].ToString(),
                            dataRow2["Incubation_Duration"].ToString(),
                            dataRow2["Zone"].ToString(),
                            dataRow2["Has_Been_Run"].ToString(),
                            dataRow2["Labware"].ToString(),
                            dataRow2["Is_Lidded"].ToString(),
                            dataRow2["Is_Sealed"].ToString()
                        });
                    }
                    continue;
                }
                throw new InvalidOperationException("Content Manager cannot identify plate source '" + source?.ToString() + "' as LIFOStack or RandomAccessHotel");
            }
        }

        private void AddColumnForHasBeenRun()
        {
            if (RuntimeDataManager.ContainsTable(RandomAccessTableName))
            {
                IEnumerable<ColumnInfo> columnInfo = RuntimeDataManager.GetColumnInfo(RandomAccessTableName);
                if (!columnInfo.Any((ColumnInfo c) => c.Name == "Has_Been_Run"))
                {
                    RuntimeDataManager.AddColumn(RandomAccessTableName, "Has_Been_Run", "TEXT");
                }
                if (!columnInfo.Any((ColumnInfo c) => c.Name == "Is_Lidded"))
                {
                    RuntimeDataManager.AddColumn(RandomAccessTableName, "Is_Lidded", "TEXT");
                }
                if (!columnInfo.Any((ColumnInfo c) => c.Name == "Is_Sealed"))
                {
                    RuntimeDataManager.AddColumn(RandomAccessTableName, "Is_Sealed", "TEXT");
                }
            }
            if (RuntimeDataManager.ContainsTable(LIFOTableName))
            {
                IEnumerable<ColumnInfo> columnInfo2 = RuntimeDataManager.GetColumnInfo(LIFOTableName);
                if (!columnInfo2.Any((ColumnInfo c) => c.Name == "Plates_Lidded"))
                {
                    RuntimeDataManager.AddColumn(LIFOTableName, "Plates_Lidded", "TEXT");
                }
                if (!columnInfo2.Any((ColumnInfo c) => c.Name == "Plates_Sealed"))
                {
                    RuntimeDataManager.AddColumn(LIFOTableName, "Plates_Sealed", "TEXT");
                }
            }
        }

        private void OnDataTableUpdated(string tableName)
        {
            if (SelectedConfiguration != null && ((!string.IsNullOrWhiteSpace(LIFOTableName) && LIFOTableName == tableName) || (!string.IsNullOrWhiteSpace(RandomAccessTableName) && RandomAccessTableName == tableName)))
            {
                ContentNeedsLoading = true;
            }
        }

        public void LoadContent(bool forceLoad = false)
        {
            if (!forceLoad && !ContentNeedsLoading)
            {
                return;
            }
            Exception e = null;
            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                    LIFOContents.Clear();
                    RandomAccessContents.Clear();
                    AddColumnForHasBeenRun();
                    DataTable table = RuntimeDataManager.GetTable(LIFOTableName);
                    if (!table.Columns.Cast<DataColumn>().Any((DataColumn c) => c.ColumnName == "Labware"))
                    {
                        RuntimeDataManager.AddColumn(LIFOTableName, "Labware", "TEXT");
                        table = RuntimeDataManager.GetTable(LIFOTableName);
                    }
                    LoadLIFOTable(table);
                    DataTable table2 = RuntimeDataManager.GetTable(RandomAccessTableName);
                    LoadRandomAccessTable(table2);
                    RuntimeDataManager.ContainsTable(LIFOTableName);
                    RuntimeDataManager.ContainsTable(RandomAccessTableName);
                }
                catch (Exception ex)
                {
                    e = ex;
                }
            });
            if (e != null)
            {
                throw e;
            }
            ContentNeedsLoading = false;
        }

        public void LoadLIFOTable(DataTable table)
        {
            if (SelectedConfiguration.PlateSources != null)
            {
                foreach (PlateSource plateSource in SelectedConfiguration.PlateSources)
                {
                    if (plateSource.GetType() == typeof(LIFOStack))
                    {
                        LIFOContents.Add(new LIFOContent
                        {
                            Name = plateSource.Name
                        });
                    }
                }
            }
            if (table != null)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (LIFOContents.Where((LIFOContent c) => c.Name == row[0].ToString()).Count() <= 0)
                    {
                        continue;
                    }
                    int result = -1;
                    if (!int.TryParse(row["Plates_In_Stack"].ToString(), out result))
                    {
                        throw new InvalidOperationException("Content Manager could not parse a number of plates from '" + row["Plates_In_Stack"].ToString() + "'");
                    }
                    LIFOContents.Where((LIFOContent c) => c.Name == row["Stack"].ToString()).FirstOrDefault().PlatesInStack = result;
                    LIFOContents.Where((LIFOContent c) => c.Name == row["Stack"].ToString()).FirstOrDefault().Zone = row["Zone"].ToString();
                    string text = row["Direction"].ToString();
                    if (text == "In")
                    {
                        text = "Output";
                    }
                    if (text == "Out")
                    {
                        text = "Input";
                    }
                    if (Enum.TryParse<LIFODirection>(text, out var result2))
                    {
                        LIFOContents.Where((LIFOContent c) => c.Name == row["Stack"].ToString()).FirstOrDefault().Direction = result2;
                    }
                    string labware = string.Empty;
                    if (table.Columns.Cast<DataColumn>().Any((DataColumn c) => c.ColumnName == "Labware"))
                    {
                        labware = ((row["Labware"] == null) ? "" : row["Labware"].ToString());
                    }
                    LIFOContents.Where((LIFOContent c) => c.Name == row["Stack"].ToString()).FirstOrDefault().Labware = labware;
                    bool result3 = false;
                    if (table.Columns.Cast<DataColumn>().Any((DataColumn c) => c.ColumnName == "Plates_Lidded"))
                    {
                        bool.TryParse(row["Plates_Lidded"].ToString(), out result3);
                    }
                    LIFOContents.Where((LIFOContent c) => c.Name == row["Stack"].ToString()).FirstOrDefault().IsLidded = result3;
                    bool result4 = false;
                    if (table.Columns.Cast<DataColumn>().Any((DataColumn c) => c.ColumnName == "Plates_Sealed"))
                    {
                        bool.TryParse(row["Plates_Sealed"].ToString(), out result4);
                    }
                    LIFOContents.Where((LIFOContent c) => c.Name == row["Stack"].ToString()).FirstOrDefault().IsSealed = result4;
                }
            }
            else
            {
                CreateNewLIFOTable();
            }
        }

        public void LoadRandomAccessTable(DataTable table)
        {
            foreach (PlateSource plateSource in SelectedConfiguration.PlateSources)
            {
                if (plateSource.GetType() == typeof(RandomAccessHotel))
                {
                    for (int i = 1; i <= ((RandomAccessHotel)plateSource).Shelves; i++)
                    {
                        RandomAccessContents.Add(new RandomAccessContent
                        {
                            Name = plateSource.Name,
                            Shelf = i
                        });
                    }
                }
            }
            if (table != null)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (RandomAccessContents.Where((RandomAccessContent c) => c.Name == row["Hotel"].ToString() && c.Shelf == Convert.ToInt32(row["Shelf"])).Count() <= 0)
                    {
                        continue;
                    }
                    RandomAccessContent randomAccessContent = RandomAccessContents.Where((RandomAccessContent c) => c.Name == row["Hotel"].ToString() && c.Shelf == int.Parse(row["Shelf"].ToString())).FirstOrDefault();
                    randomAccessContent.Barcode = row["Barcode"].ToString();
                    randomAccessContent.PreviousBarcode = row["Previous_Barcode"].ToString();
                    if (!string.IsNullOrWhiteSpace(row["Incubation_Start"].ToString()))
                    {
                        DateTime result = default(DateTime);
                        if (!DateTime.TryParse(row["Incubation_Start"].ToString(), out result))
                        {
                            throw new InvalidOperationException("Content Manager could not parse a date time from " + row["Incubation_Start"]);
                        }
                        randomAccessContent.IncubationStartTime = result;
                    }
                    if (!string.IsNullOrWhiteSpace(row["Incubation_Duration"].ToString()))
                    {
                        TimeSpan result2 = default(TimeSpan);
                        if (!TimeSpan.TryParse(row["Incubation_Duration"].ToString(), out result2))
                        {
                            throw new InvalidOperationException("Content Manager could not parse a date time from " + row["Incubation_Duration"]);
                        }
                        randomAccessContent.IncubationDuration = result2;
                    }
                    randomAccessContent.Zone = row["Zone"].ToString();
                    if (!string.IsNullOrWhiteSpace(row["Has_Been_Run"].ToString()))
                    {
                        bool result3 = false;
                        if (!bool.TryParse(row["Has_Been_Run"].ToString(), out result3))
                        {
                            throw new InvalidOperationException("Content Manager could not parse a boolean from '" + row["Has_Been_Run"]?.ToString() + "' for Has_BeenRun");
                        }
                        randomAccessContent.HasBeenRun = result3;
                    }
                    randomAccessContent.Labware = ((row["Labware"] == null) ? "" : row["Labware"].ToString());
                    if (!string.IsNullOrWhiteSpace(row["Is_Lidded"].ToString()))
                    {
                        bool result4 = false;
                        if (!bool.TryParse(row["Is_Lidded"].ToString(), out result4))
                        {
                            throw new InvalidOperationException("Content Manager could not parse a boolean from '" + row["Is_Lidded"]?.ToString() + "' for Is_Lidded");
                        }
                        randomAccessContent.IsLidded = result4;
                    }
                    if (!string.IsNullOrWhiteSpace(row["Is_Sealed"].ToString()))
                    {
                        bool result5 = false;
                        if (!bool.TryParse(row["Is_Sealed"].ToString(), out result5))
                        {
                            throw new InvalidOperationException("Content Manager could not parse a boolean from '" + row["Is_Sealed"]?.ToString() + "' for Is_Sealed");
                        }
                        randomAccessContent.IsSealed = result5;
                    }
                }
            }
            else
            {
                CreateNewRandomAccessTable();
            }
        }

        private void CreateNewLIFOTable()
        {
            LIFOContents.Clear();
            if (SelectedConfiguration.PlateSources == null)
            {
                return;
            }
            foreach (PlateSource plateSource in SelectedConfiguration.PlateSources)
            {
                if (plateSource.GetType() == typeof(LIFOStack))
                {
                    LIFOContents.Add(new LIFOContent
                    {
                        Name = plateSource.Name
                    });
                }
            }
        }

        private void CreateNewRandomAccessTable()
        {
            RandomAccessContents.Clear();
            if (SelectedConfiguration.PlateSources == null)
            {
                return;
            }
            foreach (PlateSource plateSource in SelectedConfiguration.PlateSources)
            {
                if (plateSource.GetType() == typeof(RandomAccessHotel))
                {
                    for (int i = 1; i <= ((RandomAccessHotel)plateSource).Shelves; i++)
                    {
                        RandomAccessContents.Add(new RandomAccessContent
                        {
                            Name = plateSource.Name,
                            Shelf = i
                        });
                    }
                }
            }
        }

        public void FillRandomAccessHotels()
        {
            BuildDataTables();
            List<string[]> list = RuntimeDataManager.GetAllRows(RandomAccessTableName, new string[3] { "Hotel", "Shelf", "Barcode" }).ToList();
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].Length >= 3)
                        {
                            string setColumnValue = list[i][0] + " Plate " + (i + 1);
                            if (string.IsNullOrWhiteSpace(list[i][2]))
                            {
                                RuntimeDataManager.UpdateRowByID(RandomAccessTableName, (i + 1).ToString(), "Barcode", setColumnValue);
                            }
                        }
                    }
                }
            }
        }

        public void FillRandomAccessHotels(string zone, List<string> plates)
        {
            BuildDataTables();
            List<string[]> list = (from r in RuntimeDataManager.GetAllRows(RandomAccessTableName, new string[5] { "Hotel", "Shelf", "Barcode", "Zone", "rowid" })
                                   where r[3] == zone
                                   select r).ToList();
            if (list.Count < plates.Count)
            {
                throw new ArgumentException("Not enough shelves in specified zone to for specified number of plates.");
            }
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < plates.Count; i++)
                    {
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Barcode", plates[i]);
                    }
                }
            }
        }

        public void FillRandomAccessHotels(string zone, List<string> plates, string labware, bool isSealed, bool isLidded)
        {
            BuildDataTables();
            List<string[]> list = (from r in RuntimeDataManager.GetAllRows(RandomAccessTableName, new string[5] { "Hotel", "Shelf", "Barcode", "Zone", "rowid" })
                                   where r[3] == zone
                                   select r).ToList();
            if (list.Count < plates.Count)
            {
                throw new ArgumentException("Not enough shelves in specified zone to for specified number of plates.");
            }
            lock (RuntimeDataManager.TransactionLocker)
            {
                lock (RuntimeDataManager.TransactionLocker)
                {
                    using (RuntimeDataManager.BeginTransaction())
                    {
                        for (int i = 0; i < plates.Count; i++)
                        {
                            RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Barcode", plates[i]);
                            RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Labware", labware);
                            RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Is_Sealed", isSealed.ToString());
                            RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Is_Lidded", isLidded.ToString());
                        }
                    }
                }
            }
        }

        public void ClearRandomAccessHotels()
        {
            BuildDataTables();
            List<string[]> list = RuntimeDataManager.GetAllRows(RandomAccessTableName, new string[4] { "Hotel", "Shelf", "Barcode", "rowid" }).ToList();
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][3], "Barcode", "");
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][3], "Previous_Barcode", "");
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][3], "Has_Been_Run", "False");
                    }
                }
            }
        }

        public void ClearHotelsByZone(string zone)
        {
            BuildDataTables();
            IEnumerable<string[]> source = RuntimeDataManager.GetAllRows(RandomAccessTableName, new string[5] { "Hotel", "Shelf", "Barcode", "Zone", "rowid" });
            if (!string.IsNullOrEmpty(zone))
            {
                source = source.Where((string[] r) => r[3] == zone);
            }
            List<string[]> list = source.ToList();
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Barcode", "");
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Previous_Barcode", "");
                        RuntimeDataManager.UpdateRowByID(RandomAccessTableName, list[i][4], "Has_Been_Run", "False");
                    }
                }
            }
        }

        public void RecordPlateLoad(string plateSource, string barcode, int shelf, double durationInMin, bool setDuration)
        {
            PlateSource source = null;
            GetPlateSourceIndex(plateSource, out source);
            RecordPlateLoad(source, barcode, shelf, durationInMin, setDuration);
            if (setDuration)
            {
                Clock clock = Clock.Get();
                DateTime now = clock.Now;
                TimeSpan timeSpan = TimeSpan.FromMinutes(durationInMin);
                clock.AddEventTime(now + timeSpan + TimeSpan.FromSeconds(1.0));
            }
        }

        private void UpdateLabwareInDataTable(string barcodeOfPlate)
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Labware");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find Current Labware variable.");
            }
            string tableName = Instrument.InstanceName + " Hotels";
            RuntimeDataManager.UpdateRow(tableName, "BARCODE", barcodeOfPlate, "LABWARE", variableBase.BaseValue);
        }

        private void RecordPlateLoad(PlateSource plateSource, string barcode, int shelf, double durationInMin, bool setDuration)
        {
            AddColumnForHasBeenRun();
            bool flag = plateSource is RandomAccessHotel;
            string text = (flag ? "Hotel" : "Stack");
            string text2 = (flag ? RandomAccessTableName : LIFOTableName);
            if (!LineExists(text, plateSource.Name, text2))
            {
                throw new InvalidOperationException("Content Manager could could not log a plate load in table: " + text2 + " stack/hotel: " + plateSource.Name + " barcode: " + barcode);
            }
            if (flag)
            {
                List<string[]> list = RuntimeDataManager.GetAllRows(text2, new string[2] { "Hotel", "Shelf" }).ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Length >= 2 && list[i][0] == plateSource.Name && list[i][1] == shelf.ToString())
                    {
                        RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Barcode", barcode);
                        if (setDuration)
                        {
                            TimeSpan timeSpan = TimeSpan.FromMinutes(durationInMin);
                            RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Incubation_Start", Clock.Get().NowString);
                            RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Incubation_Duration", timeSpan.ToString());
                            RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Has_Been_Run", "False");
                        }
                        else
                        {
                            RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Has_Been_Run", "True");
                        }
                    }
                }
            }
            else
            {
                string value = RuntimeDataManager.GetValue2(text2, text, plateSource.Name, "Plates_In_Stack");
                int result = -1;
                if (!int.TryParse(value, out result))
                {
                    throw new InvalidOperationException("Content manager could not parse a number of plates  from table: " + text2 + " stack: " + plateSource.Name + " value: " + value);
                }
                RuntimeDataManager.UpdateRow(text2, text, plateSource.Name, "Plates_In_Stack", (result + 1).ToString());
            }
            LoadContent(forceLoad: true);
        }

        public void RecordPlateGet(string plateSource, string barcode, int shelf)
        {
            PlateSource source = null;
            GetPlateSourceIndex(plateSource, out source);
            RecordPlateGet(source, barcode, shelf);
        }

        public void RecordPlateGet(PlateSource plateSource, string barcode, int shelf)
        {
            AddColumnForHasBeenRun();
            bool flag = plateSource is RandomAccessHotel;
            string text = (flag ? "Hotel" : "Stack");
            string text2 = (flag ? RandomAccessTableName : LIFOTableName);
            if (!LineExists(text, plateSource.Name, text2))
            {
                throw new InvalidOperationException("Content Manager could could not log a plate get in table: " + text2 + " stack/hotel: " + plateSource.Name + " barcode: " + barcode);
            }
            if (flag)
            {
                List<string[]> list = RuntimeDataManager.GetAllRows(text2, new string[3] { "Hotel", "Shelf", "Barcode" }).ToList();
                lock (RuntimeDataManager.TransactionLocker)
                {
                    using (RuntimeDataManager.BeginTransaction())
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i].Length >= 3 && list[i][0] == plateSource.Name && list[i][1] == shelf.ToString())
                            {
                                if (string.IsNullOrEmpty(barcode))
                                {
                                    RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Previous_Barcode", list[i][2]);
                                }
                                else
                                {
                                    RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Previous_Barcode", barcode);
                                }
                                RuntimeDataManager.UpdateRowByID(text2, (i + 1).ToString(), "Barcode", "");
                            }
                        }
                    }
                }
            }
            else
            {
                string value = RuntimeDataManager.GetValue2(text2, text, plateSource.Name, "Plates_In_Stack");
                int result = -1;
                if (!int.TryParse(value, out result))
                {
                    throw new InvalidOperationException("Content manager could not parse a number of plates  from table: " + text2 + " stack: " + plateSource.Name + " value: " + value);
                }
                RuntimeDataManager.UpdateRow(text2, text, plateSource.Name, "Plates_In_Stack", (result - 1).ToString());
            }
            LoadContent(forceLoad: true);
        }

        public string RecordPlateGetFromHotel(RandomAccessHotel plateSource, int shelf, out string zone, string barcode)
        {
            return RecordPlateGetFromHotel(plateSource.Name, shelf, out zone, barcode);
        }

        public string RecordPlateGetFromHotel(string hotelName, int shelf, out string zone, string barcode)
        {
            zone = string.Empty;
            AddColumnForHasBeenRun();
            string header = "Hotel";
            string randomAccessTableName = RandomAccessTableName;
            if (!LineExists(header, hotelName, randomAccessTableName))
            {
                throw new InvalidOperationException("Content Manager could could not log a plate get in table: " + randomAccessTableName + " hotel: " + hotelName + " shelf: " + shelf);
            }
            List<string[]> list = RuntimeDataManager.GetAllRows(randomAccessTableName, new string[4] { "Hotel", "Shelf", "Barcode", "Zone" }).ToList();
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].Length >= 3 && list[i][0] == hotelName && list[i][1] == shelf.ToString())
                        {
                            if (string.IsNullOrEmpty(barcode))
                            {
                                barcode = list[i][2];
                            }
                            RuntimeDataManager.UpdateRowByID(randomAccessTableName, (i + 1).ToString(), "Previous_Barcode", barcode);
                            RuntimeDataManager.UpdateRowByID(randomAccessTableName, (i + 1).ToString(), "Barcode", "");
                            zone = list[i][3];
                        }
                    }
                }
            }
            LoadContent(forceLoad: true);
            return barcode;
        }

        private bool LineExists(string header, string value, string tableName)
        {
            if (RuntimeDataManager.GetAllRows(tableName, new string[1] { header }).Any((string[] r) => r[0].Trim() == value))
            {
                return true;
            }
            return false;
        }

        public void LogLabwareInRunTable(string barcode, int source, int shelf)
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not record lid and seal status as the current workcell process variable could not be found");
            }
            VariableBase variableBase2 = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not record lid and seal status as the current plate process variable could not be found");
            }
            string tableName = RuntimeDataManager.CleanName(variableBase.BaseValue + " " + variableBase2.BaseValue + "_Runtime");
            bool flag = true;
            bool flag2 = true;
            string text = string.Empty;
            int num = source - 1;
            if (Instrument.SelectedStorageConfiguration.PlateSources.Count > num && Instrument.SelectedStorageConfiguration.PlateSources[num] is RandomAccessHotel)
            {
                text = Instrument.SelectedStorageConfiguration.PlateSources[num].Name;
            }
            if (string.IsNullOrEmpty(text))
            {
                throw new InvalidOperationException("ContentManager could not log plate in Runtime table; hotel number " + source + " not found");
            }
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (randomAccessContent.Shelf == shelf && randomAccessContent.Name == text)
                {
                    flag = randomAccessContent.IsLidded;
                    flag2 = randomAccessContent.IsSealed;
                }
            }
            RuntimeDataManager.InsertOrUpdate(tableName, "Barcode", barcode, new string[3] { "Is_Sealed", "Is_Lidded", "Owns_Lid" }, new string[3]
            {
                flag2.ToString(),
                flag.ToString(),
                flag.ToString()
            });
        }

        public void LogLabwareInRunTable(string barcode, int source)
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not record lid and seal status as the current workcell process variable could not be found");
            }
            VariableBase variableBase2 = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not record lid and seal status as the current plate process variable could not be found");
            }
            string tableName = RuntimeDataManager.CleanName(variableBase.BaseValue + " " + variableBase2.BaseValue + "_Runtime");
            bool flag = true;
            bool flag2 = true;
            string text = string.Empty;
            int num = source - 1;
            if (Instrument.SelectedStorageConfiguration.PlateSources.Count > num && Instrument.SelectedStorageConfiguration.PlateSources[num] is LIFOStack)
            {
                text = Instrument.SelectedStorageConfiguration.PlateSources[num].Name;
            }
            if (string.IsNullOrEmpty(text))
            {
                throw new InvalidOperationException("ContentManager could not log plate in Runtime table; stack number " + source + " not found");
            }
            foreach (LIFOContent lIFOContent in LIFOContents)
            {
                if (lIFOContent.Name == text)
                {
                    flag = lIFOContent.IsLidded;
                    flag2 = lIFOContent.IsSealed;
                }
            }
            RuntimeDataManager.InsertOrUpdate(tableName, "Barcode", barcode, new string[3] { "Is_Sealed", "Is_Lidded", "Owns_Lid" }, new string[3]
            {
                flag2.ToString(),
                flag.ToString(),
                flag.ToString()
            });
        }

        public bool ContainsBarcode(string barcode)
        {
            LoadContent();
            return RandomAccessContents.Any((RandomAccessContent c) => c.Barcode == barcode);
        }

        public void GetByBarcode(string barcode, out string hotelName, out int position)
        {
            LoadContent();
            hotelName = "Not found";
            position = -1;
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (randomAccessContent.Barcode == barcode)
                {
                    position = randomAccessContent.Shelf;
                    hotelName = randomAccessContent.Name;
                    return;
                }
            }
            throw new InvalidOperationException("Content Manager - Get by Barcode could not find a location for '" + barcode + "'");
        }

        public void ReturnByBarcode(string barcode, out string hotelName, out int position)
        {
            ReturnByBarcode(barcode, out hotelName, out position, errorIfPreviousShelfNotFound: true);
        }

        public void ReturnByBarcode(string barcode, out string hotelName, out int position, bool errorIfPreviousShelfNotFound)
        {
            LoadContent();
            ObservableCollection<RandomAccessContent> randomAccessContents = RandomAccessContents;
            string text = string.Empty;
            int num = -1;
            foreach (RandomAccessContent item in randomAccessContents)
            {
                if (item.PreviousBarcode == barcode && string.IsNullOrWhiteSpace(item.Barcode))
                {
                    position = item.Shelf;
                    hotelName = item.Name;
                    return;
                }
                if (string.IsNullOrWhiteSpace(item.Barcode) && num == -1)
                {
                    text = item.Name;
                    num = item.Shelf;
                }
            }
            if (errorIfPreviousShelfNotFound)
            {
                throw new InvalidOperationException("Content Manager - Return by Barcode could not find a previous location for '" + barcode + "'");
            }
            if (num == -1)
            {
                throw new InvalidOperationException("Content Manager - Return by Barcode could not find an empty shelf for '" + barcode + "'");
            }
            hotelName = text;
            position = num;
        }

        public bool MoreLIFOPlates(string startingPlateSource, bool goToOtherStacksInZone, Process process)
        {
            int indexOfSourceFromRuntimeConfig = GetIndexOfSourceFromRuntimeConfig(PlateSourceType.LIFO, AccessType.Get, process);
            if (goToOtherStacksInZone)
            {
                PlateSource source = null;
                int plateSourceIndex = GetPlateSourceIndex(startingPlateSource, out source);
                int num = indexOfSourceFromRuntimeConfig + plateSourceIndex;
                string stackZone = GetStackZone(startingPlateSource);
                LoadContent();
                ObservableCollection<LIFOContent> lIFOContents = LIFOContents;
                for (int i = num; i < lIFOContents.Count + num; i++)
                {
                    int index = i % lIFOContents.Count;
                    if (lIFOContents[index].Zone == stackZone)
                    {
                        int platesInStack = lIFOContents[index].PlatesInStack;
                        if (platesInStack > 0 || platesInStack == -1)
                        {
                            return true;
                        }
                    }
                }
            }
            else
            {
                PlateSource source2 = new PlateSource();
                int plateSourceIndex2 = GetPlateSourceIndex(startingPlateSource, out source2);
                if (plateSourceIndex2 >= LIFOContents.Count)
                {
                    throw new InvalidOperationException("Content manager could not match a content to a plate source");
                }
                if (LIFOContents[plateSourceIndex2].PlatesInStack > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public bool MoreRandomAccessPlates()
        {
            LoadContent();
            ObservableCollection<RandomAccessContent> randomAccessContents = RandomAccessContents;
            ObservableCollection<PlateSource> plateSources = Instrument.SelectedStorageConfiguration.PlateSources;
            for (int i = 0; i < plateSources.Count; i++)
            {
                PlateSource source = GetPlateSource(i);
                if (source is RandomAccessHotel && randomAccessContents.Where((RandomAccessContent c) => c.Name == source.Name && !string.IsNullOrWhiteSpace(c.Barcode) && string.IsNullOrWhiteSpace(c.PreviousBarcode)).ToList().Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public bool MoreRandomAccessPlatesInZone(string zone, bool countIncubatingPlates)
        {
            LoadContent();
            ObservableCollection<RandomAccessContent> randomAccessContents = RandomAccessContents;
            ObservableCollection<PlateSource> plateSources = Instrument.SelectedStorageConfiguration.PlateSources;
            for (int i = 0; i < plateSources.Count; i++)
            {
                PlateSource source = GetPlateSource(i);
                if (source is RandomAccessHotel && randomAccessContents.Where((RandomAccessContent c) => c.Name == source.Name && c.Zone != null && c.Zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string s) => zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string z) => z == s)) && !string.IsNullOrWhiteSpace(c.Barcode) && !c.HasBeenRun && (c.IncubationDuration == TimeSpan.FromSeconds(0.0) || countIncubatingPlates)).ToList().Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public bool FindPlateToRemoveFromIncubation(string zone, out string barcode, out string plateSourceName, out int shelf)
        {
            return FindPlateToRemoveFromIncubation(zone, cancelDeviantPlates: false, 5.0, out barcode, out plateSourceName, out shelf);
        }

        public bool FindPlateToRemoveFromIncubation(string zone, bool cancelDeviantPlates, double allowableDeviationMin, out string barcode, out string plateSourceName, out int shelf)
        {
            barcode = string.Empty;
            plateSourceName = string.Empty;
            shelf = -1;
            LoadContent();
            RandomAccessContent randomAccessContent = null;
            if (RandomAccessContents == null)
            {
                return false;
            }
            foreach (RandomAccessContent randomAccessContent2 in RandomAccessContents)
            {
                if (randomAccessContent2 == null || string.IsNullOrWhiteSpace(randomAccessContent2.Zone) || !(randomAccessContent2.Zone == zone) || string.IsNullOrWhiteSpace(randomAccessContent2.Barcode))
                {
                    continue;
                }
                _ = randomAccessContent2.IncubationStartTime;
                _ = randomAccessContent2.IncubationDuration;
                if (randomAccessContent2.IncubationStartTime != DateTime.MinValue && randomAccessContent2.IncubationDuration != TimeSpan.Zero && randomAccessContent2.IncubationStartTime + randomAccessContent2.IncubationDuration < Clock.Get().Now && !randomAccessContent2.HasBeenRun)
                {
                    if (cancelDeviantPlates && randomAccessContent2.IncubationStartTime + randomAccessContent2.IncubationDuration + TimeSpan.FromMinutes(allowableDeviationMin) < Clock.Get().Now)
                    {
                        RuntimePlateManager.SetValue(randomAccessContent2.Barcode, PlateProperty.Canceled, "True");
                    }
                    else if (randomAccessContent == null)
                    {
                        randomAccessContent = randomAccessContent2;
                    }
                    else if (randomAccessContent.IncubationStartTime + randomAccessContent.IncubationDuration > randomAccessContent2.IncubationStartTime + randomAccessContent2.IncubationDuration)
                    {
                        randomAccessContent = randomAccessContent2;
                    }
                }
            }
            Clock.Get().AdvanceSimulationTime();
            if (randomAccessContent == null)
            {
                return false;
            }
            plateSourceName = randomAccessContent.Name;
            shelf = randomAccessContent.Shelf;
            barcode = randomAccessContent.Barcode;
            return true;
        }

        public List<RandomAccessContent> FindPlateToRemoveFromIncubation(string zone, bool cancelDeviantPlates, double allowableDeviationMin)
        {
            List<RandomAccessContent> list = new List<RandomAccessContent>();
            LoadContent();
            if (RandomAccessContents == null)
            {
                return list;
            }
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (randomAccessContent == null || string.IsNullOrWhiteSpace(randomAccessContent.Zone) || !(randomAccessContent.Zone == zone) || string.IsNullOrWhiteSpace(randomAccessContent.Barcode))
                {
                    continue;
                }
                _ = randomAccessContent.IncubationStartTime;
                _ = randomAccessContent.IncubationDuration;
                if (randomAccessContent.IncubationStartTime != DateTime.MinValue && randomAccessContent.IncubationDuration != TimeSpan.Zero && randomAccessContent.IncubationStartTime + randomAccessContent.IncubationDuration < Clock.Get().Now && !randomAccessContent.HasBeenRun)
                {
                    if (cancelDeviantPlates && randomAccessContent.IncubationStartTime + randomAccessContent.IncubationDuration + TimeSpan.FromMinutes(allowableDeviationMin) < Clock.Get().Now)
                    {
                        RuntimePlateManager.SetValue(randomAccessContent.Barcode, PlateProperty.Canceled, "True");
                    }
                    else
                    {
                        list.Add(randomAccessContent);
                    }
                }
            }
            Clock.Get().AdvanceSimulationTime();
            return list;
        }

        public void SetInitialValuesOnAll()
        {
            LoadContent(forceLoad: true);
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                randomAccessContent.HasBeenRun = false;
                randomAccessContent.IncubationDuration = TimeSpan.FromSeconds(0.0);
                randomAccessContent.IncubationStartTime = DateTime.MinValue;
            }
            SaveData.Execute();
        }

        public void FindNextHotelPositionToGetByZone(string zoneName, out string plateSourceName, out int position)
        {
            string barcode = string.Empty;
            FindNextHotelPositionToGetByZone(zoneName, out plateSourceName, out position, out barcode);
        }

        public void FindNextHotelPositionToGetByZone(string zoneName, out string plateSourceName, out int position, out string barcode)
        {
            plateSourceName = "Not set";
            position = -1;
            LoadContent();
            ObservableCollection<RandomAccessContent> randomAccessContents = RandomAccessContents;
            ObservableCollection<PlateSource> plateSources = Instrument.SelectedStorageConfiguration.PlateSources;
            for (int i = 0; i < plateSources.Count; i++)
            {
                PlateSource source = GetPlateSource(i);
                if (!(source is RandomAccessHotel))
                {
                    continue;
                }
                List<RandomAccessContent> list = randomAccessContents.Where((RandomAccessContent c) => c.Name == source.Name && !string.IsNullOrWhiteSpace(c.Barcode) && c.Zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string s) => zoneName.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string z) => z == s)) && !c.HasBeenRun && c.IncubationDuration == TimeSpan.FromSeconds(0.0)).ToList();
                if (list.Count > 0)
                {
                    RandomAccessContent randomAccessContent = list.First();
                    position = randomAccessContent.Shelf;
                    plateSourceName = source.Name;
                    barcode = randomAccessContent.Barcode;
                    return;
                }
            }
            throw new InvalidOperationException("Content Manager could not find a hotel to draw from in zone " + zoneName);
        }

        public void FindShelfToLoad(string barcode, string zone, out string plateSourceName, out int position)
        {
            FindPreviousShelf(barcode, zone, throwException: false, out plateSourceName, out position);
            if (!string.IsNullOrEmpty(plateSourceName) || position != -1)
            {
                return;
            }
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (string.IsNullOrWhiteSpace(randomAccessContent.Barcode) && (randomAccessContent.Zone == zone || string.IsNullOrWhiteSpace(zone)))
                {
                    position = randomAccessContent.Shelf;
                    plateSourceName = randomAccessContent.Name;
                    return;
                }
            }
            throw new InvalidOperationException("Content Manager could not find a place to put barcode " + barcode);
        }

        public bool AnyShelvesAvailable(string zone)
        {
            bool result = false;
            LoadContent();
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (string.IsNullOrWhiteSpace(randomAccessContent.Barcode))
                {
                    result = true;
                }
            }
            return result;
        }

        public void FindPreviousShelf(string barcode, string zone, bool throwException, out string plateSourceName, out int position)
        {
            plateSourceName = string.Empty;
            position = -1;
            LoadContent();
            ObservableCollection<RandomAccessContent> randomAccessContents = RandomAccessContents;
            foreach (RandomAccessContent item in randomAccessContents)
            {
                if (item.PreviousBarcode == barcode && string.IsNullOrWhiteSpace(item.Barcode) && (item.Zone == zone || string.IsNullOrWhiteSpace(zone)))
                {
                    position = item.Shelf;
                    plateSourceName = item.Name;
                    return;
                }
            }
            if (randomAccessContents.Any((RandomAccessContent c) => string.IsNullOrWhiteSpace(c.Barcode) && (c.Zone == zone || string.IsNullOrWhiteSpace(zone))))
            {
                RandomAccessContent randomAccessContent = randomAccessContents.Where((RandomAccessContent c) => string.IsNullOrWhiteSpace(c.Barcode) && c.Zone == zone).FirstOrDefault();
                position = randomAccessContent.Shelf;
                plateSourceName = randomAccessContent.Name;
            }
            if (throwException)
            {
                throw new InvalidOperationException("Content Manager could not place barcode " + barcode + " on previous shelf either because it was not found or was occupied.");
            }
        }

        public bool BarcodeHadPreviousShelf(string barcode, out string plateSourceName, out int position, string zone = "ANY_ZONE")
        {
            plateSourceName = string.Empty;
            position = -1;
            LoadContent();
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (randomAccessContent.PreviousBarcode == barcode && string.IsNullOrWhiteSpace(randomAccessContent.Barcode) && (randomAccessContent.Zone == zone || zone == "ANY_ZONE"))
                {
                    position = randomAccessContent.Shelf;
                    plateSourceName = randomAccessContent.Name;
                    return true;
                }
            }
            return false;
        }

        public void FindNextHotelPositionToReturn(string barcode, bool returnToStartIfPossible, string startingPlateSource, bool goToOtherHotelsInZone, bool countUp, int startingPosition, out string plateSourceName, out int position)
        {
            LoadContent();
            ObservableCollection<RandomAccessContent> randomAccessContents = RandomAccessContents;
            if (returnToStartIfPossible)
            {
                foreach (RandomAccessContent item in randomAccessContents)
                {
                    if (item.PreviousBarcode == barcode && string.IsNullOrWhiteSpace(item.Barcode))
                    {
                        position = item.Shelf;
                        plateSourceName = item.Name;
                        return;
                    }
                }
            }
            plateSourceName = "Not set";
            position = -1;
            int indexOfSourceFromRuntimeConfig = GetIndexOfSourceFromRuntimeConfig(PlateSourceType.RandomAccess, AccessType.Get);
            PlateSource source2 = null;
            int plateSourceIndex = GetPlateSourceIndex(startingPlateSource, out source2);
            int num = indexOfSourceFromRuntimeConfig + plateSourceIndex;
            if (!goToOtherHotelsInZone)
            {
                return;
            }
            GetStackZone(startingPlateSource);
            ObservableCollection<PlateSource> plateSources = Instrument.SelectedStorageConfiguration.PlateSources;
            for (int i = num; i < plateSources.Count; i++)
            {
                PlateSource source = GetPlateSource(i);
                if (!(source is RandomAccessHotel))
                {
                    continue;
                }
                List<RandomAccessContent> list = randomAccessContents.Where((RandomAccessContent c) => c.Name == source.Name && !string.IsNullOrWhiteSpace(c.Barcode)).ToList();
                if (list.Count <= 0)
                {
                    continue;
                }
                RandomAccessContent randomAccessContent = list[0];
                foreach (RandomAccessContent item2 in list)
                {
                    if (item2.Shelf < randomAccessContent.Shelf)
                    {
                        randomAccessContent = item2;
                    }
                }
                position = randomAccessContent.Shelf;
                plateSourceName = source.Name;
                if (list.Count == 1)
                {
                    SetIndexOfSource(indexOfSourceFromRuntimeConfig + 1, PlateSourceType.RandomAccess, AccessType.Get);
                }
                return;
            }
            throw new InvalidOperationException("Content Manager could not find a hotel to draw from. Starting source: " + startingPlateSource + " Go to others in zone: " + goToOtherHotelsInZone);
        }

        public void UpdateLIFOContent(int position, int plates)
        {
            LoadContent(forceLoad: true);
            foreach (LIFOContent lIFOContent in LIFOContents)
            {
                if (GetPlateSourceIndex(lIFOContent.Name) == position - 1)
                {
                    int platesInStack = lIFOContent.PlatesInStack;
                    lIFOContent.PlatesInStack = plates;
                    if (plates == 0 && platesInStack > 0)
                    {
                        lIFOContent.Direction = LIFODirection.Output;
                    }
                }
            }
            SaveData.Execute();
        }

        public void UpdateLIFOLabware(int position, string labware, bool onlyIfEmpty)
        {
            LoadContent(forceLoad: true);
            foreach (LIFOContent lIFOContent in LIFOContents)
            {
                if (GetPlateSourceIndex(lIFOContent.Name) == position - 1 && (lIFOContent.PlatesInStack == 0 || !onlyIfEmpty))
                {
                    lIFOContent.Labware = labware;
                }
            }
            SaveData.Execute();
        }

        public void UpdateLIFODirection(int position, LIFODirection direction)
        {
            LoadContent(forceLoad: true);
            foreach (LIFOContent lIFOContent in LIFOContents)
            {
                if (GetPlateSourceIndex(lIFOContent.Name) == position - 1)
                {
                    if (direction == LIFODirection.Input)
                    {
                        lIFOContent.Direction = LIFODirection.Input;
                    }
                    else
                    {
                        lIFOContent.Direction = LIFODirection.Output;
                    }
                }
            }
            SaveData.Execute();
        }

        public virtual LIFOContent GetNextLifoOutput(string zone)
        {
            if (zone.Contains("{"))
            {
                zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Parameters.Variables);
            }
            LoadContent();
            IEnumerable<LIFOContent> source = LIFOContents.Where((LIFOContent c) => c.Zone == zone && c.Direction == LIFODirection.Input && c.PlatesInStack != 0);
            LIFOContent lIFOContent = source.FirstOrDefault((LIFOContent c) => c.PlatesInStack > 0);
            if (lIFOContent != null)
            {
                return lIFOContent;
            }
            return source.FirstOrDefault();
        }

        public LIFOContent GetNextLifoInput(string zone)
        {
            return GetNextLifoInput(zone, string.Empty);
        }

        public LIFOContent GetNextLifoInput(string zone, string labware)
        {
            if (zone.Contains("{"))
            {
                zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Parameters.Variables);
            }
            LoadContent();
            Log.Trace("Looking for input stack in zone " + zone);
            IEnumerable<LIFOContent> enumerable = LIFOContents.Where((LIFOContent c) => c.Zone == zone && c.Direction == LIFODirection.Output && (c.PlatesInStack == -1 || c.PlatesInStack < GetCapacityForStack(c)));
            if (!string.IsNullOrEmpty(labware))
            {
                enumerable = LIFOContents.Where((LIFOContent c) => c.Zone == zone && c.Direction == LIFODirection.Output && (c.PlatesInStack == -1 || c.PlatesInStack < GetCapacityForStack(c)) && (c.Labware == string.Empty || c.Labware == labware));
            }
            Log.Trace("Found " + enumerable.Count() + enumerable);
            LIFOContent lIFOContent = null;
            lIFOContent = ((!enumerable.Any((LIFOContent c) => c.Direction == LIFODirection.Output && c.PlatesInStack > 0)) ? enumerable.FirstOrDefault() : (from c in enumerable
                                                                                                                                                             where c.Direction == LIFODirection.Output && c.PlatesInStack > 0
                                                                                                                                                             orderby c.PlatesInStack descending
                                                                                                                                                             select c).FirstOrDefault());
            if (lIFOContent == null)
            {
                foreach (LIFOContent item in LIFOContents.Where((LIFOContent c) => c.Zone == zone && c.Direction == LIFODirection.Input && c.PlatesInStack == 0))
                {
                    item.Direction = LIFODirection.Output;
                }
                lIFOContent = LIFOContents.Where((LIFOContent c) => c.Zone == zone && c.Direction == LIFODirection.Output && c.PlatesInStack != -1 && c.PlatesInStack < GetCapacityForStack(c) && (c.Labware == string.Empty || c.Labware == labware)).FirstOrDefault();
            }
            if (lIFOContent == null)
            {
                throw new Exception("No stacks available for input");
            }
            SaveData.Execute();
            return lIFOContent;
        }

        public void FindNextStackPositionToGet(string startingPlateSource, bool goToOtherStacksInZone, out string plateSourceName, out int position)
        {
            plateSourceName = "Not set";
            position = -1;
            int indexOfSourceFromRuntimeConfig = GetIndexOfSourceFromRuntimeConfig(PlateSourceType.LIFO, AccessType.Get);
            if (goToOtherStacksInZone)
            {
                PlateSource source = null;
                int plateSourceIndex = GetPlateSourceIndex(startingPlateSource, out source);
                int num = indexOfSourceFromRuntimeConfig + plateSourceIndex;
                string stackZone = GetStackZone(startingPlateSource);
                LoadContent();
                ObservableCollection<LIFOContent> lIFOContents = LIFOContents;
                for (int i = num; i < lIFOContents.Count + num; i++)
                {
                    int num2 = i % lIFOContents.Count;
                    if (!(lIFOContents[num2].Zone == stackZone))
                    {
                        continue;
                    }
                    int platesInStack = lIFOContents[num2].PlatesInStack;
                    if (platesInStack > 0)
                    {
                        plateSourceName = GetPlateStack(num2).Name;
                        position = platesInStack;
                        if (position == 1)
                        {
                            SetIndexOfSource(indexOfSourceFromRuntimeConfig + 1, PlateSourceType.LIFO, AccessType.Get);
                        }
                        break;
                    }
                }
            }
            else
            {
                PlateSource source2 = new PlateSource();
                int plateSourceIndex2 = GetPlateSourceIndex(startingPlateSource, out source2);
                if (plateSourceIndex2 >= LIFOContents.Count)
                {
                    throw new InvalidOperationException("Content manager could not match a content to a plate source");
                }
                LIFOContent lIFOContent = LIFOContents[plateSourceIndex2];
                position = lIFOContent.PlatesInStack;
                if (position <= 0)
                {
                    throw new InvalidOperationException("Content Manager was asked for the position of the next plate to get in stack '" + startingPlateSource + "' but data tables indicate that the stack is empty.");
                }
                plateSourceName = startingPlateSource;
            }
        }

        public void FindNextStackPositionToReplace(string startingPlateSource, int startingPosition, int platesStarted, bool goToOtherStacksInZone, out string plateSourceName, out int position)
        {
            plateSourceName = "Not set";
            position = -1;
            int indexOfSourceFromRuntimeConfig = GetIndexOfSourceFromRuntimeConfig(PlateSourceType.LIFO, AccessType.Return);
            PlateSource source = null;
            int plateSourceIndex = GetPlateSourceIndex(startingPlateSource, out source);
            int num = indexOfSourceFromRuntimeConfig + plateSourceIndex;
            if (goToOtherStacksInZone)
            {
                string stackZone = GetStackZone(startingPlateSource);
                LoadContent();
                ObservableCollection<LIFOContent> lIFOContents = LIFOContents;
                for (int i = num; i < lIFOContents.Count + num; i++)
                {
                    int num2 = i % lIFOContents.Count;
                    if (!(lIFOContents[num2].Zone == stackZone))
                    {
                        continue;
                    }
                    int platesInStack = lIFOContents[num2].PlatesInStack;
                    LIFOStack plateStack = GetPlateStack(num2);
                    if (plateStack == null)
                    {
                        throw new InvalidOperationException("Content Manager found a source at index '" + num2 + "' but it was not a LIFO Stack.");
                    }
                    int capacityForStack = GetCapacityForStack(plateStack);
                    if (platesInStack < capacityForStack)
                    {
                        plateSourceName = plateStack.Name;
                        position = platesInStack + 1;
                        if (position == capacityForStack)
                        {
                            SetIndexOfSource(indexOfSourceFromRuntimeConfig + 1, PlateSourceType.LIFO, AccessType.Return);
                        }
                        break;
                    }
                }
            }
            else
            {
                PlateSource source2 = new PlateSource();
                int plateSourceIndex2 = GetPlateSourceIndex(startingPlateSource, out source2);
                if (plateSourceIndex2 >= LIFOContents.Count)
                {
                    throw new InvalidOperationException("Content manager could not match a content to a plate source");
                }
                LIFOContent lIFOContent = LIFOContents[plateSourceIndex2];
                LIFOStack lIFOStack = source2 as LIFOStack;
                if (lIFOStack == null)
                {
                    throw new InvalidOperationException("Content Manager could not cast source named '" + source2.Name + "' as a LIFO Stack.");
                }
                int capacityForStack2 = GetCapacityForStack(lIFOStack);
                position = lIFOContent.PlatesInStack;
                if (position >= capacityForStack2)
                {
                    throw new InvalidOperationException("Content Manager was asked for the position of the next plate to place in stack '" + startingPlateSource + "' but data tables indicate that the stack is full.");
                }
                plateSourceName = startingPlateSource;
            }
        }

        protected int GetCapacityForStack(LIFOStack plateSource)
        {
            double height = plateSource.Height;
            string labwareName = GetCurrentPlateProcess().LabwareName;
            double stackHeightInMm = LabwareManager.GetStackHeightInMm(labwareName);
            return (int)(height / stackHeightInMm);
        }

        public int GetCapacityForStack(LIFOContent lifoContent)
        {
            LIFOStack lIFOStack = Instrument.SelectedStorageConfiguration.PlateSources.FirstOrDefault((PlateSource s) => s.Name == lifoContent.Name && s is LIFOStack) as LIFOStack;
            if (lIFOStack == null)
            {
                throw new InvalidOperationException("Content Manager could not find a LIFO source to match LIFOContent " + lifoContent.Name);
            }
            return GetCapacityForStack(lIFOStack);
        }

        private WorkcellProcess GetCurrentWorkcellProcess()
        {
            VariableBase assayVariable = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (assayVariable == null)
            {
                throw new InvalidOperationException("ContentManager could not find a variable named " + VariableNameHelper.CurrentWorkcellProcessVariableName);
            }
            WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.Where((WorkcellProcess a) => a.Name == assayVariable.BaseValue).FirstOrDefault();
            if (workcellProcess == null)
            {
                workcellProcess = ProgramManager.CurrentProgram.Assays.FirstOrDefault();
            }
            if (workcellProcess == null)
            {
                throw new InvalidOperationException("Content Manager can not find a workcell process named " + assayVariable.BaseValue);
            }
            return workcellProcess;
        }

        private PlateProcess GetCurrentPlateProcess()
        {
            WorkcellProcess currentWorkcellProcess = GetCurrentWorkcellProcess();
            VariableBase plateProcessVariable = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (plateProcessVariable == null)
            {
                throw new InvalidOperationException("ContentManager could not find a variable named " + VariableNameHelper.CurrentPlateProcessVariableName);
            }
            PlateProcess plateProcess = GetCurrentWorkcellProcess().SubProcesses.Where((Process p) => p.Name == plateProcessVariable.BaseValue).FirstOrDefault() as PlateProcess;
            if (plateProcess == null && currentWorkcellProcess.StartupProcess.Name == plateProcessVariable.BaseValue)
            {
                plateProcess = currentWorkcellProcess.StartupProcess;
            }
            if (plateProcess == null && currentWorkcellProcess.ShutdownProcess.Name == plateProcessVariable.BaseValue)
            {
                plateProcess = currentWorkcellProcess.ShutdownProcess;
            }
            if (plateProcess == null)
            {
                throw new InvalidOperationException("Content Manager can not find a plate process named " + plateProcessVariable.BaseValue);
            }
            return plateProcess;
        }

        public void ResetLifoStacks()
        {
            foreach (LIFOContent lIFOContent2 in LIFOContents)
            {
                lIFOContent2.PlatesInStack = 0;
                lIFOContent2.Direction = LIFODirection.Input;
            }
            LIFOContent lIFOContent = LIFOContents.LastOrDefault();
            if (lIFOContent != null)
            {
                lIFOContent.Direction = LIFODirection.Output;
            }
        }

        private string GetVariableNameOfGetStackIndex(string currentAssayName = "Use Name Of Current Running Assay Based On Variable", string currentPlateProcessName = "Use Name Of Current Running Plate Process Based On Variable")
        {
            string assayName = ((currentAssayName == "Use Name Of Current Running Assay Based On Variable") ? GetCurrentWorkcellProcess().Name : currentAssayName);
            string plateProcessName = ((currentPlateProcessName == "Use Name Of Current Running Plate Process Based On Variable") ? GetCurrentPlateProcess().Name : currentPlateProcessName);
            return RuntimeConfigurationManager.GetProcessSpecificName(assayName, plateProcessName, Instrument.InstanceName + " Get Stack Index");
        }

        private string GetVariableNameOfReturnStackIndex(string currentAssayName = "Use Name Of Current Running Assay Based On Variable", string currentPlateProcessName = "Use Name Of Current Running Plate Process Based On Variable")
        {
            string assayName = ((currentAssayName == "Use Name Of Current Running Assay Based On Variable") ? GetCurrentWorkcellProcess().Name : currentAssayName);
            string plateProcessName = ((currentPlateProcessName == "Use Name Of Current Running Plate Process Based On Variable") ? GetCurrentPlateProcess().Name : currentPlateProcessName);
            return RuntimeConfigurationManager.GetProcessSpecificName(assayName, plateProcessName, Instrument.InstanceName + " Return Stack Index");
        }

        private string GetVariableNameOfGetHotelIndex(string currentAssayName = "Use Name Of Current Running Assay Based On Variable", string currentPlateProcessName = "Use Name Of Current Running Plate Process Based On Variable")
        {
            string assayName = ((currentAssayName == "Use Name Of Current Running Assay Based On Variable") ? GetCurrentWorkcellProcess().Name : currentAssayName);
            string plateProcessName = ((currentPlateProcessName == "Use Name Of Current Running Plate Process Based On Variable") ? GetCurrentPlateProcess().Name : currentPlateProcessName);
            return RuntimeConfigurationManager.GetProcessSpecificName(assayName, plateProcessName, Instrument.InstanceName + " Get Hotel Index");
        }

        private string GetVariableNameOfReturnHotelIndex(string currentAssayName = "Use Name Of Current Running Assay Based On Variable", string currentPlateProcessName = "Use Name Of Current Running Plate Process Based On Variable")
        {
            string assayName = ((currentAssayName == "Use Name Of Current Running Assay Based On Variable") ? GetCurrentWorkcellProcess().Name : currentAssayName);
            string plateProcessName = ((currentPlateProcessName == "Use Name Of Current Running Plate Process Based On Variable") ? GetCurrentPlateProcess().Name : currentPlateProcessName);
            return RuntimeConfigurationManager.GetProcessSpecificName(assayName, plateProcessName, Instrument.InstanceName + " Return Hotel Index");
        }

        private int GetIndexOfSourceFromRuntimeConfig(PlateSourceType sourceType, AccessType accessType)
        {
            return GetIndexOfSourceFromRuntimeConfig(sourceType, accessType, null);
        }

        private int GetIndexOfSourceFromRuntimeConfig(PlateSourceType sourceType, AccessType accessType, Process process)
        {
            string text = "None found";
            text = ((sourceType == PlateSourceType.LIFO) ? ((accessType != 0) ? GetVariableNameOfReturnStackIndex() : ((process == null) ? GetVariableNameOfGetStackIndex() : GetVariableNameOfGetStackIndex(GetAssayNameFromProcess(process), GetPlateProcessNameFromProcess(process)))) : ((accessType != 0) ? GetVariableNameOfReturnHotelIndex() : ((process == null) ? GetVariableNameOfGetHotelIndex() : GetVariableNameOfGetHotelIndex(GetAssayNameFromProcess(process), GetPlateProcessNameFromProcess(process)))));
            string value = RuntimeConfigurationManager.GetValue(text);
            int result = -1;
            if (!int.TryParse(value, out result))
            {
                throw new InvalidOperationException("ContentManager could not parse " + value + " to an integer");
            }
            return result;
        }

        private string GetAssayNameFromProcess(Process process)
        {
            if (process is PlateProcess)
            {
                return process.Parent.Name;
            }
            if (process is WorkcellProcess)
            {
                return process.Name;
            }
            if (process is PoolProcess)
            {
                return process.Parent.Parent.Name;
            }
            if (process.Parent is PoolProcess)
            {
                return process.Parent.Parent.Parent.Name;
            }
            if (process.Parent is PlateProcess)
            {
                return process.Parent.Parent.Name;
            }
            throw new InvalidOperationException("Could not find WorkcellProcess name.");
        }

        private string GetPlateProcessNameFromProcess(Process process)
        {
            if (process is PlateProcess)
            {
                return process.Name;
            }
            if (process is PoolProcess)
            {
                return process.Parent.Name;
            }
            if (process.Parent is PoolProcess)
            {
                return process.Parent.Parent.Name;
            }
            if (process.Parent is PlateProcess)
            {
                return process.Parent.Name;
            }
            throw new InvalidOperationException("Could not find PlateProcess name.");
        }

        private void SetIndexOfSource(int index, PlateSourceType sourceType, AccessType accessType)
        {
            string text = "None found";
            text = ((sourceType == PlateSourceType.LIFO) ? ((accessType != 0) ? GetVariableNameOfReturnStackIndex() : GetVariableNameOfGetStackIndex()) : ((accessType != 0) ? GetVariableNameOfReturnHotelIndex() : GetVariableNameOfGetHotelIndex()));
            RuntimeConfigurationManager.SetVariable(text, index.ToString());
        }

        public void CreateGetStackIndexVariable(string assayName, string plateProcessName)
        {
            RuntimeConfigurationManager.SetOrAddVariable(GetVariableNameOfGetStackIndex(assayName, plateProcessName), "0", "0");
        }

        public void CreateReturnStackIndexVariable(string assayName, string plateProcessName)
        {
            RuntimeConfigurationManager.SetOrAddVariable(GetVariableNameOfReturnStackIndex(assayName, plateProcessName), "0", "0");
        }

        public void CreateGetHotelIndexVariable(string assayName, string plateProcessName)
        {
            RuntimeConfigurationManager.SetOrAddVariable(GetVariableNameOfGetHotelIndex(assayName, plateProcessName), "0", "0");
        }

        public void CreateReturnHotelIndexVariable(string assayName, string plateProcessName)
        {
            RuntimeConfigurationManager.SetOrAddVariable(GetVariableNameOfReturnHotelIndex(assayName, plateProcessName), "0", "0");
        }

        private string GetHotelZone(string startingPlateSource)
        {
            AddColumnForHasBeenRun();
            return RuntimeDataManager.GetValue2(RandomAccessTableName, "Hotel", startingPlateSource, "Zone") ?? throw new InvalidOperationException("ContentManager could not get the zone for hotel " + startingPlateSource);
        }

        private string GetStackZone(string startingPlateSource)
        {
            return RuntimeDataManager.GetValue2(LIFOTableName, "Stack", startingPlateSource, "Zone") ?? throw new InvalidOperationException("ContentManager could not get the zone for stack " + startingPlateSource);
        }

        public int GetPlateSourceIndex(string plateSourceName, out PlateSource source)
        {
            source = Instrument.SelectedStorageConfiguration.PlateSources.Where((PlateSource ps) => ps.Name == plateSourceName).FirstOrDefault();
            if (source == null)
            {
                throw new InvalidOperationException("Content manager could not find a plate source named " + plateSourceName);
            }
            return Instrument.SelectedStorageConfiguration.PlateSources.IndexOf(source);
        }

        public int GetPlateSourceIndex(string sourceName)
        {
            PlateSource plateSource = Instrument.SelectedStorageConfiguration.PlateSources.Where((PlateSource ps) => ps.Name == sourceName).FirstOrDefault();
            if (plateSource == null)
            {
                throw new InvalidOperationException("Content manager could not find a plate source named " + sourceName);
            }
            return Instrument.SelectedStorageConfiguration.PlateSources.IndexOf(plateSource);
        }

        public LIFOStack GetPlateStack(int lifoIndex)
        {
            int num = 0;
            foreach (PlateSource plateSource in Instrument.SelectedStorageConfiguration.PlateSources)
            {
                if (num == lifoIndex && plateSource is LIFOStack)
                {
                    return plateSource as LIFOStack;
                }
                if (plateSource is LIFOStack)
                {
                    num++;
                }
            }
            throw new InvalidOperationException("Cannot match a source to the LIFO content index of " + lifoIndex + " for instrument " + Instrument.InstanceName);
        }

        public RandomAccessHotel GetPlateHotel(int randomAccessIndex)
        {
            int num = 0;
            foreach (PlateSource plateSource in Instrument.SelectedStorageConfiguration.PlateSources)
            {
                if (num == randomAccessIndex && plateSource is RandomAccessHotel)
                {
                    return plateSource as RandomAccessHotel;
                }
                if (plateSource is RandomAccessHotel)
                {
                    num++;
                }
            }
            throw new InvalidOperationException("Cannot match a source to the random access content index of " + randomAccessIndex + " for instrument " + Instrument.InstanceName);
        }

        public PlateSource GetPlateSource(int plateSourcesIndex)
        {
            PlateSource plateSource = null;
            if (Instrument.SelectedStorageConfiguration.PlateSources.Count > plateSourcesIndex)
            {
                return Instrument.SelectedStorageConfiguration.PlateSources[plateSourcesIndex];
            }
            throw new InvalidOperationException("Cannot find plate source index " + plateSourcesIndex + " as the plate source count is " + Instrument.SelectedStorageConfiguration.PlateSources.Count);
        }

        public PlateSource GetPlateSource(string plateSourceName)
        {
            return Instrument.SelectedStorageConfiguration.PlateSources.Where((PlateSource ps) => ps.Name == plateSourceName).FirstOrDefault() ?? throw new InvalidOperationException("Content manager could not find a plate source named " + plateSourceName);
        }

        public string GetLabwareName(PlateSource plateSource)
        {
            foreach (LIFOContent lIFOContent in LIFOContents)
            {
                if (lIFOContent.Name == plateSource.Name)
                {
                    if (lIFOContent.Labware == null)
                    {
                        return string.Empty;
                    }
                    return lIFOContent.Labware;
                }
            }
            foreach (RandomAccessContent randomAccessContent in RandomAccessContents)
            {
                if (randomAccessContent.Name == plateSource.Name)
                {
                    if (randomAccessContent.Labware == null)
                    {
                        return string.Empty;
                    }
                    return randomAccessContent.Labware;
                }
            }
            throw new InvalidOperationException("Could not match plate source named '" + plateSource.Name + "' with a LIFO or Random Access content");
        }

        public string GetNextBarcode()
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Content Manager could not find a variable named '" + VariableNameHelper.CurrentWorkcellProcessVariableName + "'");
            }
            VariableBase variableBase2 = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Content Manager could not find a variable named '" + VariableNameHelper.CurrentPlateProcessVariableName + "'");
            }
            string tableName = RuntimeDataManager.CleanName(variableBase.BaseValue + " " + variableBase2.BaseValue + "_Runtime");
            IEnumerable<string[]> allRows = RuntimeDataManager.GetAllRows(tableName, new string[1] { "Barcode" });
            int num = 1;
            foreach (string[] item in allRows)
            {
                if (item.Length != 0 && (item[0] == variableBase2.BaseValue + " " + num || item[0] == variableBase2.BaseValue + num))
                {
                    num++;
                }
            }
            return variableBase2.BaseValue + " " + num;
        }

        public string DeQueueBarcode(string tableName)
        {
            return DeQueueBarcode(tableName, "");
        }

        public string DeQueueBarcode(string tableName, string barcodeToRemove)
        {
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<PlateInQueue>(tableName);
            }
            ObservableDataTableCollection<PlateInQueue> observableDataTableCollection = RuntimeDataManager.LoadCollectionFromTable<PlateInQueue>(tableName);
            if (!observableDataTableCollection.Any())
            {
                throw new InvalidOperationException("Content Manager could find a queued barcode in table " + tableName + ".");
            }
            PlateInQueue plateInQueue = observableDataTableCollection.First();
            if (!string.IsNullOrWhiteSpace(barcodeToRemove))
            {
                plateInQueue = observableDataTableCollection.Where((PlateInQueue p) => p.Barcode == barcodeToRemove).FirstOrDefault();
                if (plateInQueue == null)
                {
                    throw new InvalidOperationException("Content Manager could find the queued barcode '" + barcodeToRemove + "' in table " + tableName + ".");
                }
            }
            observableDataTableCollection.Remove(plateInQueue);
            return plateInQueue.Barcode;
        }

        public void GetLocationOfPlateInHotel(string barcode, out string plateSourceName, out int shelf, out bool plateWasHere)
        {
            plateWasHere = false;
            plateSourceName = string.Empty;
            shelf = -1;
            LoadContent();
            RandomAccessContent randomAccessContent = RandomAccessContents.Where((RandomAccessContent c) => c.Barcode == barcode).FirstOrDefault();
            if (randomAccessContent != null)
            {
                plateSourceName = randomAccessContent.Name;
                shelf = randomAccessContent.Shelf;
            }
            else
            {
                randomAccessContent = RandomAccessContents.Where((RandomAccessContent c) => c.PreviousBarcode == barcode).FirstOrDefault();
            }
            if (randomAccessContent != null)
            {
                plateWasHere = true;
                return;
            }
            throw new InvalidOperationException("Content Manager could not find plate " + barcode + " and no previous barcode by that name was found.");
        }

        public string GetBarcodeAtLocation(RandomAccessHotel plateSource, int shelf)
        {
            string header = "Hotel";
            string randomAccessTableName = RandomAccessTableName;
            if (!LineExists(header, plateSource.Name, randomAccessTableName))
            {
                throw new InvalidOperationException("Content Manager could could not find plate to verify in table: " + randomAccessTableName + " hotel: " + plateSource.Name + " shelf: " + shelf);
            }
            List<string[]> list = RuntimeDataManager.GetAllRows(randomAccessTableName, new string[4] { "Hotel", "Shelf", "Barcode", "Zone" }).ToList();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Length >= 3 && list[i][0] == plateSource.Name && list[i][1] == shelf.ToString())
                {
                    return list[i][2];
                }
            }
            return string.Empty;
        }

        public bool AnyQueuedBarcodes(string tableName, out string barcode)
        {
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<PlateInQueue>(tableName);
            }
            ObservableDataTableCollection<PlateInQueue> source = RuntimeDataManager.LoadCollectionFromTable<PlateInQueue>(tableName);
            barcode = (from p in source
                       where ReadyToComeOutOfQueue(p)
                       select p.Barcode).FirstOrDefault();
            return !string.IsNullOrEmpty(barcode);
        }

        private bool ReadyToComeOutOfQueue(PlateInQueue plate)
        {
            if (!string.IsNullOrWhiteSpace(plate.Time))
            {
                DateTime time = DateTime.MinValue;
                if (!Clock.Get().TryParse(plate.Time, out time) && !DateTime.TryParse(plate.Time, out time))
                {
                    return false;
                }
                if (time <= Clock.Get().Now)
                {
                    return true;
                }
                return false;
            }
            return true;
        }

        public void EnQueueBarcode(string tableName, string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                throw new InvalidOperationException(Instrument.InstanceName + " - cannot enqueue blank barcode");
            }
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<PlateInQueue>(tableName);
            }
            RuntimeDataManager.LoadCollectionFromTable<PlateInQueue>(tableName).Add(new PlateInQueue
            {
                Barcode = barcode,
                Sync = true
            });
        }

        public void EnQueueBarcodes(string tableName, List<string> barcodes)
        {
            if (barcodes.Count < 1)
            {
                throw new InvalidOperationException(Instrument.InstanceName + " - cannot enque blank barcode");
            }
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<PlateInQueue>(tableName);
            }
            ObservableDataTableCollection<PlateInQueue> observableDataTableCollection = RuntimeDataManager.LoadCollectionFromTable<PlateInQueue>(tableName);
            int num = 0;
            foreach (string barcode in barcodes)
            {
                PlateInQueue plateInQueue = new PlateInQueue();
                plateInQueue.Barcode = barcode;
                plateInQueue.Sync = true;
                observableDataTableCollection.Insert(num, plateInQueue);
                num += 2;
                if (num >= observableDataTableCollection.Count())
                {
                    num = observableDataTableCollection.Count;
                }
            }
        }

        public void ExecuteSaveData()
        {
            SaveData.Execute();
        }
    }
}
