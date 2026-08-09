using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Serialization;
using BioFoundry.StorageBaseDrvier.Editor.Basic;
using BioFoundry.StorageBaseDrvier.Views;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common;
using BioFoundry.ApplicationManager.Instruments;
using Prism.Commands;
using BioFoundry.ApplicationManager.Loggers;
using Process = BioFoundry.ApplicationManager.Processes.Process;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.StorageBaseDrvier.Processes;
using BioFoundry.Controls.Languages;

namespace BioFoundry.StorageBaseDrvier
{
    public class UniversalStorageInstrument : Instrument
    {
        public const string HotelIconImageUri = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";

        public const string StackIconImageUri = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitStack.png";

        public const string TopDownImageUri = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/pie.png";

        private static ConfigurationManager ConfigurationManagerPrivate;

        private string PatternFilePathPrivate;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ProgramManager ProgramManagerPrivate;

        private StorageManager StorageManagerPrivate;

        public static string[] PickListColumns = new string[4] { "Barcode", "Hotel", "Shelf", "Complete" };

        private List<string> ContentsTableColumns = new List<string> { "Barcode", "Hotel", "Shelf", "Previous_Hotel", "Previous_Shelf", "In_Time", "Desired_Duration" };

        private Dictionary<string, DateTime> ZoneGetTimesPrivate = new Dictionary<string, DateTime>();

        private RuntimeOrderStarterWindow OrderScreen;

        private IDisposable barcodeChangedSubscription;

        private ConfigurationManager ConfigurationManager
        {
            get
            {
                if (ConfigurationManagerPrivate == null)
                {
                    ConfigurationManagerPrivate = ProgramManager.CurrentProgram.LocalConfigurationManager;
                }
                return ConfigurationManagerPrivate;
            }
        }

        public string PatternFilePath
        {
            get
            {
                if (PatternFilePathPrivate == null)
                {
                    PatternFilePathPrivate = ConfigurationManager.GetOrDefault<string>(GetConfigurationManagerPatternFileKey(base.InstanceName), string.Empty);
                }
                return PatternFilePathPrivate;
            }
            set
            {
                if (PatternFilePathPrivate != value)
                {
                    StorageManager.ClearPatternFileShelves();
                    PatternFilePathPrivate = value;
                    ConfigurationManager.Set<string>(GetConfigurationManagerPatternFileKey(), value);
                    RaisePropertyChanged("PatternFilePath");
                }
            }
        }

        [XmlIgnore]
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

        [XmlIgnore]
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

        [XmlIgnore]
        public StorageManager StorageManager
        {
            get
            {
                if (base.IsLinkable && base.Linked && !string.IsNullOrEmpty(base.LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == base.LinkedTo);
                    if (instrument != null && instrument is UniversalStorageInstrument)
                    {
                        return (instrument as UniversalStorageInstrument).StorageManager;
                    }
                }
                return StorageManagerPrivate;
            }
            set
            {
                if (base.IsLinkable && base.Linked && !string.IsNullOrEmpty(base.LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == base.LinkedTo);
                    if (instrument != null && instrument is UniversalStorageInstrument)
                    {
                        if ((instrument as UniversalStorageInstrument).StorageManager != value)
                        {
                            (instrument as UniversalStorageInstrument).StorageManager = value;
                            RaisePropertyChanged("StorageManager");
                        }
                        return;
                    }
                }
                SetProperty(ref StorageManagerPrivate, value);
            }
        }

        [Obsolete]
        public override ContentManager ContentManager
        {
            get
            {
                return null;
            }
            set
            {
                if (value != null)
                {
                    throw new InvalidOperationException("ContentManager is deprecated and cannot be set or used in UniversalStorageInstrument");
                }
            }
        }

        public string ContentsTableName => RuntimeDataManager.CleanName(base.InstanceName + "_Contents");

        public string PickListTableName => RuntimeDataManager.CleanName(base.InstanceName + "_Pick_List");

        [XmlIgnore]
        public Dictionary<string, DateTime> ZoneGetTimes
        {
            get
            {
                return ZoneGetTimesPrivate;
            }
            set
            {
                SetProperty(ref ZoneGetTimesPrivate, value);
            }
        }



        //[XmlIgnore]
        //public bool CycleTest
        //{
        //    get
        //    {

        //        return base.Parameters.GetValue<bool>("CycleTest");
        //    }
        //    set
        //    {
        //        if (base.Parameters.GetValue<bool>("CycleTest") != value)
        //        {
        //            base.Parameters.SetValue("CycleTest", value);
        //            OnPropertyChanged("CycleTest");
        //        }
        //    }
        //}

        private string GetConfigurationManagerPatternFileKey(string instrumentName = null)
        {
            return (instrumentName ?? base.InstanceName) + ".PatternFile";
        }

        public UniversalStorageInstrument()
        {
            StorageManager = new StorageManager(this, HardwareStorageType.StacksAndHotels);
            ContentManager = null;
            base.MinimumSupportedBioFoundryVersion = "1.0.0";
            base.Category = InstrumentCategory.Storage;
            ConfigurationManagerPrivate = null;
            base.PropertiesButtons.Add(new PropertiesButton
            {
                Name = "Configure",
                ToolTip = "Configure Storage",
                Command = new XRelayCommand<object>(delegate
                {
                    if (base.Linked && !string.IsNullOrEmpty(base.LinkedTo))
                    {
                        MessageBox.Show("You can not edit the configuration of a storage that is linked to another. If you need to configure this storage you will need to un-link it first." + Environment.NewLine + "If your goal is to change the layout image use the Configure dropdown above, not the Configure button." + Environment.NewLine, "Linked Storage");
                    }
                    else
                    {
                        Program currentProgram = ProgramManager.CurrentProgram;
                        BuildDataTables(currentProgram, RuntimeDataManager);
                        StorageManager.DataTableHelper.CreateShelfAndStackRows();
                        LaunchStorageConfiguration();
                        StorageManager.DataTableHelper.CreateShelfAndStackRows();
                    }
                })
            });
            base.PropertiesButtons.Add(new PropertiesButton
            {
                Name = "Content",
                ToolTip = "Edit Content",
                Command = new XRelayCommand<object>(delegate
                {
                    try
                    {
                        StorageManager.DataTableHelper.CreateShelfAndStackRows();
                        LaunchStorageContentView();
                    }
                    catch (Exception ex)
                    {
                        string text = ex.Message;
                        if (ex.InnerException != null)
                        {
                            text = text + " Inner: " + ex.InnerException.Message;
                        }
                        Log.LogException(ex, "Error while trying to open the content editor for " + base.InstanceName);
                        MessageBox.Show(text, LanguageManager.Instance.GetLangValue("Error loading Content Editor"));
                    }
                })
            });
            base.RunTimeButton = new PropertiesButton
            {
                Name = "Content",
                ToolTip = "Edit Content",
                Command = new XRelayCommand<object>(delegate
                {
                    StorageManager.DataTableHelper.CreateShelfAndStackRows();
                    LaunchStorageContentView();
                })
            };
            if (base.SelectedStorageConfiguration == null && base.StorageConfigurations != null && base.StorageConfigurations.Count > 0)
            {
                base.SelectedStorageConfiguration = base.StorageConfigurations.FirstOrDefault();
            }


            //base.Parameters.Variables.Add(new BooleanVariable("CycleTest", initialValue: false));
        }

        public void ShowOrderScreen()
        {
            UIHelper.RunOnGuiThread((Action)delegate
            {
                if (OrderScreen == null)
                {
                    StorageManager.DataTableHelper.CreateShelfAndStackRows();
                    StorageManager.DataTableHelper.WorkingShelfCollection = new ObservableCollection<ShelfRow>(StorageManager.DataTableHelper.AllShelves);
                    OrderScreen = new RuntimeOrderStarterWindow();
                    OrderScreen.SetStorageManager(StorageManager);
                    ((Window)(object)OrderScreen).Owner = Application.Current.MainWindow;
                    ((Window)(object)OrderScreen).WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    ((Window)(object)OrderScreen).Show();
                    ((Window)(object)OrderScreen).Closed += OrderScreen_Closed;
                }
                else
                {
                    ((UIElement)(object)OrderScreen).Focus();
                }
            });
        }

        private void OrderScreen_Closed(object sender, EventArgs e)
        {
            OrderScreen = null;
        }

        public override void LaunchStorageContentView()
        {
            StorageManager.DataTableHelper.WorkingShelfCollection = new ObservableCollection<ShelfRow>(StorageManager.DataTableHelper.AllShelves);
            StorageManager.DataTableHelper.WorkingStackCollection = new ObservableCollection<StackContentRow>(StorageManager.DataTableHelper.AllStackContents);
            StorageContentEditorWindow view = new StorageContentEditorWindow
            {
                Owner = Application.Current.MainWindow
            };
            ((FrameworkElement)(object)view).Loaded += delegate
            {
                view.Onloaded(this);
            };
            ((Window)(object)view).ShowDialog();
        }

        public override void LoadStorageFromFile(string fileName)
        {
            throw new NotImplementedException();
        }

        public void LoadRandomAccessFromFile(string fileName)
        {
            StorageDataImportFileProcessor.Process(fileName, StorageManager);
        }

        public void ExportRandomAccessToFile(string fileName)
        {
            StorageDataImportFileProcessor.WriteRandomAccessStorageToFile(fileName, StorageManager);
        }

        public void LoadLIFOFromFile(string fileName)
        {
            StorageDataImportFileProcessor.ProcessForLIFO(fileName, StorageManager);
        }

        public void ExportLIFOToFile(string fileName)
        {
            StorageDataImportFileProcessor.WriteLIFOStorageToFile(fileName, StorageManager);
        }

        public override void Initialize()
        {
            base.Initialize();
            StopIsRequested = false;
            if (AppDomain.CurrentDomain.FriendlyName.ToLower().Contains("remote"))
            {
                return;
            }
            if (barcodeChangedSubscription == null)
            {
                barcodeChangedSubscription = BootStrapCache.MessagingService.Subscribe(delegate (BarcodeChangedMessage m)
                {
                    OnBarcodeRenamed(m);
                });
            }
            StorageManager.DataTableHelper.CreateShelfAndStackRows();
            ZoneGetTimes.Clear();
        }

        public override void SimulateInitialization()
        {
            base.SimulateInitialization();
            StopIsRequested = false;
            if (AppDomain.CurrentDomain.FriendlyName.ToLower().Contains("remote"))
            {
                return;
            }
            if (barcodeChangedSubscription == null)
            {
                barcodeChangedSubscription = BootStrapCache.MessagingService.Subscribe(delegate (BarcodeChangedMessage m)
                {
                    OnBarcodeRenamed(m);
                });
            }
            ZoneGetTimes.Clear();
        }

        public override void Shutdown()
        {
            base.Shutdown();
            if (barcodeChangedSubscription != null)
            {
                barcodeChangedSubscription.Dispose();
                barcodeChangedSubscription = null;
            }
        }

        public override void SimulateShutDown()
        {
            base.SimulateShutDown();
            if (barcodeChangedSubscription != null)
            {
                barcodeChangedSubscription.Dispose();
                barcodeChangedSubscription = null;
            }
        }

        public override void ClearHotels()
        {
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    foreach (ShelfRow allShelf in StorageManager.AllShelves)
                    {
                        allShelf.Barcode = string.Empty;
                        allShelf.IncubationStart = default(DateTime);
                        allShelf.IncubationDuration = default(TimeSpan);
                    }
                }
            }
        }

        public override void ClearHotels(string zone)
        {
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    foreach (ShelfRow allShelf in StorageManager.AllShelves)
                    {
                        if (allShelf.Zone == zone)
                        {
                            allShelf.Barcode = string.Empty;
                            allShelf.IncubationStart = default(DateTime);
                            allShelf.IncubationDuration = default(TimeSpan);
                        }
                    }
                }
            }
        }

        public override void ClearStacks()
        {
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    foreach (StackContentRow allStackContent in StorageManager.AllStackContents)
                    {
                        allStackContent.Plates_In_Stack = 0;
                    }
                }
            }
        }

        public override void ClearStacks(string zone)
        {
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    foreach (StackContentRow allStackContent in StorageManager.AllStackContents)
                    {
                        if (allStackContent.Zone == zone)
                        {
                            allStackContent.Plates_In_Stack = 0;
                        }
                    }
                }
            }
        }

        public override void FillStacks(string zone, string labware, int plates)
        {
            FillStacks(zone, labware, plates, isSelaed: false, isLidded: false);
        }

        public override void FillStacks(string zone, string labware, int plates, bool isSelaed, bool isLidded)
        {
            if (StorageManager == null)
            {
                throw new InvalidOperationException("Storage Manager is null");
            }
            foreach (StackContentRow item in StorageManager.AllStackContents.Where((StackContentRow s) => StorageManager.ZonesMatch(zone, s.Zone)).ToList())
            {
                int num = Math.Min(item.GetStackCapacity(labware), plates);
                plates -= num;
                item.Labware = labware;
                item.Plates_Sealed = isSelaed;
                item.Plates_Lidded = isLidded;
                item.Direction = "Input";
                item.Plates_In_Stack = num;
            }
        }

        public override void FillHotels(string zone, List<string> plates)
        {
            if (StorageManager.AllShelves.Count < plates.Count)
            {
                throw new InvalidOperationException("Could not populate zone '" + zone + " with plates since the number of shelves was less than the specified list of plates");
            }
            List<ShelfRow> list = StorageManager.AllShelves.Where((ShelfRow s) => s.Zone == zone && string.IsNullOrWhiteSpace(s.Barcode)).ToList();
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < plates.Count; i++)
                    {
                        list[i].Barcode = plates[i];
                    }
                }
            }
        }

        public override void FillHotels(string zone, string rootName, int plates)
        {
            List<string> list = new List<string>();
            for (int i = 1; i <= plates; i++)
            {
                list.Add(rootName + i);
            }
            FillHotels(zone, list);
        }

        public override void FillHotels(string zone, string rootName, int plates, string labware, bool isSealed, bool isLidded)
        {
            List<string> list = new List<string>();
            for (int i = 1; i <= plates; i++)
            {
                list.Add(rootName + i);
            }
            FillHotels(zone, list, labware, isSealed, isLidded);
        }

        private void FillHotels(string zone, List<string> plates, string labware, bool isSealed, bool isLidded)
        {
            if (StorageManager == null)
            {
                return;
            }
            if (StorageManager.AllShelves.Count < plates.Count)
            {
                throw new InvalidOperationException("Could not populate zone '" + zone + " with plates since the number of shelves was less than the specified list of plates");
            }
            List<ShelfRow> list = StorageManager.AllShelves.Where((ShelfRow s) => s.Zone == zone && string.IsNullOrWhiteSpace(s.Barcode)).ToList();
            lock (RuntimeDataManager.TransactionLocker)
            {
                using (RuntimeDataManager.BeginTransaction())
                {
                    for (int i = 0; i < plates.Count; i++)
                    {
                        list[i].Barcode = plates[i];
                        list[i].Labware = labware;
                        list[i].Is_Sealed = isSealed;
                        list[i].Is_Lidded = isLidded;
                    }
                }
            }
        }

        public override bool ContainsBarcode(string barcode)
        {
            return StorageManager.AllShelves.Any((ShelfRow s) => s.Barcode == barcode);
        }

        public override void LaunchStorageConfiguration()
        {
            DefaultStorageConfigurationView defaultStorageConfigurationView = new DefaultStorageConfigurationView();
            ((FrameworkElement)(object)defaultStorageConfigurationView).DataContext = this;
            ((Window)(object)defaultStorageConfigurationView).Owner = Application.Current.MainWindow;
            ((Window)(object)defaultStorageConfigurationView).ShowDialog();
        }

        public override int GetPlatesInHotelsByZone(string zone)
        {
            if (StorageManager != null)
            {
                return StorageManager.AllShelves.Count((ShelfRow r) => !string.IsNullOrEmpty(r.Barcode) && r.Zone.Split(',').Any((string z) => z == zone));
            }
            return 0;
        }

        public override int GetPlatesInStacksByZone(string zone)
        {
            if (StorageManager != null)
            {
                int num = 0;
                {
                    foreach (StackContentRow item in StorageManager.AllStackContents.Where((StackContentRow s) => s.Zone.Split(',').Any((string z) => z == zone)))
                    {
                        num += item.Plates_In_Stack;
                    }
                    return num;
                }
            }
            return 0;
        }

        protected virtual void OnBarcodeRenamed(BarcodeChangedMessage message)
        {
            foreach (ShelfRow allShelf in StorageManager.AllShelves)
            {
                if (allShelf.Previous_Barcode == message.OldBarcode)
                {
                    allShelf.Previous_Barcode = message.NewBarcode;
                }
            }
        }

        public override void BuildTeachPoints(Action<string> teachPointBuilder)
        {
            if (base.Nests.Count > 0)
            {
                base.BuildTeachPoints(teachPointBuilder);
                return;
            }
            if (!RuntimeDataManager.ContainsTable(StorageManager.DataTableHelper.HotelTableName) || !RuntimeDataManager.ContainsTable(StorageManager.DataTableHelper.StackTableName))
            {
                StorageManager.DataTableHelper.CreateShelfAndStackRows();
            }
            ObservableCollection<ShelfRow> allShelves = StorageManager.AllShelves;
            if (allShelves != null && allShelves.Count > 0)
            {
                foreach (string item in StorageManager.AllShelves.Select((ShelfRow s) => s.Hotel).Distinct())
                {
                    teachPointBuilder("");
                    teachPointBuilder(item + " Scan");
                    teachPointBuilder(item + " Top");
                    teachPointBuilder(item + " Bottom");
                    teachPointBuilder(item + " Retracted");
                    teachPointBuilder(item + " Safe");
                }
            }
            ObservableCollection<StackContentRow> allStackContents = StorageManager.AllStackContents;
            if (allStackContents == null || allStackContents.Count <= 0)
            {
                return;
            }
            foreach (string item2 in StorageManager.AllStackContents.Select((StackContentRow s) => s.Stack).Distinct())
            {
                _ = item2;
                teachPointBuilder("");
                teachPointBuilder(base.InstanceName + " Stack Top");
                teachPointBuilder(base.InstanceName + " Stack Bottom");
                teachPointBuilder(base.InstanceName + " Stack Safe");
            }
        }

        public virtual InstrumentProcess GetEditContentProcess()
        {
            return new EditContentsProcess();
        }

        public override void OnInstrumentRenamed(string oldName, string newName, bool variables, bool sequences, bool teachPoints, bool procedures, bool commands, bool processes, bool tables)
        {
            base.OnInstrumentRenamed(oldName, newName, variables, sequences, teachPoints, procedures, commands, processes, tables);
            if (tables)
            {
                StorageManager.DataTableHelper.RenameDataTables(oldName, newName);
            }
            RegisterZoneProviders();
            HandleRenameOnInstrumentProcessWithZoneProviders(oldName, newName);
            GetConfigurationManagerPatternFileKey(oldName);
            if (ConfigurationManager.ContainsKey(GetConfigurationManagerPatternFileKey(oldName)))
            {
                ConfigurationManager.TryRemove(GetConfigurationManagerPatternFileKey(oldName));
                ConfigurationManager.Set<string>(GetConfigurationManagerPatternFileKey(newName), PatternFilePath);
            }
        }

        private void HandleRenameOnInstrumentProcessWithZoneProviders(string oldName, string newName)
        {
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                foreach (PlateProcess subProcess in assay.SubProcesses)
                {
                    foreach (InstrumentProcess item in from ip in subProcess.GetAllInstrumentProcesses()
                                                       where ip.Instrument == this
                                                       select ip)
                    {
                        foreach (StringVariable item2 in from StringVariable s in item.Strategies.SelectMany((ProcessExecutionStrategy s) => s.Parameters.Variables.Where((VariableBase v) => v is StringVariable))
                                                         where s.Options != null
                                                         select s)
                        {
                            for (int i = 0; i < item2.Options.Count; i++)
                            {
                                if (item2.Options[i] == "[" + oldName + " Zones]")
                                {
                                    item2.Options[i] = "[" + newName + " Zones]";
                                }
                            }
                        }
                    }
                }
            }
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
            RegisterZoneProviders();
        }

        private void RegisterZoneProviders()
        {
            if (ProgramManager?.CurrentProgram != null && ((object)ProgramManager.CurrentProgram).GetType().GetProperties().Any((PropertyInfo p) => p.Name == "DynamicStringOptionsProvider"))
            {
                dynamic currentProgram = ProgramManager.CurrentProgram;
                Func<IEnumerable<string>> func = GetHotelZones;
                Func<IEnumerable<string>> func2 = GetStackZones;
                currentProgram.DynamicStringOptionsProvider.RegisterOptions(base.InstanceName + " Hotel Zones", func);
                currentProgram.DynamicStringOptionsProvider.RegisterOptions(base.InstanceName + " Stack Zones", func2);
            }
        }

        private IEnumerable<string> GetHotelZones()
        {
            return StorageManager.AllShelves.Select((ShelfRow s) => s.Zone).Distinct();
        }

        private IEnumerable<string> GetStackZones()
        {
            return StorageManager.AllStackContents.Select((StackContentRow s) => s.Zone).Distinct();
        }

        public void EnsureQueueAndArchiveTablesExist(string tableName)
        {
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<TimePointWorklistItem>(tableName);
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
                IEnumerableExtensions.ForEach<DataTableDescription>(from t in RuntimeDataManager.GetDataTableDescriptions()
                                                                    where t.Name == tableName
                                                                    select t, (Action<DataTableDescription>)delegate (DataTableDescription t)
                                                                    {
                                                                        t.ClearAtBeginningOfRun = false;
                                                                    });
            }
        }

        [Obsolete]
        public virtual bool AnyQueuedBarcodesReady(WorklistResponseStrategy responseStrategy, string tableName, bool reshuffle, out string barcode, out bool readyBarcodeIsPresent)
        {
            return AnyQueuedBarcodesReady(responseStrategy, tableName, reshuffle, out barcode, out readyBarcodeIsPresent, "");
        }

        public virtual bool AnyQueuedBarcodesReady(WorklistResponseStrategy responseStrategy, string tableName, bool reshuffle, out string barcode, out bool readyBarcodeIsPresent, string batch)
        {
            bool condition = false;
            barcode = string.Empty;
            readyBarcodeIsPresent = false;
            bool flag = false;
            EnsureQueueAndArchiveTablesExist(tableName);
            List<TimePointWorklistItem> list = RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName).ToList();
            if (list == null || list.Count < 1)
            {
                barcode = string.Empty;
                readyBarcodeIsPresent = false;
                return false;
            }
            Trace.WriteLineIf(condition, "AnyQueuedBarcodesReady responseStrategy=" + responseStrategy.ToString() + ", reshuffle = " + reshuffle + ", batch=" + batch);
            Trace.WriteLineIf(condition, "  queue size=" + ((list == null) ? "0" : list.Count.ToString()));
            Trace.WriteLineIf(condition, "  queue: " + string.Join(", ", list.Select((TimePointWorklistItem q) => q.Barcode)));
            List<TimePointWorklistItem> orderedQueue = list.OrderBy((TimePointWorklistItem p) => (!string.IsNullOrWhiteSpace(p.Time)) ? p.ParseTime() : DateTime.MinValue).ToList();
            IEnumerable<TimePointWorklistItem> source = orderedQueue.Where((TimePointWorklistItem item) => (string.IsNullOrWhiteSpace(item.Time) || item.ParseTime() < Clock.Get().Now) && !string.IsNullOrWhiteSpace(item.Barcode));
            TimePointWorklistItem timePointWorklistItem = null;
            TimePointWorklistItem nextInStorageByBatch = null;
            TimePointWorklistItem timePointWorklistItem2 = source.FirstOrDefault((TimePointWorklistItem p) => StorageManager.AllShelves.Any((ShelfRow s) => s.Barcode.Trim() == p.Barcode.Trim()));
            if (string.IsNullOrWhiteSpace(batch))
            {
                timePointWorklistItem = source.FirstOrDefault();
                nextInStorageByBatch = timePointWorklistItem2;
            }
            else
            {
                timePointWorklistItem = source.FirstOrDefault((TimePointWorklistItem p) => p.Batch == batch);
                nextInStorageByBatch = source.FirstOrDefault((TimePointWorklistItem p) => p.Batch == batch && StorageManager.AllShelves.Any((ShelfRow s) => s.Barcode.Trim() == p.Barcode.Trim()));
            }
            Trace.WriteLineIf(condition, "  firstPlate=" + ((timePointWorklistItem == null) ? "null" : timePointWorklistItem.Barcode));
            Trace.WriteLineIf(condition, "  firstPresentPlate=" + ((timePointWorklistItem2 == null) ? "null" : timePointWorklistItem2.Barcode));
            if (timePointWorklistItem == null)
            {
                readyBarcodeIsPresent = false;
                flag = false;
            }
            else if (timePointWorklistItem == timePointWorklistItem2)
            {
                barcode = timePointWorklistItem.Barcode;
                readyBarcodeIsPresent = true;
                flag = true;
            }
            else
            {
                switch (responseStrategy)
                {
                    case WorklistResponseStrategy.Error:
                        readyBarcodeIsPresent = false;
                        flag = true;
                        break;
                    case WorklistResponseStrategy.Wait:
                        readyBarcodeIsPresent = false;
                        flag = false;
                        break;
                    case WorklistResponseStrategy.NextAvailable:
                        if (nextInStorageByBatch == null)
                        {
                            readyBarcodeIsPresent = false;
                            flag = false;
                        }
                        else
                        {
                            barcode = nextInStorageByBatch.Barcode;
                            readyBarcodeIsPresent = true;
                            flag = true;
                        }
                        break;
                    default:
                        if (nextInStorageByBatch != null && responseStrategy == WorklistResponseStrategy.Reshuffle)
                        {
                            if (reshuffle)
                            {
                                IEnumerable<TimePointWorklistItem> enumerable = orderedQueue.Where((TimePointWorklistItem p) => orderedQueue.IndexOf(p) < orderedQueue.IndexOf(nextInStorageByBatch));
                                Trace.WriteLineIf(condition, "  platesToMove " + enumerable.Count() + ": " + string.Join(", ", enumerable.Select((TimePointWorklistItem p) => p.Barcode)));
                                foreach (TimePointWorklistItem plate in enumerable)
                                {
                                    TimePointWorklistItem timePointWorklistItem3 = list.FirstOrDefault((TimePointWorklistItem p) => p.Barcode == plate.Barcode);
                                    if (timePointWorklistItem3 == null)
                                    {
                                        throw new InvalidOperationException("Error while trying to reshuffle plate worklist");
                                    }
                                    list.Remove(timePointWorklistItem3);
                                    list.Add(timePointWorklistItem3);
                                }
                                RuntimeDataManager.ClearTable(tableName);
                                DataTable table = RuntimeDataManager.GetTable(tableName);
                                Trace.WriteLineIf(condition, "  reshuffled queue: " + string.Join(", ", list.Select((TimePointWorklistItem q) => q.Barcode)));
                                foreach (TimePointWorklistItem item in list)
                                {
                                    DataRow dataRow = table.NewRow();
                                    dataRow["Barcode"] = item.Barcode;
                                    dataRow["Time"] = item.Time;
                                    dataRow["Data"] = item.Data;
                                    dataRow["EstimatedDuration"] = item.EstimatedDuration;
                                    dataRow["Batch"] = item.Batch;
                                    table.Rows.Add(dataRow);
                                }
                                RuntimeDataManager.Save(tableName, table);
                            }
                            barcode = nextInStorageByBatch.Barcode;
                            readyBarcodeIsPresent = true;
                            flag = true;
                        }
                        else
                        {
                            barcode = string.Empty;
                            readyBarcodeIsPresent = false;
                            flag = false;
                        }
                        break;
                }
            }
            Trace.WriteLineIf(condition, "  barcode=" + barcode + ", readyBarcodeIsPresent=" + readyBarcodeIsPresent + ", ret=" + flag);
            return flag;
        }

        protected ShelfRow GetShelfToLoad(string zone, string barcode, bool preferOriginalLocation)
        {
            ShelfRow shelfRow = StorageManager.AllShelves.Where((ShelfRow s) => string.IsNullOrWhiteSpace(s.Barcode) && StorageManager.ZonesMatch(zone, s.Zone)).FirstOrDefault();
            ShelfRow shelfRow2 = StorageManager.AllShelves.Where((ShelfRow s) => string.IsNullOrWhiteSpace(s.Barcode) && s.Previous_Barcode == barcode && StorageManager.ZonesMatch(zone, s.Zone)).FirstOrDefault();
            ShelfRow shelfRow3 = shelfRow;
            if (preferOriginalLocation && shelfRow2 != null)
            {
                shelfRow3 = shelfRow2;
            }
            if (shelfRow3 == null)
            {
                throw new InvalidOperationException("Get Shelf To Load could not find available shelf. Barcode: '" + barcode + "'");
            }
            return shelfRow3;
        }

        public override void UpdateBarcode(string hotelName, int shelf, string barcode)
        {
            ShelfRow shelfRow = StorageManager.AllShelves.Where((ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf).FirstOrDefault();
            if (shelfRow != null)
            {
                shelfRow.Barcode = barcode;
                return;
            }
            throw new InvalidOperationException($"{base.InstanceName} could not find hotel '{hotelName}' shelf '{shelf}' to update with barcode '{barcode}'");
        }

        protected ShelfRow FindLastIncubateShelf(string zone, out TimeSpan longestOverdue, out Process previousPlateCommand, out string providingProcess)
        {
            ShelfRow mostOverduePlateLocation = null;
            previousPlateCommand = null;
            providingProcess = null;
            string name = Process.FindCurrentWorkcellProcess().Name;
            Process process = Process.FindCurrentInstrumentProcess();
            PlateProcess plateProcess = Process.FindCurrentPlateProcess();
            Trace.WriteLineIf(condition: false, "FindLastIncubateShelf(" + zone + "): currentInstProcess=" + process.Name + ", plateProcess=" + plateProcess.Name);
            while (process.Parent is PoolProcess)
            {
                process = process.Parent;
                Trace.WriteLineIf(condition: false, "  out of pool process: currentInstProcess=" + process.Name);
            }
            longestOverdue = TimeSpan.FromSeconds(-1.0);
            int num = plateProcess.SubProcesses.IndexOf(process) - 1;
            PoolProcess poolProcess;
            while (true)
            {
                if (num < 0)
                {
                    throw new InvalidOperationException("'Find In Incubation' evaluated an invalid index for the providing process");
                }
                previousPlateCommand = plateProcess.SubProcesses[num];
                if (previousPlateCommand == null)
                {
                    throw new InvalidOperationException("Plate Process '" + plateProcess.Name + "' has a null command element.");
                }
                poolProcess = previousPlateCommand as PoolProcess;
                if (!(previousPlateCommand is WorkflowProcess))
                {
                    break;
                }
                Trace.WriteLineIf(condition: false, "  skipping workflow process");
                num--;
            }
            if (poolProcess != null)
            {
                Trace.WriteLineIf(condition: false, "  search " + poolProcess.SubProcesses.Count + " processes in a pool process");
                foreach (Process item in poolProcess.SubProcesses.Reverse())
                {
                    string text = name + "." + plateProcess.Name + "." + item.Name;
                    if (StorageManager.AnyIncubatingPlates(zone, text, out var mostOverduePlateLocation2, out var mostOverduePlateTime))
                    {
                        Trace.WriteLineIf(condition: false, string.Concat(" longest overdue in process '", item.Name, "' is ", mostOverduePlateTime, " in shelf ", mostOverduePlateLocation2));
                        if (longestOverdue < mostOverduePlateTime)
                        {
                            longestOverdue = mostOverduePlateTime;
                            previousPlateCommand = item;
                            providingProcess = text;
                            mostOverduePlateLocation = mostOverduePlateLocation2;
                        }
                    }
                }
            }
            else
            {
                providingProcess = name + "." + plateProcess.Name + "." + previousPlateCommand.Name;
                StorageManager.AnyIncubatingPlates(zone, providingProcess, out mostOverduePlateLocation, out longestOverdue);
            }
            if (longestOverdue < TimeSpan.Zero)
            {
                Trace.WriteLineIf(condition: false, "  no overdue incubations found.");
                return null;
            }
            Trace.WriteLineIf(condition: false, "  overdue incubation found in " + providingProcess + " in shelf " + mostOverduePlateLocation);
            return mostOverduePlateLocation;
        }

        public static void RethrowProcessException(string message)
        {
            throw new InvalidOperationException(message)
            {
                Data = {
                {
                    (object)"RETHROW",
                    (object)null
                } }
            };
        }
    }
}
