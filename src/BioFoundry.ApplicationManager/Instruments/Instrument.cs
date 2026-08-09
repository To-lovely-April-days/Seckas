using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Serialization;
using ValidationError = BioFoundry.ApplicationManager.Validates.ValidationError;

namespace BioFoundry.ApplicationManager.Instruments
{
    [Serializable]
    [XmlRoot(ElementName = "Instrument", Namespace = "")]
    public class Instrument : WorkcellItem, IValidatable, IViewable
    {
        private InstrumentProcess CurrentlyExecutingProcessPrivate;

        private bool AdvancedExpandedPrivate;

        private bool IsLinkablePrivate;

        private bool LinkedPrivate;

        private bool _isLinkedEnabled;

        private string _linkedOptionTooltip;

        private string LinkedToPrivate;

        private ObservableCollection<string> _linkOptions;

        private bool DisableTraceLoggingPrivate;

        private bool CanConnectOnDemandPrivate;

        private double ProgressPrivate;

        private bool IsRemotePrivate;

        private string RemoteIPPrivate = "192.168.0.99";

        private int RemotePortPrivate;

        private bool ConnectOnDemandPrivate;

        private bool DelayShutdownPrivate;

        private string ShutdownMinutesPrivate;

        private bool CanLockPrivate = true;

        private ObservableCollection<InstrumentProcess> ProcessesPrivate;

        private ObservableCollection<string> NestsPrivate = new ObservableCollection<string> { "Default" };

        private string TopDownImagePrivate;

        private string RecoveryBarcodePrivate;

        private string RecoveryColorPrivate = "#FF9FD387";

        private bool RecoveryVisibilityPrivate;

        private string PaletteImagePrivate;

        private InstrumentConfiguration SelectedConfigurationPrivate;

        private UserControl ActiveTopDownViewPrivate;

        private bool HasBeenInitializedPrivate;

        private bool RetryFlagPrivate;

        private string SerialNumberPrivate;

        [XmlAttribute]
        private string InstanceNamePrivate;

        private string DescriptionPrivate;

        private string BackgroundImageLocationPrivate;

        private IMessagingService MessagingServiceBacking;

        private Brush ColorBrushPrivate;

        private string ErrorTextPrivate;

        private static ObservableCollection<string> BackGroundFileNamesPrivate;

        private static ObservableCollection<Image> BackgroundImagesPrivate;

        private ThreadSafeObservableCollection<string> PlatesOnNestsPrivate = new ThreadSafeObservableCollection<string>();

        private ContentManager ContentManagerPrivate;

        private StorageConfiguration SelectedStorageConfigurationPrivate;

        private ObservableCollection<StorageConfiguration> StorageConfigurationsPrivate;

        private bool HasBeenModifiedPrivate;

        protected List<string> ChangesToIgnore = new List<string> { "HasBeenInitialized", "IsSelected", "LinkOptions", "LinkedOptionTooltip", "AdvancedExpanded" };

        private IEnumerable<InstrumentCommand> CommandsPrivate;

        private Parameters ParametersPrivate;

        private ObservableCollection<PropertiesButton> PropertiesButtonsPrivate;

        private ObservableCollection<PropertiesButton> BasicViewRuntimeButtonsPrivate = new ObservableCollection<PropertiesButton>();

        private PropertiesButton RunTimeButtonPrivate;

        private bool DoNotSimulatePrivate;

        private bool IsSelectivelySimulatedPrivate;

        private bool IsLayoutLockedPrivate;

        private bool IsDisabledPrivate;

        public readonly object AsyncCommandListLock = new object();

        private List<InstrumentCommand> AsyncCommandsInOrderPrivate = new List<InstrumentCommand>();

        private InstrumentStatus StatusPrivate;

        private ProgramManager ProgramManager;

        private string RemoteLaunchCommandPrivate = "MSTSC /v:192.168.0.42";

        private InstrumentCategory CategoryPrivate;

        private string DesignatedRobotPrivate;

        private ObservableCollection<string> AvaliableRobotsPrivate;

        private Visibility ShowReadyEvaluationBadgePrivate;

        private Visibility ShowSkipEvaluationBadgePrivate;

        private int _defaultInstrumentPropertiesViewCount;

        private bool _isInstrumentPropertiesViewForCommandsBeingShown;

        private static object _platesOnNestLockObj;

        private string StationPrivate;

        public string MinimumSupportedBioFoundryVersion { get; set; }
        [XmlIgnore]
        public string CurrentlyExecutingWorkflowGuid { get; set; }

        [XmlIgnore]
        public string CurrentlyExecutingWorkflowName { get; set; }

        [XmlIgnore]
        public InstrumentProcess CurrentlyExecutingProcess
        {
            get
            {
                return CurrentlyExecutingProcessPrivate;
            }
            set
            {
                if (CurrentlyExecutingProcessPrivate != value)
                {
                    CurrentlyExecutingProcessPrivate = value;
                    OnPropertyChanged("CurrentlyExecutingProcess");
                }
            }
        } 

        public virtual bool ShowInProcessDesigner
        {
            get
            {
                if (Linked || Processes == null || !Processes.Any())
                {
                    return false;
                }
                return true;
            }
        }

        public InstrumentDocumentation Documentation { get; set; }

        [XmlIgnore]
        public bool AdvancedExpanded
        {
            get
            {
                return AdvancedExpandedPrivate;
            }
            set
            {
                if (AdvancedExpandedPrivate != value)
                {
                    AdvancedExpandedPrivate = value;
                    OnPropertyChanged("AdvancedExpanded");
                }
            }
        }

        [XmlIgnore]
        public bool IsLinkable
        {
            get
            {
                return IsLinkablePrivate;
            }
            set
            {
                if (IsLinkablePrivate != value)
                {
                    IsLinkablePrivate = value;
                    OnPropertyChanged("IsLinkable");
                }
            }
        }

        public bool Linked
        {
            get
            {
                return LinkedPrivate;
            }
            set
            {
                if (LinkedPrivate != value)
                {
                    LogChange("Linked", LinkedPrivate, value);
                    LinkedPrivate = value;
                    OnPropertyChanged("Linked");
                    if (!value || LinkOptions == null || LinkOptions.Count == 0)
                    {
                        LinkedTo = "";
                    }
                    else
                    {
                        LinkedTo = LinkOptions[0];
                    }
                }
            }
        }

        public bool IsLinkedEnabled
        {
            get
            {
                return _isLinkedEnabled;
            }
            set
            {
                if (_isLinkedEnabled != value)
                {
                    _isLinkedEnabled = value;
                    OnPropertyChanged("IsLinkedEnabled");
                }
            }
        }

        public string LinkedOptionTooltip
        {
            get
            {
                return _linkedOptionTooltip;
            }
            set
            {
                if (_linkedOptionTooltip != value)
                {
                    _linkedOptionTooltip = value;
                    OnPropertyChanged("LinkedOptionTooltip");
                }
            }
        }

        public string LinkedTo
        {
            get
            {
                return LinkedToPrivate;
            }
            set
            {
                if (LinkedToPrivate != value)
                {
                    LogChange("LinkedTo", LinkedToPrivate, value);
                    LinkedToPrivate = value;
                    OnPropertyChanged("LinkedTo");
                }
            }
        }

        public ObservableCollection<string> LinkOptions
        {
            get
            {
                return _linkOptions;
            }
            set
            {
                if (_linkOptions != value)
                {
                    _linkOptions = value;
                    OnPropertyChanged("LinkOptions");
                }
            }
        }

        public bool DisableTraceLogging
        {
            get
            {
                return DisableTraceLoggingPrivate;
            }
            set
            {
                if (DisableTraceLoggingPrivate != value)
                {
                    LogChange("DisableTraceLogging", DisableTraceLoggingPrivate, value);
                    DisableTraceLoggingPrivate = value;
                    OnPropertyChanged("DisableTraceLogging");
                }
            }
        }

        [XmlAttribute]
        [Obsolete]
        public bool IsLandscape
        {
            get
            {
                return Grip == NestGrip.Landscape;
            }
            set
            {
                if (value)
                {
                    Grip = NestGrip.Landscape;
                }
            }
        }

        [XmlAttribute]
        public bool CanConnectOnDemand
        {
            get
            {
                return CanConnectOnDemandPrivate;
            }
            set
            {
                if (CanConnectOnDemandPrivate != value)
                {
                    CanConnectOnDemandPrivate = value;
                    OnPropertyChanged("CanConnectOnDemand");
                }
            }
        }

        public double Progress
        {
            get
            {
                return ProgressPrivate;
            }
            set
            {
                if (ProgressPrivate != value)
                {
                    ProgressPrivate = value;
                    OnPropertyChanged("Progress");
                }
            }
        }

        [XmlAttribute]
        public NestGrip Grip { get; set; }

        [XmlAttribute]
        public bool IsBarcodeScanner { get; set; }

        public bool IsRemote
        {
            get
            {
                return IsRemotePrivate;
            }
            set
            {
                if (IsRemotePrivate != value)
                {
                    LogChange("IsRemote", IsRemotePrivate, value);
                    IsRemotePrivate = value;
                    OnPropertyChanged("IsRemote");
                }
            }
        }

        public string RemoteIP
        {
            get
            {
                return RemoteIPPrivate;
            }
            set
            {
                if (RemoteIPPrivate != value)
                {
                    LogChange("RemoteIP", RemoteIPPrivate, value);
                    RemoteIPPrivate = value;
                    OnPropertyChanged("RemoteIP");
                }
            }
        }

        public int RemotePort
        {
            get
            {
                return RemotePortPrivate;
            }
            set
            {
                if (RemotePortPrivate != value)
                {
                    LogChange("RemotePort", RemotePortPrivate, value);
                    RemotePortPrivate = value;
                    OnPropertyChanged("RemotePort");
                }
            }
        }

        public bool ConnectOnDemand
        {
            get
            {
                return ConnectOnDemandPrivate;
            }
            set
            {
                if (ConnectOnDemandPrivate != value)
                {
                    LogChange("ConnectOnDemand", ConnectOnDemandPrivate, value);
                    ConnectOnDemandPrivate = value;
                    OnPropertyChanged("ConnectOnDemand");
                }
            }
        }

        public bool DelayShutdown
        {
            get
            {
                return DelayShutdownPrivate;
            }
            set
            {
                if (DelayShutdownPrivate != value)
                {
                    DelayShutdownPrivate = value;
                    OnPropertyChanged("DelayShutdown");
                }
            }
        }

        [XmlAttribute]
        public string ShutdownMinutes
        {
            get
            {
                return ShutdownMinutesPrivate;
            }
            set
            {
                if (ShutdownMinutesPrivate != value)
                {
                    ShutdownMinutesPrivate = value;
                    OnPropertyChanged("ShutdownMinutes");
                }
            }
        }

        public TimeSpan ShutdownDelay
        {
            get
            {
                double result = 0.0;
                if (!double.TryParse(ShutdownMinutes, out result))
                {
                    return TimeSpan.Zero;
                }
                return TimeSpan.FromMinutes(result);
            }
        }

        [XmlIgnore]
        public bool CanLock
        {
            get
            {
                return CanLockPrivate;
            }
            set
            {
                if (CanLockPrivate != value)
                {
                    CanLockPrivate = value;
                    OnPropertyChanged("CanLock");
                }
            }
        }

        public ObservableCollection<InstrumentProcess> Processes
        {
            get
            {
                return ProcessesPrivate;
            }
            set
            {
                if (ProcessesPrivate != value)
                {
                    ProcessesPrivate = value;
                    OnPropertyChanged("Processes");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> Nests
        {
            get
            {
                return NestsPrivate;
            }
            set
            {
                if (NestsPrivate != value)
                {
                    NestsPrivate = value;
                    OnPropertyChanged("Nests");
                }
            }
        }

        public string TopDownImage
        {
            get
            {
                if (string.IsNullOrEmpty(TopDownImagePrivate))
                {
                    return ImageLocation;
                }
                return TopDownImagePrivate;
            }
            set
            {
                if (TopDownImagePrivate != value)
                {
                    TopDownImagePrivate = value;
                }
            }
        }

        public string Signature { get; protected set; }

        public UserControl NestRecoveryView => new NestRecoveryView();

        public string RecoveryBarcode
        {
            get
            {
                return RecoveryBarcodePrivate;
            }
            set
            {
                if (RecoveryBarcodePrivate != value)
                {
                    RecoveryBarcodePrivate = value;
                    OnPropertyChanged("RecoveryBarcode");
                }
            }
        }

        public string RecoveryColor
        {
            get
            {
                return RecoveryColorPrivate;
            }
            set
            {
                if (RecoveryColorPrivate != value)
                {
                    RecoveryColorPrivate = value;
                    OnPropertyChanged("RecoveryColor");
                }
            }
        }

        public bool RecoveryVisible
        {
            get
            {
                if (string.IsNullOrEmpty(RecoveryBarcode))
                {
                    return false;
                }
                return RecoveryVisibilityPrivate;
            }
            set
            {
                if (RecoveryVisibilityPrivate != value)
                {
                    RecoveryVisibilityPrivate = value;
                    OnPropertyChanged("RecoveryVisible");
                }
            }
        }

        [XmlAttribute]
        public string PaletteImage
        {
            get
            {
                if (string.IsNullOrWhiteSpace(PaletteImagePrivate))
                {
                    return TopDownImage;
                }
                return PaletteImagePrivate;
            }
            set
            {
                if (PaletteImagePrivate != value)
                {
                    PaletteImagePrivate = value;
                    OnPropertyChanged("PaletteImage");
                }
            }
        }

        public object TopDownView => GetView(ViewContext.DeckView);

        public object PropertiesView => GetView(ViewContext.Properties);

        public ObservableCollection<InstrumentConfiguration> Configurations { get; set; }

        public InstrumentConfiguration SelectedConfiguration
        {
            get
            {
                return SelectedConfigurationPrivate;
            }
            set
            {
                if (SelectedConfigurationPrivate == value)
                {
                    return;
                }
                if (value != null && Configurations.Any())
                {
                    LogChange("Configuration", SelectedConfigurationPrivate?.Name, value?.Name);
                    SelectedConfigurationPrivate = Configurations.FirstOrDefault((InstrumentConfiguration c) => c.Name == value.Name);
                    if (SelectedConfigurationPrivate != null)
                    {
                        TopDownImage = SelectedConfigurationPrivate.ImageUrl;
                        base.WidthInMillimeters = SelectedConfigurationPrivate.WidthInMilliMeters;
                        base.HeithInMillimeters = SelectedConfigurationPrivate.HeightInMilliMeters;
                    }
                }
                OnPropertyChanged("SelectedConfiguration");
                OnPropertyChanged("TopDownView");
                OnPropertyChanged("TopDownImage");
                OnPropertyChanged("ActiveTopDownView");
            }
        }

        [XmlIgnore]
        public UserControl ActiveTopDownView
        {
            get
            {
                return ActiveTopDownViewPrivate;
            }
            set
            {
                if (ActiveTopDownViewPrivate != value)
                {
                    ActiveTopDownViewPrivate = value;
                    OnPropertyChanged("ActiveTopDownView");
                }
            }
        }

        [XmlIgnore]
        public bool HasBeenInitialized
        {
            get
            {
                return HasBeenInitializedPrivate;
            }
            set
            {
                if (HasBeenInitializedPrivate != value)
                {
                    HasBeenInitializedPrivate = value;
                    OnPropertyChanged("HasBeenInitialized");
                }
            }
        }

        [XmlIgnore]
        public bool RetryFlag
        {
            get
            {
                return RetryFlagPrivate;
            }
            set
            {
                if (RetryFlagPrivate != value)
                {
                    RetryFlagPrivate = value;
                    OnPropertyChanged("RetriedFlag");
                }
            }
        }

        public string SerialNumber
        {
            get
            {
                return SerialNumberPrivate;
            }
            set
            {
                if (SerialNumberPrivate != value)
                {
                    SerialNumberPrivate = value;
                    OnPropertyChanged("SerialNumber");
                }
            }
        }

        [XmlIgnore]
        public virtual bool StopIsRequested { get; set; }

        [XmlIgnore]
        public virtual bool PauseHasBeenRequested { get; set; }

        public string InstanceName
        {
            get
            {
                return InstanceNamePrivate;
            }
            set
            {
                if (InstanceNamePrivate != value)
                {
                    LogChange("Name", InstanceNamePrivate, value);
                    InstanceNamePrivate = value;
                    OnPropertyChanged("InstanceName");
                }
            }
        }

        public string DefaultInstanceName { get; set; }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlIgnore]
        public string Description
        {
            get
            {
                if (string.IsNullOrEmpty(DescriptionPrivate))
                {
                    return Manufacturer + " " + Name + (string.IsNullOrEmpty(FirmwareVersion) ? "" : (" " + FirmwareVersion));
                }
                return DescriptionPrivate;
            }
            set
            {
                if (DescriptionPrivate != value)
                {
                    DescriptionPrivate = value;
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlAttribute]
        public string FirmwareVersion { get; set; }

        [XmlAttribute]
        public string ImageLocation { get; set; }

        [XmlAttribute]
        public string BackgroundImageLocation
        {
            get
            {
                return BackgroundImageLocationPrivate;
            }
            set
            {
                if (BackgroundImageLocationPrivate != value && value != null)
                {
                    BackgroundImageLocationPrivate = value;
                    if (value != null)
                    {
                        SetCommandBackgrounds();
                    }
                    OnPropertyChanged("BackgroundImageLocation");
                    ColorBrushPrivate = null;
                    OnPropertyChanged("ColorBrush");
                }
            }
        }

        private IMessagingService MessagingService
        {
            get
            {
                if (MessagingServiceBacking == null)
                {
                    MessagingServiceBacking = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServiceBacking;
            }
        }

        [XmlIgnore]
        public Brush ColorBrush
        {
            get
            {
                if (ColorBrushPrivate == null)
                {
                    GetBrushFromBackgroundImage();
                }
                return ColorBrushPrivate;
            }
            set
            {
                if (ColorBrushPrivate != value)
                {
                    ColorBrushPrivate = value;
                    OnPropertyChanged("ColorBrush");
                }
            }
        }

        [XmlIgnore]
        public string ErrorText
        {
            get
            {
                return ErrorTextPrivate;
            }
            set
            {
                if (ErrorTextPrivate != value)
                {
                    ErrorTextPrivate = value;
                    OnPropertyChanged("ErrorText");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> BackGroundFileNames
        {
            get
            {
                return BackGroundFileNamesPrivate;
            }
            set
            {
                if (BackGroundFileNamesPrivate != value)
                {
                    BackGroundFileNamesPrivate = value;
                    OnPropertyChanged("BackGroundFileNames");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<Image> BackgroundImages
        {
            get
            {
                return BackgroundImagesPrivate;
            }
            set
            {
                if (BackgroundImagesPrivate != value)
                {
                    BackgroundImagesPrivate = value;
                    OnPropertyChanged("BackgroundImages");
                }
            }
        }

        [XmlIgnore]
        public ThreadSafeObservableCollection<string> PlatesOnNests
        {
            get
            {
                return PlatesOnNestsPrivate;
            }
            set
            {
                if (PlatesOnNestsPrivate != value)
                {
                    PlatesOnNestsPrivate = value;
                    OnPropertyChanged("PlatesOnNests");
                }
            }
        }

        [XmlIgnore]
        public virtual ContentManager ContentManager
        {
            get
            {
                if (IsLinkable && Linked && !string.IsNullOrEmpty(LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == LinkedTo);
                    if (instrument != null)
                    {
                        return instrument.ContentManager;
                    }
                }
                if (ContentManagerPrivate == null)
                {
                    ContentManagerPrivate = new ContentManager(this);
                }
                return ContentManagerPrivate;
            }
            set
            {
                if (IsLinkable && Linked && !string.IsNullOrEmpty(LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == LinkedTo);
                    if (instrument != null)
                    {
                        if (instrument.ContentManager != value)
                        {
                            instrument.ContentManager = value;
                            OnPropertyChanged("ContentManager");
                        }
                        return;
                    }
                }
                if (ContentManagerPrivate != value)
                {
                    ContentManagerPrivate = value;
                    OnPropertyChanged("ContentManager");
                }
            }
        }

        [XmlIgnore]
        public StorageConfiguration SelectedStorageConfiguration
        {
            get
            {
                if (IsLinkable && Linked && !string.IsNullOrEmpty(LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == LinkedTo);
                    if (instrument != null)
                    {
                        return instrument.SelectedStorageConfiguration;
                    }
                }
                return SelectedStorageConfigurationPrivate;
            }
            set
            {
                if (IsLinkable && Linked && !string.IsNullOrEmpty(LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == LinkedTo);
                    if (instrument != null)
                    {
                        if (instrument.SelectedStorageConfiguration != value)
                        {
                            instrument.SelectedStorageConfiguration = value;
                            OnPropertyChanged("SelectedStorageConfiguration");
                        }
                        return;
                    }
                }
                if (SelectedStorageConfigurationPrivate != value)
                {
                    SelectedStorageConfigurationPrivate = value;
                    OnPropertyChanged("SelectedStorageConfiguration");
                }
            }
        }

        [XmlArray]
        public ObservableCollection<StorageConfiguration> StorageConfigurations
        {
            get
            {
                if (IsLinkable && Linked && !string.IsNullOrEmpty(LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == LinkedTo);
                    if (instrument != null)
                    {
                        return instrument.StorageConfigurationsPrivate;
                    }
                }
                return StorageConfigurationsPrivate;
            }
            set
            {
                if (IsLinkable && Linked && !string.IsNullOrEmpty(LinkedTo))
                {
                    Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == LinkedTo);
                    if (instrument != null)
                    {
                        if (instrument.StorageConfigurations != value)
                        {
                            instrument.StorageConfigurations = value;
                            OnPropertyChanged("StorageConfigurations");
                        }
                        return;
                    }
                }
                if (StorageConfigurationsPrivate != value)
                {
                    StorageConfigurationsPrivate = value;
                    OnPropertyChanged("StorageConfigurations");
                }
                if (StorageConfigurationsPrivate == null)
                {
                    return;
                }
                foreach (StorageConfiguration item in StorageConfigurationsPrivate)
                {
                    item.PropertyChanged += StorageConfiguration_PropertyChanged;
                }
            }
        }

        [XmlIgnore]
        public XRelayCommand Advanced { get; set; }

        [XmlAttribute]
        public string Manufacturer { get; set; }

        [XmlIgnore]
        public bool HasBeenModified
        {
            get
            {
                return HasBeenModifiedPrivate;
            }
            set
            {
                if (HasBeenModifiedPrivate != value)
                {
                    HasBeenModifiedPrivate = value;
                    OnPropertyChanged("HasBeenModified");
                }
            }
        }

        public virtual IEnumerable<InstrumentCommand> Commands
        {
            get
            {
                return CommandsPrivate;
            }
            set
            {
                if (CommandsPrivate != value)
                {
                    CommandsPrivate = value;
                    OnPropertyChanged("Commands");
                }
            }
        }

        [XmlElement]
        public Parameters Parameters
        {
            get
            {
                return ParametersPrivate;
            }
            set
            {
                if (ParametersPrivate != value)
                {
                    if (ParametersPrivate != null)
                    {
                        UnsubscribeFromParameterChanges();
                    }
                    ParametersPrivate = value;
                    if (ParametersPrivate != null)
                    {
                        SubscribeToParameterChanges();
                    }
                    OnPropertyChanged("Parameters");
                }
            }
        }

        public ObservableCollection<PropertiesButton> PropertiesButtons
        {
            get
            {
                return PropertiesButtonsPrivate;
            }
            set
            {
                if (PropertiesButtonsPrivate != value)
                {
                    PropertiesButtonsPrivate = value;
                    OnPropertyChanged("PropertiesButtons");
                }
            }
        }

        public ObservableCollection<PropertiesButton> BasicViewRuntimeButtons
        {
            get
            {
                return BasicViewRuntimeButtonsPrivate;
            }
            set
            {
                if (BasicViewRuntimeButtonsPrivate != value)
                {
                    BasicViewRuntimeButtonsPrivate = value;
                    OnPropertyChanged("BasicViewRuntimeButtons");
                }
            }
        }

        public PropertiesButton RunTimeButton
        {
            get
            {
                return RunTimeButtonPrivate;
            }
            set
            {
                if (RunTimeButtonPrivate != value)
                {
                    RunTimeButtonPrivate = value;
                    OnPropertyChanged("RunTimeButton");
                }
            }
        }

        [XmlAttribute]
        public bool DoNotSimulate
        {
            get
            {
                return DoNotSimulatePrivate;
            }
            set
            {
                if (DoNotSimulatePrivate != value)
                {
                    DoNotSimulatePrivate = value;
                    OnPropertyChanged("DoNotSimulate");
                }
            }
        }

        [XmlAttribute]
        public bool IsSelectivelySimulated
        {
            get
            {
                return IsSelectivelySimulatedPrivate;
            }
            set
            {
                if (IsSelectivelySimulatedPrivate != value)
                {
                    IsSelectivelySimulatedPrivate = value;
                    OnPropertyChanged("IsSelectivelySimulated");
                }
            }
        }

        [XmlAttribute]
        public bool IsLayoutLocked
        {
            get
            {
                return IsLayoutLockedPrivate;
            }
            set
            {
                if (IsLayoutLockedPrivate != value)
                {
                    IsLayoutLockedPrivate = value;
                    OnPropertyChanged("IsLayoutLocked");
                }
            }
        }

        [XmlAttribute]
        public bool IsLocked
        {
            get
            {
                return Status == InstrumentStatus.Locked;
            }
            set
            {
                if (value)
                {
                    Status = InstrumentStatus.Locked;
                }
                else if (Status == InstrumentStatus.Locked)
                {
                    Status = InstrumentStatus.Ready;
                }
                OnPropertyChanged("IsLocked");
            }
        }

        [XmlAttribute]
        public bool IsDisabled
        {
            get
            {
                return IsDisabledPrivate;
            }
            set
            {
                if (IsDisabledPrivate != value)
                {
                    IsDisabledPrivate = value;
                    OnPropertyChanged("IsDisabled");
                    OnPropertyChanged(string.Empty);
                }
            }
        }

        [XmlIgnore]
        internal bool AsyncBusySet { get; set; }

        internal InstrumentStatus NonAsyncCompensatedStatus => StatusPrivate;

        public List<InstrumentCommand> AsyncCommandsInOrder
        {
            get
            {
                return AsyncCommandsInOrderPrivate;
            }
            set
            {
                if (AsyncCommandsInOrderPrivate != value)
                {
                    AsyncCommandsInOrderPrivate = value;
                    OnPropertyChanged("AsyncCommandsInOrder");
                }
            }
        }

        [XmlIgnore]
        public InstrumentStatus Status
        {
            get
            {
                if (AsyncBusySet && StatusPrivate == InstrumentStatus.Ready)
                {
                    return InstrumentStatus.Busy;
                }
                return StatusPrivate;
            }
            set
            {
                if (StatusPrivate != value)
                {
                    StatusPrivate = value;
                    OnPropertyChanged("Status");
                    if (value == InstrumentStatus.Locked && !IsLocked)
                    {
                        IsLocked = true;
                    }
                    else if (IsLocked && value != InstrumentStatus.Locked)
                    {
                        IsLocked = false;
                    }
                    if (ProgramManager == null)
                    {
                        ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                    }
                    if (ProgramManager.CurrentProgram != null)
                    {
                        VariableBase variable = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == InstanceName + ".Status");
                        if (variable != null)
                        {
                            Application.Current.Dispatcher.Invoke(delegate
                            {
                                variable.BaseValue = value.ToString();
                                MessagingService.Publish(new InstrumentStatusChangedMessage(this, this));
                            });
                        }
                        else
                        {
                            Log.Trace(InstanceName + " status variable does not exist, could not be set to " + value);
                        }
                        UpdatePlatesOnNest();
                    }
                }
                if (value == InstrumentStatus.Busy)
                {
                    AsyncBusySet = false;
                }
            }
        }

        public bool WasInitializedInSimulationMode { get; private set; }

        [XmlIgnore]
        public XRelayCommand Lock { get; private set; }

        [XmlIgnore]
        public XRelayCommand LaunchRemote { get; private set; }

        [XmlIgnore]
        public XRelayCommand AddStorageConfiguration { get; private set; }

        [XmlIgnore]
        public XRelayCommand EditStorageConfigurationName { get; private set; }

        [XmlIgnore]
        public XRelayCommand<object> RemoveStorageConfiguration { get; private set; }

        public string RemoteLaunchCommand
        {
            get
            {
                return RemoteLaunchCommandPrivate;
            }
            set
            {
                if (RemoteLaunchCommandPrivate != value)
                {
                    RemoteLaunchCommandPrivate = value;
                    OnPropertyChanged("RemoteLaunchCommand");
                }
            }
        }

        public InstrumentCategory Category
        {
            get
            {
                if (CategoryPrivate == InstrumentCategory.Miscellaneous)
                {
                    DescriptionAttribute descriptionAttribute = GetType().GetCustomAttributes(typeof(DescriptionAttribute), inherit: true).Cast<DescriptionAttribute>().FirstOrDefault();
                    if (descriptionAttribute != null && !string.IsNullOrEmpty(descriptionAttribute.Description) && Enum.TryParse<InstrumentCategory>(descriptionAttribute.Description, out var result))
                    {
                        return result;
                    }
                }
                return CategoryPrivate;
            }
            set
            {
                if (CategoryPrivate != value)
                {
                    CategoryPrivate = value;
                    OnPropertyChanged("Category");
                }
            }
        }

        public string DesignatedRobot
        {
            get
            {
                return DesignatedRobotPrivate;
            }
            set
            {
                if (DesignatedRobotPrivate != value)
                {
                    string designatedRobotPrivate = DesignatedRobotPrivate;
                    DesignatedRobotPrivate = value;
                    OnDesignatedRobotChanged(designatedRobotPrivate);
                    OnPropertyChanged("DesignatedRobot");
                }
            }
        }

        public ObservableCollection<string> AvaliableRobots
        {
            get
            {
                return AvaliableRobotsPrivate;
            }
            set
            {
                if (AvaliableRobotsPrivate != value)
                {
                    AvaliableRobotsPrivate = value;
                    OnPropertyChanged("AvaliableRobots");
                }
            }
        }

        public bool ImplementsStreamlinedProcessTiming { get; set; }

        [XmlIgnore]
        public Visibility ShowReadyEvaluationBadge
        {
            get
            {
                return ShowReadyEvaluationBadgePrivate;
            }
            set
            {
                ShowReadyEvaluationBadgePrivate = value;
                OnPropertyChanged("ShowReadyEvaluationBadge");
            }
        }

        [XmlIgnore]
        public Visibility ShowSkipEvaluationBadge
        {
            get
            {
                return ShowSkipEvaluationBadgePrivate;
            }
            set
            {
                ShowSkipEvaluationBadgePrivate = value;
                OnPropertyChanged("ShowSkipEvaluationBadge");
            }
        }

        public bool IsInstrumentPropertiesViewForCommandsBeingShown
        {
            get
            {
                bool isInstrumentPropertiesViewForCommandsBeingShown = _isInstrumentPropertiesViewForCommandsBeingShown;
                _isInstrumentPropertiesViewForCommandsBeingShown = false;
                return isInstrumentPropertiesViewForCommandsBeingShown;
            }
        }

        public string Station
        {
            get
            {
                return StationPrivate;
            }
            set
            {
                if (StationPrivate != value)
                {
                    StationPrivate = value;
                    OnPropertyChanged("Station");
                }
            }
        }

        [XmlIgnore]
        public bool Loaded { get; set; }

        [XmlIgnore]
        public bool DoesNotAcceptPlates { get; set; }

        public int NumberOfStacks { get; set; }

        public int NumberOfHotels { get; set; }

        public event EventHandler PlatesOnNestMayHaveChanged;

        public string[] Run(string commandName, params object[] parameters)
        {
            Parameters parameters2 = BootStrapCache.ProgramManager.CurrentProgram.Parameters;
            InstrumentCommand instrumentCommand = (Commands.FirstOrDefault((InstrumentCommand c) => c.Name == commandName) ?? throw new ArgumentException("Could not find a command named " + commandName)).CreateNewInstance() as InstrumentCommand;
            for (int i = 0; i < parameters.Length; i++)
            {
                if (instrumentCommand.InputParameters.Variables.Count <= i)
                {
                    throw new ArgumentException("Too many parameters specified for this command.");
                }
                instrumentCommand.InputParameters.Variables[i].BaseValue = parameters[i].ToString();
            }
            Parameters parameters3 = instrumentCommand.InputParameters.Clone();
            instrumentCommand.Execute(parameters3, parameters2);
            parameters3.DisposeOfEventSubscriptions();
            return instrumentCommand.LastExecutionOutputParameters.Variables.Select((VariableBase v) => v.BaseValue).ToArray();
        }

        public Task<string[]> RunAsync(string commandName, params object[] parameters)
        {
            return Task.Factory.StartNew(() => Run(commandName, parameters));
        }

        public virtual void ClearStacks()
        {
            if (ContentManager == null)
            {
                return;
            }
            lock (ContentManager.RuntimeDataManager.TransactionLocker)
            {
                using (ContentManager.RuntimeDataManager.BeginTransaction())
                {
                    ContentManager.BuildDataTables();
                    foreach (LIFOContent lIFOContent in ContentManager.LIFOContents)
                    {
                        ContentManager.RuntimeDataManager.InsertOrUpdate(ContentManager.LIFOTableName, "Stack", lIFOContent.Name, new string[6] { "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" }, new string[6]
                        {
                            "0",
                            lIFOContent.Zone,
                            string.Empty,
                            LIFODirection.Input.ToString(),
                            "False",
                            "False"
                        });
                    }
                }
            }
        }

        public virtual void ClearStacks(string zone)
        {
            if (ContentManager == null)
            {
                return;
            }
            lock (ContentManager.RuntimeDataManager.TransactionLocker)
            {
                using (ContentManager.RuntimeDataManager.BeginTransaction())
                {
                    ContentManager.BuildDataTables();
                    foreach (LIFOContent item in ContentManager.LIFOContents.Where((LIFOContent c) => c.Zone == zone || string.IsNullOrEmpty(zone)))
                    {
                        ContentManager.RuntimeDataManager.InsertOrUpdate(ContentManager.LIFOTableName, "Stack", item.Name, new string[6] { "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" }, new string[6]
                        {
                            "0",
                            item.Zone,
                            string.Empty,
                            LIFODirection.Input.ToString(),
                            "False",
                            "False"
                        });
                    }
                }
            }
        }

        public virtual void FillStacks(string zone, string labware, int plates)
        {
            FillStacks(zone, labware, plates, isSelaed: false, isLidded: false);
        }

        public virtual void FillStacks(string zone, string labware, int plates, bool isSelaed, bool isLidded)
        {
            if (ContentManager == null)
            {
                return;
            }
            lock (ContentManager.RuntimeDataManager.TransactionLocker)
            {
                using (ContentManager.RuntimeDataManager.BeginTransaction())
                {
                    ContentManager.BuildDataTables();
                    IEnumerable<LIFOContent> enumerable = ContentManager.LIFOContents.Where((LIFOContent c) => c.Zone == zone || string.IsNullOrEmpty(zone));
                    foreach (LIFOContent item in enumerable)
                    {
                        item.Labware = labware;
                        int num = Math.Min(ContentManager.GetCapacityForStack(item), plates);
                        plates -= num;
                        ContentManager.RuntimeDataManager.InsertOrUpdate(ContentManager.LIFOTableName, "Stack", item.Name,
                            new string[6] { "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" },
                            new string[6]
                        {
                            num.ToString(),
                            item.Zone,
                            labware,
                            LIFODirection.Input.ToString(),
                            "False",
                            "False"
                        });
                    }
                    LIFOContent lIFOContent = enumerable.LastOrDefault();
                    if (lIFOContent != null)
                    {
                        ContentManager.RuntimeDataManager.InsertOrUpdate(ContentManager.LIFOTableName, "Stack", lIFOContent.Name, new string[6] { "Plates_In_Stack", "Zone", "Labware", "Direction", "Plates_Lidded", "Plates_Sealed" }, new string[6]
                        {
                            "0",
                            lIFOContent.Zone,
                            labware,
                            LIFODirection.Output.ToString(),
                            "False",
                            "False"
                        });
                    }
                }
            }
        }

        public virtual void ClearHotels()
        {
            if (ContentManager != null)
            {
                ContentManager.ClearRandomAccessHotels();
            }
        }

        public virtual void ClearHotels(string zone)
        {
            if (ContentManager != null)
            {
                ContentManager.ClearHotelsByZone(zone);
            }
        }

        public virtual void FillHotels(string zone, List<string> plates)
        {
            if (ContentManager != null)
            {
                ContentManager.FillRandomAccessHotels(zone, plates);
            }
        }

        public virtual void FillHotels(string zone, string rootName, int plates)
        {
            if (ContentManager != null)
            {
                List<string> plates2 = (from i in Enumerable.Range(1, plates)
                                        select rootName + i).ToList();
                ContentManager.FillRandomAccessHotels(zone, plates2);
            }
        }

        public virtual void FillHotels(string zone, string rootName, int plates, string labware, bool isSealed, bool isLidded)
        {
            if (ContentManager != null)
            {
                List<string> plates2 = (from i in Enumerable.Range(1, plates)
                                        select rootName + i).ToList();
                ContentManager.FillRandomAccessHotels(zone, plates2, labware, isSealed, isLidded);
            }
        }

        public virtual int GetPlatesInHotelsByZone(string zone)
        {
            if (ContentManager != null)
            {
                return ContentManager.RandomAccessContents.Count((RandomAccessContent r) => !string.IsNullOrEmpty(r.Barcode) && r.Zone.Split(',').Any((string z) => z == zone));
            }
            return 0;
        }

        public virtual int GetPlatesInStacksByZone(string zone)
        {
            if (ContentManager != null)
            {
                int num = 0;
                {
                    foreach (LIFOContent item in ContentManager.LIFOContents.Where((LIFOContent s) => s.Zone.Split(',').Any((string z) => z == zone)))
                    {
                        num += item.PlatesInStack;
                    }
                    return num;
                }
            }
            return 0;
        }

        public virtual bool ContainsBarcode(string barcode)
        {
            if (ContentManager != null)
            {
                return ContentManager.ContainsBarcode(barcode);
            }
            return false;
        }

        public virtual bool PreviouslyContainedBarcode(string barcode)
        {
            if (ContentManager != null)
            {
                ContentManager.LoadContent();
                return ContentManager.RandomAccessContents.Any((RandomAccessContent c) => c.PreviousBarcode == barcode);
            }
            return false;
        }

        public virtual void ReDefineHotels(int numberOfHotels, int hotelNameStartIndex, int shelves, double pitch)
        {
            UIHelper.RunOnGuiThread(delegate
            {
                StorageConfiguration selectedStorageConfiguration = SelectedStorageConfiguration;
                selectedStorageConfiguration.PlateSources.Clear();
                for (int i = hotelNameStartIndex; i <= hotelNameStartIndex + (numberOfHotels - 1); i++)
                {
                    selectedStorageConfiguration.PlateSources.Add(new RandomAccessHotel
                    {
                        Name = "Hotel " + i,
                        Pitch = pitch,
                        Shelves = shelves
                    });
                }
                try
                {
                    if (ContentManager != null)
                    {
                        ContentManager.BuildDataTables();
                    }
                    else
                    {
                        object obj = this;
                        ((dynamic)obj).StorageManager.DataTableHelper.CreateShelfAndStackRows();
                    }
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Script call to instrument ReconfigureHotels"));
                }
            });
        }

        public virtual void DefineHotelZone(string hotelName, int startShelf, int endShelf, string zone)
        {
            if (string.IsNullOrWhiteSpace(hotelName))
            {
                throw new ArgumentException("hotelName can not be null or empty");
            }
            if (startShelf <= 0 || endShelf < startShelf)
            {
                throw new ArgumentException("startShelf or endShelf are invalid");
            }
            if (ContentManager != null)
            {
                ContentManager.BuildDataTables();
                List<string[]> source = (from r in ContentManager.RuntimeDataManager.GetAllRows(ContentManager.RandomAccessTableName, new string[5] { "Hotel", "Shelf", "Barcode", "Zone", "rowid" })
                                         where r[0] == hotelName
                                         select r).ToList();
                int index;
                for (index = startShelf; index <= endShelf; index++)
                {
                    string[] array = source.FirstOrDefault((string[] r) => r[1] == index.ToString());
                    if (array == null)
                    {
                        throw new InvalidOperationException("Could not find a matching shelf '" + index + "' in " + hotelName);
                    }
                    ContentManager.RuntimeDataManager.UpdateRowByID(ContentManager.RandomAccessTableName, array[4], "Zone", zone);
                }
                return;
            }
            dynamic val = ((dynamic)this).StorageManager;
            if (val != null)
            {
                for (int i = startShelf; i <= endShelf; i++)
                {
                    foreach (dynamic item in val.AllShelves)
                    {
                        if (item.Hotel == hotelName && item.Shelf == i)
                        {
                            item.Zone = zone;
                        }
                    }
                }
                return;
            }
            throw new InvalidOperationException("StorageManager is null");
        }

        private void RefreshLinkOptions(out bool isLinkedStateValid)
        {
            isLinkedStateValid = true;
            if (BootStrapCache.ProgramManager != null && BootStrapCache.ProgramManager.CurrentProgram != null && IsLinkable)
            {
                List<string> list = (from i in BootStrapCache.ProgramManager.CurrentProgram.Instruments
                                     where i.IsLinkable && i != this && !i.Linked
                                     select i.InstanceName).ToList();
                List<string> list2 = (from i in BootStrapCache.ProgramManager.CurrentProgram.Instruments
                                      where i.IsLinkable && i != this && i.Linked && i.LinkedTo == InstanceName
                                      select i into s
                                      select s.InstanceName).ToList();
                bool flag = (list.Count != 0 || Linked) && list2.Count == 0;
                string linkedOptionTooltip = "";
                if (flag)
                {
                    linkedOptionTooltip = ((!Linked) ? "Link to another storage instrument." : ("Linked to '" + LinkedTo + "'."));
                }
                else if (list2.Count != 0)
                {
                    linkedOptionTooltip = "Storage instruments linked to this: " + string.Join(", ", list2.ToArray());
                }
                else if (list.Count == 0)
                {
                    linkedOptionTooltip = "There are no storage instruments to link to.";
                }
                isLinkedStateValid = !Linked || (!string.IsNullOrEmpty(LinkedTo) && list.Contains(LinkedTo));
                IsLinkedEnabled = flag;
                LinkOptions = new ObservableCollection<string>(list);
                LinkedOptionTooltip = linkedOptionTooltip;
            }
        }

        private static void RefreshAllLinkOptions(bool resetInvalidLinkedOption = false)
        {
            if (BootStrapCache.ProgramManager == null || BootStrapCache.ProgramManager.CurrentProgram == null || BootStrapCache.ProgramManager.CurrentProgram.Instruments == null)
            {
                return;
            }
            foreach (Instrument item in BootStrapCache.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i.IsLinkable))
            {
                item.RefreshLinkOptions(out var isLinkedStateValid);
                if (!isLinkedStateValid)
                {
                    item.Linked = false;
                }
            }
        }

        static Instrument()
        {
            _platesOnNestLockObj = new object();
            BackGroundFileNamesPrivate = new ObservableCollection<string>();
            BackgroundImagesPrivate = new ObservableCollection<Image>();
            SetBackgroundFileNames();
        }

        public Instrument()
        {
            Category = InstrumentCategory.Miscellaneous;
            if (this is IRobotInstrument)
            {
                DoesNotAcceptPlates = true;
            }
            Parameters = new Parameters();
            PropertiesButtons = new ObservableCollection<PropertiesButton>();
            Description = string.Empty;
            FirmwareVersion = string.Empty;
            Name = string.Empty;
            Status = InstrumentStatus.Ready;
            Manufacturer = "Unknown";
            Configurations = new ObservableCollection<InstrumentConfiguration>();
            IMessagingService MessagingService = BootStrapper.GetInstance<IMessagingService>();
            MessagingService.Subscribe<InsturmentAddOrRemoveMessage>(delegate
            {
                UpdateAvailableRobots();
            });
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                UpdateAvailableRobots();
            });
            MessagingService.Subscribe(delegate (LayoutDesignerLockChangedMessage m)
            {
                IsLayoutLocked = m.IsLocked;
            });
            SubscribeToParameterChanges();
            Lock = new XRelayCommand(delegate
            {
                if (Status == InstrumentStatus.Locked)
                {
                    Status = InstrumentStatus.Ready;
                }
                else if (Status == InstrumentStatus.Ready)
                {
                    Status = InstrumentStatus.Locked;
                }
            });
            LaunchRemote = new XRelayCommand(delegate
            {
                if (!string.IsNullOrEmpty(RemoteLaunchCommand))
                {
                    int num = RemoteLaunchCommand.IndexOf(' ');
                    if (num > 0)
                    {
                        string fileName = RemoteLaunchCommand.Substring(0, num);
                        string arguments = RemoteLaunchCommand.Substring(num);
                        System.Diagnostics.Process.Start(fileName, arguments);
                    }
                    else
                    {
                        System.Diagnostics.Process.Start(RemoteLaunchCommand);
                    }
                }
            });
            AddStorageConfiguration = new XRelayCommand(delegate
            {
                int i = default(int);
                for (i = 1; i <= StorageConfigurations.Count + 1; i++)
                {
                    if (StorageConfigurations.Where((StorageConfiguration c) => c.Name == LanguageManager.Instance.GetLangValue("Storage Configuration") + i).Count() == 0)
                    {
                        PossibleTypes possibleTypes = PossibleTypes.Both;
                        if (ContentManager != null)
                        {
                            possibleTypes = ContentManager.PossibleTypes;
                        }
                        StorageConfiguration storageConfiguration2 = new StorageConfiguration(LanguageManager.Instance.GetLangValue("Storage Configuration") + i, 10, possibleTypes);
                        StorageConfigurations.Add(storageConfiguration2);
                        SelectedStorageConfiguration = StorageConfigurations[StorageConfigurations.IndexOf(storageConfiguration2)];
                        storageConfiguration2.PropertyChanged += StorageConfiguration_PropertyChanged;
                        break;
                    }
                }
            });
            RemoveStorageConfiguration = new XRelayCommand<object>(delegate (object o )
            {
                StorageConfiguration storageConfiguration = o as StorageConfiguration;
                if (UserInteraction.RequestResponse("Are you sure?", "Delete " + storageConfiguration.Name, MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    StorageConfigurations.Remove(storageConfiguration);
                    storageConfiguration.PropertyChanged -= StorageConfiguration_PropertyChanged;
                }
            });
            if (SelectedStorageConfiguration == null && StorageConfigurations != null && StorageConfigurations.Count > 0)
            {
                SelectedStorageConfiguration = StorageConfigurations.FirstOrDefault();
            }
            Advanced = new XRelayCommand(delegate
            {
                MessagingService.Publish(new CloseInstrumentFunctionsPopupMessage(this));
                AdvancedInstrumentOptionsViewModel model = new AdvancedInstrumentOptionsViewModel(this);
                AdvancedInstrumentOptionsWindow window = new AdvancedInstrumentOptionsWindow
                {
                    DataContext = model
                };
                _defaultInstrumentPropertiesViewCount++;
                if (_defaultInstrumentPropertiesViewCount == 1)
                {
                    _isInstrumentPropertiesViewForCommandsBeingShown = true;
                }
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                window.Owner = Application.Current.MainWindow;
                window.Closed += delegate
                {
                    model.EndLogging();
                };
                window.Closed += AdvancedInstrumentOptionsWindow_Closed;
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    window.Show();
                });
            }, ( ) => _defaultInstrumentPropertiesViewCount == 0);
        }

        private void AdvancedInstrumentOptionsWindow_Closed(object sender, EventArgs e)
        {
            _defaultInstrumentPropertiesViewCount--;
        }

        private void StorageConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PlateSources")
            {
                UnsaveProgram();
            }
        }

        public virtual void UpdatePlatesOnNest()
        {
            lock (_platesOnNestLockObj)
            {
                PlatesOnNests.Clear();
                foreach (string nest in Nests)
                {
                    string variableName = CompositionHelper.PlateOnNestVariableName(this, nest);
                    VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == variableName);
                    if (variableBase != null)
                    {
                        string baseValue = variableBase.BaseValue;
                        PlatesOnNests.Add(((nest == "Default") ? "Nest" : nest) + ": " + (string.IsNullOrEmpty(baseValue) ? "Empty" : baseValue));
                    }
                }
                RaisePlatesOnNestMayHaveChanged();
            }
        }

        protected virtual void RaisePlatesOnNestMayHaveChanged()
        {
            this.PlatesOnNestMayHaveChanged?.Invoke(this, new EventArgs());
        }

        public virtual void UpdatePlatesOnNest(List<string> plates)
        {
            lock (_platesOnNestLockObj)
            {
                UpdatePlatesOnNest();
                plates.Clear();
                foreach (string platesOnNest in PlatesOnNests)
                {
                    plates.Add(platesOnNest);
                }
            }
        }

        private static void SetBackgroundFileNames()
        {
            try
            {
                BackGroundFileNamesPrivate.Clear();
                string path = new FileInfo(Assembly.GetEntryAssembly().Location).DirectoryName + "\\Backgrounds\\";
                if (Directory.Exists(path))
                {
                    FileInfo[] files = new DirectoryInfo(path).GetFiles("*.png", SearchOption.AllDirectories);
                    foreach (FileInfo fileInfo in files)
                    {
                        BackGroundFileNamesPrivate.Add(fileInfo.FullName);
                    }
                }
                BackgroundImagesPrivate.Clear();
                foreach (string item in BackGroundFileNamesPrivate)
                {
                    BackgroundImagesPrivate.Add(new Image
                    {
                        Width = 24.0,
                        Height = 24.0,
                        Source = new BitmapImage
                        {
                            UriSource = new Uri(item)
                        }
                    });
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Loading instrument backgrounds."));
            }
        }

        private void UnsubscribeFromParameterChanges()
        {
            Parameters.PropertyChanged -= v_PropertyChanged;
            ParametersPrivate.Variables.CollectionChanged -= Variables_CollectionChanged;
            foreach (VariableBase variable in ParametersPrivate.Variables)
            {
                variable.PropertyChanged -= v_PropertyChanged;
            }
        }

        private void SubscribeToParameterChanges()
        {
            Parameters.PropertyChanged += v_PropertyChanged;
            Parameters.Variables.CollectionChanged += Variables_CollectionChanged;
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            foreach (VariableBase variable in Parameters.Variables)
            {
                variable.PropertyChanged += v_PropertyChanged;
            }
        }

        private void v_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UnsaveProgram();
        }

        protected   void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            if (!ChangesToIgnore.Contains(propertyName))
            {
                UnsaveProgram();
            }
        }

        private void UnsaveProgram()
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (ProgramManager.CurrentProgram != null)
            {
                ProgramManager.CurrentProgram.HasBeenModified = true;
            }
            HasBeenModified = true;
        }

        public virtual string GetAssemblyVersion()
        {
            return GetType().Assembly.GetInformationalVersion();
        }

        public virtual Instrument CreateNewInstance(InstrumentInstance instance, bool loadDefaultValues)
        {
            Instrument instrument = Activator.CreateInstance(GetType()) as Instrument;
            instrument.Grip = instance.Grip;
            instrument.InstanceName = instance.InstanceName;
            instrument.SerialNumber = instance.SerialNumber;
            instrument.BackgroundImageLocation = GetInstrumentBackgroundPathFromInstance(instance.BackgroundImageLocation);
            instrument.IsSelectivelySimulated = instance.IsSelectivelySimulated;
            instrument.IsDisabled = instance.IsDisabled;
            instrument.IsLocked = instance.IsLocked;
            instrument.LayoutPositionLeftInMillimeters = instance.LayoutPositionLeftInMillimeters;
            instrument.LayoutPositionTopInMillimeters = instance.LayoutPositionTopInMillimeters;
            instrument.Rotation = instance.Rotation;
            if (instance.StorageConfigurations != null && instance.StorageConfigurations.Count > 0)
            {
                instrument.StorageConfigurations = instance.StorageConfigurations;
                instrument.SelectedStorageConfiguration = instrument.StorageConfigurations.Where((StorageConfiguration sc) => sc.Name == instance.SelectedStorageConfiguration).FirstOrDefault();
            }
            instrument.SelectedConfiguration = instrument.Configurations.Where((InstrumentConfiguration c) => c.Name == instance.SelectedInstrumentConfiguration).FirstOrDefault();
            if (instance.Parameters != null)
            {
                bool flag = true;
                foreach (VariableBase v in instance.Parameters.Variables)
                {
                    if (!instrument.Parameters.Variables.Any((VariableBase a) => a.Name == v.Name))
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    instrument.Parameters = instance.Parameters;
                }
            }
            if (instrument.Parameters == null)
            {
                instrument.Parameters = Parameters.Empty();
            }
            if (loadDefaultValues)
            {
                instrument.GetSavedParametersFromConfigurationFile();
            }
            foreach (VariableBase variable in instrument.Parameters.Variables)
            {
                if (variable is StringVariable)
                {
                    StringVariable stringVariable = variable as StringVariable;
                    if (stringVariable.IsComPort || stringVariable.Name.ToUpper() == "COM PORT")
                    {
                        stringVariable.Options = new ObservableCollection<string>(SerialPort.GetPortNames());
                    }
                }
            }
            instrument.IsLandscape = instance.IsLandscape;
            instrument.IsRemote = instance.IsRemote;
            instrument.ConnectOnDemand = instance.ConnectOnDemand;
            instrument.DelayShutdown = instance.DelayShutdown;
            instrument.ShutdownMinutes = instance.ShutdownDelay;
            instrument.RemoteIP = instance.RemoteIP;
            instrument.RemotePort = instance.RemotePort;
            instrument.Linked = instance.IsLinked;
            instrument.LinkedTo = instance.LinkedTo;
            instrument.DisableTraceLogging = instance.DisableTraceLogging;
            instrument.DesignatedRobotPrivate = instance.DesignatedRobot;
            instrument.Station = instance.Station;
            if (instrument.Commands == null)
            {
                instrument.Commands = new List<InstrumentCommand>();
            }
            foreach (InstrumentCommand command in instrument.Commands)
            {
                command.Instrument = instrument;
            }
            instrument.OnLoaded();
            return instrument;
        }

        protected virtual void LogChange(string property, object oldValue, object newValue)
        {
            if (Loaded)
            {
                if (oldValue == null)
                {
                    oldValue = "NULL";
                }
                if (newValue == null)
                {
                    newValue = "NULL";
                }
                Log.LogProgramChangeContext(property, oldValue.ToString(), newValue.ToString());
            }
        }

        public virtual InstrumentCommand GetExtendNestCommand(string nest)
        {
            return null;
        }

        public virtual InstrumentCommand GetRetractNestCommand(string nest)
        {
            return null;
        }

        private string GetInstrumentBackgroundPathFromInstance(string instancePath)
        {
            if (string.IsNullOrEmpty(instancePath))
            {
                return instancePath;
            }
            if (instancePath.StartsWith("%InstallFolder%"))
            {
                return Path.Combine(new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).FullName + "Backgrounds", instancePath.TrimStart("%InstallFolder%".ToCharArray()));
            }
            return instancePath;
        }

        public virtual void OnInstrumentAddedToProgram(Program program)
        {
            if (!program.Variables.Any((VariableBase v) => v.Name == InstanceName + ".Status"))
            {
                StringVariable stringVariable = new StringVariable(InstanceName + ".Status")
                {
                    InitialValue = "Ready"
                };
                stringVariable.NotUserChangable = true;
                stringVariable.Options = new ObservableCollection<string>(from InstrumentStatus s in Enum.GetValues(typeof(InstrumentStatus))
                                                                          select s.ToString());
                stringVariable.ConstrainToOptions = true;
                program.Variables.Add(stringVariable);
            }
            if (BackGroundFileNames.Count < 1)
            {
                System.Windows.MessageBox.Show("No background images could be found.");
            }
            else
            {
                int index = program.Instruments.Count % BackGroundFileNames.Count;
                if (string.IsNullOrEmpty(BackgroundImageLocation))
                {
                    BackgroundImageLocation = BackGroundFileNames[index];
                }
            }
            UpdateAvailableRobots();
            RefreshAllLinkOptions(resetInvalidLinkedOption: true);
        }

        private void UpdateAvailableRobots()
        {
            AvaliableRobots = new ObservableCollection<string>(from i in BootStrapCache.ProgramManager.CurrentProgram.Instruments
                                                               where i is IRobotInstrument
                                                               select i.InstanceName);
            if (AvaliableRobots.Any() && string.IsNullOrEmpty(DesignatedRobot))
            {
                DesignatedRobot = AvaliableRobots.FirstOrDefault();
            }
            if (AvaliableRobots.Count() > 1)
            {
                AvaliableRobots.Add("None");
            }
        }

        public virtual bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            bool result = true;
            if (string.IsNullOrEmpty(Name))
            {
                errors.Add(new ValidationError("Instrument not named", this));
                result = false;
            }
            foreach (VariableBase variable in Parameters.Variables)
            {
                if (variable is StringVariable)
                {
                    if ((variable as StringVariable).CanBeEmpty && string.IsNullOrEmpty(variable.BaseValue))
                    {
                        variable.BaseValue = string.Empty;
                    }
                    else if (!(variable as StringVariable).CanBeEmpty && string.IsNullOrEmpty(variable.BaseValue))
                    {
                        errors.Add(new ValidationError("Value cannot be blank: " + variable.Name, this));
                        result = false;
                    }
                }
                else if (string.IsNullOrEmpty(variable.BaseValue))
                {
                    errors.Add(new ValidationError("Value cannot be blank: " + variable.Name, this));
                    result = false;
                }
            }
            return result;
        }

        public virtual void OnLoaded()
        {
            MessagingService.Subscribe<ProgramPauseMessage>(delegate
            {
                PauseHasBeenRequested = true;
            });
            MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                PauseHasBeenRequested = false;
            });
            List<InstrumentCommand> list = Commands.ToList();
            IEnumerable<ExternalInstrumentCommand> enumerable = from c in BootStrapper.GetInstances<ExternalInstrumentCommand>()
                                                                where c.InstrumentType == GetType()
                                                                select c;
            foreach (ExternalInstrumentCommand item in enumerable)
            {
                item.InstrumentInstanceName = InstanceName;
            }
            list.AddRange(enumerable);
            Commands = list;
            Loaded = true;
            SetVariableContexts();
        }

        private void SetVariableContexts()
        {
            Parameters.Variables.ForEach(delegate (VariableBase v)
            {
                v.Context = VariableContext.InstrumentProperty;
            });
        }

        public virtual void Initialize()
        {
            RetryFlag = false;
        }

        public virtual void LocalInitializeIfRunningRemote()
        {
        }

        public virtual void HandleErrorBeforeUserNotification(InstrumentCommand commandThatErrored)
        {
        }

        public virtual void HandleErrorAfterUserNotification(InstrumentCommand commandThatErrored, ProgramManager.RuntimeExceptionResponse userResponse)
        {
            if (userResponse == ProgramManager.RuntimeExceptionResponse.Ignore || userResponse == ProgramManager.RuntimeExceptionResponse.Modify)
            {
                Status = InstrumentStatus.Ready;
            }
        }

        public virtual Window BeforeErrorPopup(ErrorPopupWindowView view, ErrorPopupWindowViewModel viewModel, InstrumentCommand commandThatErrored)
        {
            return view;
        }

        public virtual void SimulateInitialization()
        {
            WasInitializedInSimulationMode = true;
        }

        public virtual void Shutdown()
        {
            WasInitializedInSimulationMode = false;
        }

        public virtual void PlatformEmergencyStop()
        {
        }

        public virtual void RecoverFromPlatformEmergencyStop()
        {
        }

        public void ProtectedShutdown()
        {
            try
            {
                HasBeenInitialized = false;
                Shutdown();
            }
            catch (Exception ex)
            {
                Log.Trace(LanguageManager.Instance.GetLangValue("Error while shutting down instrument") + Name + ". Error = " + ex.Message);
                Log.LogException(ex, LanguageManager.Instance.GetLangValue("Shutting down") + InstanceName);
            }
        }

        public virtual void SimulateShutDown()
        {
            if (!WasInitializedInSimulationMode && IsSelectivelySimulated)
            {
                try
                {
                    Log.Trace(LanguageManager.Instance.GetLangValue("Attempting to shutdown selectively simulated") + InstanceName + LanguageManager.Instance.GetLangValue("since it was initialized before being simulated.  This is done to prevent"));
                    Shutdown();
                }
                catch (Exception ex)
                {
                    Log.Trace(LanguageManager.Instance.GetLangValue("Error while attempting to shutdown selectively simulated") + InstanceName + " - " + ex.Message);
                }
            }
            WasInitializedInSimulationMode = false;
        }

        public virtual object GetView(ViewContext context)
        {
            switch (context)
            {
                case ViewContext.Control:
                    return Name;
                case ViewContext.TreeView:
                    return Name;
                case ViewContext.Icon:
                    return string.Empty;
                case ViewContext.Title:
                    return Name;
                case ViewContext.Properties:
                    RefreshAllLinkOptions(resetInvalidLinkedOption: true);
                    return new DefaultInstrumentPropertiesView
                    {
                        DataContext = this
                    };
                case ViewContext.DeckView:
                    return new DefaultInstrumentDeckView
                    {
                        DataContext = this
                    };
                default:
                    return Name;
            }
        }

        public virtual void SimulateOutput(InstrumentCommand command)
        {
        }

        public void SetCommandBackgrounds()
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (ProgramManager.CurrentProgram == null)
            {
                return;
            }
            if (this != null)
            {
                foreach (InstrumentCommand command in Commands)
                {
                    command.BackgroundImageLocation = BackgroundImageLocation;
                }
            }
            IEnumerable<WorkFlow> enumerable = ProgramManager.CurrentProgram.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildren());
            enumerable.Where((WorkFlow w) => IsMyCommand(w));
            List<WorkFlow> list = new List<WorkFlow>();
            foreach (WorkFlow item in enumerable)
            {
                if (IsMyCommand(item))
                {
                    list.Add(item);
                    continue;
                }
                foreach (WorkFlow child in GetChildren(item))
                {
                    if (IsMyCommand(child))
                    {
                        list.Add(child);
                    }
                }
            }
            foreach (WorkFlow item2 in list)
            {
                item2.BackgroundImageLocation = BackgroundImageLocation;
            }
        }

        public virtual void OnRemovedFromProgram(Program program)
        {
            VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == InstanceName + ".Status");
            if (variableBase != null)
            {
                program.Variables.Remove(variableBase);
            }
        }

        private IEnumerable<WorkFlow> GetChildren(WorkFlow workFlow)
        {
            List<WorkFlow> list = new List<WorkFlow>();
            foreach (WorkFlow child in workFlow.GetChildren())
            {
                list.Add(child);
                list.AddRange(GetChildren(child));
            }
            return list;
        }

        private bool IsMyCommand(WorkFlow wf)
        {
            if (wf is WorkflowCommandHandler && (wf as WorkflowCommandHandler).Command is InstrumentCommand && ((wf as WorkflowCommandHandler).Command as InstrumentCommand).InstrumentInstanceName == InstanceName)
            {
                return true;
            }
            return false;
        }

        public virtual void GetSavedParametersFromConfigurationFile()
        {
            string path = Path.Combine(ConfigurationManager.AppDataFolder, "Settings.xml");
            ConfigurationManager globalConfigurationManager = ProgramManager.GlobalConfigurationManager;
            globalConfigurationManager.LoadFromFile(path, continueToSyncChangesWithFile: true);
            BackgroundImageLocation = globalConfigurationManager.GetOrDefault(InstanceName + ".BackgroundImage", string.Empty);
            foreach (VariableBase variable in Parameters.Variables)
            {
                if (globalConfigurationManager.ContainsKey(InstanceName + "." + variable.Name))
                {
                    variable.BaseValue = globalConfigurationManager.GetOrDefault(InstanceName + "." + variable.Name, string.Empty);
                }
            }
        }

        public virtual string GetOrSetPropertiesInRemoteClient(string data)
        {
            return "Base Implementation (Default response)";
        }

        public void TraceLog(string text)
        {
            LogInstrumentTrace(text);
        }

        public void LogInstrumentTrace(string text)
        {
            if (!DisableTraceLogging)
            {
                //Log.Trace(CurrentlyExecutingWorkflowGuid + " - Instrument - " + InstanceName + " - " + CurrentlyExecutingWorkflowName + " - " + text);
                Log.Trace( InstanceName + " - " + CurrentlyExecutingWorkflowName + " - " + text);
            }
        }

        private void GetBrushFromBackgroundImage()
        {
            string backgroundImageLocation = BackgroundImageLocation;
            if (!string.IsNullOrEmpty(backgroundImageLocation))
            {
                ColorBrushPrivate = new SolidColorBrush(GetPixelColor(new BitmapImage(new Uri(backgroundImageLocation, UriKind.RelativeOrAbsolute)), 32, 32));
            }
            else
            {
                ColorBrushPrivate = new SolidColorBrush(Colors.White);
            }
        }

        public static Color GetPixelColor(BitmapSource source, int x, int y)
        {
            Color result = Colors.White;
            if (source != null)
            {
                try
                {
                    CroppedBitmap croppedBitmap = new CroppedBitmap(source, new Int32Rect(x, y, 1, 1));
                    byte[] array = new byte[4];
                    croppedBitmap.CopyPixels(array, 4, 0);
                    result = Color.FromRgb(array[2], array[1], array[0]);
                    return result;
                }
                catch (Exception)
                {
                    return result;
                }
            }
            return result;
        }

        public virtual void BuildTeachPoints(Action<string> teachPointBuilder)
        {
            if (this is IRobotInstrument || DoesNotAcceptPlates)
            {
                return;
            }
            if (Nests.Count > 1)
            {
                foreach (string nest in Nests)
                {
                    teachPointBuilder("");
                    teachPointBuilder(InstanceName + " " + nest + " Safe");
                    teachPointBuilder(InstanceName + " " + nest + " Nest");
                }
            }
            else if (Nests.Count == 1)
            {
                teachPointBuilder("");
                teachPointBuilder(InstanceName + " Safe");
                teachPointBuilder(InstanceName + " Nest");
            }
            if (NumberOfStacks == 1 || ToString() == "PeakRobotics.Carousel.Driver.CarouselInstrument")
            {
                teachPointBuilder("");
                teachPointBuilder(InstanceName + " Stack Top");
                teachPointBuilder(InstanceName + " Stack Bottom");
                teachPointBuilder(InstanceName + " Stack Safe");
            }
            else
            {
                for (int i = 1; i <= NumberOfStacks; i++)
                {
                    teachPointBuilder("");
                    teachPointBuilder("Stack " + i + " Top");
                    teachPointBuilder("Stack " + i + " Bottom");
                    teachPointBuilder("Stack " + i + " Safe");
                }
            }
            if (NumberOfHotels == 1 || ToString() == "PeakRobotics.Carousel.Driver.CarouselInstrument")
            {
                teachPointBuilder("");
                teachPointBuilder(InstanceName + " Hotel Top");
                teachPointBuilder(InstanceName + " Hotel Bottom");
                teachPointBuilder(InstanceName + " Hotel Retracted");
                teachPointBuilder(InstanceName + " Hotel Safe");
                return;
            }
            for (int j = 1; j <= NumberOfHotels; j++)
            {
                teachPointBuilder("Hotel " + j + " Scan");
                teachPointBuilder("Hotel " + j + " Top");
                teachPointBuilder("Hotel " + j + " Bottom");
                teachPointBuilder("Hotel " + j + " Retracted");
                teachPointBuilder("Hotel " + j + " Safe");
                teachPointBuilder("");
            }
        }

        public virtual IEnumerable<Sequence> BuildSequences(IEnumerable<Sequence> existingSequences)
        {
            if (this is IRobotInstrument || DoesNotAcceptPlates)
            {
                yield break;
            }
            foreach (string nest in Nests)
            {
                string nestName = InstanceName + ((nest == "Default") ? "" : (" " + nest));
                if (existingSequences != null && !existingSequences.Any((Sequence s) => s.Name == "Get Plate From " + nestName))
                {
                    yield return new Sequence
                    {
                        Name = "Get Plate From " + nestName,
                        Commands = new ObservableCollection<RobotCommand>
                        {
                            new MoveCommand
                            {
                                LocationName = nestName + " Safe",
                                ProfileName = "Default",
                                BlendOverwrite = true
                            },
                            new PickPlateCommand
                            {
                                LocationName = nestName + " Nest",
                                ProfileName = "Default",
                                WaitForInstrument = InstanceName,
                                BlendOverwrite = true
                            },
                            new MoveCommand
                            {
                                LocationName = nestName + " Safe",
                                ProfileName = "Default",
                                BlendOverwrite = true
                            }
                        }
                    };
                }
                if (existingSequences != null && !existingSequences.Any((Sequence s) => s.Name == "Put Plate On " + nestName))
                {
                    yield return new Sequence
                    {
                        Name = "Put Plate On " + nestName,
                        Commands = new ObservableCollection<RobotCommand>
                        {
                            new MoveCommand
                            {
                                LocationName = nestName + " Safe",
                                ProfileName = "Default",
                                BlendOverwrite = true
                            },
                            new PlacePlateCommand
                            {
                                LocationName = nestName + " Nest",
                                ProfileName = "Default",
                                WaitForInstrument = InstanceName,
                                BlendOverwrite = true
                            },
                            new MoveCommand
                            {
                                LocationName = nestName + " Safe",
                                ProfileName = "Default",
                                BlendOverwrite = true
                            }
                        }
                    };
                }
            }
        }

        public virtual void BuildVariables(Program program, IRobotInstrument robotInstrument)
        {
            if (this is IRobotInstrument)
            {
                if (Nests.Count > 1)
                {
                    foreach (string nest in Nests)
                    {
                        string variableName3 = "Plate On " + InstanceName + " " + nest;
                        if (!program.Variables.Any((VariableBase v) => v.Name == variableName3))
                        {
                            program.Variables.Add(new StringVariable(variableName3));
                        }
                    }
                }
                else
                {
                    string variableName2 = "Plate On " + InstanceName;
                    if (!program.Variables.Any((VariableBase v) => v.Name == variableName2))
                    {
                        program.Variables.Add(new StringVariable(variableName2));
                    }
                }
                if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Current Labware"))
                {
                    ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Current Labware"));
                }
            }
            else
            {
                if (DoesNotAcceptPlates)
                {
                    return;
                }
                foreach (string nest2 in Nests)
                {
                    string text = InstanceName + ((nest2 == "Default") ? "" : (" " + nest2));
                    string variableName = "Plate On " + text;
                    if (!program.Variables.Any((VariableBase v) => v.Name == variableName))
                    {
                        program.Variables.Add(new StringVariable(variableName));
                    }
                }
            }
        }

        public virtual void BuildDataTables(Program program, RuntimeDataManager database)
        {
        }

        public virtual void LaunchStorageConfiguration()
        {
            DefaultStorageConfigurationView defaultStorageConfigurationView = new DefaultStorageConfigurationView();
            defaultStorageConfigurationView.DataContext = this;
            defaultStorageConfigurationView.Owner = Application.Current.MainWindow;
            defaultStorageConfigurationView.ShowDialog();
        }

        public virtual void LaunchStorageContentView()
        {
            ContentManager.SelectedConfiguration = StorageConfigurations.FirstOrDefault();
            ContentManager.LoadContent(forceLoad: true);
            StorageContentEditorWindow storageContentEditorWindow = new StorageContentEditorWindow();
            storageContentEditorWindow.DataContext = this;
            storageContentEditorWindow.Owner = Application.Current.MainWindow;
            storageContentEditorWindow.ShowDialog();
        }

        public virtual void LoadStorageFromFile(string fileName)
        {
            ContentManager.SelectedConfiguration = StorageConfigurations.FirstOrDefault();
            ContentManager.LoadContent(forceLoad: true);
            ContentManager.LoadFromFile(fileName);
            ContentManager.SaveData.Execute();
        }

        public virtual void OnDesignatedRobotChanged(string oldValue)
        {
            Instrument instrument = BootStrapCache.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).ToList().FirstOrDefault((Instrument r) => r.InstanceName == DesignatedRobot);
            if (instrument == null)
            {
                return;
            }
            string title;
            foreach (string nest in Nests)
            {
                string text = InstanceName + ((nest == "Default") ? "" : (" " + nest));
                _ = "Plate On " + text;
                title = "Get Plate From " + text;
                Procedure procedure = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == title);
                if (procedure != null)
                {
                    IEnumerable<WorkFlow> childrenRecursive = procedure.WorkFlow.GetChildrenRecursive();
                    IEnumerable<InstrumentCommand> enumerable = from InstrumentCommand ic in from w in childrenRecursive
                                                                                             where w is WorkflowCommandHandler
                                                                                             select (w as WorkflowCommandHandler).Command into c
                                                                                             where c is InstrumentCommand
                                                                                             select c
                                                                where ic.Instrument is IRobotInstrument
                                                                select ic;
                    if (enumerable.Any())
                    {
                        foreach (InstrumentCommand item in enumerable)
                        {
                            item.Instrument = instrument;
                            childrenRecursive.Where((WorkFlow w) => w is WorkflowCommandHandler).ForEach(delegate (WorkFlow w)
                            {
                                (w as WorkflowCommandHandler).RaisePropertyChanged("BackgroundImageLocation");
                                (w as WorkflowCommandHandler).RaisePropertyChanged("ImageLocation");
                                (w as WorkflowCommandHandler).RaisePropertyChanged("Description");
                            });
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(oldValue))
                    {
                        foreach (SetVariableCommand item2 in (from w in childrenRecursive
                                                              where w is WorkflowCommandHandler
                                                              select (w as WorkflowCommandHandler).Command into c
                                                              where c is SetVariableCommand
                                                              select c).Cast<SetVariableCommand>())
                        {
                            if (item2.TargetVariable == "Plate On " + oldValue)
                            {
                                item2.TargetVariable = "Plate On " + instrument.InstanceName;
                            }
                            if (item2.Left == "Plate On " + oldValue)
                            {
                                item2.Left = "Plate On " + instrument.InstanceName;
                            }
                        }
                        foreach (RecordPlateMoveCommand item3 in (from w in childrenRecursive
                                                                  where w is WorkflowCommandHandler
                                                                  select (w as WorkflowCommandHandler).Command into c
                                                                  where c is RecordPlateMoveCommand
                                                                  select c).Cast<RecordPlateMoveCommand>())
                        {
                            VariableBase variableBase = item3.InputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == "Source Nest");
                            if (variableBase != null && variableBase.BaseValue == "Plate On " + oldValue)
                            {
                                variableBase.BaseValue = "Plate On " + instrument.InstanceName;
                            }
                            VariableBase variableBase2 = item3.InputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == "Destination Nest");
                            if (variableBase2 != null && variableBase2.BaseValue == "Plate On " + oldValue)
                            {
                                variableBase2.BaseValue = "Plate On " + instrument.InstanceName;
                            }
                        }
                    }
                }
                title = "Put Plate On " + text;
                procedure = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == title);
                if (procedure == null)
                {
                    continue;
                }
                IEnumerable<WorkFlow> childrenRecursive2 = procedure.WorkFlow.GetChildrenRecursive();
                IEnumerable<InstrumentCommand> enumerable2 = from InstrumentCommand ic in from w in childrenRecursive2
                                                                                          where w is WorkflowCommandHandler
                                                                                          select (w as WorkflowCommandHandler).Command into c
                                                                                          where c is InstrumentCommand
                                                                                          select c
                                                             where ic.Instrument is IRobotInstrument
                                                             select ic;
                if (enumerable2.Any())
                {
                    foreach (InstrumentCommand item4 in enumerable2)
                    {
                        item4.Instrument = instrument;
                    }
                    childrenRecursive2.Where((WorkFlow w) => w is WorkflowCommandHandler).ForEach(delegate (WorkFlow w)
                    {
                        (w as WorkflowCommandHandler).RaisePropertyChanged("BackgroundImageLocation");
                        (w as WorkflowCommandHandler).RaisePropertyChanged("ImageLocation");
                        (w as WorkflowCommandHandler).RaisePropertyChanged("Description");
                    });
                }
                if (string.IsNullOrWhiteSpace(oldValue))
                {
                    continue;
                }
                foreach (SetVariableCommand item5 in (from w in childrenRecursive2
                                                      where w is WorkflowCommandHandler
                                                      select (w as WorkflowCommandHandler).Command into c
                                                      where c is SetVariableCommand
                                                      select c).Cast<SetVariableCommand>())
                {
                    if (item5.TargetVariable == "Plate On " + oldValue)
                    {
                        item5.TargetVariable = "Plate On " + instrument.InstanceName;
                    }
                    if (item5.Left == "Plate On " + oldValue)
                    {
                        item5.Left = "Plate On " + instrument.InstanceName;
                    }
                }
                foreach (RecordPlateMoveCommand item6 in (from w in childrenRecursive2
                                                          where w is WorkflowCommandHandler
                                                          select (w as WorkflowCommandHandler).Command into c
                                                          where c is RecordPlateMoveCommand
                                                          select c).Cast<RecordPlateMoveCommand>())
                {
                    VariableBase variableBase3 = item6.InputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == "Source Nest");
                    if (variableBase3 != null && variableBase3.BaseValue == "Plate On " + oldValue)
                    {
                        variableBase3.BaseValue = "Plate On " + instrument.InstanceName;
                    }
                    VariableBase variableBase4 = item6.InputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == "Destination Nest");
                    if (variableBase4 != null && variableBase4.BaseValue == "Plate On " + oldValue)
                    {
                        variableBase4.BaseValue = "Plate On " + instrument.InstanceName;
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(oldValue))
            {
                CompositionManager instance = BootStrapper.GetInstance<CompositionManager>();
                instance.BuildTeachPoints();
                instance.BuildSequences();
            }
        }

        public virtual IEnumerable<Procedure> BuildProcedures(Program program, IRobotInstrument robotInstrument)
        {
            if (this is IRobotInstrument)
            {
                if ((this as IRobotInstrument).Robot.PlateTransferStyle != PlateTransferStyle.Move)
                {
                    yield break;
                }
                string moveProcedureName = InstanceName + " Move Plate";
                if (program.Procedures.Any((Procedure p) => p.Title == moveProcedureName))
                {
                    yield break;
                }
                Procedure procedure = Procedure.Create(moveProcedureName, program, open: false);
                InstrumentCommand instrumentCommand = Commands.FirstOrDefault((InstrumentCommand c) => c.Name == "Move Plate");
                if (instrumentCommand != null)
                {
                    InstrumentCommand instrumentCommand2 = instrumentCommand.CreateNewInstance() as InstrumentCommand;
                    instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "From").BaseValue = "{Move From}";
                    instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "To").BaseValue = "{Move To}";
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = instrumentCommand2
                    });
                }
            }
            else
            {
                if (DoesNotAcceptPlates)
                {
                    yield break;
                }
                bool isPlateMover = ProgramManager.CurrentProgram.Instruments.Any((Instrument i) => i is IRobotInstrument && (i as IRobotInstrument).Robot.PlateTransferStyle == PlateTransferStyle.Move) && !ProgramManager.CurrentProgram.Instruments.Any((Instrument i) => i is IRobotInstrument && (i as IRobotInstrument).Robot.PlateTransferStyle == PlateTransferStyle.GetPlateThenPutPlate);
                string title;
                foreach (string nest in Nests)
                {
                    string nestName = InstanceName + ((nest == "Default") ? "" : (" " + nest));
                    string variableName = "Plate On " + nestName;
                    title = "Get Plate From " + nestName;
                    if (!program.Procedures.Any((Procedure p) => p.Title == title) && !isPlateMover)
                    {
                        Procedure procedure2 = Procedure.Create(title, program, open: false);
                        InstrumentCommand extendNestCommand = GetExtendNestCommand(nest);
                        if (extendNestCommand != null)
                        {
                            extendNestCommand.WaitForInstrumentToBeReadyBeforeExecution = true;
                            procedure2.AddWorkflow(new WorkflowCommandHandler
                            {
                                Command = extendNestCommand.CreateNewInstance()
                            });
                        }
                        Command command = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
                        command.InputParameters.SetValue("Sequence", "Get Plate From " + nestName);
                        command.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                        command.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                        command.UseProcessTimeForEstimatedDuration = true;
                        procedure2.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command
                        });
                        RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                        recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = variableName;
                        recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = "Plate On " + robotInstrument.InstanceName;
                        procedure2.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = recordPlateMoveCommand
                        });
                        InstrumentCommand retractNestCommand = GetRetractNestCommand(nest);
                        if (retractNestCommand != null)
                        {
                            retractNestCommand.WaitForInstrumentToBeReadyBeforeExecution = true;
                            procedure2.AddWorkflow(new WorkflowCommandHandler
                            {
                                Command = retractNestCommand.CreateNewInstance()
                            });
                        }
                        yield return procedure2;
                    }
                    title = "Put Plate On " + nestName;
                    if (!program.Procedures.Any((Procedure p) => p.Title == title) && !isPlateMover)
                    {
                        Procedure procedure3 = Procedure.Create(title, program, open: false);
                        InstrumentCommand extendNestCommand2 = GetExtendNestCommand(nest);
                        if (extendNestCommand2 != null)
                        {
                            extendNestCommand2.WaitForInstrumentToBeReadyBeforeExecution = true;
                            procedure3.AddWorkflow(new WorkflowCommandHandler
                            {
                                Command = extendNestCommand2.CreateNewInstance()
                            });
                        }
                        Command command2 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
                        command2.InputParameters.SetValue("Sequence", "Put Plate On " + nestName);
                        command2.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                        command2.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                        command2.UseProcessTimeForEstimatedDuration = true;
                        procedure3.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command2
                        });
                        RecordPlateMoveCommand recordPlateMoveCommand2 = new RecordPlateMoveCommand();
                        recordPlateMoveCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = "Plate On " + robotInstrument.InstanceName;
                        recordPlateMoveCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = variableName;
                        procedure3.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = recordPlateMoveCommand2
                        });
                        InstrumentCommand retractNestCommand2 = GetRetractNestCommand(nest);
                        if (retractNestCommand2 != null)
                        {
                            retractNestCommand2.WaitForInstrumentToBeReadyBeforeExecution = true;
                            procedure3.AddWorkflow(new WorkflowCommandHandler
                            {
                                Command = retractNestCommand2.CreateNewInstance()
                            });
                        }
                        yield return procedure3;
                    }
                }
                if (NumberOfStacks == 1)
                {
                    title = "Get Plate From " + InstanceName + " Stack";
                    if (!program.Procedures.Any((Procedure p) => p.Title == title))
                    {
                        Procedure procedure4 = Procedure.Create(title, program, open: false);
                        Command command3 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Get From Stack").CreateNewInstance();
                        command3.InputParameters.SetValue("Stack", InstanceName + " Stack");
                        procedure4.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command3
                        });
                        yield return procedure4;
                    }
                    title = "Put Plate In " + InstanceName + " Stack";
                    if (!program.Procedures.Any((Procedure p) => p.Title == title))
                    {
                        Procedure procedure5 = Procedure.Create(title, program, open: false);
                        Command command4 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Put In Stack").CreateNewInstance();
                        command4.InputParameters.SetValue("Stack", InstanceName + " Stack");
                        procedure5.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command4
                        });
                        yield return procedure5;
                    }
                }
                else
                {
                    for (int stackNumber2 = 0; stackNumber2 < NumberOfStacks; stackNumber2++)
                    {
                        title = "Get Plate From " + InstanceName + " Stack " + stackNumber2;
                        if (!program.Procedures.Any((Procedure p) => p.Title == title))
                        {
                            Procedure procedure6 = Procedure.Create(title, program, open: false);
                            Command command5 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Get From Stack").CreateNewInstance();
                            command5.InputParameters.SetValue("Stack", InstanceName + " Stack " + stackNumber2);
                            procedure6.AddWorkflow(new WorkflowCommandHandler
                            {
                                Command = command5
                            });
                            yield return procedure6;
                        }
                        title = "Put Plate In " + InstanceName + " Stack " + stackNumber2;
                        if (!program.Procedures.Any((Procedure p) => p.Title == title))
                        {
                            Procedure procedure7 = Procedure.Create(title, program, open: false);
                            Command command6 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Put In Stack").CreateNewInstance();
                            command6.InputParameters.SetValue("Stack", InstanceName + " Stack " + stackNumber2);
                            procedure7.AddWorkflow(new WorkflowCommandHandler
                            {
                                Command = command6
                            });
                            yield return procedure7;
                        }
                    }
                }
                if (NumberOfHotels == 1)
                {
                    title = "Get Plate From " + InstanceName + " Hotel";
                    if (!program.Procedures.Any((Procedure p) => p.Title == title))
                    {
                        Procedure procedure8 = Procedure.Create(title, program, open: false);
                        Command command7 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Get From Hotel").CreateNewInstance();
                        command7.InputParameters.SetValue("Hotel", InstanceName + " Hotel");
                        command7.InputParameters.SetValue("Position", "{Shelf}");
                        procedure8.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command7
                        });
                        yield return procedure8;
                    }
                    title = "Put Plate In " + InstanceName + " Hotel";
                    if (!program.Procedures.Any((Procedure p) => p.Title == title))
                    {
                        Procedure procedure9 = Procedure.Create(title, program, open: false);
                        Command command8 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Put In Hotel").CreateNewInstance();
                        command8.InputParameters.SetValue("Hotel", InstanceName + " Hotel");
                        command8.InputParameters.SetValue("Position", "{Shelf}");
                        procedure9.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command8
                        });
                        yield return procedure9;
                    }
                    yield break;
                }
                for (int stackNumber2 = 0; stackNumber2 < NumberOfHotels; stackNumber2++)
                {
                    title = "Get Plate From " + InstanceName + " Hotel " + stackNumber2;
                    if (!program.Procedures.Any((Procedure p) => p.Title == title))
                    {
                        Procedure procedure10 = Procedure.Create(title, program, open: false);
                        Command command9 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Get From Hotel").CreateNewInstance();
                        command9.InputParameters.SetValue("Hotel", InstanceName + " Hotel " + stackNumber2);
                        command9.InputParameters.SetValue("Position", "{Shelf}");
                        procedure10.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command9
                        });
                        yield return procedure10;
                    }
                    title = "Put Plate In " + InstanceName + " Hotel " + stackNumber2;
                    if (!program.Procedures.Any((Procedure p) => p.Title == title))
                    {
                        Procedure procedure11 = Procedure.Create(title, program, open: false);
                        Command command10 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Put In Hotel").CreateNewInstance();
                        command10.InputParameters.SetValue("Hotel", InstanceName + " Hotel " + stackNumber2);
                        command10.InputParameters.SetValue("Position", "{Shelf}");
                        procedure11.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = command10
                        });
                        yield return procedure11;
                    }
                }
            }
        }

        public virtual void AfterRemoteReconnectRetry()
        {
        }

        public virtual void UpdateBarcode(string hotelName, int shelf, string barcode)
        {
            throw new NotImplementedException();
        }

        protected override void OnLayoutUpdated()
        {
            base.OnLayoutUpdated();
            if (ProgramManager != null && ProgramManager.CurrentProgram != null)
            {
                ProgramManager.CurrentProgram.LayoutUpdated = true;
            }
        }

        public virtual void OnInstrumentRenamed(string oldName, string newName, bool variables, bool sequences, bool teachPoints, bool procedures, bool commands, bool processes, bool tables)
        {
            Program currentProgram = BootStrapper.GetInstance<ProgramManager>().CurrentProgram;
            InstanceName = newName;
            if (variables)
            {
                RenamingHelper.RenameVariables(oldName, newName, currentProgram);
            }
            if (sequences)
            {
                RenamingHelper.RenameSequences(oldName, newName, currentProgram);
            }
            if (teachPoints)
            {
                RenamingHelper.RenameTeachPoints(oldName, newName, currentProgram);
            }
            if (procedures)
            {
                RenamingHelper.RenameProcedures(oldName, newName, currentProgram);
            }
            if (commands)
            {
                RenamingHelper.RenameCommands(oldName, newName, currentProgram);
            }
            if (processes)
            {
                RenamingHelper.RenameProcesses(oldName, newName, currentProgram);
            }
            if (tables)
            {
                RenamingHelper.RenameDataTables(oldName, newName, currentProgram);
            }
            foreach (Instrument instrument in currentProgram.Instruments)
            {
                if (instrument.DesignatedRobot == oldName)
                {
                    instrument.DesignatedRobot = newName;
                }
                instrument.UpdateAvailableRobots();
                if (instrument.IsLinkable && instrument.Linked && instrument.LinkedTo == oldName)
                {
                    instrument.LinkedTo = newName;
                }
            }
            RefreshAllLinkOptions(resetInvalidLinkedOption: true);
        }

        public virtual void OnInstrumentDeleted(bool variables, bool sequences, bool teachPoints, bool procedures, bool commands, bool processes, bool table)
        {
            Program currentProgram = BootStrapper.GetInstance<ProgramManager>().CurrentProgram;
            if (variables)
            {
                DeletionHelper.DeleteVariables(this, currentProgram);
            }
            if (sequences)
            {
                DeletionHelper.DeleteSequences(this, currentProgram);
            }
            if (teachPoints)
            {
                DeletionHelper.DeleteTeachPoints(this, currentProgram);
            }
            if (procedures)
            {
                DeletionHelper.DeleteProcedures(this, currentProgram);
            }
            if (commands)
            {
                DeletionHelper.DeleteCommands(this, currentProgram);
            }
            if (processes)
            {
                DeletionHelper.DeleteProcesses(this, currentProgram);
            }
            if (table)
            {
                DeletionHelper.DeleteDataTables(this, currentProgram);
            }
            foreach (Instrument instrument in currentProgram.Instruments)
            {
                if (instrument.IsLinkable && instrument.Linked && instrument.LinkedTo == InstanceName)
                {
                    instrument.LinkedTo = "";
                    instrument.Linked = false;
                }
            }
            RefreshAllLinkOptions(resetInvalidLinkedOption: true);
        }

        public void SetMostRecentCompletedTimeOnProcess()
        {
            if (CurrentlyExecutingProcess != null)
            {
                CurrentlyExecutingProcess.MostRecentInstrumentCompletion = Clock.Get().Now;
            }
        }
    }
}
