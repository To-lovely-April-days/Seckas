using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using NPOI.POIFS.NIO;

namespace BioFoundry.ApplicationManager.Datas
{ 
    public class OriginalSqliteDataStore2 : IDataStore
    {
        protected SqliteConnection Connection; 
        protected SqliteConnection MemoryConnection = new SqliteConnection(); 
        protected SqliteConnection FileConnection = new SqliteConnection();

        public string FileName { get; set; }

        public bool IsConnected { get; set; }

        public void AddColumn(string tableName, string columnName, string type)
        {
            string text = "alter table " + CleanName(tableName) + " add column " + CleanName(columnName) + " " + type;
            ExecuteCommand(text);
        }

        public void Connect(string fileName)
        {
            if (fileName.Contains(","))
            {
                throw new ArgumentException("SQLite database file can not contain a ',' in the path.");
            }
            FileName = fileName;
            MemoryConnection = new SqliteConnection();
            MemoryConnection.ConnectionString = string.Format("DataSource={0}", ":memory:");//一个专用的内存数据库 
            MemoryConnection.DefaultTimeout = 6000;
            MemoryConnection.Open();
            IsConnected = true;
            Connection = MemoryConnection;
            ExecuteCommand("PRAGMA journal_mode = OFF");
            FileConnection = new SqliteConnection();
            FileConnection.ConnectionString = $"DataSource=file:{FileName}";
            FileConnection.DefaultTimeout = 6000;
            FileConnection.Open();
            IsConnected = true;
            Connection = FileConnection;
            ExecuteCommand("PRAGMA journal_mode = OFF");
        }

        public void BeginFastSimMode()
        {
            if (Connection == MemoryConnection)
            {
                return;
            }
            foreach (string tableName in GetTableNames())
            {
                Connection = FileConnection;
                string[] array = (from c in GetColumnInfo(tableName)
                                  select c.Name).ToArray();
                IEnumerable<string[]> allRows = GetAllRows(tableName, array);
                Connection = MemoryConnection;
                CreateOrClearTable(tableName, array);
                foreach (string[] item in allRows)
                {
                    Insert(tableName, array, item);
                }
            }
            Connection = MemoryConnection;
        }

        public void EndFastSimMode()
        {
            if (Connection == FileConnection)
            {
                return;
            }
            foreach (string tableName in GetTableNames())
            {
                Connection = MemoryConnection;
                string[] array = (from c in GetColumnInfo(tableName)
                                  select c.Name).ToArray();
                IEnumerable<string[]> allRows = GetAllRows(tableName, array);
                Connection = FileConnection;
                CreateOrClearTable(tableName, array);
                foreach (string[] item in allRows)
                {
                    Insert(tableName, array, item);
                }
            }
            Connection = FileConnection;
        }

        public void CreateOrClearTable(string tableName, IEnumerable<string> columns)
        {
            ExecuteCommand("drop table if exists " + CleanName(tableName));
            ExecuteCommand("create table " + CleanName(tableName) + " (" + string.Join(",", columns.Select((string c) => CleanName(c) + " TEXT")) + ")");
        }

        public void DeleteRow(string tableName, string whereColumnName, string whereColumnValue)
        {
            string text = "delete from " + CleanName(tableName) + " where " + whereColumnName + "=\"" + whereColumnValue + "\"";
            ExecuteCommand(text);
        }

        public void DeleteTable(string tableName)
        {
            ExecuteCommand("DROP TABLE IF EXISTS " + tableName);
        }

        public void ExecuteCommand(string text)
        {
            using DbCommand dbCommand = Connection.CreateCommand();
            dbCommand.CommandText = text;
            dbCommand.ExecuteNonQuery();
        }

        public string ExecuteScalarCommand(string text)
        {
            object obj = null;
            using (DbCommand dbCommand = Connection.CreateCommand())
            {
                dbCommand.CommandText = text;
                obj = dbCommand.ExecuteScalar();
                if (obj == null)
                {
                    return "NULL";
                }
            }
            return obj.ToString();
        }

        public List<string[]> Query(string text, string[] columns)
        {
            List<string[]> list = new List<string[]>();
            using DbCommand dbCommand = Connection.CreateCommand();
            dbCommand.CommandText = text;
            DbDataReader reader = dbCommand.ExecuteReader();
            while (ReadRow(reader))
            {
                string[] array = new string[columns.Length];
                for (int i = 0; i < columns.Length; i++)
                {
                    array[i] = GetData(reader, columns[i]);
                }
                list.Add(array);
            }
            return list;
        }

        public IDataReader Query(string text)
        {
            using DbCommand dbCommand = Connection.CreateCommand();
            dbCommand.CommandText = text;
            return dbCommand.ExecuteReader();
        }

        public bool ReadRow(IDataReader reader)
        {
            return reader.Read();
        }

        public string GetData(IDataReader reader, string column)
        {
            if (reader.IsDBNull(reader.GetOrdinal(column)))
            {
                return null;
            }
            return reader.GetValue(reader.GetOrdinal(column)).ToString();
        }

        public string GetData(IDataReader reader, int index)
        {
            if (reader.IsDBNull(index))
            {
                return null;
            }
            return reader.GetValue(index).ToString();
        }

        public IEnumerable<string[]> GetAllRows(string tableName, string[] headers)
        {
            string text = "select " + string.Join(", ", headers) + " from " + tableName;
            return Query(text, headers);
        }

        public IEnumerable<ColumnInfo> GetColumnInfo(string tableName)
        {
            new List<ColumnInfo>();
            return from r in Query("PRAGMA table_info('" + tableName + "')", new string[2] { "name", "type" })
                   select new ColumnInfo
                   {
                       Name = r[0],
                       Type = r[1]
                   };
        }

        public IEnumerable<string> GetTableNames()
        {
            return from r in Query("SELECT * FROM sqlite_master where type='table'", new string[1] { "name" })
                   select r[0];
        }

        public string GetValue2(string tableName, string whereColumnName, string whereColumnValue, string getColumnName)
        {
            string text = "select " + CleanName(getColumnName) + " from " + CleanName(tableName) + " where " + whereColumnName + "=\"" + whereColumnValue + "\"";
            return ExecuteScalarCommand(text);
        }

        public string CleanName(string name)
        {
            return DatabaseManager.CleanNameStatic(name);
        }

        public string GetValueByRowID(string tableName, string rowID, string getColumnName)
        {
            throw new NotImplementedException();
        }

        public void Insert(string table, string[] headers, string[] values)
        {
            string text = "insert or replace into " + table + " (" + string.Join(", ", headers) + ") values ('" + string.Join("', '", values) + "')";
            ExecuteCommand(text);
        }

        public string InsertOnly(string table, string[] headers, string[] values)
        {
            string text = "insert into " + table + " (" + string.Join(", ", headers) + ") values ('" + string.Join("', '", values) + "'); select last_insert_rowid();";
            return ExecuteScalarCommand(text);
        }

        public void Resume()
        {
            Connection.Open();
        }

        public void SetValue(string table, string key, string valueColumn, string value)
        {
            string text = "insert or replace into " + CleanName(table) + " (Key," + CleanName(valueColumn) + ") values ('" + key + "','" + value + "')";
            ExecuteCommand(text);
        }

        public void Shutdown()
        {
            if (Connection != null && Connection.State != 0)
            {
                Connection.Close();
            }
            IsConnected = false;
        }

        public void Suspend()
        {
            Connection.Close();
        }

        public void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string setColumnName, string setColumnValue)
        {
            string text = "update " + CleanName(tableName) + " set " + CleanName(setColumnName) + "='" + setColumnValue + "' where " + whereColumnName + "='" + whereColumnValue + "'";
            ExecuteCommand(text);
            if (whereColumnName != setColumnName && !GetAllRows(tableName, new string[1] { whereColumnName }).Any((string[] r) => r[0] == whereColumnValue))
            {
                throw new InvalidOperationException("DatabaseManager - Update Row failed. No pair '" + whereColumnName + "' = '" + whereColumnValue + "' exists");
            }
        }

        public void UpdateRowByID(string tableName, string rowID, string setColumnName, string setColumnValue)
        {
            throw new NotImplementedException();
        }
    }

    public class OriginalSqliteDataStore : IDataStore
    {
        protected SqliteConnection Connection;
        protected SqliteConnection MemoryConnection = new SqliteConnection();
        protected SqliteConnection FileConnection = new SqliteConnection();

        public string FileName { get; set; }

        public bool IsConnected { get; set; }

        public void AddColumn(string tableName, string columnName, string type)
        {
            string text = "alter table " + CleanName(tableName) + " add column " + CleanName(columnName) + " " + type;
            ExecuteCommand(text);
        }

        public void Connect(string fileName)
        {
            if (fileName.Contains(","))
            {
                throw new ArgumentException("SQLite database file can not contain a ',' in the path.");
            }
            FileName = fileName;
            MemoryConnection = new SqliteConnection();
            MemoryConnection.ConnectionString = string.Format("DataSource={0}", ":memory:");//一个专用的内存数据库 
            MemoryConnection.DefaultTimeout = 6000;
            MemoryConnection.Open();
            IsConnected = true;
            Connection = MemoryConnection;
            ExecuteCommand("PRAGMA journal_mode = OFF");
            FileConnection = new SqliteConnection();
            FileConnection.ConnectionString = $"DataSource=file:{FileName}";
            FileConnection.DefaultTimeout = 6000;
            FileConnection.Open();
            IsConnected = true;
            Connection = FileConnection;
            ExecuteCommand("PRAGMA journal_mode = OFF");
        }

        public void BeginFastSimMode()
        {
            if (Connection == MemoryConnection)
            {
                return;
            }
            foreach (string tableName in GetTableNames())
            {
                Connection = FileConnection;
                string[] array = (from c in GetColumnInfo(tableName)
                                  select c.Name).ToArray();
                IEnumerable<string[]> allRows = GetAllRows(tableName, array);
                Connection = MemoryConnection;
                CreateOrClearTable(tableName, array);
                foreach (string[] item in allRows)
                {
                    Insert(tableName, array, item);
                }
            }
            Connection = MemoryConnection;
        }

        public void EndFastSimMode()
        {
            if (Connection == FileConnection)
            {
                return;
            }
            foreach (string tableName in GetTableNames())
            {
                Connection = MemoryConnection;
                string[] array = (from c in GetColumnInfo(tableName)
                                  select c.Name).ToArray();
                IEnumerable<string[]> allRows = GetAllRows(tableName, array);
                Connection = FileConnection;
                CreateOrClearTable(tableName, array);
                foreach (string[] item in allRows)
                {
                    Insert(tableName, array, item);
                }
            }
            Connection = FileConnection;
        }

        public void CreateOrClearTable(string tableName, IEnumerable<string> columns)
        {
            ExecuteCommand("drop table if exists " + CleanName(tableName));
            ExecuteCommand("create table " + CleanName(tableName) + " (" + string.Join(",", columns.Select((string c) => CleanName(c) + " TEXT")) + ")");
        }

        public void DeleteRow(string tableName, string whereColumnName, string whereColumnValue)
        {
            string text = "delete from " + CleanName(tableName) + " where " + whereColumnName + "=\"" + whereColumnValue + "\"";
            ExecuteCommand(text);
        }

        public void DeleteTable(string tableName)
        {
            ExecuteCommand("DROP TABLE IF EXISTS " + tableName);
        }

        public void ExecuteCommand(string text)
        {
            using DbCommand dbCommand = Connection.CreateCommand();
            dbCommand.CommandText = text;
            dbCommand.ExecuteNonQuery();
        }

        public string ExecuteScalarCommand(string text)
        {
            object obj = null;
            using (DbCommand dbCommand = Connection.CreateCommand())
            {
                dbCommand.CommandText = text;
                obj = dbCommand.ExecuteScalar();
                if (obj == null)
                {
                    return "NULL";
                }
            }
            return obj.ToString();
        }

        public List<string[]> Query(string text, string[] columns)
        {
            List<string[]> list = new List<string[]>();
            using DbCommand dbCommand = Connection.CreateCommand();
            dbCommand.CommandText = text;
            DbDataReader reader = dbCommand.ExecuteReader();
            while (ReadRow(reader))
            {
                string[] array = new string[columns.Length];
                for (int i = 0; i < columns.Length; i++)
                {
                    array[i] = GetData(reader, columns[i]);
                }
                list.Add(array);
            }
            return list;
        }

        public IDataReader Query(string text)
        {
            using DbCommand dbCommand = Connection.CreateCommand();
            dbCommand.CommandText = text;
            return dbCommand.ExecuteReader();
        }

        public bool ReadRow(IDataReader reader)
        {
            return reader.Read();
        }

        public string GetData(IDataReader reader, string column)
        {
            if (reader.IsDBNull(reader.GetOrdinal(column)))
            {
                return null;
            }
            return reader.GetValue(reader.GetOrdinal(column)).ToString();
        }

        public string GetData(IDataReader reader, int index)
        {
            if (reader.IsDBNull(index))
            {
                return null;
            }
            return reader.GetValue(index).ToString();
        }

        public IEnumerable<string[]> GetAllRows(string tableName, string[] headers)
        {
            string text = "select " + string.Join(", ", headers) + " from " + tableName;
            return Query(text, headers);
        }

        public IEnumerable<ColumnInfo> GetColumnInfo(string tableName)
        {
            new List<ColumnInfo>();
            return from r in Query("PRAGMA table_info('" + tableName + "')", new string[2] { "name", "type" })
                   select new ColumnInfo
                   {
                       Name = r[0],
                       Type = r[1]
                   };
        }

        public IEnumerable<string> GetTableNames()
        {
            return from r in Query("SELECT * FROM sqlite_master where type='table'", new string[1] { "name" })
                   select r[0];
        }

        public string GetValue2(string tableName, string whereColumnName, string whereColumnValue, string getColumnName)
        {
            string text = "select " + CleanName(getColumnName) + " from " + CleanName(tableName) + " where " + whereColumnName + "=\"" + whereColumnValue + "\"";
            return ExecuteScalarCommand(text);
        }

        public string CleanName(string name)
        {
            return DatabaseManager.CleanNameStatic(name);
        }

        public string GetValueByRowID(string tableName, string rowID, string getColumnName)
        {
            throw new NotImplementedException();
        }

        public void Insert(string table, string[] headers, string[] values)
        {
            string text = "insert or replace into " + table + " (" + string.Join(", ", headers) + ") values ('" + string.Join("', '", values) + "')";
            ExecuteCommand(text);
        }

        public string InsertOnly(string table, string[] headers, string[] values)
        {
            string text = "insert into " + table + " (" + string.Join(", ", headers) + ") values ('" + string.Join("', '", values) + "'); select last_insert_rowid();";
            return ExecuteScalarCommand(text);
        }

        public void Resume()
        {
            Connection.Open();
        }

        public void SetValue(string table, string key, string valueColumn, string value)
        {
            string text = "insert or replace into " + CleanName(table) + " (Key," + CleanName(valueColumn) + ") values ('" + key + "','" + value + "')";
            ExecuteCommand(text);
        }

        public void Shutdown()
        {
            if (Connection != null && Connection.State != 0)
            {
                Connection.Close();
            }
            IsConnected = false;
        }

        public void Suspend()
        {
            Connection.Close();
        }

        public void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string setColumnName, string setColumnValue)
        {
            string text = "update " + CleanName(tableName) + " set " + CleanName(setColumnName) + "='" + setColumnValue + "' where " + whereColumnName + "='" + whereColumnValue + "'";
            ExecuteCommand(text);
            if (whereColumnName != setColumnName && !GetAllRows(tableName, new string[1] { whereColumnName }).Any((string[] r) => r[0] == whereColumnValue))
            {
                throw new InvalidOperationException("DatabaseManager - Update Row failed. No pair '" + whereColumnName + "' = '" + whereColumnValue + "' exists");
            }
        }

        public void UpdateRowByID(string tableName, string rowID, string setColumnName, string setColumnValue)
        {
            throw new NotImplementedException();
        }
    }
}
