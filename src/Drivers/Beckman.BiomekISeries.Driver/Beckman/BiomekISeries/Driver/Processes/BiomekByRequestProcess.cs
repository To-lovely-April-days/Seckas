
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace Beckman.BiomekISeries.Driver.Processes
{
  public class BiomekByRequestProcess : InstrumentProcess
  {
    public BiomekByRequestProcess()
    {
      ((Process) this).Name = "By Request";
      ((Process) this).ImageSource = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/Icon.png";
      ObservableCollection<ProcessExecutionStrategy> observableCollection1 = new ObservableCollection<ProcessExecutionStrategy>();
      ProcessExecutionStrategy executionStrategy1 = new ProcessExecutionStrategy();
      executionStrategy1.Name = "File Monitor";
      executionStrategy1.Description = "Monitors a file for labware load and remove requests from the liquid handler. If the file contains 'load', GBG will load a plate and overwrite the file with 'loaded'.  If the file says 'remove', GBG will remove a plate and overwrite the file with 'removed'.  If the file is empty or contains any other text, GBG will wait.";
      Parameters parameters1 = new Parameters();
      ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
      StringVariable stringVariable1 = new StringVariable("Biomek.Status File");
      ((VariableBase) stringVariable1).HelpText = "The file to monitor for load and remove requests.";
      stringVariable1.IsFile = true;
      observableCollection2.Add((VariableBase) stringVariable1);
      StringVariable stringVariable2 = new StringVariable("Biomek.Nest", "Position 1");
      ((VariableBase) stringVariable2).HelpText = "The nest to load and unload from.";
      observableCollection2.Add((VariableBase) stringVariable2);
      parameters1.Variables = observableCollection2;
      executionStrategy1.Parameters = parameters1;
      observableCollection1.Add(executionStrategy1);
      ProcessExecutionStrategy executionStrategy2 = new ProcessExecutionStrategy();
      executionStrategy2.Name = "Variable Monitor";
      executionStrategy2.Description = "Monitors a file for labware load and remove requests from the liquid handler. If the file contains 'load', GBG will load a plate and overwrite the file with 'loaded'.  If the file says 'remove', GBG will remove a plate and overwrite the file with 'removed'.  If the file is empty or contains any other text, GBG will wait.";
      Parameters parameters2 = new Parameters();
      ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
      StringVariable stringVariable3 = new StringVariable("Biomek.Status Variable");
      ((VariableBase) stringVariable3).HelpText = "The Biomek variable to monitor for load and remove requests.";
      observableCollection3.Add((VariableBase) stringVariable3);
      StringVariable stringVariable4 = new StringVariable("Biomek.Nest", "Position 1");
      ((VariableBase) stringVariable4).HelpText = "The nest to load and unload from.";
      observableCollection3.Add((VariableBase) stringVariable4);
      parameters2.Variables = observableCollection3;
      executionStrategy2.Parameters = parameters2;
      observableCollection1.Add(executionStrategy2);
      this.Strategies = observableCollection1;
    }

    public override void OnBeginProgramUpdate(Program program)
    {
      base.OnBeginProgramUpdate(program);
      string instrumentInstanceName = this.InstrumentInstanceName;
      this.AddStrategyVariablesIfTheyDontExist(program);
      string startProcedureName = this.InstrumentInstanceName + "." + ((Process) this).Name + ".Start";
      if (!((IEnumerable<Procedure>) program.Procedures).Any<Procedure>((Func<Procedure, bool>) (p => p.Title == startProcedureName)))
      {
        Procedure procedure = ((Process) this).CreateProcedure(startProcedureName);
        WriteToFileCommand writeToFileCommand = new WriteToFileCommand();
        ((Command) writeToFileCommand).InputParameters.SetValue<string>("File Name", "{Biomek.Status File}");
        ((Command) writeToFileCommand).InputParameters.SetValue<bool>("Go to Next Line", true);
        ((Command) writeToFileCommand).InputParameters.SetValue<bool>("Overwrite File", true);
        ((Command) writeToFileCommand).InputParameters.SetValue<string>("Text", "loaded");
        BranchingWorkflow branchingWorkflow1 = new BranchingWorkflow();
        branchingWorkflow1.Evaluation = new VariableEvaluation()
        {
          Left = "Strategy",
          LeftType = (Identifier) 1,
          Right = "File Monitor",
          RightType = (Identifier) 0,
          Evaluator = (Evaluator) 0
        };
        branchingWorkflow1.YesBranch.AddToSequence((WorkFlow) new WorkflowCommandHandler()
        {
          Command = (Command) writeToFileCommand
        });
        InstrumentCommand command = this.CreateCommand("Set Variables", new Dictionary<string, string>()
        {
          {
            "Variables and Values",
            "{Biomek.Status Variable}=loaded"
          }
        });
        branchingWorkflow1.NoBranch.AddToSequence((WorkFlow) new WorkflowCommandHandler()
        {
          Command = (Command) command
        });
        BranchingWorkflow branchingWorkflow2 = branchingWorkflow1;
        procedure.AddWorkflow((WorkFlow) branchingWorkflow2);
      }
      this.BuildGetPutProceduresIfTheyDontExist(program);
      string grabProcedureName = ((Process) this).GetGrabPlateProcedureName();
      Procedure procedure1 = ((IEnumerable<Procedure>) program.Procedures).FirstOrDefault<Procedure>((Func<Procedure, bool>) (p => p.Title == grabProcedureName));
      if (procedure1 == null || procedure1.WorkFlow.GetChildren().Any<WorkFlow>((Func<WorkFlow, bool>) (c =>
      {
        if (!(c is BranchingWorkflow))
          return false;
        return (c as BranchingWorkflow).Evaluation.Right == "File Monitor" || (c as BranchingWorkflow).Evaluation.Right == "Variable Monitor";
      })))
        return;
      BranchingWorkflow branchingWorkflow3 = new BranchingWorkflow();
      branchingWorkflow3.Evaluation = new VariableEvaluation()
      {
        Left = "Strategy",
        LeftType = (Identifier) 1,
        Right = "File Monitor",
        RightType = (Identifier) 0,
        Evaluator = (Evaluator) 0
      };
      WriteToFileCommand writeToFileCommand1 = new WriteToFileCommand();
      ((Command) writeToFileCommand1).InputParameters.SetValue<string>("File Name", "{Biomek.Status File}");
      ((Command) writeToFileCommand1).InputParameters.SetValue<bool>("Go to Next Line", true);
      ((Command) writeToFileCommand1).InputParameters.SetValue<bool>("Overwrite File", true);
      ((Command) writeToFileCommand1).InputParameters.SetValue<string>("Text", "removed");
      branchingWorkflow3.YesBranch.AddToSequence((WorkFlow) new WorkflowCommandHandler()
      {
        Command = (Command) writeToFileCommand1
      });
      BranchingWorkflow branchingWorkflow4 = new BranchingWorkflow();
      branchingWorkflow4.Evaluation = new VariableEvaluation()
      {
        Left = "Strategy",
        LeftType = (Identifier) 1,
        Right = "Variable Monitor",
        RightType = (Identifier) 0,
        Evaluator = (Evaluator) 0
      };
      InstrumentCommand command1 = this.CreateCommand("Set Variables", new Dictionary<string, string>()
      {
        {
          "Variables and Values",
          "{Biomek.Status Variable}=removed"
        }
      });
      branchingWorkflow4.YesBranch.AddToSequence((WorkFlow) new WorkflowCommandHandler()
      {
        Command = (Command) command1
      });
      procedure1.AddWorkflow((WorkFlow) branchingWorkflow3);
      procedure1.AddWorkflow((WorkFlow) branchingWorkflow4);
    }

    protected override ProcessStatus GetStatusInternal()
    {
      if (this.Instrument.IsDisabled)
      {
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 7, "Instrument is disabled");
        return (ProcessStatus) 7;
      }
      if (this.Instrument.Status == InstrumentStatus.Error)
      {
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 3, "Instrument in error");
        return (ProcessStatus) 3;
      }
      if (this.SelectedStrategy == null)
      {
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "No strategy selected");
        return (ProcessStatus) 1;
      }
      string nestVariableName = ((Process) this).GetNestVariableName();
      VariableBase variableBase = ((IEnumerable<VariableBase>) ((Process) this).ProgramManager.CurrentProgram.Variables).Where<VariableBase>((Func<VariableBase, bool>) (v => v.Name == nestVariableName)).FirstOrDefault<VariableBase>();
      if (variableBase == null)
        throw new InvalidOperationException(((Process) this).Name + " could not find a variable named " + nestVariableName);
      bool flag = !string.IsNullOrWhiteSpace(variableBase.BaseValue);
      if (this.SelectedStrategy.Name == "File Monitor")
      {
        string path = Variable.ReplaceVariablesInText(this.SelectedStrategy.Parameters.GetValue<string>("Biomek.Status File"), (IEnumerable<VariableBase>) ((Process) this).ProgramManager.CurrentProgram.Variables);
        if (!File.Exists(path))
        {
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "No status file found");
          return (ProcessStatus) 1;
        }
        string lower = File.ReadAllText(path).Trim().ToLower();
        if (string.IsNullOrWhiteSpace(lower))
        {
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status file found but last entry was blank");
          return (ProcessStatus) 1;
        }
        if (lower == "load")
        {
          if (flag)
          {
            ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status file set to 'load' but a plate was already present");
            return (ProcessStatus) 1;
          }
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 0, "Status file set to 'load'");
          return (ProcessStatus) 0;
        }
        if (lower == "remove")
        {
          if (!flag)
          {
            ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status file set to 'remove' but no plate is present");
            return (ProcessStatus) 1;
          }
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 2, "Status file set to 'remove'");
          return (ProcessStatus) 2;
        }
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status file found but content not correct. Expected content is 'load' or 'remove'");
        return (ProcessStatus) 1;
      }
      string lower1 = this.GetStatusVariableValue().ToLower();
      if (string.IsNullOrWhiteSpace(lower1))
      {
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Biomek status variable was blank");
        return (ProcessStatus) 1;
      }
      if (lower1 == "load")
      {
        if (flag)
        {
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status variable set to 'load' but a plate was already present");
          return (ProcessStatus) 1;
        }
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 0, "Status variable set to 'load'");
        return (ProcessStatus) 0;
      }
      if (lower1 == "remove")
      {
        if (!flag)
        {
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status variable set to 'remove' but no plate is present");
          return (ProcessStatus) 1;
        }
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 2, "Status variable set to 'remove'");
        return (ProcessStatus) 2;
      }
      ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Status variable content not correct. Expected content is 'load' or 'remove'");
      return (ProcessStatus) 1;
    }

    public override string GetNestVariableName() => "Plate On " + this.InstrumentInstanceName + " " + this.SelectedStrategy.Parameters.GetValue<string>("Biomek.Nest");

    public override string GetGrabPlateProcedureName() => "Get Plate From " + this.InstrumentInstanceName + " " + this.SelectedStrategy.Parameters.GetValue<string>("Biomek.Nest");

    public override string GetPutPlateProcedureName() => "Put Plate On " + this.InstrumentInstanceName + " " + this.SelectedStrategy.Parameters.GetValue<string>("Biomek.Nest");

    private string GetStatusVariableValue()
    {
      SequenceBasedLiquidHandlerInstrument instrument = this.Instrument as SequenceBasedLiquidHandlerInstrument;
      if (((Instrument) instrument).IsSelectivelySimulated || ((Process) this).ProgramManager.CurrentProgram.IsInSimulationMode || !(instrument.Driver as BiomekDriver).IsMethodLoaded())
        return "";
      if (!((Instrument) instrument).HasBeenInitialized)
        return "";
      try
      {
        InstrumentCommand variablesCommand = instrument.GetGetVariablesCommand();
        ((Command) variablesCommand).InputParameters.SetValue<string>("Variables", Variable.ReplaceVariablesInText(this.SelectedStrategy.Parameters.GetValue<string>("Biomek.Status Variable"), (IEnumerable<VariableBase>) ((Process) this).ProgramManager.CurrentProgram.Variables));
        ((Command) variablesCommand).Execute();
        return ((IEnumerable<string>) ((Command) variablesCommand).OutputParameters.GetValue<string>("Variables and Values").Split('=')).Last<string>().Trim();
      }
      catch (Exception ex)
      {
        return "";
      }
    }

    private void AddStrategyVariablesIfTheyDontExist(Program program)
    {
      foreach (ProcessExecutionStrategy strategy in (Collection<ProcessExecutionStrategy>) this.Strategies)
      {
        foreach (VariableBase variable1 in (Collection<VariableBase>) strategy.Parameters.Variables)
        {
          VariableBase variable = variable1;
          if (!((IEnumerable<VariableBase>) program.Variables).Any<VariableBase>((Func<VariableBase, bool>) (v => v.Name == variable.Name)))
          {
            VariableBase variableBase = variable.Clone();
            if (variableBase is StringVariable)
              (variableBase as StringVariable).ConstrainToOptions = false;
            program.Variables.Add(variableBase);
          }
        }
      }
    }

    private void BuildGetPutProceduresIfTheyDontExist(Program program)
    {
      string putName = ((Process) this).GetPutPlateProcedureName();
      string getName = ((Process) this).GetGrabPlateProcedureName();
      string str = this.InstrumentInstanceName + " " + this.SelectedStrategy.Parameters.GetValue<string>("Biomek.Nest");
      string nestVariableName = ((Process) this).GetNestVariableName();
      IEnumerable<Instrument> source = ((IEnumerable<Instrument>) program.Instruments).Where<Instrument>((Func<Instrument, bool>) (i => i is IRobotInstrument));
      Instrument instrument = source.FirstOrDefault<Instrument>((Func<Instrument, bool>) (r => (r as IRobotInstrument).Robot.Name == this.Instrument.DesignatedRobot));
      if (instrument == null && source.Any<Instrument>())
        instrument = source.FirstOrDefault<Instrument>();
      if (instrument == null)
        return;
      if (!((IEnumerable<Procedure>) program.Procedures).Any<Procedure>((Func<Procedure, bool>) (p => p.Title == putName)))
      {
        Procedure procedure = ((Process) this).CreateProcedure(putName);
        Command newInstance = ((Command) instrument.Commands.First<InstrumentCommand>((Func<InstrumentCommand, bool>) (c => ((Command) c).Name == "Execute Sequence"))).CreateNewInstance();
        newInstance.InputParameters.SetValue<string>("Sequence", "Put Plate On " + str);
        ((IEnumerable<VariableBase>) newInstance.InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Current Labware")).BaseValue = "{Current Labware}";
        newInstance.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
        newInstance.UseProcessTimeForEstimatedDuration = true;
        procedure.AddWorkflow((WorkFlow) new WorkflowCommandHandler()
        {
          Command = newInstance
        });
        RecordPlateMoveCommand plateMoveCommand = new RecordPlateMoveCommand();
        ((IEnumerable<VariableBase>) ((Command) plateMoveCommand).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Source Nest")).BaseValue = "Plate On " + instrument.InstanceName;
        ((IEnumerable<VariableBase>) ((Command) plateMoveCommand).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Destination Nest")).BaseValue = nestVariableName;
        procedure.AddWorkflow((WorkFlow) new WorkflowCommandHandler()
        {
          Command = (Command) plateMoveCommand
        });
      }
      if (((IEnumerable<Procedure>) program.Procedures).Any<Procedure>((Func<Procedure, bool>) (p => p.Title == getName)))
        return;
      Procedure procedure1 = ((Process) this).CreateProcedure(getName);
      Command newInstance1 = ((Command) instrument.Commands.First<InstrumentCommand>((Func<InstrumentCommand, bool>) (c => ((Command) c).Name == "Execute Sequence"))).CreateNewInstance();
      newInstance1.InputParameters.SetValue<string>("Sequence", "Get Plate From " + str);
      ((IEnumerable<VariableBase>) newInstance1.InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Current Labware")).BaseValue = "{Current Labware}";
      newInstance1.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
      newInstance1.UseProcessTimeForEstimatedDuration = true;
      procedure1.AddWorkflow((WorkFlow) new WorkflowCommandHandler()
      {
        Command = newInstance1
      });
      RecordPlateMoveCommand plateMoveCommand1 = new RecordPlateMoveCommand();
      ((IEnumerable<VariableBase>) ((Command) plateMoveCommand1).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Source Nest")).BaseValue = nestVariableName;
      ((IEnumerable<VariableBase>) ((Command) plateMoveCommand1).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Destination Nest")).BaseValue = "Plate On " + instrument.InstanceName;
      procedure1.AddWorkflow((WorkFlow) new WorkflowCommandHandler()
      {
        Command = (Command) plateMoveCommand1
      });
    }
  }
}
