

using Beckman.BiomekISeries.Driver.Processes;
using Beckman.BiomekISeries.Driver.Steps;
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
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;

namespace Beckman.BiomekISeries.Driver
{
  [Export(typeof (Instrument))]
  public class BiomekInstrument : SequenceBasedLiquidHandlerInstrument
  {
    public const string IconImageUri = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/Icon.png";
    public const string TopDownImageUri = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/i5Deck.png";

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

    public virtual bool PauseHasBeenRequested
    {
      get => ((Instrument) this).PauseHasBeenRequested;
      set
      {
        ((Instrument) this).PauseHasBeenRequested = value;
        if (this.Driver == null)
          return;
        (this.Driver as BiomekDriver).Pause(value);
      }
    }

    public BiomekInstrument()
    {
      ((Instrument) this).Name = "Biomek";
      ((Instrument) this).Manufacturer = "Beckman";
      ((Instrument) this).ImageLocation = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/Icon.png";
      ((Instrument) this).TopDownImage = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/i5Deck.png";
      //((Instrument) this).MinimumSupportedGreenButtonGoVersion = "4.0";
      ((Instrument) this).Category = (InstrumentCategory) 3;
      ((WorkcellItem) this).HeithInMillimeters = 810.0;
      ((WorkcellItem) this).WidthInMillimeters = 1120.0;
      ObservableCollection<VariableBase> variables = ((Instrument) this).Parameters.Variables;
      StringVariable stringVariable = new StringVariable("Restart Remote Client", "C:\\Program Files (x86)\\Green Button Go\\Green Button Go Remote Client\\Restart\\RestartRemoteClient.exe");
      ((VariableBase) stringVariable).HelpText = "The path and file name of the remote restart client.";
      variables.Add((VariableBase) stringVariable);
      List<DeckLayout> defaultDeckLayouts1 = this.DefaultDeckLayouts;
      DeckLayout deckLayout1 = new DeckLayout();
      deckLayout1.Name = "i5";
      deckLayout1.DeckImageUri = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/i5Deck.png";
      deckLayout1.HeightInMM = 810.0;
      deckLayout1.WidthInMM = 1120.0;
      deckLayout1.NestWidth = 66.0;
      deckLayout1.NestHeight = 46.0;
      ObservableCollection<Nest> observableCollection1 = new ObservableCollection<Nest>();
      observableCollection1.Add(new Nest()
      {
        Name = "Position 1",
        X = 58.0,
        Y = 80.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection1.Add(new Nest()
      {
        Name = "Position 2",
        X = 58.0,
        Y = 135.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection1.Add(new Nest()
      {
        Name = "Position 3",
        X = 58.0,
        Y = 190.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection1.Add(new Nest()
      {
        Name = "Position 4",
        X = 58.0,
        Y = 245.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection1.Add(new Nest()
      {
        Name = "Position 5",
        X = 58.0,
        Y = 300.0,
        Height = 46.0,
        Width = 66.0
      });
      deckLayout1.Nests = observableCollection1;
      defaultDeckLayouts1.Add(deckLayout1);
      List<DeckLayout> defaultDeckLayouts2 = this.DefaultDeckLayouts;
      DeckLayout deckLayout2 = new DeckLayout();
      deckLayout2.Name = "i7";
      deckLayout2.DeckImageUri = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/i7Deck.png";
      deckLayout2.HeightInMM = 830.0;
      deckLayout2.WidthInMM = 1720.0;
      deckLayout2.NestWidth = 66.0;
      deckLayout2.NestHeight = 46.0;
      ObservableCollection<Nest> observableCollection2 = new ObservableCollection<Nest>();
      observableCollection2.Add(new Nest()
      {
        Name = "Position 1",
        X = 58.0,
        Y = 80.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection2.Add(new Nest()
      {
        Name = "Position 2",
        X = 58.0,
        Y = 135.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection2.Add(new Nest()
      {
        Name = "Position 3",
        X = 58.0,
        Y = 190.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection2.Add(new Nest()
      {
        Name = "Position 4",
        X = 58.0,
        Y = 245.0,
        Height = 46.0,
        Width = 66.0
      });
      observableCollection2.Add(new Nest()
      {
        Name = "Position 5",
        X = 58.0,
        Y = 300.0,
        Height = 46.0,
        Width = 66.0
      });
      deckLayout2.Nests = observableCollection2;
      defaultDeckLayouts2.Add(deckLayout2);
      ((Instrument) this).Documentation = new InstrumentDocumentation()
      {
        Connection = "The " + ((Instrument) this).Name + " must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via an ethernet cable.",
        Installation = "Copy the driver files into the 'C:\\Program Files (x86)\\Green Button Go\\Drivers\\' folder on the integration computer.  Omit the '(x86)' on 32-bit operating systems.  If the file was downloaded from the Internet, it may be necessary to unblock the file.  First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or check the 'Unblock' button if it exists.",
        Introduction = "The " + ((Instrument) this).Manufacturer + " " + ((Instrument) this).Name + " driver provides an interface to the " + ((Instrument) this).Manufacturer + " " + ((Instrument) this).Name + " for Green Button Go.",
        RequiredHardware = ((Instrument) this).Manufacturer + " " + ((Instrument) this).Name + " and an eethernet cable.",
        Supporting3rdPartySoftware = "None."
      };
      ObservableCollection<InstrumentProcess> observableCollection3 = new ObservableCollection<InstrumentProcess>();
      SequenceProcess sequenceProcess = new SequenceProcess();
      ((InstrumentProcess) sequenceProcess).Instrument = (Instrument) this;
      ((Process) sequenceProcess).ImageSource = ((Instrument) this).ImageLocation;
      observableCollection3.Add((InstrumentProcess) sequenceProcess);
      BiomekByRequestProcess byRequestProcess = new BiomekByRequestProcess();
      byRequestProcess.Instrument = (Instrument) this;
      ((Process) byRequestProcess).ImageSource = ((Instrument) this).ImageLocation;
      observableCollection3.Add((InstrumentProcess) byRequestProcess);
      BiomekStageInputProcess stageInputProcess = new BiomekStageInputProcess();
      stageInputProcess.Instrument = (Instrument) this;
      ((Process) stageInputProcess).ImageSource = ((Instrument) this).ImageLocation;
      observableCollection3.Add((InstrumentProcess) stageInputProcess);
      ((Instrument) this).Processes = observableCollection3;
      List<InstrumentCommand> instrumentCommandList = new List<InstrumentCommand>();
      instrumentCommandList.Add(this.GetMoveParametersCommand());
      instrumentCommandList.Add(this.GetRunSequenceActivitiesCommand());
      instrumentCommandList.Add(this.GetLoadProtocolCommand());
      instrumentCommandList.Add(this.GetRunProtocolCommand());
      instrumentCommandList.Add(this.GetMoveProtocolCommand());
      instrumentCommandList.Add(this.GetLoadAndRunProtocolCommand());
      instrumentCommandList.Add(this.GetSetVariablesCommand());
      instrumentCommandList.Add(this.GetGetVariablesCommand());
      ((Instrument) this).Commands = (IEnumerable<InstrumentCommand>) instrumentCommandList;
    }

    public override void Initialize()
    {
      base.Initialize();
      if (this.Driver == null)
        this.Driver = (ISequenceDriver) new BiomekDriver((Action<string>) (t => ((Instrument) this).TraceLog(t)));
      ((Instrument) this).TraceLog("Initialize Started...");
      string empty = string.Empty;
      if (((IEnumerable<VariableBase>) ((Instrument) this).Parameters.Variables).Any<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Workspace")))
        ((Instrument) this).Parameters.GetValue<string>("Workspace");
      (this.Driver as BiomekDriver).Connect(empty);
    }

    public override void Shutdown()
    {
      ((Instrument) this).TraceLog("Shutdown Started...");
      (this.Driver as BiomekDriver).Disconnect(((Instrument) this).Parameters.GetOrDefault<string>("Restart Remote Client", string.Empty));
    }

    public override void InitializeAdditionalStepTypes()
    {
      base.InitializeAdditionalStepTypes();
      this.SequenceManager.AddToListOfStepTypes((SequenceStep) new BiomekMoveProtocolStep());
    }

    public virtual InstrumentCommand GetMoveProtocolCommand()
    {
      InstrumentCommand moveProtocolCommand = new InstrumentCommand();
      ((Command) moveProtocolCommand).Name = "Move Protocol";
      moveProtocolCommand.HelpText = "Loads and runs a custom “MOVE” Biomek method to move labware between source and destination locations";
      moveProtocolCommand.InstrumentInstanceName = ((Instrument) this).InstanceName;
      ((Command) moveProtocolCommand).ImageLocation = ((Instrument) this).ImageLocation;
      Parameters parameters = new Parameters();
      ObservableCollection<VariableBase> observableCollection = new ObservableCollection<VariableBase>();
      StringVariable stringVariable1 = new StringVariable("Starting Nest");
      ((VariableBase) stringVariable1).HelpText = "Name of the source nest defined in the Biomek Instrument layout";
      observableCollection.Add((VariableBase) stringVariable1);
      StringVariable stringVariable2 = new StringVariable("Ending Nest");
      ((VariableBase) stringVariable2).HelpText = "Name of the destination nest defined in the Biomek Instrument layout";
      observableCollection.Add((VariableBase) stringVariable2);
      NumberVariable numberVariable = new NumberVariable("Timeout (min)", false, 0.0, double.MaxValue, 5.0);
      ((VariableBase) numberVariable).HelpText = "Timeout in minutes to wait for the move completion. Default is set to 3 minutes";
      observableCollection.Add((VariableBase) numberVariable);
      parameters.Variables = observableCollection;
      ((Command) moveProtocolCommand).InputParameters = parameters;
      moveProtocolCommand.Action = (Func<Parameters, Parameters>) (p =>
      {
        string startingNest = p.GetValue<string>("Starting Nest");
        string endingNest = p.GetValue<string>("Ending Nest");
        (this.Driver as BiomekDriver).MoveProtocol(p.GetValue<double>("Timeout (min)"), startingNest, endingNest);
        return Parameters.Empty();
      });
      moveProtocolCommand.ContinueAction = (Func<Parameters, Parameters>) (p =>
      {
        this.Driver.ContinueOnProtocolError(p.GetValue<double>("Timeout (min)"));
        return Parameters.Empty();
      });
      return moveProtocolCommand;
    }
  }
}
