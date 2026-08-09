using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    [Export]
    public class DataHelper
    {
        [Import]
        public RuntimeDataManager DataTableManager { get; set; }

        public string GetBarcodeOfPlateOnNest(Instrument instrument, string nest)
        {
            return string.Empty;
        }

        public string ExecuteQuery(string query)
        {
            return DataTableManager.ExecuteScalarCommand(query);
        }

        public void ExecuteCommand(string command)
        {
            DataTableManager.ExecuteCommand(command);
        }

        public IEnumerable<ColumnInfo> GetColumnInfo(string tableName)
        {
            return DataTableManager.GetColumnInfo(tableName);
        }

        public void SyncVariable(string name, string value, ProgramManager programManager)
        {
            if (programManager.CurrentProgram != null)
            {
                VariableBase variableBase = programManager.CurrentProgram.Parameters.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
                if (variableBase != null && !string.IsNullOrWhiteSpace(variableBase.BaseValue))
                {
                    string tableName = DataTableManager.CleanName(variableBase.BaseValue + "_Variables");
                    DataTableManager.InsertOrUpdate(tableName, "Name", DataTableManager.CleanTextForContents(name), new string[1] { "Value" }, new string[1] { value });
                }
            }
        }

        public void SyncVariable(string name, string value, string tableName)
        {
            tableName = DataTableManager.CleanTextForContents(tableName);
            if (DataTableManager.IsConnected)
            {
                if (!DataTableManager.ContainsTable(tableName))
                {
                    DataTableManager.CreateOrClearTable(tableName, new string[2] { "Name", "Value" });
                }
                DataTableManager.InsertOrUpdate(tableName, "Name", DataTableManager.CleanTextForContents(name), new string[1] { "Value" }, new string[1] { value });
            }
        }
    }
}
