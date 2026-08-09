
//using BioSero.GreenButtonGo.Variables;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor.Sequence_Correlations
{
  public class IfVariableRule : CorrelationRule
  {
    private string VariablePrivate;
    private string ValuePrivate;

    public string Variable
    {
      get => this.VariablePrivate;
      set
      {
        if (!(this.VariablePrivate != value))
          return;
        this.VariablePrivate = value;
        this.OnPropertyChanged(nameof (Variable));
      }
    }

    public string Value
    {
      get => this.ValuePrivate;
      set
      {
        if (!(this.ValuePrivate != value))
          return;
        this.ValuePrivate = value;
        this.OnPropertyChanged(nameof (Value));
      }
    }

    public bool IsRuleMet()
    {
      VariableBase variableBase = ((IEnumerable<VariableBase>) this.ProgramManager.CurrentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>) (v => v.Name == this.Variable));
      if (variableBase == null)
        throw new InvalidOperationException("Sequence variable rule could not find a variable named '" + this.Variable + "'");
      return variableBase.BaseValue == this.Value;
    }
  }
}
