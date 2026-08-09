
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class MoveStep : SequenceStep
    {
        private string PositionPrivate;

        public string Position
        {
            get => this.PositionPrivate;
            set
            {
                if (!(this.PositionPrivate != value))
                    return;
                this.PositionPrivate = value;
                this.OnPropertyChanged(nameof(Position));
                if (this.SequenceManager != null)
                    this.SequenceManager.UpdateGUI();
                if (string.IsNullOrEmpty(this.TriggeringInstrumentProcess) && !string.IsNullOrEmpty(this.TriggeringPlateProcess))
                    this.TriggeringInstrumentProcess = this.InstrumentProcesses.FirstOrDefault<string>();
            }
        }

        public virtual string GetArmSequenceFromSetPosition() => throw new NotImplementedException();

        public virtual string GetNestVariableName() => "Plate On " + this.InstrumentInstanceName + " " + this.Position;

        public virtual string GetNestVariableValue()
        {
            string variableName = this.GetNestVariableName();
            return (((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).Where<VariableBase>((Func<VariableBase, bool>)(v => v.Name == variableName)).FirstOrDefault<VariableBase>() ?? throw new InvalidOperationException("Liquid Handler move step could not find a variable named '" + variableName + "'")).BaseValue;
        }
    }
}
