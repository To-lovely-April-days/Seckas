

using BeckmanCoulter.NetSILAS.Messages;
using IntegratedSolutionsNet60.UI.WPF.Converters;
using Sagian.IS.Modules.CustomLengthShuttle;
using Sagian.SILAS2005;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using System.Xml.Linq;
namespace Sagian.IS.Modules.ServoShuttle.Model
{
    public class ConfigModel : XMLStructuredMessage
    {
        private const string COMMAND_TO_SELF = "Command To Self";
        private const string COMMAND_REPLY_FROM_SELF = "Command Reply From Self";
        public const string KEY_COMPORT = "Com Port";
        public const string KEY_LANDSCAPE = "Landscape?";
        public const string KEY_POSITIONS = "Positions";
        public const string KEY_LENGTH = "Length";
        public const string KEY_BARCODE_READER_INSTALLED = "Barcode Reader Installed?";
        public const string KEY_READ_BARCODE = "Barcode Read Setting";
        public const string KEY_REPLACE_BARCODE = "Always Replace Barcode?";
        public const string KEY_HAS_SINGLE_LINKED_POSITION = "Has Single Linked Position?";
        public const string KEY_MAX_SPEED = "Max Speed";
        public const string KEY_RAMP_SPEED = "Ramp Speed";
        public const string KEY_BARCODE_READER_RETRIES = "Barcode Reader Retries";
        public const string KEY_LOG_FAILED_ATTEMPTS = "Log Failed Attempts?";
        public const string KEY_HOME_ON_LEFT = "Home On Left";
        public const string KEY_MIN_LENGTH = "Minimum Length";
        public const string KEY_SELECTED_PIPETTING_DELIDDING_DEVICE_NAME = "Pipetting and Delidding Device";
        public const double DEFAULT_LENGTH = 0.0;
        public const int DEFAULT_BARCODE_READER_RETRIES = 5;
        private bool devicesLoaded;
        private DescriptiveEnumConverter barcodeReaderSettingsConverter = new DescriptiveEnumConverter(typeof(BarcodeReaderSetting));
        private PositionList _Positions;
        private ShuttlePosition _selectedPosition;
        private SafeObservableCollection<DeviceDefinition> _AvailableDevices;
        private SafeObservableCollection<DeviceDefinition> _AvailablePipettingDeliddingDevices;
        private DialogEnvironment _Environment;
        private Dispatcher dispatcher = Dispatcher.CurrentDispatcher;

        public bool IsHardwarePresent { get; set; }

        public bool IsReadOnly => false;

        public string ComPort
        {
            get => this.Message.GetValue("Com Port");
            set
            {
                if (!(value != this.ComPort))
                    return;
                this.Message.SetValue("Com Port", value);
                this.FirePropertyChanged(nameof(ComPort));
            }
        }

        public SafeObservableCollection<string> AvailablePorts { get; private set; }

        public bool Landscape
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Landscape?")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data != null && (bool)(XElement)data;
            }
            set
            {
                bool landscape = this.Landscape;
                if (value == landscape)
                    return;
                this.Message.SetValue("Landscape?", value ? "True" : "False");
                this.FirePropertyChanged(nameof(Landscape));
            }
        }

        public int MaxSpeed
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Max Speed")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data == null ? 100 : (int)(XElement)data;
            }
            set
            {
                int maxSpeed = this.MaxSpeed;
                if (value == maxSpeed)
                    return;
                this.Message.SetValue("Max Speed", Math.Max(0, Math.Min(100, value)).ToString());
                this.FirePropertyChanged(nameof(MaxSpeed));
            }
        }

        public int RampSpeed
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Ramp Speed")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data == null ? 100 : (int)(XElement)data;
            }
            set
            {
                int rampSpeed = this.RampSpeed;
                if (value == rampSpeed)
                    return;
                this.Message.SetValue("Ramp Speed", Math.Max(0, Math.Min(100, value)).ToString());
                this.FirePropertyChanged(nameof(RampSpeed));
            }
        }

        public BarcodeReaderSetting ReadBarcodeSetting
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Barcode Read Setting")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                if (data == null)
                    return BarcodeReaderSetting.PassingReader;
                try
                {
                    return (BarcodeReaderSetting)this.barcodeReaderSettingsConverter.ConvertFrom((object)data.Value);
                }
                catch
                {
                    return BarcodeReaderSetting.PassingReader;
                }
            }
            set
            {
                BarcodeReaderSetting readBarcodeSetting = this.ReadBarcodeSetting;
                if (value == readBarcodeSetting)
                    return;
                try
                {
                    this.Message.SetValue("Barcode Read Setting", (string)this.barcodeReaderSettingsConverter.ConvertTo((object)value, typeof(string)));
                    this.FirePropertyChanged(nameof(ReadBarcodeSetting));
                }
                catch
                {
                }
            }
        }

        public bool LogFailedAttempts
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Log Failed Attempts?")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data != null && (bool)(XElement)data;
            }
            set
            {
                bool logFailedAttempts = this.LogFailedAttempts;
                if (value == logFailedAttempts)
                    return;
                this.Message.SetValue("Log Failed Attempts?", value ? "True" : "False");
                this.FirePropertyChanged(nameof(LogFailedAttempts));
            }
        }

        public bool HomeOnLeft
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Home On Left")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data != null && (bool)(XElement)data;
            }
            set
            {
                bool homeOnLeft = this.HomeOnLeft;
                if (value == homeOnLeft)
                    return;
                this.Message.SetValue("Home On Left", value ? "True" : "False");
                this.FirePropertyChanged(nameof(HomeOnLeft));
            }
        }

        public string BiomekMoveStepPositions
        {
            get
            {
                if (this.Positions == null || this.Positions.Count == 0)
                    return string.Empty;
                double min = this.Positions.Max<ShuttlePosition>((Func<ShuttlePosition, double>)(p => p.Distance));
                double max = this.Positions.Min<ShuttlePosition>((Func<ShuttlePosition, double>)(p => p.Distance));
                ShuttlePosition shuttlePosition1 = this.Positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.Distance == min));
                ShuttlePosition shuttlePosition2 = this.Positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.Distance == max));
                return shuttlePosition1 == null || shuttlePosition2 == null ? string.Empty : string.Format("{0},{1}", (object)shuttlePosition1.Name, (object)shuttlePosition2.Name);
            }
        }

        public bool IsBarcodeReaderInstalled
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Barcode Reader Installed?")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data != null && (bool)(XElement)data;
            }
            set
            {
                bool barcodeReaderInstalled = this.IsBarcodeReaderInstalled;
                if (value == barcodeReaderInstalled)
                    return;
                this.Message.SetValue("Barcode Reader Installed?", value ? "True" : "False");
                this.FirePropertyChanged(nameof(IsBarcodeReaderInstalled));
                if (!value)
                {
                    this.ReadBarcodeSetting = BarcodeReaderSetting.Never;
                    foreach (ShuttlePosition shuttlePosition in this.Positions.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(position => position.IsBarcodeReader)).ToList<ShuttlePosition>())
                        this.Positions.Remove(shuttlePosition);
                }
                else
                {
                    if (this.Positions.Any<ShuttlePosition>((Func<ShuttlePosition, bool>)(position => position.IsBarcodeReader)))
                        return;
                    this.Positions.Add(new ShuttlePosition(this)
                    {
                        IsBarcodeReader = true,
                        Distance = this.Length / 2.0
                    });
                }
            }
        }

        public bool AlwaysReplaceBarcode
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Always Replace Barcode?")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data != null && (bool)(XElement)data;
            }
            set
            {
                bool alwaysReplaceBarcode = this.AlwaysReplaceBarcode;
                if (value == alwaysReplaceBarcode)
                    return;
                this.Message.SetValue("Always Replace Barcode?", value ? "True" : "False");
                this.FirePropertyChanged(nameof(AlwaysReplaceBarcode));
            }
        }

        public PositionList Positions
        {
            get
            {
                if (this._Positions == null)
                    this.GeneratePositions();
                return this._Positions;
            }
        }

        public ShuttlePosition SelectedPosition
        {
            get => this._selectedPosition;
            set
            {
                if (value == this._selectedPosition)
                    return;
                this._selectedPosition = value;
                this.FirePropertyChanged(nameof(SelectedPosition));
            }
        }

        public double MinimumLength
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data minimumLength = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Minimum Length")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                if (minimumLength != null)
                    return (double)(XElement)minimumLength;
                this.Message.SetValue("Minimum Length", "48.16");
                return 48.16;
            }
        }

        public double Length
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data length = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == nameof(Length))).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                if (length != null)
                    return (double)(XElement)length;
                this.Message.SetValue(nameof(Length), 0.0.ToString());
                return 0.0;
            }
            set
            {
                double length = this.Length;
                if (value == length)
                    return;
                foreach (ShuttlePosition position in (MessageList<ShuttlePosition>)this.Positions)
                {
                    if (position.Distance > value)
                    {
                        if (position.IsTested)
                            position.IsTested = false;
                        position.Distance = value;
                    }
                }
                this.Message.SetValue(nameof(Length), value.ToString());
                this.FirePropertyChanged(nameof(Length));
            }
        }

        public int BarcodeReaderRetries
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data barcodeReaderRetries = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Barcode Reader Retries")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                if (barcodeReaderRetries != null)
                    return (int)(XElement)barcodeReaderRetries;
                this.Message.SetValue("Barcode Reader Retries", 5.ToString());
                return 5;
            }
            set
            {
                int barcodeReaderRetries = this.BarcodeReaderRetries;
                if (value == barcodeReaderRetries)
                    return;
                this.Message.SetValue("Barcode Reader Retries", value.ToString());
                this.FirePropertyChanged(nameof(BarcodeReaderRetries));
            }
        }

        public SafeObservableCollection<DeviceDefinition> AvailableDevices
        {
            get
            {
                if (!this.devicesLoaded)
                    throw new Exception("Unable to load available devices from the Keeper.");
                return this._AvailableDevices;
            }
        }

        public SafeObservableCollection<DeviceDefinition> AvailablePipettingDeliddingDevices
        {
            get
            {
                if (!this.devicesLoaded)
                    throw new Exception("Unable to load available devices from the Keeper.");
                return this._AvailablePipettingDeliddingDevices;
            }
        }

        public DeviceDefinition SelectedPipettingDeliddingDevice
        {
            get
            {
                BeckmanCoulter.NetSILAS.Messages.Data data = this.Message.Values.Where<BeckmanCoulter.NetSILAS.Messages.Data>((Func<BeckmanCoulter.NetSILAS.Messages.Data, bool>)(d => d.Name == "Pipetting and Delidding Device")).FirstOrDefault<BeckmanCoulter.NetSILAS.Messages.Data>();
                return data == null ? (DeviceDefinition)null : this.AvailablePipettingDeliddingDevices.FirstOrDefault<DeviceDefinition>((Func<DeviceDefinition, bool>)(device => device.Name == (string)(XElement)data));
            }
            set
            {
                DeviceDefinition pipettingDeliddingDevice = this.SelectedPipettingDeliddingDevice;
                if (value == pipettingDeliddingDevice)
                    return;
                this.Message.SetValue("Pipetting and Delidding Device", value == null ? string.Empty : value.Name);
                this.FirePropertyChanged(nameof(SelectedPipettingDeliddingDevice));
            }
        }

        public DialogEnvironment Environment
        {
            get => this._Environment;
            set
            {
                this._Environment = value;
                this.RefreshAvailableDevices();
            }
        }

        public ConfigModel()
        {
            this.Initialize();
            this.Length = 0.0;
        }

        public ConfigModel(Message msg)
          : base(msg)
        {
            this.Initialize();
            if (this._Message.ValueExists(nameof(Length)))
                return;
            this.Length = 0.0;
        }

        private void Initialize() => this.RefreshAvailablePorts();

        public void RefreshAvailablePorts()
        {
            this.AvailablePorts = new SafeObservableCollection<string>(this.dispatcher, (IEnumerable<string>)SerialPort.GetPortNames());
            this.FirePropertyChanged("AvailablePorts");
            if (this.AvailablePorts.Count <= 0 || !string.IsNullOrEmpty(this.ComPort))
                return;
            this.ComPort = this.AvailablePorts[0];
        }

        public void RefreshAvailableDevices()
        {
            try
            {
                this._AvailableDevices = new SafeObservableCollection<DeviceDefinition>(this.dispatcher);
                this._AvailablePipettingDeliddingDevices = new SafeObservableCollection<DeviceDefinition>(this.dispatcher);
                Translation translation = this.Environment.Portal.Translations.Add("Module List Query", "Keeper", "%MN", "Module List Query");
                Translation waitFor = this.Environment.Portal.Translations.Add("Module List Reply", "%MN", "Keeper", "Module List Reply");
                ModuleListQuery toSend1 = new ModuleListQuery()
                {
                    MatchPath = "%Class\\SAMI4\\Transporter"
                };
                SILASMessage silasMessage1 = translation.SendExpect((SILASMessage)(StructuredMessage)toSend1, waitFor, 5000);
                ModuleListQuery toSend2 = new ModuleListQuery()
                {
                    MatchPath = "%Class\\Biomek FX"
                };
                SILASMessage silasMessage2 = translation.SendExpect((SILASMessage)(StructuredMessage)toSend2, waitFor, 5000);
                ModuleListQuery toSend3 = new ModuleListQuery()
                {
                    MatchPath = "%Class\\SAMI4\\PositionHost\\Commands\\Delid"
                };
                SILASMessage silasMessage3 = translation.SendExpect((SILASMessage)(StructuredMessage)toSend3, waitFor, 5000);
                var first = silasMessage1.ValueKeys.OfType<string>().Where<string>((Func<string, bool>)(k => !k.StartsWith("%"))).Select(transporterName => new
                {
                    TransporterName = transporterName,
                    GripPath = string.Format("{0}\\%Class\\SAMI4\\Transporter\\Grips", (object)transporterName)
                });
                var list = silasMessage2.ValueKeys.OfType<string>().Where<string>((Func<string, bool>)(k => !k.StartsWith("%"))).Select(biomekName => new
                {
                    TransporterName = biomekName,
                    GripPath = string.Format("{0}\\%Class\\SAMI4\\Biomek Devices\\{0}:LeftPod\\Transporter\\Grips", (object)biomekName)
                }).ToList();
                IEnumerable<DeviceDefinition> source1 = first.Union(list).Select(transporter => new
                {
                    TransporterName = transporter.TransporterName,
                    GripNames = KeeperData.GetMessage(this.Environment.Portal, transporter.GripPath).To<OneBasedMessageList>().Enumerable<StructuredMessage>().Select<StructuredMessage, IStructuredMessage>((Func<StructuredMessage, IStructuredMessage>)(gripBranch => (IStructuredMessage)gripBranch)).Where<IStructuredMessage>((Func<IStructuredMessage, bool>)(gripBranch => gripBranch != null)).Select<IStructuredMessage, string>((Func<IStructuredMessage, string>)(gripBranch => gripBranch.Values[(object)"Name"] as string)).Where<string>((Func<string, bool>)(gripName => !string.IsNullOrEmpty(gripName)))
                }).Select(transporter => new DeviceDefinition()
                {
                    Name = transporter.TransporterName,
                    AvailableGrips = (ObservableCollection<string>)new SafeObservableCollection<string>(this.dispatcher, transporter.GripNames)
                });
                this._AvailableDevices.Clear();
                foreach (DeviceDefinition deviceDefinition in (IEnumerable<DeviceDefinition>)source1.OrderBy<DeviceDefinition, string>((Func<DeviceDefinition, string>)(transporter => transporter.Name)))
                    this._AvailableDevices.Add(deviceDefinition);
                IEnumerable<string> delidderNames = silasMessage3.ValueKeys.OfType<string>().Where<string>((Func<string, bool>)(k => !k.StartsWith("%"))).Union<string>(list.Select(biomek => biomek.TransporterName));
                IEnumerable<DeviceDefinition> source2 = this._AvailableDevices.Where<DeviceDefinition>((Func<DeviceDefinition, bool>)(deviceDefinition => delidderNames.Contains<string>(deviceDefinition.Name)));
                this._AvailablePipettingDeliddingDevices.Clear();
                foreach (DeviceDefinition deviceDefinition in (IEnumerable<DeviceDefinition>)source2.OrderBy<DeviceDefinition, string>((Func<DeviceDefinition, string>)(delidder => delidder.Name)))
                    this._AvailablePipettingDeliddingDevices.Add(deviceDefinition);
                this.devicesLoaded = true;
            }
            catch (Exception ex)
            {
            }
        }

        public void RefreshShuttleLength()
        {
            Command toSend = new Command();
            toSend.CommandName = "Get Shuttle Length";
            toSend.Parameters = (CommandParameters)new GetShuttleLength_CommandParameters()
            {
                COMPort = this.ComPort
            };
            toSend.Address.FromName = this.Environment.Portal.ModuleName;
            toSend.Address.ToName = this.Environment.Portal.ModuleName;
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)toSend, this.Environment.Portal.Translations["Command Reply From Self"], 30000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                double result;
                if (loadInto.Success && double.TryParse(loadInto.ReturnValue, out result))
                {
                    this.Length = result;
                }
                else
                {
                    if (loadInto.Success)
                        return;
                    int num = (int)MessageBox.Show(loadInto.Error.ErrorText, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
            }
            else
            {
                int num1 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
        }

        public void SavePositionsToDevice()
        {
            SavePositions_CommandParameters commandParameters = new SavePositions_CommandParameters()
            {
                COMPort = this.ComPort
            };
            int num1 = 0;
            IEnumerable<ShuttlePosition> shuttlePositions = this.Positions.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(pos => !pos.IsBarcodeReader && pos.IsTested));
            ShuttlePosition shuttlePosition1 = this.Positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(pos => pos.IsBarcodeReader));
            foreach (ShuttlePosition shuttlePosition2 in shuttlePositions)
            {
                shuttlePosition2.Index = num1;
                commandParameters.Positions[shuttlePosition2.Index] = shuttlePosition2.Distance.ToString();
                ++num1;
            }
            if (shuttlePosition1 != null)
                commandParameters.Positions[this.Positions.Count - 1] = "BCR:" + (object)shuttlePosition1.Distance;
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)new Command()
            {
                CommandName = "Save Positions",
                Parameters = (CommandParameters)commandParameters
            }, this.Environment.Portal.Translations["Command Reply From Self"], 30000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                if (loadInto.Success)
                    return;
                int num2 = (int)MessageBox.Show(loadInto.Error.ErrorText, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
            else
            {
                int num3 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
        }

        public void LoadPositionsFromDevice()
        {
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)new Command()
            {
                CommandName = "Get Positions",
                Parameters = (CommandParameters)new GetPositions_CommandParameters()
                {
                    COMPort = this.ComPort
                }
            }, this.Environment.Portal.Translations["Command Reply From Self"], 30000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                if (loadInto.Success)
                {
                    string[] strArray = loadInto.ReturnValue.Split(new char[1]
                    {
            ' '
                    }, StringSplitOptions.RemoveEmptyEntries);
                    double distance;
                    for (int index = 0; index < strArray.Length; ++index)
                    {
                        if (strArray[index].StartsWith("BCR:"))
                        {
                            double.TryParse(strArray[index].Substring(4), out distance);
                            if (this.Positions.BCRPosition != null)
                            {
                                this.Positions.BCRPosition.Distance = distance;
                                this.Positions.BCRPosition.Index = 100;
                            }
                            else
                                this.Positions.Add(new ShuttlePosition(this)
                                {
                                    Name = "BarcodeReader",
                                    DeviceName = "N/A",
                                    Grip = "N/A",
                                    Distance = distance,
                                    IsBarcodeReader = true,
                                    Index = 100
                                });
                        }
                        else
                        {
                            double.TryParse(strArray[index], out distance);
                            ShuttlePosition shuttlePosition = this.Positions.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(x => x.Distance == distance)).FirstOrDefault<ShuttlePosition>();
                            if (shuttlePosition == null || shuttlePosition.IsBarcodeReader)
                            {
                                this.Positions.Add(new ShuttlePosition(this)
                                {
                                    Distance = distance,
                                    Index = index
                                });
                            }
                            else
                            {
                                shuttlePosition.Distance = distance;
                                shuttlePosition.IsBarcodeReader = false;
                            }
                        }
                    }
                }
                else
                {
                    int num = (int)MessageBox.Show(loadInto.Error.ErrorText);
                }
            }
            else
            {
                int num1 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
        }

        public double GetCurrentShuttlePosition()
        {
            double result = 0.0;
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)new Command()
            {
                CommandName = "Get Current Position",
                Parameters = (CommandParameters)new GetCurrentPosition_CommandParameters()
                {
                    COMPort = this.ComPort
                }
            }, this.Environment.Portal.Translations["Command Reply From Self"], 30000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                if (loadInto.Success)
                {
                    double.TryParse(loadInto.ReturnValue, out result);
                }
                else
                {
                    int num = (int)MessageBox.Show(loadInto.Error.ErrorText, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
            }
            else
            {
                int num1 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
            return result;
        }

        public string ReadBarcode()
        {
            string str = "";
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)new Command()
            {
                CommandName = "Read Barcode",
                Parameters = (CommandParameters)new ReadBarcode_CommandParameters()
                {
                    COMPort = this.ComPort,
                    BarcodeReaderRetries = this.BarcodeReaderRetries,
                    MaxSpeed = this.MaxSpeed,
                    RampSpeed = this.RampSpeed
                }
            }, this.Environment.Portal.Translations["Command Reply From Self"], 100000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                if (loadInto.Success)
                {
                    str = loadInto.ReturnValue;
                }
                else
                {
                    int num = (int)MessageBox.Show(loadInto.Error.ErrorText, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
            }
            else
            {
                int num1 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
            return str;
        }

        public void HomeShuttle()
        {
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)new Command()
            {
                CommandName = "Home Device",
                Parameters = (CommandParameters)new Home_CommandParameters()
                {
                    COMPort = this.ComPort
                }
            }, this.Environment.Portal.Translations["Command Reply From Self"], 100000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                if (loadInto.Success)
                    return;
                int num = (int)MessageBox.Show(loadInto.Error.ErrorText, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
            else
            {
                int num1 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
        }

        public string MoveShuttle(double cms)
        {
            string str1 = string.Empty;
            if (this.Positions != null)
            {
                ShuttlePosition shuttlePosition = this.Positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.Distance == cms));
                if (shuttlePosition != null)
                    str1 = shuttlePosition.Name;
            }
            string str2 = "";
            SILASMessage msg = this.Environment.Portal.Translations["Command To Self"].SendExpect((SILASMessage)(StructuredMessage)new Command()
            {
                CommandName = "Absolute Move",
                Parameters = (CommandParameters)new AbsoluteMove_CommandParameters()
                {
                    CMs = cms,
                    Speed = this.MaxSpeed,
                    COMPort = this.ComPort,
                    AssociatedPosition = str1
                }
            }, this.Environment.Portal.Translations["Command Reply From Self"], 100000);
            if (msg != null)
            {
                CommandReply loadInto = new CommandReply();
                StructuredMessage.Load((StructuredMessage)loadInto, msg, typeof(CommandReply));
                if (loadInto.Success)
                {
                    str2 = loadInto.ReturnValue;
                }
                else
                {
                    int num = (int)MessageBox.Show(loadInto.Error.ErrorText, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
            }
            else
            {
                int num1 = (int)MessageBox.Show("Command timed out", "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
            return str2;
        }

        protected override void OnMessageChanged(Message oldMessage)
        {
            base.OnMessageChanged(oldMessage);
            this.GeneratePositions();
        }

        protected void GeneratePositions()
        {
            this._Positions = new PositionList(this, this.Message.GetMessage("Positions") != null ? new Message(this.Message.GetMessage("Positions"), true) : new Message());
            this.Message.SetMessage("Positions", this._Positions.Message, true);
            this.FirePropertyChanged("Positions");
        }

        public void CaptureDevicePositions()
        {
            SILASMessage message = (SILASMessage)KeeperData.GetMessage(this.Environment.Portal, "SAMI4 InstallerTool\\DeviceLocations");
            message.SetValue("True", new string[1] { "Absolute" });
            KeeperData.SetMessage(this.Environment.Portal, "ShuttleWorkspaceFixes", (StructuredMessage)message);
        }
    }
}
