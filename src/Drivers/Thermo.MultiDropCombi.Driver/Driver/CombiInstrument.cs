using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager;
using LibUsbDotNet.LibUsb;
using LibUsbDotNet.Main;
using LibUsbDotNet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Composition;
using System.ComponentModel;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.Base.Common;
using Thermo.MultiDropCombi.Driver.Process;
using BioFoundry.ApplicationManager.Labwares;
using Thermo.MultiDropCombi.Driver.Messages;
using System.Threading;
using BioFoundry.ApplicationManager.Loggers;

namespace Thermo.MultiDropCombi.Driver.Driver
{
    [Export(typeof(Instrument))]
    [Description("Dispensers_and_Washers")]
    public class CombiInstrument : Instrument
    {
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

        public CombiInstrument()
        {
            Name = "Multidrop Combi";
            Manufacturer = "Thermo";
            //base.MinimumSupportedGreenButtonGoVersion = "3.4";
            Category = InstrumentCategory.Dispensers_and_Washers;
            Description = "A nano to micro volume bulk reagent dispenser connected to the computer running Green Button Go (or the Green Button Go Remote Client via a serial or USB cable).";
            ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            TopDownImage = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/multidropcombinl.png";
            base.WidthInMillimeters = 600;
            base.HeithInMillimeters = 460;
            try
            {
                Collection<VariableBase> variables = Parameters.Variables;
                StringVariable stringVariable = new StringVariable("Device");
                stringVariable.Options = new ObservableCollection<string>(UsbDevice.AllDevices.Select<UsbRegistry, string>((r) => r.Device.Info.ProductString));
                variables.Add(stringVariable);
            }
            catch
            {
                Parameters.Variables.Add(new StringVariable("Device")
                {
                    Options = new ObservableCollection<string>()
                });
            }
            try
            {
                Collection<VariableBase> variables2 = Parameters.Variables;
                StringVariable stringVariable2 = new StringVariable("Serial Number");
                stringVariable2.Options = new ObservableCollection<string>(UsbDevice.AllDevices.Select<UsbRegistry, string>((d) => d.Device.Info.SerialString));
                variables2.Add(stringVariable2);
            }
            catch
            {
                Parameters.Variables.Add(new StringVariable("Serial Number")
                {
                    Options = new ObservableCollection<string>()
                });
            }
            Parameters.Variables.Add(new StringVariable("Reagent Bottle ID", "Bottle_1")
            {
                HelpText = "Identifier to use as the dispense source for any dispenses when publishing dispense events to Data Services"
            });
            Parameters.Variables.Add(new StringVariable("Waste ID", "Waste")
            {
                HelpText = "Identifier to use as the destination for the prime waste when publishing prime events to Data Services"
            });
            ObservableCollection<InstrumentProcess> observableCollection = new ObservableCollection<InstrumentProcess>();
            observableCollection.Add(new MultiDropCombiDispenseProcess
            {
                Instrument = this
            });
            observableCollection.Add(new MultiDropCombiShakeProcess
            {
                Instrument = this
            });
            Processes = observableCollection;
            List<InstrumentCommand> list = new List<InstrumentCommand>();
            InstrumentCommand instrumentCommand = new InstrumentCommand();
            instrumentCommand.Name = "Run Protocol";
            instrumentCommand.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            instrumentCommand.HelpText = "Runs protocol.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable3 = new StringVariable("Plate Type", CombiDriver.PlateTypes.First().Name, false);
            stringVariable3.HelpText = "Type of plate being used.";
            stringVariable3.Options = new ObservableCollection<string>(CombiDriver.PlateTypes.Select((p) => p.Name));
            stringVariable3.ConstrainToOptions = true;
            observableCollection2.Add(stringVariable3);
            observableCollection2.Add(new StringVariable("Protocol Name", string.Empty, false)
            {
                HelpText = "Name of the protocol to run."
            });
            observableCollection2.Add(new NumberVariable("Timeout (sec)", true, 1.0, 2147483647.0, 300.0)
            {
                HelpText = "Amount of time before timing out the protocol."
            });
            parameters.Variables = observableCollection2;
            instrumentCommand.InputParameters = parameters;
            instrumentCommand.Action = delegate (Parameters p)
            {
                string plateTypeName = p.GetValue<string>("Plate Type");
                string value = p.GetValue<string>("Protocol Name");
                int value2 = p.GetValue<int>("Timeout (sec)");
                CombiPlateType combiPlateType = CombiDriver.PlateTypes.FirstOrDefault((t) => t.Name == plateTypeName);
                if (combiPlateType == null)
                {
                    throw new InvalidOperationException("Plate Type: " + plateTypeName + " is not valid. Please select a plate type from the provided list.");
                }
                Driver.StartProtocolFromMemory(value, combiPlateType.Number, TimeSpan.FromSeconds(value2));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand);
            InstrumentCommand instrumentCommand2 = new InstrumentCommand();
            instrumentCommand2.Name = "Dispense Plate";
            instrumentCommand2.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            instrumentCommand2.HelpText = "Dispenses to all of the wells in the plate.";
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
            observableCollection3.Add(new NumberVariable("Volume (uL)", true, 5.0, 1000.0, 5.0)
            {
                HelpText = "How much liquid to dispense into each well."
            });
            observableCollection3.Add(new StringVariable("Labware", "Default")
            {
                HelpText = "Name of the labware being used."
            });
            observableCollection3.Add(new NumberVariable("Custom Plate Type", true, -1.0, 29.0, -1.0)
            {
                HelpText = "Enter 0 to 29 for custom plate types, or -1 to use default."
            });
            observableCollection3.Add(new NumberVariable("Dispense Height (mm)", false, 5.0, 30.0, 15.0));
            observableCollection3.Add(new NumberVariable("Timeout (sec)", true, 1.0, 2147483647.0, 30.0)
            {
                HelpText = "Amount of time to wait before timing out the current dispense."
            });
            parameters2.Variables = observableCollection3;
            instrumentCommand2.InputParameters = parameters2;
            instrumentCommand2.Action = delegate (Parameters p)
            {
                int orDefault = p.GetOrDefault("Timeout (sec)", 300);
                int value = p.GetValue<int>("Volume (uL)");
                string currentLabware = p.GetValue<string>("Labware");
                int orDefault2 = p.GetOrDefault("Custom Plate Type", -1);
                LabwareDefinition labwareDefinition = Enumerable.Where<LabwareDefinition>(LabwareManager.Labware, (l) => l.Name == currentLabware).FirstOrDefault<LabwareDefinition>();
                if (labwareDefinition == null)
                {
                    throw new InvalidOperationException("Can not find selected labware.");
                }
                int wells = labwareDefinition.Wells;
                if (wells != 96 && wells != 384)
                {
                    throw new ArgumentException("Multidrop Combi is only compatible with 96 or 384 well plates");
                }
                if (wells == 96 && (value > 1000 || value < 5))
                {
                    throw new ArgumentException("Error: The range of dispense volume is 5 to 1000 microliters. Volume must be in increments of 5.");
                }
                if (wells == 384 && (value > 100 || value < 5))
                {
                    throw new ArgumentException("Error: The range of dispense volume is 5 to 100 microliters. Volume must be in increments of 5.");
                }
                if (orDefault2 == -1)
                {
                    Driver.SetPlateType(wells == 96 ? 0 : 5);
                }
                else
                {
                    Driver.SetPlateType(orDefault2);
                }
                Driver.SetColumnVolume(0, 0);
                for (int i = 0; i < (wells == 96 ? 12 : 24); i++)
                {
                    Driver.SetColumnVolume(i, value);
                }
                Driver.SetDispenseHeight(p.GetValue<double>("Dispense Height (mm)"));
                Driver.StartRemoteDispense(TimeSpan.FromSeconds(orDefault));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand2);
            InstrumentCommand instrumentCommand3 = new InstrumentCommand();
            instrumentCommand3.Name = "Dispense Columns";
            instrumentCommand3.HelpText = "Allows user to dispense into plate by column.";
            instrumentCommand3.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            Parameters parameters3 = new Parameters();
            ObservableCollection<VariableBase> observableCollection4 = new ObservableCollection<VariableBase>();
            observableCollection4.Add(new NumberVariable("Volume (uL)", true, 5.0, 1000.0, 5.0)
            {
                HelpText = "How much liquid to dispense into each well."
            });
            observableCollection4.Add(new NumberVariable("Start Column", true, 1.0, 24.0, 1.0)
            {
                HelpText = "The column number to start dispensing at."
            });
            observableCollection4.Add(new NumberVariable("Columns", true, 1.0, 24.0, 1.0)
            {
                HelpText = "How many columns to dispense to."
            });
            observableCollection4.Add(new StringVariable("Labware", "Default")
            {
                HelpText = "The name of the labware being used.  Only used when 'Custom Plate Type' is set to -1."
            });
            observableCollection4.Add(new NumberVariable("Custom Plate Type", true, -1.0, 29.0, -1.0)
            {
                HelpText = "Enter 0 to 29 for custom plate types, or -1 to use default."
            });
            observableCollection4.Add(new NumberVariable("Dispense Height (mm)", false, 5.0, 30.0, 15.0)
            {
                HelpText = "The height to dispense from."
            });
            observableCollection4.Add(new NumberVariable("Timeout (sec)", true, 1.0, 2147483647.0, 30.0)
            {
                HelpText = "How long to wait before timing out the dispense."
            });
            parameters3.Variables = observableCollection4;
            instrumentCommand3.InputParameters = parameters3;
            instrumentCommand3.Action = delegate (Parameters p)
            {
                int orDefault = p.GetOrDefault("Timeout (sec)", 300);
                int value = p.GetValue<int>("Volume (uL)");
                int value2 = p.GetValue<int>("Start Column");
                int value3 = p.GetValue<int>("Columns");
                string currentLabware = p.GetValue<string>("Labware");
                int orDefault2 = p.GetOrDefault("Custom Plate Type", -1);
                LabwareDefinition labwareDefinition = Enumerable.Where<LabwareDefinition>(LabwareManager.Labware, (l) => l.Name == currentLabware).FirstOrDefault<LabwareDefinition>();
                if (labwareDefinition == null)
                {
                    throw new InvalidOperationException("Can not find selected labware.");
                }
                int wells = labwareDefinition.Wells;
                if (value % 5 != 0)
                {
                    throw new ArgumentException("Volume must be in increments of 5 uL.");
                }
                if (wells != 96 && wells != 384)
                {
                    throw new ArgumentException("Multidrop Combi is only compatible with 96 or 384 well plates");
                }
                if (wells == 96 && (value > 1000 || value < 5))
                {
                    throw new ArgumentException("Error: The range of dispense volume is 5 to 1000 microliters. Volume must be in increments of 5.");
                }
                if (wells == 96 && (value > 100 || value < 5))
                {
                    throw new ArgumentException("Error: The range of dispense volume is 5 to 100 microliters. Volume must be in increments of 5.");
                }
                if (orDefault2 == -1)
                {
                    Driver.SetPlateType(wells == 96 ? 0 : 5);
                }
                else
                {
                    Driver.SetPlateType(orDefault2);
                }
                Driver.SetColumnVolume(0, 0);
                for (int i = value2; i < value2 + value3; i++)
                {
                    Driver.SetColumnVolume(i, value);
                }
                Driver.SetDispenseHeight(p.GetValue<double>("Dispense Height (mm)"));
                try
                {
                    Driver.StartRemoteDispense(TimeSpan.FromSeconds(orDefault));
                    BootStrapCache.MessagingService.SafePublish<DispenseAllColumnsMessage>(new DispenseAllColumnsMessage(this)
                    {
                        Columns = value3,
                        StartColumn = value2,
                        Labware = labwareDefinition.Name,
                        VolumeInMicroLiters = (double)value
                    }, false);
                }
                catch (Exception ex)
                {
                    BootStrapCache.MessagingService.SafePublish<DispenseAllColumnsMessage>(new DispenseAllColumnsMessage(this)
                    {
                        Columns = value3,
                        StartColumn = value2,
                        Labware = labwareDefinition.Name,
                        VolumeInMicroLiters = (double)value,
                        Error = true,
                        Details = ex.Message
                    }, false);
                    throw ex;
                }
                return Parameters.Empty();
            };
            list.Add(instrumentCommand3);
            InstrumentCommand instrumentCommand4 = new InstrumentCommand();
            instrumentCommand4.Name = "Prime";
            instrumentCommand4.HelpText = "Primes the Combi for dispensing.";
            instrumentCommand4.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            Parameters parameters4 = new Parameters();
            ObservableCollection<VariableBase> observableCollection5 = new ObservableCollection<VariableBase>();
            observableCollection5.Add(new NumberVariable("Volume (uL)", true, 5.0, 10000.0, 10.0)
            {
                HelpText = "How much liquid each well will be filled with."
            });
            observableCollection5.Add(new StringVariable("Notes", "Prime"));
            parameters4.Variables = observableCollection5;
            instrumentCommand4.InputParameters = parameters4;
            instrumentCommand4.Action = delegate (Parameters p)
            {
                int value = p.GetValue<int>("Volume (uL)");
                string orDefault = Parameters.GetOrDefault<string>("Waste ID", "Waste");
                string orDefault2 = Parameters.GetOrDefault<string>("Reagent Bottle ID", "Bottle_1");
                string orDefault3 = p.GetOrDefault<string>("Notes", "Prime");
                try
                {
                    Driver.Prime(value);
                    BootStrapCache.MessagingService.SafePublish<VolumeTransferMessage>(new VolumeTransferMessage(this, (double)value, orDefault2, orDefault, SerialNumber)
                    {
                        Details = orDefault3
                    }, false);
                }
                catch (Exception ex)
                {
                    BootStrapCache.MessagingService.SafePublish<VolumeTransferMessage>(new VolumeTransferMessage(this, (double)value, orDefault2, orDefault, SerialNumber)
                    {
                        Error = true,
                        Details = orDefault3 + ": " + ex.Message
                    }, false);
                    throw ex;
                }
                return Parameters.Empty();
            };
            list.Add(instrumentCommand4);
            list.Add(new InstrumentCommand
            {
                Name = "Reset",
                HelpText = "Resets Combi for use.",
                ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png",
                Action = delegate (Parameters p)
                {
                    Driver.Reset(30.0);
                    Thread.Sleep(8000);
                    Driver.Connect();
                    return Parameters.Empty();
                }
            });
            InstrumentCommand instrumentCommand5 = new InstrumentCommand();
            instrumentCommand5.Name = "Shake";
            instrumentCommand5.HelpText = "Mixes liquid in wells.";
            instrumentCommand5.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            Parameters parameters5 = new Parameters();
            ObservableCollection<VariableBase> observableCollection6 = new ObservableCollection<VariableBase>();
            observableCollection6.Add(new NumberVariable("Time (sec)", true, 1.0, 2147483647.0, 3.0)
            {
                HelpText = "How long to mix for."
            });
            observableCollection6.Add(new NumberVariable("Distance (mm)", true, 1.0, 5.0)
            {
                HelpText = "How far the plate will move to during shaking."
            });
            observableCollection6.Add(new NumberVariable("Speed (Hz)", true, 1.0, 20.0)
            {
                HelpText = "The frequency at which the plate will oscillate."
            });
            parameters5.Variables = observableCollection6;
            instrumentCommand5.InputParameters = parameters5;
            instrumentCommand5.Action = delegate (Parameters p)
            {
                int value = p.GetValue<int>("Time (sec)");
                int value2 = p.GetValue<int>("Distance (mm)");
                int value3 = p.GetValue<int>("Speed (Hz)");
                if (value2 > CombiDriver.MaxDistanceAtSpeed[value3])
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        "Maximum shake distance for speed ",
                        value3.ToString(),
                        " Hz is ",
                        CombiDriver.MaxDistanceAtSpeed[value3].ToString(),
                        " mm"
                    }));
                }
                try
                {
                    Driver.Shake(TimeSpan.FromSeconds(value), value2, value3);
                    BootStrapCache.MessagingService.SafePublish<ShakeMessage>(new ShakeMessage(this)
                    {
                        DistanceInMM = (double)value2,
                        SpeedInHz = (double)value3,
                        TimeInSeconds = (double)value
                    }, false);
                }
                catch (Exception ex)
                {
                    BootStrapCache.MessagingService.SafePublish<ShakeMessage>(new ShakeMessage(this)
                    {
                        DistanceInMM = (double)value2,
                        SpeedInHz = (double)value3,
                        TimeInSeconds = (double)value,
                        Error = true,
                        Details = ex.ToString()
                    }, false);
                    throw ex;
                }
                return Parameters.Empty();
            };
            list.Add(instrumentCommand5);
            InstrumentCommand instrumentCommand6 = new InstrumentCommand();
            instrumentCommand6.Name = "Empty";
            instrumentCommand6.HelpText = "Empties liquid that is currently held by the combi.";
            instrumentCommand6.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            Parameters parameters6 = new Parameters();
            ObservableCollection<VariableBase> observableCollection7 = new ObservableCollection<VariableBase>();
            observableCollection7.Add(new NumberVariable("Time (sec)", true, 1.0, 60.0, 3.0)
            {
                HelpText = "How long to empty for."
            });
            parameters6.Variables = observableCollection7;
            instrumentCommand6.InputParameters = parameters6;
            instrumentCommand6.Action = delegate (Parameters p)
            {
                int value = p.GetValue<int>("Time (sec)");
                Driver.Empty(TimeSpan.FromSeconds(value));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand6);
            InstrumentCommand instrumentCommand7 = new InstrumentCommand();
            instrumentCommand7.Name = "Send Command";
            instrumentCommand7.HelpText = "Allows user to manually send commands to instrument.";
            instrumentCommand7.ImageLocation = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            Parameters parameters7 = new Parameters();
            ObservableCollection<VariableBase> observableCollection8 = new ObservableCollection<VariableBase>();
            observableCollection8.Add(new StringVariable("Command", "Ver")
            {
                HelpText = "The command to send."
            });
            observableCollection8.Add(new StringVariable("Arguments", string.Empty)
            {
                HelpText = "Arguments to send with the command."
            });
            observableCollection8.Add(new NumberVariable("Timeout (sec)", true, 1.0, 2147483647.0)
            {
                HelpText = "How long before timing out the sent command."
            });
            parameters7.Variables = observableCollection8;
            instrumentCommand7.InputParameters = parameters7;
            instrumentCommand7.Action = delegate (Parameters p)
            {
                string value = p.GetValue<string>("Command");
                string value2 = p.GetValue<string>("Arguments");
                int value3 = p.GetValue<int>("Timeout (sec)");
                Driver.SendCommand(value, value2, TimeSpan.FromSeconds(value3));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand7);
            Commands = list;
        }



        public override void Initialize()
        {
            string serialNumber = Parameters.GetOrDefault("Serial Number", string.Empty);
            if (Driver == null)
            {
                Driver = new CombiDriver();
            }
            string deviceText = Parameters.GetOrDefault("Device", string.Empty);
            if (!string.IsNullOrEmpty(deviceText) && deviceText.ToLower().StartsWith("com"))
            {
                Driver.InitializeSerial(deviceText);
            }
            else if (string.IsNullOrWhiteSpace(deviceText))
            {
                Driver.InitializeUSB(serialNumber);
            }
            else
            {
                UsbRegistry usbRegistry = UsbDevice.AllDevices.FirstOrDefault<UsbRegistry>((i) => i.Device.Info.ProductString == deviceText && i.Device.Info.SerialString == serialNumber);
                if (usbRegistry == null)
                {
                    Log.InstrumentTrace("Combi - USB connect - No exact match found, checking for match with Device name or Serial Number.");
                    usbRegistry = UsbDevice.AllDevices.FirstOrDefault<UsbRegistry>((i) => i.Device.Info.ProductString == deviceText || i.Device.Info.SerialString == serialNumber);
                }
                if (usbRegistry == null)
                {
                    UsbRegDeviceList allDevices = UsbDevice.AllDevices;
                    List<string> list;
                    if (allDevices == null)
                    {
                        list = null;
                    }
                    else
                    {
                        list = allDevices.Select<UsbRegistry, string>((d) => d.Device.Info.ProductString + " - " + d.Device.Info.SerialString).ToList();
                    }
                    List<string> list2 = list;
                    if (list2 != null && list2.Count == 0)
                    {
                        Log.InstrumentTrace("Combi Connection - Checking AllWinUsbDevies.");
                        UsbRegDeviceList allWinUsbDevices = UsbDevice.AllWinUsbDevices;
                        List<string> list3;
                        if (allWinUsbDevices == null)
                        {
                            list3 = null;
                        }
                        else
                        {
                            list3 = allWinUsbDevices.Select<UsbRegistry, string>((d) => d.Device.Info.ProductString + " - " + d.Device.Info.SerialString).ToList();
                        }
                        list2 = list3;
                    }
                    if (list2 != null && list2.Count == 0)
                    {
                        Log.InstrumentTrace("Combi Connection - Checking AllLibUsbDevies.");
                        UsbRegDeviceList allLibUsbDevices = UsbDevice.AllLibUsbDevices;
                        List<string> list4;
                        if (allLibUsbDevices == null)
                        {
                            list4 = null;
                        }
                        else
                        {
                            list4 = allLibUsbDevices.Select<UsbRegistry, string>((d) => d.Device.Info.ProductString + " - " + d.Device.Info.SerialString).ToList();
                        }
                        list2 = list4;
                    }
                    if (list2 != null && list2.Count == 0)
                    {
                        Log.InstrumentTrace("Combi Connection - Checking LibUsb.LibUsbRegistry.DeviceList");
                        List<LibUsbRegistry> deviceList = LibUsbRegistry.DeviceList;
                        List<string> list5;
                        if (deviceList == null)
                        {
                            list5 = null;
                        }
                        else
                        {
                            list5 = deviceList.Select((d) => d.Device.Info.ProductString + " - " + d.Device.Info.SerialString).ToList();
                        }
                        list2 = list5;
                    }
                    throw new InvalidOperationException("Unable to find device based on Device and Serial Number.  Available devices:  " + string.Join(Environment.NewLine, list2));
                }
                Driver.InitializeUSB(usbRegistry);
            }
            Driver.Connect();
        }



        public override void Shutdown()
        {
            if (Driver != null)
            {
                Driver.Shutdown();
            }
        }



        private CombiDriver Driver;

        private LabwareManager LabwareManagerPrivate;
    }
}
