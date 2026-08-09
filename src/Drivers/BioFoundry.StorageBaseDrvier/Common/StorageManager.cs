using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Instruments;
using Prism.Commands;
using BioFoundry.Controls.Languages;

namespace BioFoundry.StorageBaseDrvier
{
    public class StorageManager : BindableBase
    {
        public class Content : BindableBase
        {
            private string ZonePrivate; 
            private bool IsSelectedPrivate; 
            private string LabwarePrivate = string.Empty;

            public string Name { get; set; }

            public bool IsSelected
            {
                get
                {
                    return IsSelectedPrivate;
                }
                set
                {
                  SetProperty(ref IsSelectedPrivate,value);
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

            public static List<string> AllLabware => new string[1] { "" }.Concat(BootStrapper.GetInstance<LabwareManager>().Labware.Select((LabwareDefinition l) => l.Name)).ToList();

            public virtual void Clear()
            {
            }
             
        }

        private IMessagingService MessagingServicePrivate;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ProgramManager ProgramManagerPrivate;

        private RuntimeConfigurationManager RuntimeConfigurationManagerPrivate;

        private LabwareManager LabwareManagerPrivate;

        private StorageDataTableHelper DataTableHelperPrivate;

        private Instrument InstrumentPrivate;

        private ObservableCollection<ShelfRow> AllShelvesPrivate;

        private List<ShelfRow> PatternFileShelvesPrivate;

        private string ZonePrivate;

        private string LabwarePrivate;

        private bool IsLiddedPrivate;

        private bool IsSealedPrivate;

        private string SequenceTextPrivate;

        private bool StackPlatesSealedPrivate;

        private bool StackPlatesLiddedPrivate;

        public static string DefaultZoneOptions = "Zone 1,Zone 2,Source,Destination,Intermediate,Copies,Tips,Assay Plates,Enzyme Plates,Protien Plates,Crystal Plates";

        private ObservableCollection<string> _ZoneOptions;

        public static string DefaultPlateBarcodeOptions = "Plate ,Source ,Destination ,Intermediate ,Copies ,Tips ,Assay Plate ,Enzyme Plate ,Protien Plate ,Crystal Plate ";

        private ObservableCollection<string> _PlateBarcodeOptions;

        private Dictionary<string, bool?> MorePlatesInZoneCache = new Dictionary<string, bool?>();

        private Dictionary<string, bool?> MoreHoldPlatesInZoneCache = new Dictionary<string, bool?>();

        private const bool TRACE_INCUBATION = true;

        private int StackPlateIndex;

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

        public StorageDataTableHelper DataTableHelper
        {
            get
            {
                return DataTableHelperPrivate;
            }
            set
            {
                SetProperty(ref DataTableHelperPrivate, value);
            }
        }

        public Instrument Instrument
        {
            get
            {
                return InstrumentPrivate;
            }
            set
            {
                SetProperty(ref InstrumentPrivate, value);
            }
        }

        public ObservableCollection<ShelfRow> AllShelves
        {
            get
            {
                if (AllShelvesPrivate == null)
                {
                    AllShelvesPrivate = UpdateAllShelves();
                }
                return AllShelvesPrivate;
            }
        }

        public List<ShelfRow> PatternFileShelves
        {
            get
            {
                if (PatternFileShelvesPrivate == null)
                {
                    PatternFileShelvesPrivate = LoadPatternFile();
                }
                return PatternFileShelvesPrivate;
            }
        }

        public ObservableCollection<StackContentRow> AllStackContents => DataTableHelper.AllStackContents;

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

        public ObservableCollection<string> ZoneOptions
        {
            get
            {
                if (_ZoneOptions == null)
                {
                    _ZoneOptions = new ObservableCollection<string>(from z in BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault<string>("Storage Zone Options", DefaultZoneOptions).Split(',')
                                                                    select z.Trim());
                }
                return _ZoneOptions;
            }
            set
            {
                _ZoneOptions = value;
                RaisePropertyChanged("ZoneOptions");
            }
        }

        public ObservableCollection<string> PlateBarcodeOptions
        {
            get
            {
                if (_PlateBarcodeOptions == null)
                {
                    _PlateBarcodeOptions = new ObservableCollection<string>(BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault<string>("Storage Plate Barcode Options", DefaultPlateBarcodeOptions).Split(','));
                }
                return _PlateBarcodeOptions;
            }
            set
            {
                _PlateBarcodeOptions = value;
                RaisePropertyChanged("PlateBarcodeOptions");
            }
        }

        public XRelayCommand SetZone { get; private set; }

        public XRelayCommand SetLabware { get; private set; }

        public XRelayCommand SetLIFOZone { get; private set; }

        public XRelayCommand SetLIFOLabware { get; private set; }

        public XRelayCommand SetIsLidded { get; private set; }

        public XRelayCommand SetIsSealed { get; private set; }

        public XRelayCommand SetStackPlatesSealed { get; private set; }

        public XRelayCommand SetStackPlatesLidded { get; private set; }

        public XRelayCommand GenerateBarcodeSequence { get; private set; }

        public static List<string> AllLabware => new string[1] { "" }.Concat(BootStrapper.GetInstance<LabwareManager>().Labware.Select((LabwareDefinition l) => l.Name)).ToList();

        public StorageConfiguration SelectedStorageConfiguration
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
                    RaisePropertyChanged("SelectedStorageConfiguration");
                    DataTableHelper.FireOnPropertyChanged("AllShelves");
                    DataTableHelper.FireOnPropertyChanged("TypeSelectorVisibility");
                }
            }
        }

        public void ClearPatternFileShelves()
        {
            PatternFileShelvesPrivate = null;
        }

        public ObservableCollection<ShelfRow> UpdateAllShelves()
        {
            if (PatternFileShelves == null)
            {
                return DataTableHelper.AllShelves;
            }
            return new ObservableCollection<ShelfRow>(ProcessPatternFileShelves());
        }

        public StorageManager(Instrument instrument, HardwareStorageType hardwareType)    
        { 
            Instrument = instrument;
            DataTableHelper = new StorageDataTableHelper(Instrument, hardwareType);
            SetZone = new XRelayCommand( delegate
            {
                foreach (ShelfRow allShelf in AllShelves)
                {
                    if (allShelf.IsSelected)
                    {
                        allShelf.Zone = Zone;
                    }
                }
            });
            SetLIFOZone = new XRelayCommand(delegate
            {
                foreach (StackContentRow allStackContent in AllStackContents)
                {
                    if (allStackContent.IsSelected)
                    {
                        allStackContent.Zone = Zone;
                    }
                }
            });
            GenerateBarcodeSequence = new XRelayCommand(delegate
            {
                if (!string.IsNullOrEmpty(SequenceText))
                {
                    List<char> list = new List<char>();
                    List<char> list2 = new List<char>();
                    foreach (char item in SequenceText.Reverse())
                    {
                        if (list2.Count == 0 && char.IsDigit(item))
                        {
                            list.Insert(0, item);
                        }
                        else
                        {
                            list2.Insert(0, item);
                        }
                    }
                    string text = new string(list2.ToArray());
                    int num = 1;
                    if (list.Count > 0)
                    {
                        num = int.Parse(new string(list.ToArray()));
                    }
                    foreach (ShelfRow allShelf2 in AllShelves)
                    {
                        if (allShelf2.IsSelected)
                        {
                            allShelf2.Barcode = text + num;
                            num++;
                        }
                    }
                }
            });
            SetLabware = new XRelayCommand(delegate
            {
                foreach (ShelfRow allShelf3 in AllShelves)
                {
                    if (allShelf3.IsSelected)
                    {
                        allShelf3.Labware = Labware;
                    }
                }
            });
            SetLIFOLabware = new XRelayCommand(delegate
            {
                foreach (StackContentRow allStackContent2 in AllStackContents)
                {
                    if (allStackContent2.IsSelected)
                    {
                        allStackContent2.Labware = Labware;
                    }
                }
            });
            SetIsLidded = new XRelayCommand(delegate
            {
                foreach (ShelfRow allShelf4 in AllShelves)
                {
                    if (allShelf4.IsSelected)
                    {
                        allShelf4.Is_Lidded = IsLidded;
                    }
                }
            });
            SetIsSealed = new XRelayCommand(delegate
            {
                foreach (ShelfRow allShelf5 in AllShelves)
                {
                    if (allShelf5.IsSelected)
                    {
                        allShelf5.Is_Sealed = IsSealed;
                    }
                }
            });
            SetStackPlatesSealed = new XRelayCommand(delegate
            {
                foreach (StackContentRow allStackContent3 in AllStackContents)
                {
                    if (allStackContent3.IsSelected)
                    {
                        allStackContent3.Plates_Sealed = StackPlatesSealed;
                    }
                }
            });
            SetStackPlatesLidded = new XRelayCommand(delegate
            {
                foreach (StackContentRow allStackContent4 in AllStackContents)
                {
                    if (allStackContent4.IsSelected)
                    {
                        allStackContent4.Plates_Lidded = StackPlatesLidded;
                    }
                }
            });
            MessagingService.Subscribe<DataTableModifiedMessage>((Action<DataTableModifiedMessage>)delegate (DataTableModifiedMessage m)
            {
                if (m.TableName == DataTableHelper.HotelTableName)
                {
                    OnHotelTableChanged();
                }
            });
        }

        public string GetCurrentWorkcellProcessVariableValue()
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (variableBase == null || string.IsNullOrWhiteSpace(variableBase.BaseValue))
            {
                throw new InvalidOperationException("Could not find variable '" + VariableNameHelper.CurrentWorkcellProcessVariableName + "' or value was blank");
            }
            return variableBase.BaseValue;
        }

        public string GetCurrentPlateProcessVariableValue()
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (variableBase == null || string.IsNullOrWhiteSpace(variableBase.BaseValue))
            {
                throw new InvalidOperationException("Could not find variable '" + VariableNameHelper.CurrentPlateProcessVariableName + "' or value was blank");
            }
            return variableBase.BaseValue;
        }

        public string GetCurrentRunTableName()
        {
            return RuntimeDataManager.CleanName(GetCurrentWorkcellProcessVariableValue() + "_" + GetCurrentPlateProcessVariableValue() + "_Runtime");
        }

        public void UpdateCurrentRunTableByBarcode(string barcode, string[] columns, string[] entries)
        {
            string currentRunTableName = GetCurrentRunTableName();
            if (RuntimeDataManager.ContainsTable(currentRunTableName))
            {
                RuntimeDataManager.InsertOrUpdate(currentRunTableName, "Barcode", barcode, columns, entries);
            }
        }

        public RunTableRow GetRunTableRowForCurrentProcess(string barcode)
        {
            return new RunTableRow(GetCurrentRunTableName(), barcode);
        }

        private void OnHotelTableChanged()
        {
            AllShelvesPrivate = null;
            string[] array = MorePlatesInZoneCache.Keys.ToArray();
            foreach (string key in array)
            {
                MorePlatesInZoneCache[key] = null;
            }
            array = MoreHoldPlatesInZoneCache.Keys.ToArray();
            foreach (string key2 in array)
            {
                MoreHoldPlatesInZoneCache[key2] = null;
            }
        }

        public bool MoreRandomAccessPlatesInZone(string zone)
        {
            if (string.IsNullOrWhiteSpace(zone))
            {
                zone = GetAllHotelZonesWithPlates(this).FirstOrDefault() ?? "";
            }
            string key = zone;
            if (!MorePlatesInZoneCache.ContainsKey(key))
            {
                MorePlatesInZoneCache.Add(key, null);
            }
            if (MorePlatesInZoneCache[key].HasValue)
            {
                return MorePlatesInZoneCache[key].Value;
            }
            if (AllShelves.Where((ShelfRow shelf) => ZonesMatch(zone, shelf.Zone) && !string.IsNullOrWhiteSpace(shelf.Barcode) && !shelf.Has_Been_Run && string.IsNullOrWhiteSpace(shelf.Placed_By_Process)).Any())
            {
                MorePlatesInZoneCache[key] = true;
                return true;
            }
            MorePlatesInZoneCache[key] = false;
            return false;
        }

        public bool MoreHoldPlatesInZone(string zone, string providingProcess)
        {
            if (!MoreHoldPlatesInZoneCache.ContainsKey(providingProcess))
            {
                MoreHoldPlatesInZoneCache.Add(providingProcess, null);
            }
            if (MoreHoldPlatesInZoneCache[providingProcess].HasValue)
            {
                return MoreHoldPlatesInZoneCache[providingProcess].Value;
            }
            if (FindPlateToRemoveFromHold(zone, providingProcess) != null)
            {
                MoreHoldPlatesInZoneCache[providingProcess] = true;
                return true;
            }
            MoreHoldPlatesInZoneCache[providingProcess] = false;
            return false;
        }

        public bool ZonesMatch(string desiredZone, string comparisonZone, out bool blankZone)
        {
            if (string.IsNullOrWhiteSpace(desiredZone) || string.IsNullOrWhiteSpace(comparisonZone))
            {
                blankZone = true;
                return true;
            }
            if (desiredZone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string dz) => comparisonZone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string z) => z == dz)))
            {
                blankZone = false;
                return true;
            }
            blankZone = false;
            return false;
        }

        public bool ZonesMatch(string desiredZone, string comparisonZone)
        {
            bool blankZone = false;
            return ZonesMatch(desiredZone, comparisonZone, out blankZone);
        }

        public List<ShelfRow> AllIncubatingPlates(string zone, string providingProcess, bool cancelDeviantPlates, double acceptableDeviationMin, Dictionary<ShelfRow, TimeSpan> allOverdueIncubatingPlates = null)
        {
            if (cancelDeviantPlates)
            {
                CancelDeviantPlates(zone, providingProcess, acceptableDeviationMin);
            }
            List<ShelfRow> list = AllShelves.Where(delegate (ShelfRow shelf)
            {
                if (!string.IsNullOrWhiteSpace(shelf.Zone) && ZonesMatch(zone, shelf.Zone) && !string.IsNullOrWhiteSpace(shelf.Barcode))
                {
                    _ = shelf.IncubationStart;
                    _ = shelf.IncubationDuration;
                    if (shelf.IncubationStart != DateTime.MinValue && !shelf.Has_Been_Run)
                    {
                        return shelf.Placed_By_Process == providingProcess;
                    }
                }
                return false;
            }).ToList();
            if (allOverdueIncubatingPlates != null)
            {
                allOverdueIncubatingPlates.Clear();
                DateTime now = Clock.Get().Now;
                foreach (ShelfRow item in list.Where((ShelfRow shelf) => shelf.IncubationStart + shelf.IncubationDuration < now).ToList())
                {
                    allOverdueIncubatingPlates.Add(item, now - (item.IncubationStart + item.IncubationDuration));
                }
            }
            if (list.Count != 0)
            {
                Trace.WriteLineIf(condition: true, "AllIncubatingPlates for '" + providingProcess + "'...");
                {
                    foreach (ShelfRow item2 in list)
                    {
                        string text = "   " + item2.ToString();
                        if (text.Length < 25)
                        {
                            text += new string(' ', 25 - text.Length);
                        }
                        text += item2.Barcode;
                        if (text.Length < 45)
                        {
                            text += new string(' ', 45 - text.Length);
                        }
                        if (allOverdueIncubatingPlates != null && allOverdueIncubatingPlates.ContainsKey(item2))
                        {
                            text = text + "     overdue " + allOverdueIncubatingPlates[item2].TotalMinutes.ToString("F3");
                        }
                        Trace.WriteLineIf(condition: true, text);
                    }
                    return list;
                }
            }
            return list;
        }

        public List<ShelfRow> AllIncubatingPlates(string zone, string providingProcess, Dictionary<ShelfRow, TimeSpan> allOverdueIncubatingPlates = null)
        {
            return AllIncubatingPlates(zone, providingProcess, cancelDeviantPlates: false, 5.0, allOverdueIncubatingPlates);
        }

        public bool AnyIncubatingPlates(string zone, string providingProcess, bool cancelDeviantPlates, double acceptableDeviationMin, out ShelfRow mostOverduePlateLocation, out TimeSpan mostOverduePlateTime)
        {
            mostOverduePlateLocation = null;
            mostOverduePlateTime = TimeSpan.Zero;
            Dictionary<ShelfRow, TimeSpan> dictionary = new Dictionary<ShelfRow, TimeSpan>();
            List<ShelfRow> list = AllIncubatingPlates(zone, providingProcess, cancelDeviantPlates, acceptableDeviationMin, dictionary);
            if (dictionary.Count != 0)
            {
                foreach (KeyValuePair<ShelfRow, TimeSpan> item in dictionary)
                {
                    if (item.Value >= mostOverduePlateTime)
                    {
                        mostOverduePlateTime = item.Value;
                        mostOverduePlateLocation = item.Key;
                    }
                }
            }
            return list.Count != 0;
        }

        public bool AnyIncubatingPlates(string zone, string providingProcess, out ShelfRow mostOverduePlateLocation, out TimeSpan mostOverduePlateTime)
        {
            return AnyIncubatingPlates(zone, providingProcess, cancelDeviantPlates: false, 5.0, out mostOverduePlateLocation, out mostOverduePlateTime);
        }

        [Obsolete]
        public bool AnyIncubatingPlates(string zone, string providingProcess, out ShelfRow mostOverduePlateLocation)
        {
            TimeSpan mostOverduePlateTime;
            return AnyIncubatingPlates(zone, providingProcess, cancelDeviantPlates: false, 5.0, out mostOverduePlateLocation, out mostOverduePlateTime);
        }

        public void CancelDeviantPlates(string zone, string providingProcess, double acceptableDeviationMin)
        {
            foreach (ShelfRow plate in AllShelves.Where(delegate (ShelfRow shelf)
            {
                if (!string.IsNullOrWhiteSpace(shelf.Zone) && ZonesMatch(zone, shelf.Zone) && !string.IsNullOrWhiteSpace(shelf.Barcode))
                {
                    _ = shelf.IncubationStart;
                    _ = shelf.IncubationDuration;
                    if (shelf.IncubationStart != DateTime.MinValue && !shelf.Has_Been_Run && shelf.Placed_By_Process == providingProcess)
                    {
                        return shelf.IncubationStart + shelf.IncubationDuration + TimeSpan.FromMinutes(acceptableDeviationMin) < Clock.Get().Now;
                    }
                }
                return false;
            }).ToList())
            {
                plate.Has_Been_Run = true;
                foreach (string item in (from t in RuntimeDataManager.GetTableNames()
                                         where t.Trim().EndsWith("Runtime")
                                         select t).ToList())
                {
                    string[] headers = new string[1] { "Barcode" };
                    if (RuntimeDataManager.GetAllRows(item, headers).ToList().Any((string[] b) => b.Length == 1 && b[0] == plate.Barcode))
                    {
                        RuntimeDataManager.UpdateRow(item, "Barcode", plate.Barcode, "Canceled", "True");
                    }
                }
            }
        }

        public ShelfRow FindPlateToRemoveFromHold(string zone, string providingProcess)
        {
            return AllShelves.Where(delegate (ShelfRow shelf)
            {
                if (!string.IsNullOrWhiteSpace(shelf.Zone) && ZonesMatch(zone, shelf.Zone) && !string.IsNullOrWhiteSpace(shelf.Barcode))
                {
                    _ = shelf.IncubationStart;
                    _ = shelf.IncubationDuration;
                    if (shelf.IncubationStart != DateTime.MinValue && !shelf.Has_Been_Run)
                    {
                        return shelf.Placed_By_Process == providingProcess;
                    }
                }
                return false;
            }).FirstOrDefault();
        }

        public void SetInitialValuesOnAll()
        {
            StackPlateIndex = 0;
            foreach (ShelfRow allShelf in AllShelves)
            {
                allShelf.Has_Been_Run = false;
                allShelf.IncubationDuration = TimeSpan.FromSeconds(0.0);
                allShelf.IncubationStart = DateTime.MinValue;
                allShelf.Placed_By_Process = string.Empty;
            }
        }

        public void SetInitialValuesOnAllStacks()
        {
            StackPlateIndex = 0;
        }

        public StackContentRow FindNextPlateFromStackByZone(string zone, bool errorIfNone)
        {
            if (string.IsNullOrWhiteSpace(zone))
            {
                zone = GetAllStackZonesWithPlates(this).FirstOrDefault() ?? "";
            }
            IEnumerable<StackContentRow> source = AllStackContents.Where((StackContentRow stack) => stack.Zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string s) => zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string z) => z == s)) && stack.DirectionEnum == LIFODirection.Input && stack.Plates_In_Stack != 0);
            StackContentRow stackContentRow = null;
            stackContentRow = ((!source.Any((StackContentRow s) => s.Plates_In_Stack > 0)) ? source.FirstOrDefault() : (from s in source
                                                                                                                        where s.Plates_In_Stack > 0
                                                                                                                        orderby s.Stack_Physical_Position
                                                                                                                        select s).FirstOrDefault());
            if (stackContentRow == null && errorIfNone)
            {
                throw new InvalidOperationException("Could not find next plate to get from stacks in zone '" + zone + "'");
            }
            return stackContentRow;
        }

        public double GetHotelPitch(ShelfRow shelf)
        {
            return GetHotelFromShelf(shelf).Pitch;
        }

        public int GetHotelShelfCount(ShelfRow shelf)
        {
            return GetHotelFromShelf(shelf).Shelves;
        }

        public RandomAccessHotel GetHotelFromShelf(ShelfRow shelf)
        {
            string hotelName = shelf.Hotel;
            return (Instrument.SelectedStorageConfiguration.PlateSources.Where((PlateSource h) => h.Name == hotelName && h is RandomAccessHotel).FirstOrDefault() as RandomAccessHotel) ?? throw new InvalidOperationException("Storage Manager could not find a hotel named '" + hotelName + "'");
        }

        public string GetNextBarcode()
        {
            string currentRunTableName = GetCurrentRunTableName();
            string currentPlateProcessVariableValue = GetCurrentPlateProcessVariableValue();
            if (RuntimeDataManager.ContainsTable(currentRunTableName))
            {
                IEnumerable<string[]> allRows = RuntimeDataManager.GetAllRows(currentRunTableName, new string[1] { "Barcode" });
                int num = 1;
                foreach (string[] item in allRows)
                {
                    if (item.Length != 0 && (item[0] == currentPlateProcessVariableValue + " " + num || item[0] == currentPlateProcessVariableValue + num))
                    {
                        num++;
                    }
                }
                return currentPlateProcessVariableValue + " " + num;
            }
            StackPlateIndex++;
            return "Plate " + StackPlateIndex;
        }

        public void ClearTable(string tableName)
        {
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<TimePointWorklistItem>(tableName);
            }
            ObservableDataTableCollection<TimePointWorklistItem> observableDataTableCollection = RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName);
            while (observableDataTableCollection.Count > 0)
            {
                observableDataTableCollection.RemoveAt(0);
            }
        }

        public TimePointWorklistItem DeQueueBarcode(string tableName, string barcodeToRemove = "", string batch = "")
        {
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<TimePointWorklistItem>(tableName);
            }
            ObservableDataTableCollection<TimePointWorklistItem> observableDataTableCollection = RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName);
            List<TimePointWorklistItem> source = observableDataTableCollection.OrderBy((TimePointWorklistItem p) => (!string.IsNullOrWhiteSpace(p.Time)) ? p.ParseTime() : DateTime.MinValue).ToList();
            if (!source.Any())
            {
                throw new InvalidOperationException("Storage Manager could not find a queued barcode in table " + tableName + ".");
            }
            TimePointWorklistItem timePointWorklistItem = ((string.IsNullOrWhiteSpace(batch) && !source.Any((TimePointWorklistItem p) => p.Batch == batch)) ? source.FirstOrDefault() : source.FirstOrDefault((TimePointWorklistItem p) => p.Batch == batch));
            if (!string.IsNullOrWhiteSpace(barcodeToRemove))
            {
                timePointWorklistItem = source.Where((TimePointWorklistItem p) => p.Barcode == barcodeToRemove).FirstOrDefault();
                if (timePointWorklistItem == null)
                {
                    throw new InvalidOperationException("Storage Manager could find the queued barcode '" + barcodeToRemove + "' in table " + tableName + ".");
                }
            }
            observableDataTableCollection.Remove(timePointWorklistItem);
            return timePointWorklistItem;
        }

        public void RecordCompletedWorklistItem(CompletedTimePointWorklistItem item)
        {
            string archiveTableName = DataTableHelper.ArchiveTableName;
            EnsureArchiveTableExists();
            ObservableDataTableCollection<CompletedTimePointWorklistItem> observableDataTableCollection = RuntimeDataManager.LoadCollectionFromTable<CompletedTimePointWorklistItem>(archiveTableName);
            item.Sync = true;
            observableDataTableCollection.Add(item);
        }

        public void EnsureArchiveTableExists()
        {
            string archiveTableName = DataTableHelper.ArchiveTableName;
            if (!RuntimeDataManager.ContainsTable(archiveTableName))
            {
                RuntimeDataManager.CreateOrClearTable<CompletedTimePointWorklistItem>(archiveTableName);
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
            }
        }

        public void EnQueueBarcodes(string tableName, List<string> barcodes, bool clear)
        {
            if (barcodes.Count < 1)
            {
                throw new InvalidOperationException(Instrument.InstanceName + " - cannot enque blank barcode");
            }
            tableName = RuntimeDataManager.CleanName(tableName);
            if (!RuntimeDataManager.ContainsTable(tableName))
            {
                RuntimeDataManager.CreateOrClearTable<TimePointWorklistItem>(tableName);
            }
            ObservableDataTableCollection<TimePointWorklistItem> observableDataTableCollection = RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName);
            if (clear)
            {
                observableDataTableCollection.Clear();
            }
            int num = 0;
            foreach (string barcode in barcodes)
            {
                TimePointWorklistItem timePointWorklistItem = new TimePointWorklistItem();
                timePointWorklistItem.Barcode = barcode;
                timePointWorklistItem.Sync = true;
                observableDataTableCollection.Insert(num, timePointWorklistItem);
                num += 2;
                if (num >= observableDataTableCollection.Count())
                {
                    num = observableDataTableCollection.Count;
                }
            }
        }

        public static List<string> GetAllStackZonesWithPlates(StorageManager storageManager)
        {
            return (from s in storageManager.AllStackContents
                    where s.DirectionEnum == LIFODirection.Input && s.Plates_In_Stack != 0
                    select s into r
                    select r.Zone).Distinct().ToList();
        }

        public static Dictionary<string, List<StackContentRow>> GetAllStackZonesWithRoom(StorageManager storageManager, out bool enoughRoom, string labware = "", int requiredRoom = 1)
        {
            Dictionary<string, List<StackContentRow>> dictionary = new Dictionary<string, List<StackContentRow>>();
            foreach (StackContentRow item in storageManager.AllStackContents.Where((StackContentRow s) => s.DirectionEnum == LIFODirection.Output && s.Plates_In_Stack < s.GetStackCapacity(labware)))
            {
                if (item.Plates_In_Stack < item.GetStackCapacity(labware))
                {
                    if (!dictionary.ContainsKey(item.Zone))
                    {
                        dictionary.Add(item.Zone, new List<StackContentRow> { item });
                    }
                    else
                    {
                        dictionary[item.Zone].Add(item);
                    }
                }
            }
            dictionary.ToList().Sort((KeyValuePair<string, List<StackContentRow>> pair1, KeyValuePair<string, List<StackContentRow>> pair2) => pair1.Value.Count.CompareTo(pair2.Value.Count));
            enoughRoom = dictionary.Values.Sum((List<StackContentRow> v) => v.Count) >= requiredRoom;
            return dictionary;
        }

        public static List<string> GetAllHotelZonesWithPlates(StorageManager storageManager, bool haveBeenRun = false)
        {
            return (from s in storageManager.AllShelves
                    where !string.IsNullOrEmpty(s.Barcode) && s.Has_Been_Run == haveBeenRun
                    select s into r
                    select r.Zone).Distinct().ToList();
        }

        public static string GetAnyHotelZoneWithPlates(StorageManager storageManager, bool haveBeenRun = false)
        {
            List<string> allHotelZonesWithPlates = GetAllHotelZonesWithPlates(storageManager, haveBeenRun);
            if (allHotelZonesWithPlates.Count != 0)
            {
                return allHotelZonesWithPlates[0];
            }
            return "";
        }

        public static string GetAnyHotelZoneWithPlates(Instrument instrument, bool haveBeenRun = false)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                return "";
            }
            return GetAnyHotelZoneWithPlates(universalStorageInstrument.StorageManager, haveBeenRun);
        }

        public static Dictionary<string, List<ShelfRow>> GetAllHotelZonesWithRoom(StorageManager storageManager, out bool enoughRoom, int requiredRoom = 1)
        {
            Dictionary<string, List<ShelfRow>> dictionary = new Dictionary<string, List<ShelfRow>>();
            ObservableCollection<ShelfRow> allShelves = storageManager.AllShelves;
            List<ShelfRow> list = allShelves.Where((ShelfRow s) => string.IsNullOrEmpty(s.Barcode)).ToList();
            allShelves.Where((ShelfRow s) => !string.IsNullOrEmpty(s.Barcode)).ToList();
            foreach (ShelfRow item in list)
            {
                if (!dictionary.ContainsKey(item.Zone))
                {
                    dictionary.Add(item.Zone, new List<ShelfRow> { item });
                }
                else
                {
                    dictionary[item.Zone].Add(item);
                }
            }
            dictionary.ToList().Sort((KeyValuePair<string, List<ShelfRow>> pair1, KeyValuePair<string, List<ShelfRow>> pair2) => pair1.Value.Count.CompareTo(pair2.Value.Count));
            enoughRoom = dictionary.Values.Sum((List<ShelfRow> s) => s.Count) >= requiredRoom;
            return dictionary;
        }

        public static string GetAnyHotelZoneWithRoom(StorageManager storageManager)
        {
            List<ShelfRow> list = storageManager.AllShelves.Where((ShelfRow s) => string.IsNullOrEmpty(s.Barcode)).ToList();
            if (list.Count != 0)
            {
                return list[0].Zone;
            }
            return "";
        }

        public static string GetAnyHotelZoneWithRoom(Instrument instrument)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                return "";
            }
            return GetAnyHotelZoneWithRoom(universalStorageInstrument.StorageManager);
        }

        public static List<string> GetAllStackZonesWithPlates(Instrument instrument)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                return new List<string>();
            }
            return GetAllStackZonesWithPlates(universalStorageInstrument.StorageManager);
        }

        public static string GetAnyStackZoneWithPlates(StorageManager storageManager)
        {
            List<string> allStackZonesWithPlates = GetAllStackZonesWithPlates(storageManager);
            if (allStackZonesWithPlates.Count != 0)
            {
                return allStackZonesWithPlates[0];
            }
            return "";
        }

        public static string GetAnyStackZoneWithPlates(Instrument instrument)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                return "";
            }
            return GetAnyStackZoneWithPlates(universalStorageInstrument.StorageManager);
        }

        public static Dictionary<string, List<StackContentRow>> GetAllStackZonesWithRoom(Instrument instrument, out bool enoughRoom, string labware = "", int requiredRoom = 1)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                enoughRoom = false;
                return null;
            }
            return GetAllStackZonesWithRoom(universalStorageInstrument.StorageManager, out enoughRoom, labware, requiredRoom);
        }

        public static List<string> GetAllHotelZonesWithPlates(Instrument instrument, bool haveBeenRun = false)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                return new List<string>();
            }
            return GetAllHotelZonesWithPlates(universalStorageInstrument.StorageManager, haveBeenRun);
        }

        public static Dictionary<string, List<ShelfRow>> GetAllHotelZonesWithRoom(Instrument instrument, out bool enoughRoom, int requiredRoom = 1)
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument == null)
            {
                enoughRoom = false;
                return null;
            }
            return GetAllHotelZonesWithRoom(universalStorageInstrument.StorageManager, out enoughRoom, requiredRoom);
        }

        public static bool ChangeEmptyInputStackToOutput(Instrument instrument, string zone = "")
        {
            UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
            if (universalStorageInstrument != null)
            {
                foreach (StackContentRow allStackContent in universalStorageInstrument.StorageManager.AllStackContents)
                {
                    if (allStackContent.Plates_In_Stack == 0 && (string.IsNullOrEmpty(zone) || allStackContent.Zone == zone))
                    {
                        allStackContent.DirectionEnum = LIFODirection.Output;
                        return true;
                    }
                }
            }
            return false;
        }

        private List<ShelfRow> LoadPatternFile()
        {
            if (Instrument == null)
            {
                return null;
            }
            string patternFilePath = (Instrument as UniversalStorageInstrument).PatternFilePath;
            if (string.IsNullOrEmpty(patternFilePath))
            {
                return null;
            }
            if (!File.Exists(patternFilePath))
            {
                throw new InvalidOperationException("Unable to find pattern file:  " + patternFilePath);
            }
            string[] array = File.ReadAllLines(patternFilePath);
            if (array == null || !array.Any())
            {
                throw new InvalidOperationException("pattern file is empty.  " + patternFilePath);
            }
            if (array.First().ToLower().Contains("shelf"))
            {
                array = array.Skip(1).ToArray();
            }
            List<ShelfRow> list = new List<ShelfRow>();
            for (int i = 0; i < array.Length; i++)
            {
                string[] fields = array[i].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (fields.Count() != 2)
                {
                    throw new InvalidOperationException("Improper formatting for pattern file.  Format should be 'Hotel Name, Shelf Number'.");
                }
                if (!int.TryParse(fields[1].Trim(), out var shelfNumber))
                {
                    throw new InvalidOperationException("Unable to parse shelf number: " + fields[1] + ". Please check format of file.  Format should be 'Hotel Name, Shelf Number'. (ex: Hotel 1,1)");
                }
                if (!list.Any((ShelfRow pfs) => pfs.Hotel == fields[0] && pfs.Shelf == shelfNumber))
                {
                    list.Add(new ShelfRow
                    {
                        Hotel = fields[0],
                        Shelf = shelfNumber
                    });
                }
            }
            return list;
        }

        private List<ShelfRow> ProcessPatternFileShelves()
        {
            ObservableCollection<ShelfRow> allShelves = DataTableHelper.AllShelves;
            if (allShelves == null)
            {
                return null;
            }
            try
            {
                List<ShelfRow> shelves = new List<ShelfRow>();
                PatternFileShelves.ForEach(delegate (ShelfRow pfs)
                {
                    shelves.Add(allShelves.First((ShelfRow al) => al.Hotel == pfs.Hotel && al.Shelf == pfs.Shelf));
                });
                List<ShelfRow> second = allShelves.Where((ShelfRow al) => !shelves.Any((ShelfRow pfs) => al.Hotel == pfs.Hotel && al.Shelf == pfs.Shelf)).ToList();
                return shelves.Union(second).ToList();
            }
            catch
            {
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Unable to process pattern file.  Please verify that the locations specified in the pattern file exist on the instrument."));
            }
        }
    }
}
