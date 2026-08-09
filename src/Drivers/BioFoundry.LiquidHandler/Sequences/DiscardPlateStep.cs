
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class DiscardPlateStep : SequenceStep
    {
        private string PositionPrivate;
        private bool RemoveIfPresentPrivate;
        private RuntimeDataManager RuntimeDataManagerPrivate;

        public override string Name => "Register Plate Discarded";

        public override string GenericDescription => "Registers that a plate on the deck has been discarded";

        public override string SpecificDescription => "from " + this.Position;

        public string Position
        {
            get => this.PositionPrivate;
            set
            {
                if (!(this.PositionPrivate != value))
                    return;
                this.PositionPrivate = value;
                if (this.SequenceManager != null)
                    this.SequenceManager.UpdateGUI();
                if (string.IsNullOrEmpty(this.TriggeringInstrumentProcess) && !string.IsNullOrEmpty(this.TriggeringPlateProcess))
                    this.TriggeringInstrumentProcess = this.InstrumentProcesses.FirstOrDefault<string>();
                this.OnPropertyChanged(nameof(Position));
                this.OnPropertyChanged("SpecificDescription");
                this.OnPropertyChanged("DeckView");
            }
        }

        public bool RemoveIfPresent
        {
            get => this.RemoveIfPresentPrivate;
            set
            {
                if (this.RemoveIfPresentPrivate == value)
                    return;
                this.RemoveIfPresentPrivate = value;
                this.OnPropertyChanged(nameof(RemoveIfPresent));
            }
        }

        [XmlIgnore]
        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (this.RuntimeDataManagerPrivate == null)
                    this.RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                return this.RuntimeDataManagerPrivate;
            }
        }

        public virtual string GetNestVariableName() => "Plate On " + this.InstrumentInstanceName + " " + this.Position;

        public override SequenceStep Clone()
        {
            DiscardPlateStep discardPlateStep = new DiscardPlateStep();
            discardPlateStep.Position = this.Position;
            discardPlateStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            discardPlateStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            discardPlateStep.InstrumentInstanceName = this.InstrumentInstanceName;
            discardPlateStep.SequenceManager = this.SequenceManager;
            discardPlateStep.IsConditional = this.IsConditional;
            //discardPlateStep.Evaluation = this.Evaluation.Clone();
            discardPlateStep.HelpText = this.HelpText;
            return (SequenceStep)discardPlateStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            TrashStepPropertiesView2 propertiesView = new TrashStepPropertiesView2();
            propertiesView.DataContext = (object)this;
            return (object)propertiesView;
        }

        public virtual string GetNestVariableValue()
        {
            string variableName = this.GetNestVariableName();
            return (((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).Where<VariableBase>((Func<VariableBase, bool>)(v => v.Name == variableName)).FirstOrDefault<VariableBase>() ?? throw new InvalidOperationException("Liquid Handler move step could not find a variable named '" + variableName + "'")).BaseValue;
        }

        public override bool ShouldExecute()
        {
            if (!this.IsConditional)
                return true;
            if (!this.RemoveIfPresent)
                return ((Evaluation)this.Evaluation).Evaluate(this.ProgramManager.CurrentProgram.Parameters);
            return !string.IsNullOrWhiteSpace(this.GetNestVariableValue());
        }

        public override void UpdateDeckState(DeckState state)
        {
            string position = this.Position;
            string empty = string.Empty;
            state.UpdateValue(position, empty);
        }

        public override void ExecuteStep(
          SequenceManager sequenceManager,
          string sequenceName,
          bool isContinueAfterError,
          bool simulate,
          Program currentProgram,
          SequenceBasedLiquidHandlerInstrument instrument)
        {
            if (isContinueAfterError)
                return;
            string variableNameToClear = "Plate On " + this.InstrumentInstanceName + " " + this.Position;
            VariableBase variableBase = ((IEnumerable<VariableBase>)currentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == variableNameToClear));
            string str1 = variableBase != null ? variableBase.BaseValue : throw new InvalidOperationException(this.Name + " failed. Could not find the nest variable '" + variableNameToClear + "'");
            variableBase.BaseValue = string.Empty;
            string triggeringPlateProcess = this.TriggeringPlateProcess;
            string instrumentProcess = this.TriggeringInstrumentProcess;
            string str2 = ((DatabaseManager)this.RuntimeDataManager).CleanName((this.SequenceManager.GetSequence(sequenceName) ?? throw new InvalidOperationException("Could not find sequence named " + sequenceName)).WorkcellProcessName + " " + triggeringPlateProcess + "_Runtime");
            List<ColumnInfo> list = ((DatabaseManager)this.RuntimeDataManager).GetColumnInfo(str2).ToList<ColumnInfo>();
            string processColumnName = this.InstrumentInstanceName + "_" + instrumentProcess;
            processColumnName = ((DatabaseManager)this.RuntimeDataManager).CleanName(processColumnName);
            foreach (ColumnInfo columnInfo in ((IEnumerable<ColumnInfo>)list).Where<ColumnInfo>((Func<ColumnInfo, bool>)(c => c.Name.StartsWith(processColumnName) && c.Name.Contains("_Start"))))
            {
                string endColumnName = columnInfo.Name.TrimEnd("_Start".ToCharArray());
                endColumnName += "_End";
                endColumnName = ((DatabaseManager)this.RuntimeDataManager).CleanName(endColumnName);
                if (!((IEnumerable<ColumnInfo>)list).Any<ColumnInfo>((Func<ColumnInfo, bool>)(c => c.Name == endColumnName)))
                    ((DatabaseManager)this.RuntimeDataManager).AddColumn(str2, endColumnName, "TEXT");
                ((DatabaseManager)this.RuntimeDataManager).InsertOrUpdate(str2, "Barcode", str1, new string[1]
                {
          endColumnName
                }, new string[1] { Clock.Get().NowString });
            }
        }
    }
}
