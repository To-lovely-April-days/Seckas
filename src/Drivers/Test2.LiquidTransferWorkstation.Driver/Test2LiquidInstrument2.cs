using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using BioFoundry.LiquidHandler.Deck;
using BioFoundry.LiquidHandler.Processes;
using BioFoundry.LiquidHandler.Sequences;
using BioHandlerControl;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;

namespace Test2.LiquidTransferWorkstation.Driver
{

    [Export(typeof(Instrument))]
    public class Test2LiquidInstrument : SequenceBasedLiquidHandlerInstrument
    {
        public const string IconImageUri = "pack://application:,,,/Test2.LiquidTransferWorkstation.Driver;component/Images/Icon.png";
        public const string i5ImageUri = "pack://application:,,,/Test2.LiquidTransferWorkstation.Driver;component/Images/i5Deck.png";
        public const string i7ImageUri = "pack://application:,,,/Test2.LiquidTransferWorkstation.Driver;component/Images/i7Deck.png";


        public Test2LiquidInstrument()
        {
            this.Name = "Nemo";
            this.Manufacturer = "BioHandler";
            this.ImageLocation = IconImageUri;
            this.TopDownImage = IconImageUri;
            //((Instrument) this).MinimumSupportedGreenButtonGoVersion = "4.0";
            this.Category = InstrumentCategory.Liquid_Handling;
            this.HeithInMillimeters = 810.0;
            this.WidthInMillimeters = 1120.0;

            #region 设置i5 i7

            ObservableCollection<VariableBase> variables = ((Instrument)this).Parameters.Variables;
            //StringVariable stringVariable = new StringVariable("Restart Remote Client", "D:\\Remote Client\\Restart\\RestartRemoteClient.exe");
            //((VariableBase)stringVariable).HelpText = "The path and file name of the remote restart client.";
            //variables.Add((VariableBase)stringVariable);

            List<DeckLayout> defaultI5DeckLayouts = this.DefaultDeckLayouts;
            DeckLayout deckLayout1 = new DeckLayout();
            deckLayout1.Name = "i5";
            deckLayout1.DeckImageUri = i5ImageUri;
            deckLayout1.HeightInMM = 810.0;
            deckLayout1.WidthInMM = 1120.0;
            deckLayout1.NestWidth = 66.0;
            deckLayout1.NestHeight = 46.0;


            ObservableCollection<Nest> i5NestCollection = new ObservableCollection<Nest>();
            i5NestCollection.Add(new Nest()
            {
                Name = "Position 1",
                X = 58.0,
                Y = 80.0,
                Height = 46.0,
                Width = 66.0
            });
            i5NestCollection.Add(new Nest()
            {
                Name = "Position 2",
                X = 58.0,
                Y = 135.0,
                Height = 46.0,
                Width = 66.0
            });
            i5NestCollection.Add(new Nest()
            {
                Name = "Position 3",
                X = 58.0,
                Y = 190.0,
                Height = 46.0,
                Width = 66.0
            });
            i5NestCollection.Add(new Nest()
            {
                Name = "Position 4",
                X = 58.0,
                Y = 245.0,
                Height = 46.0,
                Width = 66.0
            });
            i5NestCollection.Add(new Nest()
            {
                Name = "Position 5",
                X = 58.0,
                Y = 300.0,
                Height = 46.0,
                Width = 66.0
            });
            deckLayout1.Nests = i5NestCollection;
            defaultI5DeckLayouts.Add(deckLayout1);


            List<DeckLayout> defaultI7DeckLayouts = this.DefaultDeckLayouts;
            DeckLayout deckLayout2 = new DeckLayout();
            deckLayout2.Name = "i7";
            deckLayout2.DeckImageUri = i7ImageUri;
            deckLayout2.HeightInMM = 830.0;
            deckLayout2.WidthInMM = 1720.0;
            deckLayout2.NestWidth = 66.0;
            deckLayout2.NestHeight = 46.0;
            ObservableCollection<Nest> i7NestCollection = new ObservableCollection<Nest>();
            i7NestCollection.Add(new Nest()
            {
                Name = "Position 1",
                X = 58.0,
                Y = 80.0,
                Height = 46.0,
                Width = 66.0
            });
            i7NestCollection.Add(new Nest()
            {
                Name = "Position 2",
                X = 58.0,
                Y = 135.0,
                Height = 46.0,
                Width = 66.0
            });
            i7NestCollection.Add(new Nest()
            {
                Name = "Position 3",
                X = 58.0,
                Y = 190.0,
                Height = 46.0,
                Width = 66.0
            });
            i7NestCollection.Add(new Nest()
            {
                Name = "Position 4",
                X = 58.0,
                Y = 245.0,
                Height = 46.0,
                Width = 66.0
            });
            i7NestCollection.Add(new Nest()
            {
                Name = "Position 5",
                X = 58.0,
                Y = 300.0,
                Height = 46.0,
                Width = 66.0
            });
            deckLayout2.Nests = i7NestCollection;
            defaultI7DeckLayouts.Add(deckLayout2);

            #endregion

            this.Documentation = new InstrumentDocumentation()
            {
                Connection = "The " + this.Name + " must be connected to the computer running BioFoundry (or the  Remote Client) via an ethernet cable.",
                Installation = "Copy the driver files into the 'D:\\Drivers\\' folder on the integration computer.  Omit the '(x86)' on 32-bit operating systems.  If the file was downloaded from the Internet, it may be necessary to unblock the file.  First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or check the 'Unblock' button if it exists.",
                Introduction = "The " + this.Manufacturer + " " + this.Name + " driver provides an interface to the " + this.Manufacturer + " " + this.Name + " for BioFoundry.",
                RequiredHardware = this.Manufacturer + " " + this.Name + " and an eethernet cable.",
                Supporting3rdPartySoftware = "None."
            };


            //process
            ObservableCollection<InstrumentProcess> processCollection = new ObservableCollection<InstrumentProcess>();
            //1.SequenceProcess
            SequenceProcess sequenceProcess = new SequenceProcess();
            sequenceProcess.Instrument = this;
            sequenceProcess.ImageSource = ((Instrument)this).ImageLocation;

            //OccpiedProcess process = new OccpiedProcess();
            //process.Instrument = this;
            //process.ImageSource = ((Instrument)this).ImageLocation;

            //processCollection.Add((InstrumentProcess)process);
            processCollection.Add((InstrumentProcess)sequenceProcess);

            this.Processes = processCollection;

            //command--
            List<InstrumentCommand> instrumentCommandList = new List<InstrumentCommand>();

            var occpiedCmd = new InstrumentCommand
            {
                Name = "Occpied",
                HelpText = "No Function ,just Occpied.",

                Action = delegate (Parameters p)
                {
                    return Parameters.Empty();
                }
            };

            instrumentCommandList.Add(occpiedCmd);

            instrumentCommandList.Add(this.GetMoveParametersCommand());

            ///在driver里面重写了
            instrumentCommandList.Add(this.GetLoadProtocolCommand());

            instrumentCommandList.Add(this.GetRunProtocolCommand());
            instrumentCommandList.Add(this.GetLoadAndRunProtocolCommand());
            ///linquid特殊定义-非driver

            instrumentCommandList.Add(this.GetRunSequenceActivitiesCommand());

            //公用的linquid，从当前整个内存获取变量
            instrumentCommandList.Add(this.GetSetVariablesCommand());
            instrumentCommandList.Add(this.GetGetVariablesCommand());


            ((Instrument)this).Commands = (IEnumerable<InstrumentCommand>)instrumentCommandList;
        }


        public override void Initialize()
        {
            base.Initialize();
            if (this.Driver == null)
                this.Driver = (ISequenceDriver)new Test2LiquidDriver2((Action<string>)(t => ((Instrument)this).TraceLog(t)));
            this.TraceLog("Initialize Started...");
            if (this.Parameters.Variables.Any<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Workspace")))
                ((Instrument)this).Parameters.GetValue<string>("Workspace");
            (this.Driver as Test2LiquidDriver2).Connect().WaitAsync();
        }

        public override void Shutdown()
        {
            this.TraceLog("Shutdown Started...");
            //(this.Driver as TestLiquidDriver).Disconnect((this).Parameters.GetOrDefault<string>("Restart Remote Client", string.Empty));
            (this.Driver as Test2LiquidDriver2).ShutDown();
        }

        public override void InitializeAdditionalStepTypes()
        {
            base.InitializeAdditionalStepTypes();
            //特定增加1个步骤------我们的移动液体 不需要 做Move工作、整个cts交给他们执行。
            //this.SequenceManager.AddToListOfStepTypes((SequenceStep)new MoveProtocolStep());
        }


        public override bool StopIsRequested
        {
            get => base.StopIsRequested;
            set
            {
                base.StopIsRequested = value;
                if (!value || this.Driver == null)
                    return;
                this.Driver.Stop();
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

    }
}
