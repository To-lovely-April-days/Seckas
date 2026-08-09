using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Commands
{
    [Export(typeof(Command))]
    public class LookupLabwareInfo : Command
    {
        private static ProgramManager ProgramManagerPrivate;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private static ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public LookupLabwareInfo()
        {
            base.Name = "Plate Data";
            base.ImageLocation = "/BioFoundry.ApplicationManager;component/Images/wellplate.png";
            PaletteIndex = 25.0;
            base.Info = "Gets/sets runtime information on plates based on barcode.";
            base.InputParameters.Variables.Add(new StringVariable("Operation", "Get Value", canBeEmpty: false)
            {
                ConstrainToOptions = true,
                Options = new ObservableCollection<string> { "Get Value", "Set Value" }
            });
            base.InputParameters.Variables.Add(new StringVariable("Barcode"));
            base.InputParameters.Variables.Add(new StringVariable("Property", "Is Lidded", canBeEmpty: false)
            {
                Options = new ObservableCollection<string> { "Is Lidded", "Is Sealed", "Is Complete", "Is Canceled", "Labware", "Should Be Lidded", "Data" }
            });
            base.InputParameters.Variables.Add(new StringVariable("Set Value")
            {
                AllowAllVariableTypes = true
            });
            base.OutputParameters.Variables.Add(new StringVariable("Get Value")
            {
                AllowAllVariableTypes = true
            });
        }

        public override void Execute()
        {
            string barcode = base.InputParameters.GetValue<string>("Barcode");
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Lookup Labware Info - Cannot find variable named '" + VariableNameHelper.CurrentPlateProcessVariableName + "'");
            }
            VariableBase variableBase2 = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Lookup Labware Info - Cannot find variable named '" + VariableNameHelper.CurrentWorkcellProcessVariableName + "'");
            }
            string tableName = RuntimeDataManager.CleanName(variableBase2.BaseValue + " " + variableBase.BaseValue + "_Runtime");
            string value = base.InputParameters.GetValue<string>("Property");
            string text = string.Empty;
            switch (value)
            {
                case "Is Lidded":
                    text = RuntimeDataManager.CleanName("Is Lidded");
                    break;
                case "Is Sealed":
                    text = RuntimeDataManager.CleanName("Is Sealed");
                    break;
                case "Is Complete":
                    text = RuntimeDataManager.CleanName("Complete");
                    break;
                case "Is Canceled":
                    text = RuntimeDataManager.CleanName("Canceled");
                    break;
                case "Labware":
                    text = RuntimeDataManager.CleanName("Labware Type");
                    break;
                case "Should Be Lidded":
                    text = RuntimeDataManager.CleanName("Owns Lid");
                    break;
                case "Data":
                    text = RuntimeDataManager.CleanName("Data");
                    break;
            }
            if (base.InputParameters.GetValue<string>("Operation") == "Get Value")
            {
                string baseValue = ((from line in RuntimeDataManager.GetAllRows(tableName, new string[2] { "Barcode", text }).ToList()
                                     where line.Length == 2 && line[0] == barcode
                                     select line).FirstOrDefault() ?? throw new InvalidOperationException("Lookup Plate Info could not find a plate with barcode '" + barcode + "'"))[1];
                base.OutputParameters.Variables.Where((VariableBase op) => op.Name == "Get Value").FirstOrDefault().BaseValue = baseValue;
            }
            else
            {
                string value2 = base.InputParameters.GetValue<string>("Set Value");
                RuntimeDataManager.UpdateRow(tableName, "Barcode", barcode, text, value2);
            }
        }

        public override Command CreateNewInstance()
        {
            return new LookupLabwareInfo();
        }
    }
}
