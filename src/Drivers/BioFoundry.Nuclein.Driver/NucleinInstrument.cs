using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using BioFoundry.LiquidHandler.Deck;
using BioFoundry.LiquidHandler.Processes;
using BioFoundry.LiquidHandler.Sequences;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq; 

namespace BioFoundry.Nuclein.Driver
{
    [Export(typeof(Instrument))]
    public class NucleinInstrument : SequenceBasedLiquidHandlerInstrument
    {
        public const string IconUri = "pack://application:,,,/BioFoundry.Nuclein.Driver;component/Images/Icon.png";
        public const string ImageUri = "pack://application:,,,/BioFoundry.Nuclein.Driver;component/Images/deck.png";
        public const string FrontImageUri = "pack://application:,,,/BioFoundry.Nuclein.Driver;component/Images/Front.png";

        public override bool StopIsRequested
        {
            get
            {
                return base.StopIsRequested;
            }
            set
            {
                base.StopIsRequested = value;
                if (value &&  Driver != null)
                {
                     Driver.Stop();
                }
            }
        }
  
        public override bool PauseHasBeenRequested
        {
            get => base.PauseHasBeenRequested;
            set
            {
                if (base.PauseHasBeenRequested == value || this.Driver == null)
                    return;

                base.PauseHasBeenRequested = value;
                this.Driver.Pause(value);
            }
        }

        public NucleinInstrument()
        {
            base.Name = "Volador96";
            base.Manufacturer = "BioHanlder";
            base.ImageLocation = IconUri;
            base.TopDownImage = FrontImageUri;
            base.Category = InstrumentCategory.Liquid_Handling;
            base.HeithInMillimeters = 810.0;
            base.WidthInMillimeters = 1120.0;
            //base.Parameters.Variables.Add(new StringVariable("Restart Remote Client", "C:\\Program Files (x86)\\BioFoundry\\BioFoundry Remote Client\\Restart\\RestartRemoteClient.exe")
            //{
            //    HelpText = "The path and file name of the remote restart client."
            //});
            base.Parameters.Variables.Add(new StringVariable("IP", "192.168.1.115") );
            base.Parameters.Variables.Add(new NumberVariable("Port", true, 0, 10000, 888) ) ;

            DefaultDeckLayouts.Add(new DeckLayout
            {
                Name = "i8",
                DeckImageUri = ImageUri,
                HeightInMM = 810.0,
                WidthInMM = 1120.0,
                NestWidth = 66.0,
                NestHeight = 46.0,
                Nests = new ObservableCollection<Nest>
                {
                    new Nest
                    {
                        Name = "Position 1",
                        X = 41,
                        Y = 108,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 2",
                        X = 58.0,
                        Y = 45.0,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 3",
                        X = 130.0,
                        Y = 12.0,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 4",
                        X = 198.0,
                        Y = 47.0,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 5",
                        X = 222d,
                        Y = 103d,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 6",
                        X = 201d,
                        Y = 161d,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 7",
                        X = 133d,
                        Y = 188d,
                        Height = 46.0,
                        Width = 66.0
                    },
                    new Nest
                    {
                        Name = "Position 8",
                        X = 60d,
                        Y = 166d,
                        Height = 46.0,
                        Width = 66.0
                    }
                }
            });
         
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The " + base.Name + " must be connected to the computer running BioFoundry (or the BioFoundry Remote Client) via an ethernet cable.",
                //  Installation = "Copy the driver files into the 'C:\\Program Files (x86)\\BioFoundry\\Drivers\\' folder on the integration computer.  Omit the '(x86)' on 32-bit operating systems.  If the file was downloaded from the Internet, it may be necessary to unblock the file.  First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or check the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for BioFoundry.",
                RequiredHardware = base.Manufacturer + " " + base.Name + " and an ethernet cable.",
                Supporting3rdPartySoftware = "None."
            };
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new SequenceProcess
                {
                    Instrument = this,
                    ImageSource = IconUri
                }
            };
            Commands = new List<InstrumentCommand>
            {
                GetMoveParametersCommand(),
                GetRunSequenceActivitiesCommand(),
                GetLoadProtocolCommand(),
                GetRunProtocolCommand(), 
                GetLoadAndRunProtocolCommand(),
                GetSetVariablesCommand(),
                GetGetVariablesCommand()
            };
        }

        public override void Initialize()
        {
            base.Initialize();
            if (base.Driver == null)
            {
                base.Driver = new NucleinDriver(delegate (string t)
                {
                    TraceLog(t);
                });
            }
            TraceLog("Initialize Started...");
            string empty = string.Empty;
            if (Parameters.Variables.Any((VariableBase v) => v.Name == "Workspace"))
            {
                Parameters.GetValue<string>("Workspace");
            }
            string ip = base.Parameters.GetValue<string>("IP");
            int  port = base.Parameters.GetValue<int>("Port");
            (Driver as NucleinDriver).Connect(ip,port);
        }

        public override void Shutdown()
        {
            if(Driver !=null)
            {
                TraceLog("Shutdown Started...");
                //   string orDefault = base.Parameters.GetOrDefault("Restart Remote Client", string.Empty);
                (Driver as NucleinDriver).ShutDown();
                TraceLog("Shutdown Finished");
            }
         
        }

        public override void InitializeAdditionalStepTypes()
        {
            base.InitializeAdditionalStepTypes();
         //   base.SequenceManager.AddToListOfStepTypes(new BiomekMoveProtocolStep());
        }

        public override InstrumentCommand GetMoveParametersCommand()
        {
            InstrumentCommand parametersCommand1 = new InstrumentCommand();
            ((Command)parametersCommand1).Name = "Get Move Parameters";
            parametersCommand1.AlwaysRunLocal = true;
            parametersCommand1.HelpText = "Used by the Run Sequence process to determine the next movement in a sequence and output the data required to execute it";
            ((Command)parametersCommand1).ImageLocation = this.ImageLocation;
            Parameters parameters1 = new Parameters();
            ObservableCollection<VariableBase> observableCollection1 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable1 = new StringVariable("Sequence Name");
            ((VariableBase)stringVariable1).HelpText = "The name of the liquid handler Sequence defined in the sequence editor that is being run";
            observableCollection1.Add((VariableBase)stringVariable1);
            parameters1.Variables = observableCollection1;
            ((Command)parametersCommand1).InputParameters = parameters1;
            //Arm Sequence
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable2 = new StringVariable("Arm Sequence");
            ((VariableBase)stringVariable2).HelpText = "The name of the arm sequence defined in the Teach Pendant that the arm should execute in order to move the appropriate plate";
            observableCollection2.Add((VariableBase)stringVariable2);
            //Nest Variable Name
            StringVariable stringVariable3 = new StringVariable("Nest Variable Name");
            ((VariableBase)stringVariable3).HelpText = "Identifies which 'Plate On' variable the barcode will be put into or pulled from";
            observableCollection2.Add((VariableBase)stringVariable3);
            parameters2.Variables = observableCollection2;
            ((Command)parametersCommand1).OutputParameters = parameters2;
            ((Command)parametersCommand1).IsSimulatable = false;
            parametersCommand1.Action = (Func<Parameters, Parameters>)(p =>
            {
                string str = this.CheckForCompatibilityWithAnySequence(p.GetValue<string>("Sequence Name"));
                this.SequenceManager.GetSequence(str);
                //获取到第一个movestep--一般是loadplate
                MoveStep moveStep = this.SequenceManager.GetMoveStep(str);
                //拿对应的机械臂的postion 对应的location
                string sequenceFromSetPosition = moveStep.GetArmSequenceFromSetPosition();
                string nestVariableName = moveStep.GetNestVariableName();

                Rot(sequenceFromSetPosition);

                this.SequenceManager.IncrementSequence(str);
                Parameters parametersCommand2 = new Parameters();
                ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
                StringVariable stringVariable4 = new StringVariable("Arm Sequence");
                ((VariableBase)stringVariable4).BaseValue = sequenceFromSetPosition;
                observableCollection3.Add((VariableBase)stringVariable4);
                StringVariable stringVariable5 = new StringVariable("Nest Variable Name");
                ((VariableBase)stringVariable5).BaseValue = nestVariableName;
                observableCollection3.Add((VariableBase)stringVariable5);
                parametersCommand2.Variables = observableCollection3;
                return parametersCommand2;
            });
            return parametersCommand1;
        }

        private void Rot(string str)
        {
            if (IsNotSimulated == false) return;

            string msg;

            var lastChar = str.Last().ToString();
            bool res = int.TryParse(lastChar, out int nestIndex);
            if (res == false)
            {
                msg = $"机器人准备放耗材至核酸提取仪时，从字符串{str}中解析槽位失败";
                this.TraceLog(msg);
                throw new InstrumentException(msg);
            }

            if (Driver == null)
            {
                Initialize();
            }
            var dr = Driver as NucleinDriver;

            dr.LoadProtocol("Model", 0.1);
            dr.RotationNest(nestIndex);
        }

    }

}
