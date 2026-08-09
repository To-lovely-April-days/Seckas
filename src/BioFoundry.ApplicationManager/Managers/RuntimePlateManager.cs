using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    public static class RuntimePlateManager
    {
        private static ProgramManager ProgramManager => BootStrapCache.ProgramManager;

        public static void SetValue(string barcode, PlateProperty property, string value)
        {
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
            string tableName = BootStrapCache.RuntimeDataManager.CleanName(variableBase2.BaseValue + " " + variableBase.BaseValue + "_Runtime");
            BootStrapCache.RuntimeDataManager.UpdateRow(tableName, "Barcode", barcode, property.ToString(), value);
        }

        public static string GetValue(string barcode, PlateProperty property)
        {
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
            string tableName = BootStrapCache.RuntimeDataManager.CleanName(variableBase2.BaseValue + " " + variableBase.BaseValue + "_Runtime");
            return ((from line in BootStrapCache.RuntimeDataManager.GetAllRows(tableName, new string[2]
                {
                    "Barcode",
                    property.ToString()
                }).ToList()
                     where line.Length == 2 && line[0] == barcode
                     select line).FirstOrDefault() ?? throw new InvalidOperationException("Lookup Plate Info could not find a plate with barcode '" + barcode + "'"))[1];
        }
    }
}
