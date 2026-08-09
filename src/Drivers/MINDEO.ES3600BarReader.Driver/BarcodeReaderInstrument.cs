using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Threading;
using Parameters = BioFoundry.ApplicationManager.Variables.Parameters;

namespace MINDEO.ES3600BarReader.Driver
{
    [Export(typeof(Instrument))]
    public class BarcodeReaderInstrument : Instrument
    {
        private string LastScan = string.Empty;

        private object Locker = new object();

        private SerialPort Port;

        private Dictionary<string, string> TerminationCharacters = new Dictionary<string, string>
        {
            { "CR", "\r" },
            { "CR LF", "\r\n" },
            { "ETX", '\u0003'.ToString() }
        };

        private int SimulatedPlateIndex = 1;

        public const string IconImageUri = "pack://application:,,,/MINDEO.ES3600BarReader.Driver;component/images/Icon.png";

        public const string TopDownImageUri = "pack://application:,,,/MINDEO.ES3600BarReader.Driver;component/images/Top.png";

        public Dictionary<string, int> BarcodeSimulationIndexes { get; set; }

        public BarcodeReaderInstrument()
        {
            base.Name = "Barcode Reader";
            base.Manufacturer = "MINDEO";
            base.ImageLocation = IconImageUri;
            base.TopDownImage = TopDownImageUri;
            base.MinimumSupportedBioFoundryVersion = "1.0.0.0";
            base.Category = InstrumentCategory.Barcode_Reading_and_Labeling;
            base.WidthInMillimeters = 99.0;
            base.HeithInMillimeters = 263.0;
            base.Description = "Barcode scanner connected by serial cable (or virtual COM usb) and setup for serial triggering.";
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The Barcode Reader must be connected to the computer running BioFoundry (or the BioFoundry Remote Client) via a serial cable.",
                //Installation = "Copy the driver file into the 'C:\\Program Files (x86)\\BioFoundry\\Drivers\\' folder on the integration computer.  Omit the '(x86)' on 32-bit operating systems.  If the file was downloaded from the Internet, it may be necessary to unblock the file.  First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or check the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for BioFoundry.",
                RequiredHardware = base.Manufacturer + " " + base.Name + " and a serial cable.",
                Supporting3rdPartySoftware = "AutoID Navigator."
            };
            BarcodeSimulationIndexes = new Dictionary<string, int>();
            base.Parameters.Variables.Add(new StringVariable("COM Port", SerialPort.GetPortNames().FirstOrDefault())
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial port to connect through."
            });
            base.Parameters.Variables.Add(new NumberVariable("Baud Rate", isInteger: true, 2400.0, 921600.0, 9600.0)
            {
                HelpText = "Value holding the Baud Rate, which is the rate of which how much information can be sent in a certain amount of time."
            });
            base.Parameters.Variables.Add(new StringVariable("Termination Character", TerminationCharacters.Keys.First())
            {
                Options = new ObservableCollection<string>(TerminationCharacters.Keys),
                HelpText = "Compatible termination characters that can be set by the user.."
            });
            base.Parameters.Variables.Add(new StringVariable("Trigger On", "16 54 0D")
            {
                HelpText = "Value holding whether Trigger will be on or off."
            });
            base.Parameters.Variables.Add(new StringVariable("Trigger Off", "16 55 0D")
            {
                HelpText = "Value holding wither Trigger will be on or off."
            });
            base.Parameters.Variables.Add(new StringVariable("Parity", "None")
            {
                HelpText = "Value holding the value of the Parity,",
                Options = new ObservableCollection<string> { "Even", "Mark", "None", "Odd", "Space" },
                ConstrainToOptions = true
            });
            base.Parameters.Variables.Add(new NumberVariable("Data Bits", isInteger: true, 0.0, 8.0, 8.0)
            {
                HelpText = "Value containing the Data Bits."
            });
            base.Parameters.Variables.Add(new StringVariable("Stop Bits", "One")
            {
                HelpText = "Value holding the stop bits for use with instrument",
                Options = new ObservableCollection<string> { "None", "One", "OnePointFive", "Two" },
                ConstrainToOptions = true
            });
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new BarcodeReaderProcess
                {
                    Instrument = this
                }
            };
            Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = "Scan Barcode",
                    ImageLocation =IconImageUri,
                    HelpText = "Scans the current object",
                    DescriptionBuilder = (Parameters ip, Parameters op) => "Scan Barcode to " + op.Get("Barcode").OutputMappedToGlobalVariable,
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Timeout Seconds", isInteger: false, 0.0, 300.0, 5.0)
                            {
                                HelpText = "Value holding how long for the command to time out, in seconds."
                            },
                            new BooleanVariable("Error if Not Scanned", initialValue: true)
                            {
                                HelpText = "Value determining whether it will be an error for a plate's barcode not scanning."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                            {
                                HelpText = "Variable containing the barcode."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {     
                        Parameters parameters3 = new Parameters();
                            parameters3.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Barcode")
                            };
                        try
                        {
                            Port.DiscardInBuffer();
                            LastScan = string.Empty;
                            string triggerStr = base.Parameters.GetValue<string>("Trigger On");
                            string newLine = TerminationCharacters[base.Parameters.GetValue<string>("Termination Character")];
                            Port.NewLine = newLine;
                           byte[] cmdBytes=StringToBytes(triggerStr);
                           Port.Write(cmdBytes,0, cmdBytes.Length);
                            double timeoutValue = p.GetValue<double>("Timeout Seconds");
                            Port.ReadTimeout = (int)(timeoutValue * 1000.0);
                            string resStr = Port.ReadLine();

                            Log.Trace("Read " + resStr);
                            if ((resStr == null || resStr.Length==0) && p.GetValue<bool>("Error if Not Scanned"))
                            {
                                throw new InvalidOperationException("Error reading barcode");
                            }
                       
                            parameters3.SetValue("Barcode", resStr);
                            return parameters3;
                        }
                        catch (Exception ex)
                        {
                            if(ex.Message.ToUpper().Contains("TIMED OUT"))
                            {
                                parameters3.SetValue("Barcode", "NO READ");
                                return  parameters3;
                            }
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                    },
                    SimulatedAction = delegate
                    {
                        string baseValue5 = BootStrapCache.ProgramManager.CurrentProgram.Variables.First((VariableBase v) => v.Name == "Plate On " + base.InstanceName).BaseValue;
                        Parameters parameters2 = new Parameters();
                        parameters2.Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                        };
                        parameters2.SetValue("Barcode", baseValue5);
                        return parameters2;
                    }
                },
                new InstrumentCommand
                {
                    Name = "Update Barcode Data",
                    HelpText = "Updates the barcode data.",
                    ImageLocation = IconImageUri,
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Old Value")
                            {
                                HelpText = "Value to be overwritter."
                            },
                            new StringVariable("New Value")
                            {
                                HelpText = "New value that will overwrite the old one."
                            },
                            new StringVariable("Storage Datatable")
                            {
                                HelpText = "Name of the storage datatable to update previous barcode field"
                            }
                        }
                    },
                    SimulatedAction = delegate(Parameters p)
                    {
                        RuntimeDataManager instance3 = BootStrapper.GetInstance<RuntimeDataManager>();
                        ProgramManager instance4 = BootStrapper.GetInstance<ProgramManager>();
                        string baseValue3 = instance4.CurrentProgram.Variables.First((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).BaseValue;
                        string baseValue4 = instance4.CurrentProgram.Variables.First((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).BaseValue;
                        string tableName2 = instance3.CleanName(baseValue3 + " " + baseValue4 + " Runtime");
                        instance3.UpdateRow(tableName2, "Barcode", p.GetValue<string>("Old Value"), "Barcode", p.GetValue<string>("New Value"));
                        return Parameters.Empty();
                    },
                    Action = delegate(Parameters p)
                    {
                        RuntimeDataManager instance = BootStrapper.GetInstance<RuntimeDataManager>();
                        ProgramManager instance2 = BootStrapper.GetInstance<ProgramManager>();
                        string baseValue = instance2.CurrentProgram.Variables.First((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).BaseValue;
                        string baseValue2 = instance2.CurrentProgram.Variables.First((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).BaseValue;
                        string oldValue = p.GetValue<string>("Old Value");
                        string value2 = p.GetValue<string>("New Value");
                        string tableName = instance.CleanName(baseValue + " " + baseValue2 + " Runtime");
                        instance.UpdateRow(tableName, "Barcode", oldValue, "Barcode", value2);
                        string orDefault = p.GetOrDefault("Storage Datatable", "");
                        if (!string.IsNullOrWhiteSpace(orDefault))
                        {
                            foreach (string[] item in from r in instance.GetAllRows(orDefault, new string[2] { "ROWID", "PREVIOUS_BARCODE" })
                                where r[1] == oldValue
                                select r)
                            {
                                instance.UpdateRow(orDefault, "ROWID", item[0], "PREVIOUS_BARCODE", value2);
                            }
                        }
                        try
                        {
                            BootStrapCache.MessagingService.SafePublish(new BarcodeChangedMessage(this, oldValue, value2, base.InstanceName));
                        }
                        catch (Exception exception)
                        {
                            Log.LogException(exception, "Publishing barcode changed message from Keyence Barcode Reader");
                        }
                        return Parameters.Empty();
                    }
                },
        
            };
        }

        public override string GetAssemblyVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public override void Initialize()
        {
            SimulatedPlateIndex = 1;
            string comNo = base.Parameters.GetValue<string>("COM Port");
            int baudRate = base.Parameters.GetValue<int>("Baud Rate");

          
            LastScan = string.Empty;
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    if (Port != null)
                    {
                        if(Port.IsOpen) 
                            Port.Close();
                        Port.Dispose();
                        Port = null;
                    }
                    Port = new SerialPort(comNo, baudRate);

                    Port.DataBits = base.Parameters.GetOrDefault("Data Bits", 8);

                    string parityStr = base.Parameters.GetOrDefault("Parity", "None");
                    Port.Parity = (Parity)Enum.Parse(typeof(Parity), parityStr);

                    string stopBits = base.Parameters.GetOrDefault("Stop Bits", "One");
                    Port.StopBits = (StopBits)Enum.Parse(typeof(StopBits), stopBits);

                    Port.Open();
                    break;
                }
                catch (Exception ex)
                {
                    if (i == 2)
                    {
                        throw ex;
                    }
                }
            }

        }

        public override void BuildTeachPoints(Action<string> teachPointBuilder)
        {
            foreach (string nest in base.Nests)
            {
                _ = nest;
                teachPointBuilder(base.InstanceName + " Safe");
                teachPointBuilder(base.InstanceName + " Nest");
                teachPointBuilder(base.InstanceName + " Top");
                teachPointBuilder(base.InstanceName + " Bottom");
            }
        }

        public new virtual IEnumerable<Sequence> BuildSequences(IEnumerable<Sequence> existingSequences)
        {
            foreach (string nest in base.Nests)
            {
                string nestName = base.InstanceName + (nest == "Default" ? "" : " " + nest);
                if (!existingSequences.Any((s) => s.Name == "Get Plate From " + nestName))
                {
                    yield return new Sequence
                    {
                        Name = "Get Plate From " + nestName,
                        Commands = new ObservableCollection<RobotCommand>
                        {
                            new MoveCommand
                            {
                                LocationName = nestName + " Safe",
                                ProfileName = "Default"
                            }
                        }
                    };
                }
                if (!existingSequences.Any((s) => s.Name == "Put Plate On " + nestName))
                {
                    yield return new Sequence
                    {
                        Name = "Put Plate On " + nestName,
                        Commands = new ObservableCollection<RobotCommand>
                        {
                            new MoveCommand
                            {
                                LocationName = nestName + " Safe",
                                ProfileName = "Default"
                            }
                        }
                    };
                }
                yield return new Sequence
                {
                    Name = "Scan Barcode",
                    Commands = new ObservableCollection<RobotCommand>
                    {
                        new MoveCommand
                        {
                            LocationName = nestName + " Top",
                            ProfileName = "Default"
                        },
                        new MoveCommand
                        {
                            LocationName = nestName + " Bottom",
                            ProfileName = "Default"
                        },
                        new MoveCommand
                        {
                            LocationName = nestName + " Top",
                            ProfileName = "Default"
                        }
                    }
                };
            }
        }

        public override void Shutdown()
        {
            try
            {
                if (Port != null)
                {
                   if(Port.IsOpen)
                        Port.Close();
                    Port.Dispose();
                }
                Port = null;
            }
            catch (Exception ex)
            {
                Log.Trace("Error shutting down barcode scanner: " + ex.Message);
            }
        }

        public int GetIndex(string workcellProcessName, string plateProcessName)
        {
            string text = workcellProcessName + "." + plateProcessName;
            if (!BarcodeSimulationIndexes.Keys.Contains(text))
            {
                BarcodeSimulationIndexes.Add(text, 0);
            }
            return BarcodeSimulationIndexes[text];
        }

        public void SetIndex(string workcellProcessName, string plateProcessName, int index)
        {
            string text = workcellProcessName + "." + plateProcessName;
            if (!BarcodeSimulationIndexes.Keys.Contains(text))
            {
                BarcodeSimulationIndexes.Add(text, 0);
            }
            BarcodeSimulationIndexes[text] = index;
        }

        private byte[] StringToBytes(string s)
        {
            string[] str = s.Split(' ');
            int n = str.Length;

            byte[] cmdBytes = null;
            int p = 0;


            for (int k = 0; k < n; k++)
            {
                int sLen = str[k].Length;
                int bytesLen = sLen / 2;
                int position = 0;
                byte[] bytes = new byte[bytesLen];
                for (int i = 0; i < bytesLen; i++)
                {
                    string abyte = str[k].Substring(position, 2);
                    bytes[i] = Convert.ToByte(abyte, 16);
                    position += 2;
                }

                if (position >= 2)
                {
                    byte[] cmdBytes2 = new byte[p + bytesLen];
                    if (cmdBytes != null)
                    {
                        Array.Copy(cmdBytes, 0, cmdBytes2, 0, p);
                    }
                    Array.Copy(bytes, 0, cmdBytes2, p, bytesLen);
                    cmdBytes = cmdBytes2;
                    p += bytesLen;
                }
            }

            return cmdBytes;
        }
    }
}
