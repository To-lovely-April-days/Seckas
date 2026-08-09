
using BeckmanCoulter.NetSILAS.Messages;
using Sagian.IS.Modules.CustomLengthShuttle;
using Sagian.IS.Modules.ServoShuttle.Model;
using Sagian.SILAS2005;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using System.Windows.Threading;
using System.Xml.Linq;
using System.Xml.XPath;

namespace Sagian.IS.Modules.ServoShuttle
{
    public class ServoShuttleCommandHandler : CommandHandler
    {
        public const string SHUTTLE_POSITION_NAME = "Carrier";
        public const string BARCODE_READER_ERROR = "UNABLE TO READ BARCODE";
        private const string INSTALLER_TOOL_COMBINED_PATH = "SAMI4 InstallerTool\\Combined Positions";
        public const string COMMAND_INITIALIZE = "Initialize";
        public const string COMMAND_FINALIZE = "Finalize";
        public const string COMMAND_OPEN = "Open";
        public const string COMMAND_CLOSE = "Close";
        public const string COMMAND_ABSOLUTE_MOVE = "Absolute Move";
        public const string COMMAND_MOVE = "Move To Position";
        public const string COMMAND_HOME = "Home Device";
        public const string COMMAND_READ_BARCODE = "Read Barcode";
        public const string COMMAND_GET_POSITIONS = "Get Positions";
        public const string COMMAND_SAVE_POSITIONS = "Save Positions";
        public const string COMMAND_GET_SHUTTLE_LENGTH = "Get Shuttle Length";
        public const string COMMAND_GET_CURRENT_POSITION = "Get Current Position";
        public const string COMMAND_TEXT_MOVE_ABSOLUTE = "Move Distance";
        public const string COMMAND_TEXT_MOVE = "Move To Position";
        public const string COMMAND_TEXT_READ_BARCODE = "Read Barcode";
        public const string SHUTTLE_MAX_SPEED_KEY = "Speed";
        public const string SHUTTLE_RAMP_SPEED_KEY = "RampDownSpeed";
        public const string SHUTTLE_MAX_SPEED_INC_KEY = "AdjustSpeed";
        public const string SHUTTLE_RAMP_SPEED_INC_KEY = "AdjustRamp";
        public const string BARCODE_KEY = "Expected Barcode";
        private const int HWND_BROADCAST = 65535;
        private const int WM_NULL = 0;
        private Translation _needPositionTranslation;
        private Translation _receivedPositionTranslation;
        private bool _justInitialized;
        private string _firstPositionSeen;
        private List<string> _positionsNotYetSeen;
        private CombinedPositions _combinedPositions;
        public ServoShuttleDeviceController ShuttleDevice = new ServoShuttleDeviceController();
        private static System.Timers.Timer _timer = new System.Timers.Timer()
        {
            Interval = 3000.0
        };
        private bool _availableForUpdating = true;
        private Translation _NeedPositionTranslation;
        private Translation _NextPositionTranslation;
        private Translation _ShuttlePluginExistenceTranslation;
        private Translation _ShuttlePluginExistenceReplyTranslation;
        private Stopwatch sw = new Stopwatch();
        private Dispatcher dispatcher;

        private ServoShuttleSettings _Settings = new ServoShuttleSettings();

        public ServoShuttleSettings Settings
        {
            get
            {
                return this._Settings;
            }
            set
            {
                this._Settings = value;
            }
        }
        private ServoShuttleSettings ModuleSettings => (ServoShuttleSettings)this.Settings;

        static ServoShuttleCommandHandler()
        {
            ServoShuttleCommandHandler._timer.Elapsed += (ElapsedEventHandler)((o, args) => ServoShuttleCommandHandler.PostMessage((int)ushort.MaxValue, 0U, IntPtr.Zero, IntPtr.Zero));
            ServoShuttleCommandHandler._timer.Start();
        }

        public ServoShuttleCommandHandler() => this.dispatcher = Dispatcher.CurrentDispatcher;

        protected override bool UsesDefaultModuleInfoRunTouchMessage => false;

        protected override void AfterInitialize()
        {
            this.Settings = new ServoShuttleSettings();
            if (!this.Portal.Translations.Contains("NeedPosition"))
                this._needPositionTranslation = this.NeedPositionTranslation;
            if (!this.Portal.Translations.Contains("ReceivedPosition"))
                this._receivedPositionTranslation = this.NextPositionTranslation;
            base.AfterInitialize();
        }

        protected override bool HandleAborts => true;

        protected override void AbortReceived()
        {
            if (this.ModuleSettings.HardwarePresent)
                this.ShuttleDevice.Abort();
            base.AbortReceived();
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PostMessage(int hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [Sagian.SILAS2005.Command("Initialize", true, DefaultCommand = false, UIOrder = 1.0)]
        public override CommandReply PerformInitializeCommand(Sagian.SILAS2005.Command command)
        {
            var conf = (SILASMessage)(StructuredMessage)this.ModuleSettings.Configuration;
            ConfigModel msg = MessageHelper.FromSilas<ConfigModel>(conf);
            RunTouch runTouch = new RunTouch();
            string key = "Beckman Coulter Servo Shuttle Firmware";
            string str = string.Format("v{0}", (object)this.ModuleExecutableVersion);
            runTouch.Properties.Add((object)string.Format("{0} Module", (object)this.Portal.ModuleName), (object)str);
            runTouch.TouchType = "Module Information";
            this._firstPositionSeen = (string)null;
            this._positionsNotYetSeen = (List<string>)null;
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(command.Parameters.TimeIsProvided ? command.Parameters.Time : 1000);
            }
            else
            {
                try
                {
                    this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                    this.ShuttleDevice.SetBCRInstalled(msg.IsBarcodeReaderInstalled);
                    this.ShuttleDevice.Initialize();
                    runTouch.Properties.Add((object)key, (object)this.ShuttleDevice.GetVersion());
                    if (!this.ShuttleDevice.IsHomed())
                        this.ShuttleDevice.Home();
                    this.SavePositionsToDevice(msg.Positions);
                    StructuredMessage.Load((StructuredMessage)this.ModuleSettings.Configuration, msg.ToSilas(), typeof(Configuration));
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            this.BroadcastRunTouch(runTouch);
            this._justInitialized = true;
            return base.PerformInitializeCommand(command);
        }

        [Sagian.SILAS2005.Command("Open", false, DefaultCommand = false)]
        [Sagian.SILAS2005.Command("Close", false, DefaultCommand = false)]
        private CommandReply OpenOrClose(
          Sagian.SILAS2005.Command command,
          OpenOrClose_CommandParameters parameters)
        {
            ConfigModel configModel = MessageHelper.FromSilas<ConfigModel>((SILASMessage)(StructuredMessage)this.ModuleSettings.Configuration);
            List<string> stringList = new List<string>(configModel.Positions.Select<ShuttlePosition, string>((Func<ShuttlePosition, string>)(p => p.GetFullName(this.Portal.ModuleName))));
            if (configModel.Positions.Count == 0)
                throw new ApplicationException(string.Format("There are no positions defined for the '{0}' shuttle module.", (object)this.Portal.ModuleName));
            if (!stringList.Contains(parameters.Position))
                throw new ApplicationException(string.Format("The '{0}' shuttle module does not have a position named '{1}'.", (object)this.Portal.ModuleName, (object)parameters.Position));
            if (this._positionsNotYetSeen == null)
                this._positionsNotYetSeen = stringList;
            if (this._firstPositionSeen == null)
                this._firstPositionSeen = parameters.Position;
            if (this._positionsNotYetSeen.Contains(parameters.Position))
            {
                this._positionsNotYetSeen.Remove(parameters.Position);
                bool flag1 = this._firstPositionSeen == parameters.Position;
                if (this._positionsNotYetSeen.Count == 0)
                {
                    this._positionsNotYetSeen = (List<string>)null;
                    this._firstPositionSeen = (string)null;
                }
                if (!flag1)
                    return new CommandReply();
                if (command.CommandName == "Close" && parameters.IsGetting)
                    return new CommandReply();
                int maxSpeed;
                int rampSpeed;
                this.DetermineSpeeds(parameters, out maxSpeed, out rampSpeed);
                IEnumerable<string> linkedPositions = this.GetLinkedPositions(this.Portal.ModuleName);
                PositionResponse nextPosition = this.GetNextPosition(parameters, command, linkedPositions);
                string associatedDevice = nextPosition.Device;
                if (string.IsNullOrEmpty(associatedDevice))
                {
                    if (command.CommandName == "Close")
                        return new CommandReply();
                    throw new ApplicationException("Unable to determine which device is moving to the shuttle.");
                }
                BeckmanCoulter.NetSILAS.Messages.Message labware = MessageHelper.FromSilas((SILASMessage)(StructuredMessage)nextPosition.Labware);
                string linkedPosition = this.GetLinkedPosition(associatedDevice);
                if (!string.IsNullOrEmpty(linkedPosition))
                {
                    IEnumerable<string> linkedBiomekPositions = this.GetLinkedBiomekPositions(linkedPositions);
                    if (linkedBiomekPositions.Contains<string>(linkedPosition) && parameters.IsGetting && command.CommandName == "Close")
                    {
                        this.RemoveLabwareFromLinkedBiomeks(command.Transports, linkedBiomekPositions);
                        this.AddLabwareToBiomek(command.Transports, linkedPosition, labware);
                    }
                }
                ShuttlePosition shuttlePosition = configModel.Positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(pos => pos.DeviceName == associatedDevice));
                if (shuttlePosition == null)
                    throw new ApplicationException("Couldn't find a position on shuttle associated with " + associatedDevice + ".");
                bool readBarcode = false;
                if (!this.ModuleSettings.HardwarePresent)
                {
                    this.SimulateFor(command.Parameters.TimeIsProvided ? command.Parameters.Time : 1000);
                }
                else
                {
                    bool flag2 = false;
                    try
                    {
                        readBarcode = !parameters.HasReadBarcodeOverride || !this.ModuleSettings.Configuration.Positions.Enumerable<KeeperShuttlePosition>().Any<KeeperShuttlePosition>((Func<KeeperShuttlePosition, bool>)(p => p.BarcodeReader)) ? parameters.IsGetting && this.ModuleSettings.Configuration.BarcodeReaderSetting == BarcodeReaderSetting.Always : parameters.IsGetting && parameters.ReadBarcode;
                        this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                        if (this.ShuttleDevice.PositionQuery() > shuttlePosition.Distance)
                        {
                            flag2 = true;
                            this.ShuttleDevice.SetPosition(shuttlePosition.Index, Math.Min(configModel.Length, Math.Max(0.0, shuttlePosition.Distance + shuttlePosition.MovementCorrection)));
                        }
                        else
                            this.ShuttleDevice.SetPosition(shuttlePosition.Index, shuttlePosition.Distance);
                        readBarcode = readBarcode && command.CommandName != "Open";
                        string barcode = this.ShuttleDevice.MoveShuttle(shuttlePosition.Index, maxSpeed, rampSpeed, readBarcode, this.ModuleSettings.Configuration.BarcodeReaderRetries);
                        if (!readBarcode)
                        {
                            if (parameters.IsGetting)
                            {
                                if (this.ModuleSettings.Configuration.BarcodeReaderSetting == BarcodeReaderSetting.PassingReader)
                                {
                                    if (parameters.HasReadBarcodeOverride)
                                        goto label_46;
                                }
                                else
                                    goto label_46;
                            }
                            else
                                goto label_46;
                        }
                        this.BroadcastBarcode(barcode, command, this.ModuleSettings.Configuration.AlwaysReplaceBarcode);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message == "UNABLE TO READ BARCODE" && this.ModuleSettings.Configuration.LogFailedAttempts)
                        {
                            this.Portal.Translations["Device Error"].Send((SILASMessage)(StructuredMessage)new DeviceError()
                            {
                                ErrorLevel = ErrorLevel.Log,
                                ErrorType = ErrorType.HardwareFailure,
                                ErrorText = "Failed to read barcode.",
                                DueToMsg = (StructuredMessage)command
                            });
                            if (!readBarcode)
                            {
                                if (parameters.IsGetting)
                                {
                                    if (this.ModuleSettings.Configuration.BarcodeReaderSetting != BarcodeReaderSetting.PassingReader)
                                        goto label_46;
                                }
                                else
                                    goto label_46;
                            }
                            this.BroadcastBarcode(string.Empty, command, this.ModuleSettings.Configuration.AlwaysReplaceBarcode);
                        }
                        else
                            throw;
                    }
                    finally
                    {
                        try
                        {
                            if (flag2)
                                this.ShuttleDevice.SetPosition(shuttlePosition.Index, shuttlePosition.Distance);
                        }
                        catch (Exception ex)
                        {
                        }
                        this.ShuttleDevice.Close();
                    }
                }
            label_46:
                return new CommandReply();
            }
            this._positionsNotYetSeen = (List<string>)null;
            this._firstPositionSeen = (string)null;
            throw new ApplicationException(string.Format("Unexpected Open command sent to '{0}' shuttle module.  The '{1}' position has already been opened.", (object)this.Portal.ModuleName, (object)parameters.Position));
        }

        private PositionResponse GetNextPosition(
          OpenOrClose_CommandParameters parameters,
          Sagian.SILAS2005.Command command,
          IEnumerable<string> linkedPositions)
        {
            PositionResponse loadInto = new PositionResponse();
            PositionRequest positionRequest = this.GetPositionRequest(parameters, command, linkedPositions);
            if (this._justInitialized)
            {
                this._justInitialized = false;
                this.Sleep(3000);
            }
            if (this.ShuttlePluginExistenceTranslation.SendExpect((SILASMessage)(StructuredMessage)new ExistenceQuery(), this.ShuttlePluginExistenceReplyTranslation, 10000) == null)
                throw new ApplicationException("Unable to contact SAMI EX shuttle plugin.  Please ensure the shuttle software is correctly installed and try again.");
            StructuredMessage.Load((StructuredMessage)loadInto, this._needPositionTranslation.SendExpect((SILASMessage)(StructuredMessage)positionRequest, this._receivedPositionTranslation, this.ModuleSettings.Configuration.ShuttlePluginResponseTimeout) ?? throw new ApplicationException("Unable to retrieve next position from SAMI EX shuttle plugin."), typeof(PositionResponse));
            return loadInto;
        }

        [Sagian.SILAS2005.Command("Finalize", false, DefaultCommand = false)]
        protected virtual void Finalize(Sagian.SILAS2005.Command cmd)
        {
            this._positionsNotYetSeen = (List<string>)null;
            this._firstPositionSeen = (string)null;
        }

        [Sagian.SILAS2005.Command("Update", false)]
        protected void UpdatePositionLinks()
        {
            if (!this._availableForUpdating)
                return;
            this._availableForUpdating = false;
            bool createdNew = false;
            Mutex mutex = new Mutex(true, "INSTALLER_TOOL_COMBINED_POSITIONS", out createdNew);
            try
            {
                if (!createdNew)
                    mutex.WaitOne();
            }
            catch (AbandonedMutexException ex)
            {
                throw new InvalidOperationException(string.Format("Unable to update {0} module's links: Another module failed to release its lock on the linked positions.", (object)this.Portal.ModuleName));
            }
            try
            {
                PositionList positionList = new PositionList(MessageHelper.FromSilas((SILASMessage)(StructuredMessage)this.ModuleSettings.Configuration.Positions));
                ServoShuttleCommandHandler.UpdateDeviceDrawing(this.Portal, this.ModuleSettings.Configuration.Length, positionList, this.ModuleSettings.Configuration.Landscape, this.ModuleSettings.Configuration.HomeOnLeft);
                ServoShuttleCommandHandler.RelinkDevices(this.Portal, ServoShuttleCommandHandler.RemoveUnusedPositionLinks(this.Portal, positionList.Select<ShuttlePosition, string>((Func<ShuttlePosition, string>)(p => p.Name))), positionList.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.IsTested)));
                Translation translation = this.Portal.Translations.Add("Module List Query", "Keeper", "%MN", "Module List Query");
                Translation waitFor = this.Portal.Translations.Add("Module List Reply", "%MN", "Keeper", "Module List Reply");
                ModuleListQuery toSend = new ModuleListQuery()
                {
                    MatchPath = "ModuleIdentity",
                    LeafValue = "Beckman Coulter Servo Shuttle"
                };
                IEnumerable<string> shuttleNames = translation.SendExpect((SILASMessage)(StructuredMessage)toSend, waitFor, 5000).ValueKeys.OfType<string>().Where<string>((Func<string, bool>)(k => !k.StartsWith("%")));
                ServoShuttleCommandHandler.ReorderPipettingDeliddingLink(this.Portal, this.ModuleSettings.Configuration.PipettingDeliddingDevice, shuttleNames);
                CombinedPositions combinedPositions1 = this.GetCombinedPositions(true);
                Dictionary<string, string> source1 = new Dictionary<string, string>();
                int count = combinedPositions1.Collection.Count;
                int num = 0;
                foreach (PositionBlock positionBlock in combinedPositions1.Collection.ToEnumerable())
                {
                    if (positionBlock != null)
                    {
                        IEnumerable<string> source2 = positionBlock.Positions.ToEnumerable().Where<Position>((Func<Position, bool>)(p => p != null)).Select<Position, string>((Func<Position, string>)(p => p.Device));
                        if (source2.Distinct<string>().Count<string>() == 1 && !source1.ContainsKey(source2.First<string>()))
                            source1.Add(source2.First<string>(), num.ToString());
                    }
                    ++num;
                }
                foreach (string str in shuttleNames)
                {
                    CombinedPositions combinedPositions2 = this.GetCombinedPositions(true);
                    IStructuredMessage message = (IStructuredMessage)KeeperData.GetMessage(this.Portal, string.Format("{0}\\%Class\\SAMI4\\PositionHost\\Positions\\Collection", (object)str));
                    if (message != null)
                    {
                        string combinedPositionIndex;
                        if (source1.ContainsKey(str))
                        {
                            combinedPositionIndex = source1[str];
                        }
                        else
                        {
                            combinedPositionIndex = "0";
                            CombinedPositions combinedPositions3 = new CombinedPositions();
                            if (combinedPositions3.Collection == null)
                                combinedPositions3.Collection = new PositionCollection();
                            combinedPositions3.Collection.Add(new StructuredMessage());
                            for (int index = 0; index < combinedPositions2.Collection.Count; ++index)
                            {
                                if (combinedPositions2.Collection[index] != null)
                                    combinedPositions3.Collection.Add(combinedPositions2.Collection[index]);
                            }
                            KeeperData.SetMessage(this.Portal, string.Format("{0}\\Collection", (object)"SAMI4 InstallerTool\\Combined Positions"), (StructuredMessage)combinedPositions3.Collection);
                            foreach (KeyValuePair<string, string> keyValuePair in source1.ToList<KeyValuePair<string, string>>())
                            {
                                int result;
                                if (int.TryParse(keyValuePair.Value, out result))
                                    source1[keyValuePair.Key] = (result + 1).ToString();
                            }
                        }
                        IEnumerable<string> positions = message.Messages.Values.OfType<IStructuredMessage>().Select<IStructuredMessage, string>((Func<IStructuredMessage, string>)(m => m.Values[(object)"Name"] as string)).Where<string>((Func<string, bool>)(s => s != null));
                        this.LinkShuttlePositions(str, positions, combinedPositionIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                int num = (int)MessageBox.Show(string.Format("'{0}' was unable to update its Installer Tool position links: {1}", (object)this.Portal.ModuleName, (object)ex.Message));
            }
            finally
            {
                mutex.ReleaseMutex();
                this._availableForUpdating = true;
            }
        }

        public static void UpdateDeviceDrawing(
          SILASPortal portal,
          double length,
          PositionList positionList,
          bool landscapePositions,
          bool homeOnLeft)
        {
            BeckmanCoulter.NetSILAS.Messages.Message message = MessageHelper.FromSilas((SILASMessage)KeeperData.GetMessage(portal, portal.ModuleName));
            XElement node1 = message.XPathSelectElement("Message[@name='%Class']/Message[@name='SAMI4']/Message[@name='Drawing']");
            if (node1 != null)
            {
                XElement node2 = node1.XPathSelectElement("Message[@name='BoundaryPoints']");
                if (node2 != null)
                {
                    XElement xelement1 = node2.XPathSelectElement("Message[@name='2']/Data[@name='X']");
                    XElement xelement2 = node2.XPathSelectElement("Message[@name='3']/Data[@name='X']");
                    if (xelement1 != null && xelement2 != null)
                    {
                        string str = (length + 12.8).ToString();
                        xelement1.Value = str;
                        xelement2.Value = str;
                    }
                }
                XElement xelement = node1.XPathSelectElement("Message[@name='DecorationLines']");
                if (xelement != null)
                {
                    xelement.RemoveNodes();
                    double num = homeOnLeft ? 30.48 : length + 12.8 - 30.48;
                    xelement.Add((object)new XElement((XName)"Message", new object[3]
                    {
            (object) new XAttribute((XName) "name", (object) "0"),
            (object) new XElement((XName) "Message", new object[3]
            {
              (object) new XAttribute((XName) "name", (object) "Start"),
              (object) new XElement((XName) "Data", new object[2]
              {
                (object) new XAttribute((XName) "name", (object) "X"),
                (object) new XCData(num.ToString())
              }),
              (object) new XElement((XName) "Data", new object[2]
              {
                (object) new XAttribute((XName) "name", (object) "Y"),
                (object) new XCData("0")
              })
            }),
            (object) new XElement((XName) "Message", new object[3]
            {
              (object) new XAttribute((XName) "name", (object) "End"),
              (object) new XElement((XName) "Data", new object[2]
              {
                (object) new XAttribute((XName) "name", (object) "X"),
                (object) new XCData(num.ToString())
              }),
              (object) new XElement((XName) "Data", new object[2]
              {
                (object) new XAttribute((XName) "name", (object) "Y"),
                (object) new XCData("12.1")
              })
            })
                    }));
                }
                KeeperData.SetMessage(portal, portal.ModuleName, (StructuredMessage)message.ToSilas());
                ServoShuttleCommandHandler.UpdatePositions(portal, length, (IEnumerable<ShuttlePosition>)positionList, landscapePositions, homeOnLeft);
            }
            else
            {
                int num1 = (int)MessageBox.Show("Unable to update shuttle's drawing.  This may not cause any errors, but your layout will appear incorrect.");
            }
        }

        public static void ReorderPipettingDeliddingLink(
          SILASPortal portal,
          string pipettingDeliddingDevice,
          IEnumerable<string> shuttleNames)
        {
            if (string.IsNullOrEmpty(pipettingDeliddingDevice.Trim()))
                return;
            IOrderedEnumerable<IEnumerable<Position>> orderedEnumerable = ((ZeroBasedMessageList)StructuredMessage.LoadFrom(KeeperData.GetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection"), typeof(ZeroBasedMessageList))).Enumerable<PositionBlock>().Where<PositionBlock>((Func<PositionBlock, bool>)(positionBlock => positionBlock != null)).Select<PositionBlock, IEnumerable<Position>>((Func<PositionBlock, IEnumerable<Position>>)(positionBlock => positionBlock.Positions.Enumerable<Position>())).OrderBy<IEnumerable<Position>, bool>((Func<IEnumerable<Position>, bool>)(positions =>
            {
                bool flag1 = positions.Any<Position>((Func<Position, bool>)(position => position.Device == pipettingDeliddingDevice));
                bool flag2 = positions.Any<Position>((Func<Position, bool>)(position => shuttleNames.Contains<string>(position.Device)));
                return flag1 && flag2;
            }));
            PositionCollection messageData = new PositionCollection();
            foreach (IEnumerable<Position> positions in (IEnumerable<IEnumerable<Position>>)orderedEnumerable)
            {
                PositionBlock msg1 = new PositionBlock();
                msg1.Positions = new Positions();
                foreach (Position msg2 in positions)
                    msg1.Positions.Add((StructuredMessage)msg2);
                messageData.Add((StructuredMessage)msg1);
            }
            KeeperData.SetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection", (StructuredMessage)messageData);
        }

        public static void RelinkDevices(
          SILASPortal portal,
          IEnumerable<Position> positionsUnlinked,
          IEnumerable<ShuttlePosition> positionList)
        {
            var datas = positionsUnlinked.Join(positionList.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.IsTested)), (Func<Position, string>)(unlinkedPosition => unlinkedPosition.Device), (Func<ShuttlePosition, string>)(position => position.DeviceName), (unlinkedPosition, position) => new
            {
                UnlinkedPosition = unlinkedPosition,
                LinkToPosition = position
            });
            ZeroBasedMessageList messageData = (ZeroBasedMessageList)StructuredMessage.LoadFrom(KeeperData.GetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection"), typeof(ZeroBasedMessageList));
            bool flag = false;
            foreach (var data in datas)
            {
                flag = true;
                IStructuredMessage msg = (IStructuredMessage)new StructuredMessage();
                ZeroBasedMessageList basedMessageList = new ZeroBasedMessageList();
                basedMessageList.Add((StructuredMessage)data.UnlinkedPosition);
                basedMessageList.Add((StructuredMessage)new Position()
                {
                    Device = portal.ModuleName,
                    PositionName = data.LinkToPosition.Name
                });
                msg.Messages.Add((object)"Positions", (object)basedMessageList);
                messageData.Add(msg as StructuredMessage);
            }
            if (!flag)
                return;
            KeeperData.SetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection", (StructuredMessage)messageData);
        }

        private void LinkShuttlePositions(
          string shuttleModuleName,
          IEnumerable<string> positions,
          string combinedPositionIndex)
        {
            try
            {
                if (string.IsNullOrEmpty(shuttleModuleName) || positions == null || positions.Count<string>() == 1)
                    return;
                StructuredMessage messageData = new StructuredMessage();
                StructuredMessage structuredMessage1 = new StructuredMessage();
                int num = 0;
                foreach (string position in positions)
                {
                    IStructuredMessage structuredMessage2 = (IStructuredMessage)new StructuredMessage();
                    structuredMessage2.Values.Add((object)"Device", (object)shuttleModuleName);
                    structuredMessage2.Values.Add((object)"PositionName", (object)position);
                    ((IStructuredMessage)structuredMessage1).Messages.Add((object)num.ToString(), (object)structuredMessage2);
                    ++num;
                }
              ((IStructuredMessage)messageData).Messages.Add((object)"Positions", (object)structuredMessage1);
                KeeperData.SetMessage(this.Portal, string.Format("{0}\\Collection\\{1}", (object)"SAMI4 InstallerTool\\Combined Positions", (object)combinedPositionIndex), messageData);
            }
            catch (Exception ex)
            {
                int num = (int)MessageBox.Show(string.Format("'{0}' was unable to link its positions: {1}", (object)this.Portal.ModuleName, (object)ex.Message));
                throw;
            }
        }

        private PositionRequest GetPositionRequest(
          OpenOrClose_CommandParameters parameters,
          Sagian.SILAS2005.Command command,
          IEnumerable<string> linkedPositions)
        {
            PositionRequest positionRequest = new PositionRequest();
            positionRequest.SearchPosition = string.Format("{0}.{1}", (object)this.Portal.ModuleName, (object)parameters.Position);
            positionRequest.LinkedPositions = new ZeroBasedValueList();
            positionRequest.Labware = new OneBasedValueList();
            positionRequest.OpenForGet = parameters.IsGetting.ToString();
            try
            {
                int actionId = command.Tags.Executive.ActionID;
                positionRequest.ActionID = actionId.ToString();
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Unable to location shuttle command's action ID.  Unable to complete Open command.");
            }
            StructuredMessage.Load((StructuredMessage)positionRequest.Labware, (SILASMessage)(StructuredMessage)command.Transports, typeof(OneBasedValueList));
            foreach (string linkedPosition in linkedPositions)
                positionRequest.LinkedPositions.Add(linkedPosition);
            return positionRequest;
        }

        private bool DoesBiomekNeedLabwareScripts(string biomekName)
        {
            ZeroBasedValueList needingLabwareScripts = this.ModuleSettings.Configuration.BiomeksNeedingLabwareScripts;
            if (needingLabwareScripts != null)
            {
                for (int index = 0; index < needingLabwareScripts.Count; ++index)
                {
                    if (biomekName == needingLabwareScripts[index])
                        return true;
                }
            }
            return false;
        }

        private void RemoveLabwareFromLinkedBiomeks(
          OneBasedValueList transports,
          IEnumerable<string> biomekPositions)
        {
            string removeLabwareScript = this.ModuleSettings.Configuration.BiomekRemoveLabwareScript;
            Sagian.SILAS2005.Command message = new Sagian.SILAS2005.Command()
            {
                CommandName = "Script",
                Parameters = (CommandParameters)null,
                Tags = new Tags() { Controller = "SAMI4" }
            };
            foreach (string biomekPosition in biomekPositions)
            {
                int num = biomekPosition.IndexOf('.');
                string toName = biomekPosition.Substring(0, biomekPosition.IndexOf('.'));
                string str = biomekPosition.Substring(biomekPosition.IndexOf('.') + 1, biomekPosition.Length - 1 - num);
                message.Parameters = (CommandParameters)new Script_CommandParameters()
                {
                    Script = string.Format(removeLabwareScript, (object)str)
                };
                message.Transports = new OneBasedValueList();
                if (transports != null)
                {
                    for (int index = 1; index <= transports.Count; ++index)
                    {
                        string transport = transports[index];
                        message.Transports.Add(transport);
                    }
                }
              (this.Portal.Translations.Contains(toName + "Script") ? this.Portal.Translations[toName + "Script"] : this.Portal.Translations.Add(toName + "Script", toName, "SAMI4 Executive", "Command")).Send((SILASMessage)(StructuredMessage)message);
            }
        }

        private void AddLabwareToBiomek(
          OneBasedValueList transports,
          string fullPosition,
          BeckmanCoulter.NetSILAS.Messages.Message labware)
        {
            string addLabwareScript = this.ModuleSettings.Configuration.BiomekAddLabwareScript;
            string toName = fullPosition.Substring(0, fullPosition.IndexOf('.'));
            string str1 = fullPosition.Substring(fullPosition.IndexOf('.') + 1, fullPosition.Length - 1 - fullPosition.IndexOf('.'));
            Sagian.SILAS2005.Command message = new Sagian.SILAS2005.Command()
            {
                CommandName = "Script",
                Parameters = (CommandParameters)null,
                Tags = new Tags() { Controller = "SAMI4" }
            };
            for (int index = 1; index <= transports.Count; ++index)
            {
                string nextTransport = transports[index];
                message.Transports = new OneBasedValueList();
                message.Transports.Add(nextTransport);
                XElement xelement = labware.Elements((XName)"Message").Where<XElement>((Func<XElement, bool>)(labwareMessage => labwareMessage.Elements((XName)"Data").Count<XElement>((Func<XElement, bool>)(data => data.Attribute((XName)"name").Value == "ID" && data.Value == nextTransport)) > 0)).FirstOrDefault<XElement>();
                if (xelement == null)
                    throw new ApplicationException(string.Format("Unable to find expected labware with ID '{0}'.  Cannot add labware to Biomek position.", (object)nextTransport));
                string str2 = (xelement.Elements((XName)"Data").Where<XElement>((Func<XElement, bool>)(data => data.Attribute((XName)"name").Value == "LabwareClass")).FirstOrDefault<XElement>() ?? throw new ApplicationException(string.Format("Unable to find labware class associated with transport ID '{0}'.  Cannot add labware to Biomek position.", (object)nextTransport))).Value;
                string str3 = (xelement.Elements((XName)"Data").Where<XElement>((Func<XElement, bool>)(data => data.Attribute((XName)"name").Value == "LabwareName")).FirstOrDefault<XElement>() ?? throw new ApplicationException(string.Format("Unable to find labware name associated with transport ID '{0}'.  Cannot add labware to Biomek position.", (object)nextTransport))).Value;
                Script_CommandParameters commandParameters = new Script_CommandParameters()
                {
                    Script = string.Format(addLabwareScript, (object)str1, (object)nextTransport, (object)str3, (object)str2)
                };
                message.Parameters = (CommandParameters)commandParameters;
                message.Transports = new OneBasedValueList();
                message.Transports.Add(nextTransport);
                (!this.Portal.Translations.Contains(toName + "Script") ? this.Portal.Translations[toName + "Script"] : this.Portal.Translations.Add(toName + "Script", toName, "SAMI4 Executive", "Command")).Send((SILASMessage)(StructuredMessage)message);
            }
        }

        [Sagian.SILAS2005.Command("Absolute Move", true, ActionConfigCommandText = "Move Distance", DefaultCommand = false, UIOrder = 3.0)]
        public CommandReply AbsoluteMove(AbsoluteMove_CommandParameters parameters)
        {
            ConfigModel configModel = MessageHelper.FromSilas<ConfigModel>((SILASMessage)(StructuredMessage)this.ModuleSettings.Configuration);
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(parameters.TimeIsProvided ? parameters.Time : 1000);
            }
            else
            {
                try
                {
                    ShuttlePosition shuttlePosition = configModel.Positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.Name == parameters.AssociatedPosition && p.Distance == parameters.CMs));
                    double cms = parameters.CMs;
                    this.ShuttleDevice.Open(string.IsNullOrEmpty(parameters.COMPort) ? this.ModuleSettings.Configuration.ComPort : parameters.COMPort);
                    if (shuttlePosition != null && this.ShuttleDevice.PositionQuery() > parameters.CMs)
                        cms += shuttlePosition.MovementCorrection;
                    this.ShuttleDevice.AbsoluteMove(cms, parameters.Speed);
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show("Error: " + ex.StackTrace);
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            return new CommandReply();
        }

        [Sagian.SILAS2005.Command("Home Device", true)]
        public CommandReply Home(Home_CommandParameters parameters)
        {
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(parameters.TimeIsProvided ? parameters.Time : 1000);
            }
            else
            {
                try
                {
                    this.ShuttleDevice.Open(string.IsNullOrEmpty(parameters.COMPort) ? this.ModuleSettings.Configuration.ComPort : parameters.COMPort);
                    this.ShuttleDevice.Home();
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            return new CommandReply();
        }

        [Sagian.SILAS2005.Command("Move To Position", true, ActionConfigCommandText = "Move To Position", DefaultCommand = false, UIOrder = 2.0)]
        public CommandReply Move(Move_CommandParameters parameters)
        {
            var conf = (SILASMessage)(StructuredMessage)this.ModuleSettings.Configuration;
            ConfigModel configModel = MessageHelper.FromSilas<ConfigModel>(conf);
            //if (!this.ModuleSettings.HardwarePresent)
            //{
            //    this.SimulateFor(parameters.TimeIsProvided ? parameters.Time : 1000);
            //}
            //else
            //{
            //try
            //{
            //this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
            if (!this.ShuttleDevice.IsHomed())
                this.ShuttleDevice.Home();
            if (parameters.Position == null)
                throw new Exception("A position to move to was not supplied.");
            int num;
            if (parameters.Position.Name == "BarcodeReader")
                num = 100;
            else
                num = (this.ModuleSettings.Configuration.Positions.Enumerable<KeeperShuttlePosition>().FirstOrDefault<KeeperShuttlePosition>((Func<KeeperShuttlePosition, bool>)(p => p.Name == parameters.Position.Name)) ?? throw new InvalidOperationException(string.Format("Unable to move to '{0}' position.  A position with that name has does not exist in the shuttle's configuration.", (object)parameters.Position.Name))).Index;
            this.SavePositionsToDevice(configModel.Positions);


            bool flag = false;
            ShuttlePosition shuttlePosition = (ShuttlePosition)null;
            if (num <= configModel.Positions.Count - 1)
            {
                shuttlePosition = configModel.Positions[num];
                if (this.ShuttleDevice.PositionQuery() > shuttlePosition.Distance)
                {
                    flag = true;
                    this.ShuttleDevice.SetPosition(shuttlePosition.Index, Math.Min(configModel.Length, Math.Max(0.0, shuttlePosition.Distance + shuttlePosition.MovementCorrection)));
                }
                else
                    this.ShuttleDevice.SetPosition(shuttlePosition.Index, shuttlePosition.Distance);
            }
            this.ShuttleDevice.MoveShuttle(num, parameters.MaxSpeed, parameters.RampSpeed, parameters.ReadBarcode, parameters.BarcodeReaderRetries);
            if (flag)
            {
                if (shuttlePosition != null)
                    this.ShuttleDevice.SetPosition(shuttlePosition.Index, shuttlePosition.Distance);
            }


            //}
            //finally
            //{
            //    this.ShuttleDevice.Close();
            //}
            //}
            return new CommandReply();
        }

        [Sagian.SILAS2005.Command("Read Barcode", true, ActionConfigCommandText = "Read Barcode", DefaultCommand = true, UIOrder = 4.0)]
        public CommandReply ReadBarcode(Sagian.SILAS2005.Command command, ReadBarcode_CommandParameters parameters)
        {
            string barcode = "";
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(command.Parameters.TimeIsProvided ? command.Parameters.Time : 1000);
            }
            else
            {
                try
                {
                    if (parameters.COMPort != "")
                        this.ShuttleDevice.Open(parameters.COMPort);
                    else
                        this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                    barcode = this.ShuttleDevice.MoveShuttle(100, parameters.MaxSpeed, parameters.RampSpeed, true, parameters.BarcodeReaderRetries);
                    this.BroadcastBarcode(barcode, command, this.ModuleSettings.Configuration.AlwaysReplaceBarcode);
                }
                catch (Exception ex)
                {
                    if (ex.Message == "UNABLE TO READ BARCODE" && parameters.LogFailedAttempts)
                    {
                        this.Portal.Translations["Device Error"].Send((SILASMessage)(StructuredMessage)new DeviceError()
                        {
                            ErrorLevel = ErrorLevel.Log,
                            ErrorType = ErrorType.HardwareFailure,
                            ErrorText = "Failed to read barcode.",
                            DueToMsg = (StructuredMessage)command
                        });
                        this.BroadcastBarcode("", command, this.ModuleSettings.Configuration.AlwaysReplaceBarcode);
                    }
                    else
                        throw;
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            return new CommandReply() { ReturnValue = barcode };
        }

        [Sagian.SILAS2005.Command("Get Current Position", false)]
        private CommandReply GetCurrentPosition(
          GetCurrentPosition_CommandParameters parameters)
        {
            double num = 0.0;
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(parameters.TimeIsProvided ? parameters.Time : 1000);
            }
            else
            {
                try
                {
                    if (parameters.COMPort != "")
                        this.ShuttleDevice.Open(parameters.COMPort);
                    else
                        this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                    num = this.ShuttleDevice.PositionQuery();
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            return new CommandReply()
            {
                ReturnValue = num.ToString()
            };
        }

        [Sagian.SILAS2005.Command("Save Positions", false)]
        private CommandReply SavePositions(SavePositions_CommandParameters parameters)
        {
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(parameters.TimeIsProvided ? parameters.Time : 1000);
            }
            else
            {
                List<double> positions = new List<double>();
                double position = double.NaN;
                for (int index = 0; index < parameters.Positions.Count; ++index)
                {
                    if (parameters.Positions[index].StartsWith("BCR:"))
                        position = double.Parse(parameters.Positions[index].Substring(4));
                    else
                        positions.Add(double.Parse(parameters.Positions[index]));
                }
                try
                {
                    if (parameters.COMPort != "")
                        this.ShuttleDevice.Open(parameters.COMPort);
                    else
                        this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                    this.ShuttleDevice.SetPositions(positions);
                    if (this.ShuttleDevice.GetBCRInstalled())
                    {
                        if (position != double.NaN)
                            this.ShuttleDevice.SetBCRPosition(position);
                    }
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            return new CommandReply();
        }

        [Sagian.SILAS2005.Command("Get Positions", false)]
        private CommandReply GetPositions(GetPositions_CommandParameters parameters)
        {
            string str = "";
            if (!this.ModuleSettings.HardwarePresent)
            {
                this.SimulateFor(parameters.TimeIsProvided ? parameters.Time : 1000);
            }
            else
            {
                try
                {
                    if (parameters.COMPort != "")
                        this.ShuttleDevice.Open(parameters.COMPort);
                    else
                        this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                    List<double> positions = this.ShuttleDevice.GetPositions();
                    for (int index = 0; index < positions.Count; ++index)
                    {
                        if (index > 0)
                            str += " ";
                        str += positions[index].ToString("#.0#");
                    }
                    if (this.ShuttleDevice.GetBCRInstalled())
                        str = str + " BCR:" + this.ShuttleDevice.GetBCRPosition().ToString("#.0#");
                }
                finally
                {
                    this.ShuttleDevice.Close();
                }
            }
            return new CommandReply() { ReturnValue = str };
        }

        [Sagian.SILAS2005.Command("Get Shuttle Length", false)]
        private CommandReply GetShuttleLength(GetShuttleLength_CommandParameters parameters)
        {
            double length;
            try
            {
                if (!string.IsNullOrEmpty(parameters.COMPort))
                {
                    this.ShuttleDevice.Open(parameters.COMPort);
                }
                else
                {
                    if (string.IsNullOrEmpty(this.ModuleSettings.Configuration == null ? (string)null : this.ModuleSettings.Configuration.ComPort))
                        throw new Exception("No COM port has been specified.  Please select a COM port and try again.");
                    this.ShuttleDevice.Open(this.ModuleSettings.Configuration.ComPort);
                }
                length = this.ShuttleDevice.GetLength();
            }
            finally
            {
                this.ShuttleDevice.Close();
            }
            return new CommandReply()
            {
                ReturnValue = length.ToString()
            };
        }

        private void SimulateFor(int timeInMs) => this.Sleep(timeInMs);

        protected Translation NeedPositionTranslation
        {
            get
            {
                if (this._NeedPositionTranslation == null)
                    this._NeedPositionTranslation = this.Portal.Translations.Add("NeedPosition", "ShuttleIteneraryProvider", "%MN", "NeedShuttlePosition");
                return this._NeedPositionTranslation;
            }
        }

        protected Translation NextPositionTranslation
        {
            get
            {
                if (this._NextPositionTranslation == null)
                    this._NextPositionTranslation = this.Portal.Translations.Add("ReceivedPosition", "%MN", "*", "NextShuttlePosition");
                return this._NextPositionTranslation;
            }
        }

        protected Translation ShuttlePluginExistenceTranslation
        {
            get
            {
                if (this._ShuttlePluginExistenceTranslation == null)
                    this._ShuttlePluginExistenceTranslation = this.Portal.Translations.Add("ShuttlePluginExistenceQuery", "ShuttleItineraryProvider", this.Portal.ModuleName, "Existence Query");
                return this._ShuttlePluginExistenceTranslation;
            }
        }

        protected Translation ShuttlePluginExistenceReplyTranslation
        {
            get
            {
                if (this._ShuttlePluginExistenceReplyTranslation == null)
                    this._ShuttlePluginExistenceReplyTranslation = this.Portal.Translations.Add("ShuttlePluginExistenceQueryReply", this.Portal.ModuleName, "*", "Existence Query Reply");
                return this._ShuttlePluginExistenceReplyTranslation;
            }
        }

        private void DetermineSpeeds(
          OpenOrClose_CommandParameters parameters,
          out int maxSpeed,
          out int rampSpeed)
        {
            int maxSpeed1 = this.ModuleSettings.Configuration.MaxSpeed;
            int rampSpeed1 = this.ModuleSettings.Configuration.RampSpeed;
            int num1 = parameters.HasMaxSpeedIncOverride ? parameters.MaxSpeedIncOverride : 0;
            int num2 = parameters.HasRampSpeedIncOverride ? parameters.RampSpeedIncOverride : 0;
            BeckmanCoulter.NetSILAS.Messages.Message message = MessageHelper.FromSilas((SILASMessage)(StructuredMessage)parameters);
            if (!parameters.IsGetting)
            {
                maxSpeed = maxSpeed1;
                rampSpeed = rampSpeed1;
            }
            else
            {
                maxSpeed = parameters.HasMaxSpeedOverride ? parameters.MaxSpeedOverride : maxSpeed1;
                rampSpeed = parameters.HasRampSpeedOverride ? parameters.RampSpeedOverride : rampSpeed1;
                if (message.MessageExists("LabwareType"))
                {
                    int num3 = message.GetMessage("LabwareType").Elements((XName)"Data").Where<XElement>((Func<XElement, bool>)(labwareType => labwareType.Value.Trim() != "Lid")).Count<XElement>() - 1;
                    maxSpeed += num3 * num1;
                    rampSpeed += num3 * num2;
                }
            }
            if (maxSpeed > this.ModuleSettings.Configuration.MaxSpeed)
                maxSpeed = this.ModuleSettings.Configuration.MaxSpeed;
            if (rampSpeed <= this.ModuleSettings.Configuration.RampSpeed)
                return;
            rampSpeed = this.ModuleSettings.Configuration.RampSpeed;
        }

        protected CombinedPositions GetCombinedPositions(bool forceRefresh = false)
        {
            if (this._combinedPositions != null && !forceRefresh)
                return this._combinedPositions;
            this._combinedPositions = new CombinedPositions();
            KeeperData.LoadData(this.Portal, "SAMI4 InstallerTool\\Combined Positions", (StructuredMessage)this._combinedPositions);
            return this._combinedPositions;
        }

        protected string GetLinkedPosition(string deviceName)
        {
            string moduleName = this.Portal.ModuleName;
            string searchString = deviceName + ".";
            List<string> list = this.GetLinkedPositions(moduleName).Where<string>((Func<string, bool>)(p => p.StartsWith(searchString))).ToList<string>();
            if (list.Count == 0)
                return (string)null;
            return list.Count <= 1 ? list.First<string>() : throw new ApplicationException(string.Format("Found more than one '{0}' position linked to '{1}'.", (object)deviceName, (object)this.Portal.ModuleName));
        }

        protected IEnumerable<string> GetLinkedBiomekPositions(
          IEnumerable<string> allLinkedPositions)
        {
            try
            {
                IEnumerable<string> allBiomeks = MessageHelper.FromSilas((SILASMessage)KeeperData.GetMessage(this.Portal, "")).Elements((XName)"Message").Where<XElement>((Func<XElement, bool>)(moduleBranch => moduleBranch.Elements((XName)"Data").Count<XElement>((Func<XElement, bool>)(x =>
                {
                    if (!(x.Attribute((XName)"name").Value == "$Device"))
                        return false;
                    return x.Value == "BiomekFX" || x.Value == "BiomekNX";
                })) > 0)).Select<XElement, string>((Func<XElement, string>)(moduleBranch => moduleBranch.Attribute((XName)"name").Value.ToString()));
                foreach (string str in allBiomeks)
                    ;
                return allLinkedPositions.Where<string>((Func<string, bool>)(x => allBiomeks.Contains<string>(x.Substring(0, x.IndexOf('.')))));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected IEnumerable<string> GetLinkedPositions(string deviceName)
        {
            List<string> linkedPositions = new List<string>();
            CombinedPositions combinedPositions = this.GetCombinedPositions();
            for (int index1 = 0; index1 < combinedPositions.Collection.Count; ++index1)
            {
                PositionBlock positionBlock = (PositionBlock)combinedPositions.Collection[index1];
                List<string> stringList = new List<string>();
                bool flag1 = false;
                bool flag2 = true;
                string str1 = (string)null;
                for (int index2 = 0; index2 < positionBlock.Positions.Count; ++index2)
                {
                    Position position = (Position)positionBlock.Positions[index2];
                    string str2 = string.Format("{0}.{1}", (object)position.Device, (object)position.PositionName);
                    stringList.Add(str2);
                    if (position.Device == deviceName)
                        flag1 = true;
                    if (str1 == null)
                        str1 = position.Device;
                    if (flag2 && position.Device != str1)
                        flag2 = false;
                }
                if (flag1 && !flag2)
                {
                    foreach (string str3 in stringList)
                    {
                        if (!linkedPositions.Contains(str3))
                            linkedPositions.Add(str3);
                    }
                }
            }
            return (IEnumerable<string>)linkedPositions;
        }

        public void SavePositionsToDevice(PositionList positions)
        {
            IEnumerable<ShuttlePosition> source = positions.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(pos => !pos.IsBarcodeReader));
            ShuttlePosition shuttlePosition1 = positions.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>)(pos => pos.IsBarcodeReader));
            this.ShuttleDevice.SetPositionCount(source.Count<ShuttlePosition>());
            foreach (ShuttlePosition shuttlePosition2 in source)
                this.ShuttleDevice.SetPosition(shuttlePosition2.Index, shuttlePosition2.Distance);
            if (shuttlePosition1 == null)
                return;
            this.ShuttleDevice.SetBCRPosition(shuttlePosition1.Distance);
        }

        protected ServoShuttleCommandHandler.BarcodeHandleResult HandleBarcode(
          string barcode,
          Sagian.SILAS2005.Command command,
          BarcodeReaderSetting readerSetting)
        {
            return readerSetting == BarcodeReaderSetting.Never || readerSetting != BarcodeReaderSetting.Always || !(barcode == "") ? ServoShuttleCommandHandler.BarcodeHandleResult.Success : ServoShuttleCommandHandler.BarcodeHandleResult.ThrowError;
        }

        protected void BroadcastBarcode(string barcode, Sagian.SILAS2005.Command command, bool alwaysReplace)
        {
            string str = string.Empty;
            if (command.Transports.Count > 0)
                str = command.Transports[1];
            Touch message = new Touch()
            {
                TimeStamp = DateTime.Now,
                TouchType = "Read Barcode",
                TransportID = str,
                Command = command,
                CompleteTouch = true
            };
            if (alwaysReplace || barcode.Trim() != string.Empty)
                message.Properties.Add((object)"Barcode", (object)barcode);
            message.Properties.Add((object)"BarcodeRead", barcode != string.Empty ? (object)"Success" : (object)"Failed");
            this.Portal.Translations["Touch"].Send((SILASMessage)(StructuredMessage)message);
        }

        public override void Sleep(int msec)
        {
            int dwMilliseconds = msec;
            int timeElapsed = 0;
            System.Timers.Timer timer = new System.Timers.Timer();
            timer.Interval = 1000.0;
            timer.Elapsed += (ElapsedEventHandler)((o, e) => timeElapsed += 1000);
            timer.Start();
            while (timeElapsed < msec)
            {
                this.sw.Reset();
                this.sw.Start();
                //IntegratedSolutionsNet60.Controls.NativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, false, (uint) dwMilliseconds, 8);
                int num = dwMilliseconds - (int)this.sw.ElapsedMilliseconds;
                this.sw.Reset();
                this.sw.Start();
                if (num > 0)
                    this.DoEvents();
                dwMilliseconds = num - (int)this.sw.ElapsedMilliseconds;
            }
            timer.Stop();
            timer.Dispose();
        }

        private void DoEvents()
        {
            DispatcherFrame frame = new DispatcherFrame(true);
            //this.dispatcher.BeginInvoke(DispatcherPriority.Background, (Delegate) (arg => (arg as DispatcherFrame).Continue = false), (object) frame);
            Dispatcher.PushFrame(frame);
        }

        public static void UpdatePositions(
          SILASPortal portal,
          double length,
          IEnumerable<ShuttlePosition> positions,
          bool landscapePositions,
          bool homeOnLeft)
        {
            StructuredMessage message1 = KeeperData.GetMessage(portal, portal.ModuleName);
            BeckmanCoulter.NetSILAS.Messages.Message message2 = MessageHelper.FromSilas((SILASMessage)message1);
            XElement xelement1 = message2.XPathSelectElement("Message[@name='%Class']/Message[@name='SAMI4']/Message[@name='PositionHost']/Message[@name='Positions']/Message[@name='Collection']");
            Dictionary<string, double> dictionary1 = new Dictionary<string, double>();
            Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
            if (xelement1 != null)
            {
                xelement1.RemoveNodes();
                int num = 1;
                foreach (ShuttlePosition shuttlePosition in positions.Where<ShuttlePosition>((Func<ShuttlePosition, bool>)(p => p.IsTested)))
                {
                    string fullName = shuttlePosition.GetFullName(portal.ModuleName);
                    if (dictionary2.ContainsKey(fullName))
                    {
                        ++dictionary2[fullName];
                        fullName += dictionary2[fullName].ToString();
                    }
                    else
                        dictionary2.Add(fullName, 1);
                    XElement content = new XElement((XName)"Message", new object[6]
                    {
            (object) new XAttribute((XName) "name", (object) num.ToString()),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "AcceptableLabware"),
              (object) new XCData("SystemLabwarePredicate")
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "LinkType"),
              (object) new XCData("Shuttle")
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "Name"),
              (object) new XCData(fullName)
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "CanLid?"),
              (object) new XCData("True")
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "CanDelid?"),
              (object) new XCData("True")
            })
                    });
                    xelement1.Add((object)content);
                    dictionary1.Add(fullName, shuttlePosition.Distance);
                    ++num;
                }
            }
            XElement xelement2 = message2.XPathSelectElement("Message[@name='%Class']/Message[@name='SAMI4']/Message[@name='Drawing']/Message[@name='PositionExtents']");
            if (xelement2 != null)
            {
                xelement2.RemoveNodes();
                foreach (KeyValuePair<string, double> keyValuePair in dictionary1)
                {
                    double num = homeOnLeft ? keyValuePair.Value : length - keyValuePair.Value;
                    XElement content = new XElement((XName)"Message", new object[5]
                    {
            (object) new XAttribute((XName) "name", (object) keyValuePair.Key),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "Height"),
              (object) new XCData(landscapePositions ? "12.8" : "9.8")
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "Width"),
              (object) new XCData(landscapePositions ? "9.8" : "12.8")
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "X"),
              (object) new XCData(num.ToString())
            }),
            (object) new XElement((XName) "Data", new object[2]
            {
              (object) new XAttribute((XName) "name", (object) "Y"),
              (object) new XCData(landscapePositions ? "-0.45" : "1.1")
            })
                    });
                    xelement2.Add((object)content);
                }
            }
            StructuredMessage.Load(message1, message2.ToSilas(), typeof(StructuredMessage));
            KeeperData.SetMessage(portal, portal.ModuleName, message1);
        }

        public static IEnumerable<Position> RemoveUnusedPositionLinks(SILASPortal portal, IEnumerable<string> positionsToKeep)
        {
            BeckmanCoulter.NetSILAS.Messages.Message node = MessageHelper.FromSilas((SILASMessage)KeeperData.GetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection"));
            bool flag = false;
            List<Position> positionList = new List<Position>();
            foreach (XElement xpathSelectElement in node.XPathSelectElements(string.Format("Message[Message[@name='Positions' and descendant::Data[@name='Device']/text()='{0}']]", (object)portal.ModuleName)))
            {
                XAttribute xattribute = xpathSelectElement.Attribute((XName)"name");
                if (xattribute != null && !string.IsNullOrEmpty(xattribute.Value))
                {
                    string str = xattribute.Value;
                    if (xpathSelectElement.XPathSelectElements(string.Format("Message[@name='Positions']/Message[Data[@name='Device']/text()='{0}']/Data[@name='PositionName']", (object)portal.ModuleName)).Select<XElement, string>((Func<XElement, string>)(x => x.Value)).Except<string>(positionsToKeep).Any<string>())
                    {
                        IEnumerable<Position> collection = xpathSelectElement.XPathSelectElements("Message[@name='Positions']/Message").Select(position => new
                        {
                            position = position,
                            positionDevice = position.XPathSelectElement("Data[@name='Device']")
                        }).Select(_param0 => new
                        {
                            //\u003C\u003Eh__TransparentIdentifier61 = _param0,
                            positionName = _param0.position.XPathSelectElement("Data[@name='PositionName']")
                        })
                        //.Where(_param0 => _param0.\u003C\u003Eh__TransparentIdentifier61.positionDevice != null && _param0.positionName != null)
                        .Select(_param0 => new Position()
                        {
                            //Device = _param0.\u003C\u003Eh__TransparentIdentifier61.positionDevice.Value,
                            PositionName = _param0.positionName.Value
                        });
                        positionList.AddRange(collection);
                        KeeperData.SetMessage(portal, string.Format("SAMI4 InstallerTool\\Combined Positions\\Collection\\{0}", (object)str), (StructuredMessage)null);
                        flag = true;
                    }
                }
            }
            if (flag)
            {
                IStructuredMessage message = (IStructuredMessage)KeeperData.GetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection");
                IStructuredMessage messageData = (IStructuredMessage)new StructuredMessage();
                IOrderedEnumerable<int> orderedEnumerable = message.Messages.Keys.OfType<string>().Select<string, int>((Func<string, int>)(k =>
                {
                    int result;
                    if (!int.TryParse(k, out result))
                        result = -1;
                    return result;
                })).Where<int>((Func<int, bool>)(k => k > -1)).OrderBy<int, int>((Func<int, int>)(k => k));
                int num1 = 0;
                foreach (int num2 in (IEnumerable<int>)orderedEnumerable)
                {
                    messageData.Messages.Add((object)num1.ToString(), message.Messages[(object)num2.ToString()]);
                    ++num1;
                }
                KeeperData.SetMessage(portal, "SAMI4 InstallerTool\\Combined Positions\\Collection", messageData as StructuredMessage);
            }
            return (IEnumerable<Position>)positionList;
        }

        public enum BarcodeHandleResult
        {
            Success,
            LogError,
            ThrowError,
        }
    }
}
