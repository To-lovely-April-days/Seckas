
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using BioFoundry.LiquidHandler.Processes;
using BioFoundry.LiquidHandler.Sequences;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Beckman.BiomekISeries.Driver.Processes
{
  public class BiomekStageInputProcess : InstrumentProcess
  {
    public BiomekStageInputProcess()
    {
      ((Process) this).Name = "Stage";
      ((Process) this).ImageSource = "pack://application:,,,/BioSero.PlateNest.Driver;component/Images/platenestIcon.png";
      this.Category = (ProcessCategory) 0;
      ObservableCollection<ProcessExecutionStrategy> observableCollection = new ObservableCollection<ProcessExecutionStrategy>();
      observableCollection.Add(new ProcessExecutionStrategy()
      {
        Name = "Default",
        Description = "Stages a plate on this nest.",
        Parameters = new Parameters()
        {
          Variables = new ObservableCollection<VariableBase>()
        }
      });
      this.Strategies = observableCollection;
    }

    public override void OnBeginProgramUpdate(Program program)
    {
      if (!((IEnumerable<VariableBase>) program.Variables).Any<VariableBase>((Func<VariableBase, bool>) (v => v.Name == "Plate On " + this.InstrumentInstanceName + " Stage")))
        program.Variables.Add((VariableBase) new StringVariable("Plate On " + this.InstrumentInstanceName + " Stage"));
      string procedureName = this.InstrumentInstanceName + "." + ((Process) this).Name + ".Start";
      if (!((IEnumerable<Procedure>) program.Procedures).Any<Procedure>((Func<Procedure, bool>) (p => p.Title == procedureName)))
        ((Process) this).CreateProcedure(procedureName);
      procedureName = "Put Plate On " + this.InstrumentInstanceName + " Stage Nest";
      if (!((IEnumerable<Procedure>) program.Procedures).Any<Procedure>((Func<Procedure, bool>) (p => p.Title == procedureName)))
        ((Process) this).CreateProcedure(procedureName);
      procedureName = "Get Plate From " + this.InstrumentInstanceName + " Stage Nest";
      if (((IEnumerable<Procedure>) program.Procedures).Any<Procedure>((Func<Procedure, bool>) (p => p.Title == procedureName)))
        return;
      ((Process) this).CreateProcedure(procedureName);
    }

    public override string GetGrabPlateProcedureName() => "Get Plate From " + this.InstrumentInstanceName + " Stage Nest";

    public override string GetPutPlateProcedureName() => "Put Plate On " + this.InstrumentInstanceName + " Stage Nest";

    public override string GetNestVariableName() => "Plate On " + this.InstrumentInstanceName + " Stage";

    protected override ProcessStatus GetStatusInternal()
    {
      string str = ((Process) this).ProgramManager.CurrentProgram.Parameters.GetValue<string>(((Process) this).GetNestVariableName());
      if (!string.IsNullOrWhiteSpace(str))
      {
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 2, "Plate on nest: " + str);
        return (ProcessStatus) 2;
      }
      if (!string.IsNullOrEmpty(((Process) this).SkipEvaluationVariable))
      {
        VariableBase variableBase = ((IEnumerable<VariableBase>) ((Process) this).ProgramManager.CurrentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>) (v => v.Name == ((Process) this).SkipEvaluationVariable));
        if (variableBase == null)
          throw new InvalidOperationException("Skip Evaluation Variable named " + ((Process) this).SkipEvaluationVariable + " not found.");
        if (string.IsNullOrEmpty(variableBase.BaseValue) && string.IsNullOrEmpty(((Process) this).SkipEvaluationValue))
          return (ProcessStatus) 0;
        if (((Process) this).SkipEvaluationValue.ToLower() == variableBase.BaseValue.ToLower())
          return (ProcessStatus) 0;
      }
      try
      {
        Process parent = ((Process) this).Parent;
        int num = parent.SubProcesses.IndexOf((Process) this);
        SequenceProcess subProcess = parent.SubProcesses[num + 1] as SequenceProcess;
        Sequence sequence = (this.Instrument as SequenceBasedLiquidHandlerInstrument).SequenceManager.GetSequence(Variable.ReplaceVariablesInText(((IEnumerable<VariableBase>) ((InstrumentProcess) subProcess).SelectedStrategy.Parameters.Variables).First<VariableBase>().BaseValue, (IEnumerable<VariableBase>) ((Process) this).ProgramManager.CurrentProgram.Variables));
        int currentStep = sequence.CurrentStep;
        bool flag = false;
        for (int index = currentStep - 1; index < sequence.Steps.Count; ++index)
        {
          SequenceStep step = sequence.Steps[index];
          switch (step)
          {
            case AddPlateStep _:
              AddPlateStep addPlateStep = step as AddPlateStep;
              if (addPlateStep.TriggeringPlateProcess == parent.Name && addPlateStep.TriggeringInstrumentProcess == ((Process) subProcess).Name && addPlateStep.ShouldExecute())
              {
                flag = true;
                goto label_16;
              }
              else
                goto label_16;
            case RemovePlateStep _:
              goto label_16;
            default:
              continue;
          }
        }
label_16:
        if (flag)
        {
          ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 0, "Next sequence step for this process is load");
          return (ProcessStatus) 0;
        }
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Next load step in sequence is not for this process");
        return (ProcessStatus) 1;
      }
      catch (Exception ex)
      {
        Log.LogException(ex, "BiomekStageInputProcess GetStatusInternal");
        ((Process) this).ProcessStatusRecordManager.AddOrSetStatus((Process) this, (ProcessStatus) 1, "Process not designed for this configuration.");
        return (ProcessStatus) 1;
      }
    }
  }
}
