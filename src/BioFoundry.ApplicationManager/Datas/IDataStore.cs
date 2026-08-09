using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public interface IDataStore
    {
        string FileName { get; set; }

        bool IsConnected { get; }

        void BeginFastSimMode();

        void EndFastSimMode();

        void Connect(string fileName);

        IEnumerable<ColumnInfo> GetColumnInfo(string tableName);

        void ExecuteCommand(string text);

        string ExecuteScalarCommand(string text);

        List<string[]> Query(string text, string[] columns);

        IDataReader Query(string text);

        void DeleteTable(string tableName);

        void Shutdown();

        void CreateOrClearTable(string tableName, IEnumerable<string> columns);

        void AddColumn(string tableName, string columnName, string type);

        void SetValue(string table, string key, string valueColumn, string value);

        void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string setColumnName, string setColumnValue);

        void UpdateRowByID(string tableName, string rowID, string setColumnName, string setColumnValue);

        string GetValueByRowID(string tableName, string rowID, string getColumnName);

        void Insert(string table, string[] headers, string[] values);

        string InsertOnly(string table, string[] headers, string[] values);

        string GetValue2(string tableName, string whereColumnName, string whereColumnValue, string getColumnName);

        IEnumerable<string> GetTableNames();

        IEnumerable<string[]> GetAllRows(string tableName, string[] headers);

        void DeleteRow(string tableName, string whereColumnName, string whereColumnValue);

        void Resume();

        void Suspend();
    }
}
