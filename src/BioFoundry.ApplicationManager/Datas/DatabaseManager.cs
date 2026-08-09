using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Messages;

namespace BioFoundry.ApplicationManager.Datas
{
    public class DatabaseManager : BindableBase
    {
        private IDataStore Store; 
        private IMessagingService MessagingServicePrivate; 
        private Dictionary<string, IEnumerable<ColumnInfo>> ColumnInfoCache = new Dictionary<string, IEnumerable<ColumnInfo>>(); 
        private object Locker = new object(); 
        private string FileNamePrivate; 
        protected Dictionary<string, bool> EstimatedDurationConversion = new Dictionary<string, bool>(); 
        private static string[] rowId = new string[1] { "rowid" }; 
        public object TransactionLocker = new object();

        public bool CacheData { get; set; }

        public IMessagingService MessagingService
        {
            get
            {
                if (MessagingServicePrivate == null)
                {
                    MessagingServicePrivate = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServicePrivate;
            }
        }

        public bool IsConnected => Store.IsConnected;

        public string FileName
        {
            get
            {
                return FileNamePrivate;
            }
            set
            {
             SetProperty(ref FileNamePrivate, value);
            }
        }

        public BioFoundryTransaction Transaction { get; private set; }

        public DatabaseManager()
        {
            Store = BootStrapper.GetInstances<IDataStore>().FirstOrDefault();
            if (Store == null)
            {
                Store = new OriginalSqliteDataStore();
            }
        }

        public void BeginFastSimMode()
        {
            Store.BeginFastSimMode();
        }

        public void EndFastSimMode()
        {
            Store.EndFastSimMode();
        }

        public void Connect(string fileName)
        {
            lock (Locker)
            {
                Store.Connect(fileName);
            }
        }

        public IEnumerable<ColumnInfo> GetColumnInfo(string tableName)
        {
            lock (Locker)
            {
                return Store.GetColumnInfo(tableName);
            }
        }

        protected virtual void DebugLog(string text)
        {
        }

        public void ExecuteCommand(string text)
        {
            lock (Locker)
            {
                Store.ExecuteCommand(text);
            }
        }

        public string ExecuteScalarCommand(string text)
        {
            lock (Locker)
            {
                return Store.ExecuteScalarCommand(text);
            }
        }

        public IDataReader Query(string text)
        {
            lock (Locker)
            {
                return Store.Query(text);
            }
        }

        public List<string[]> Query(string text, string[] columns)
        {
            lock (Locker)
            {
                return Store.Query(text, columns);
            }
        }

        public bool ReadRow(IDataReader reader)
        {
            lock (Locker)
            {
                return reader.Read();
            }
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

        public void DeleteTable(string tableName)
        {
            lock (Locker)
            {
                Store.DeleteTable(tableName);
            }
            PublishTableChangeMessage(tableName);
        }

        public void Shutdown()
        {
            lock (Locker)
            {
                Store.Shutdown();
            }
        }

        public void AddColumn(string tableName, string columnName, string type)
        {
            lock (Locker)
            {
                Store.AddColumn(tableName, columnName, type);
            }
            PublishTableChangeMessage(tableName);
        }

        public void CreateOrClearTable(string tableName, IEnumerable<string> columns)
        {
            CreateOrClearTable(tableName, columns, publishChange: true);
        }

        public void CreateOrClearTable(string tableName, IEnumerable<string> columns, bool publishChange)
        {
            lock (Locker)
            {
                Store.CreateOrClearTable(tableName, columns);
            }
            if (publishChange)
            {
                PublishTableChangeMessage(tableName);
            }
        }

        public void CreateOrClearTable<T>(string tableName) where T : IDataTableRow
        {
            lock (Locker)
            {
                IEnumerable<string> columns = from n in ObjectToRowMappingHelper.GetColumnNames(typeof(T))
                                              where n != "Key"
                                              select CleanName(n);
                CreateOrClearTable(tableName, columns, publishChange: false);
            }
            PublishTableChangeMessage(tableName);
        }

        public void ClearTable(string tableName)
        {
            lock (Locker)
            {
                List<string> columns = new List<string>(new List<ColumnInfo>(GetColumnInfo(tableName)).Select((ColumnInfo h) => h.Name));
                CreateOrClearTable(tableName, columns, publishChange: false);
            }
            PublishTableChangeMessage(tableName);
        }

        public void SetValue(string table, string key, string valueColumn, string value)
        {
            lock (Locker)
            {
                Store.SetValue(table, key, valueColumn, value);
            }
            PublishTableChangeMessage(table);
        }

        private void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string setColumnName, string setColumnValue, bool publishChange)
        {
            lock (Locker)
            {
                Store.UpdateRow(tableName, whereColumnName, whereColumnValue, setColumnName, setColumnValue);
            }
            if (publishChange)
            {
                PublishTableChangeMessage(tableName);
            }
        }

        public void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string setColumnName, string setColumnValue)
        {
            UpdateRow(tableName, whereColumnName, whereColumnValue, setColumnName, setColumnValue, publishChange: true);
        }

        public void UpdateRow(string tableName, IDataTableRow rowObject, string propertyName)
        {
            string setColumnName = ObjectToRowMappingHelper.GetColumnName(rowObject.GetType(), propertyName);
            if (propertyName == "EstimatedDuration")
            {
                if (EstimatedDurationConversion.ContainsKey(tableName))
                {
                    if (EstimatedDurationConversion[tableName])
                    {
                        setColumnName = "Duration";
                    }
                }
                else
                {
                    EstimatedDurationConversion.Add(tableName, GetColumnInfo(tableName).Any((ColumnInfo c) => c.Name == "Duration"));
                }
            }
            UpdateRow(tableName, "rowid", rowObject.rowid, setColumnName, ObjectToRowMappingHelper.GetProperyValue(rowObject, propertyName));
        }

        public void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string[] headers, string[] values, bool publishChange = true)
        {
            lock (Locker)
            {
                if (headers.Length != values.Length)
                {
                    throw new InvalidOperationException("DatabaseManager - Update Row must get the same number of headers as values");
                }
                for (int i = 0; i < headers.Length; i++)
                {
                    UpdateRow(tableName, whereColumnName, whereColumnValue, headers[i], values[i], publishChange: false);
                }
            }
            if (publishChange)
            {
                PublishTableChangeMessage(tableName);
            }
        }

        public ObservableDataTableCollection<T> LoadCollectionFromTable<T>(string tableName) where T : DataTableRowBase
        {
            lock (Locker)
            {
                ObservableDataTableCollection<T> observableDataTableCollection = new ObservableDataTableCollection<T>(this, tableName);
                observableDataTableCollection.Sync = false;
                string[] array = (from h in GetColumnInfo(tableName)
                                  select h.Name).Concat(rowId).ToArray();
                bool flag = false;
                if (EstimatedDurationConversion.ContainsKey(tableName))
                {
                    if (EstimatedDurationConversion[tableName])
                    {
                        flag = true;
                    }
                }
                else
                {
                    flag = GetColumnInfo(tableName).Any((ColumnInfo c) => c.Name == "Duration");
                    EstimatedDurationConversion.Add(tableName, flag);
                }
                foreach (string[] allRow in GetAllRows(tableName, array))
                {
                    T val = DataTableRowBase.New<T>(tableName, this);
                    val.Sync = false;
                    for (int i = 0; i < array.Length; i++)
                    {
                        string text = array[i];
                        if (flag && text == "Duration")
                        {
                            text = "EstimatedDuration";
                        }
                        ObjectToRowMappingHelper.SetValue(val, text, allRow[i]);
                    }
                    observableDataTableCollection.Add(val);
                    val.Sync = true;
                }
                observableDataTableCollection.Sync = true;
                return observableDataTableCollection;
            }
        }

        public BioFoundryTransaction BeginTransaction()
        {
            Transaction = new BioFoundryTransaction();
            return Transaction;
        }

        public void UpdateRowByID(string tableName, string rowID, string setColumnName, string setColumnValue)
        {
            UpdateRow(tableName, "rowid", rowID, setColumnName, setColumnValue);
        }

        public void InsertOrUpdate(string tableName, string whereColumnName, string whereColumnValue, string[] headers, string[] values)
        {
            lock (Locker)
            {
                if (GetAllRows(tableName, new string[1] { whereColumnName }).Any((string[] r) => r[0] == whereColumnValue))
                {
                    UpdateRow(tableName, whereColumnName, whereColumnValue, headers, values, publishChange: false);
                }
                else
                {
                    List<string> list = new List<string>(headers);
                    list.Insert(0, whereColumnName);
                    List<string> list2 = new List<string>(values);
                    list2.Insert(0, whereColumnValue);
                    Insert(tableName, list.ToArray(), list2.ToArray());
                }
            }
            PublishTableChangeMessage(tableName);
        }

        public string GetValueByRowID(string tableName, string rowID, string getColumnName)
        {
            return GetValue(tableName, "rowid", rowID, getColumnName);
        }

        public void Insert(string table, string[] headers, string[] values)
        {
            lock (Locker)
            {
                Store.Insert(table, headers, values);
            }
        }

        public string InsertOnly(string table, string[] headers, string[] values)
        {
            lock (Locker)
            {
                return Store.InsertOnly(table, headers, values);
            }
        }

        public string Insert(IDataTableRow row)
        {
            lock (Locker)
            {
                string[] array = (from c in ObjectToRowMappingHelper.GetColumnNames(row.GetType())
                                  where c != "rowid"
                                  select c).ToArray();
                string[] values = array.Select((string c) => ObjectToRowMappingHelper.GetColumnValue(row, c)).ToArray();
                for (int i = 0; i < array.Length; i++)
                {
                    if (!(array[i] == "EstimatedDuration"))
                    {
                        continue;
                    }
                    if (EstimatedDurationConversion.ContainsKey(row.TableName))
                    {
                        if (EstimatedDurationConversion[row.TableName])
                        {
                            array[i] = "Duration";
                        }
                    }
                    else
                    {
                        EstimatedDurationConversion.Add(row.TableName, GetColumnInfo(row.TableName).Any((ColumnInfo c) => c.Name == "Duration"));
                    }
                }
                return InsertOnly(row.TableName, array, values);
            }
        }

        public string GetValue(string tableName, string whereColumnName, string whereColumnValue, string getColumnName)
        {
            return GetValue2(tableName, whereColumnName, whereColumnValue, getColumnName);
        }

        public string GetValue2(string tableName, string whereColumnName, string whereColumnValue, string getColumnName)
        {
            lock (Locker)
            {
                return Store.GetValue2(tableName, whereColumnName, whereColumnValue, getColumnName);
            }
        }

        public string CleanName(string name)
        {
            return CleanNameStatic(name);
        }

        public static string CleanNameStatic(string name)
        {
            StringBuilder stringBuilder = new StringBuilder(name.Length + 1);
            for (int i = 0; i < name.Length; i++)
            {
                if (i == 0 && char.IsDigit(name[i]))
                {
                    stringBuilder.Append('_');
                }
                if (!char.IsLetterOrDigit(name[i]))
                {
                    stringBuilder.Append('_');
                }
                else
                {
                    stringBuilder.Append(name[i]);
                }
            }
            return stringBuilder.ToString();
        }

        public string CleanTextForContents(string text)
        {
            return text.Replace("'", "_");
        }

        public IEnumerable<string> GetTableNames()
        {
            lock (Locker)
            {
                return Store.GetTableNames();
            }
        }

        public IEnumerable<string[]> GetAllRows(string tableName, string[] headers)
        {
            lock (Locker)
            {
                return Store.GetAllRows(tableName, headers);
            }
        }

        public DataTable GetTable(string tableName)
        {
            lock (Locker)
            {
                try
                {
                    DataTable dataTable = new DataTable(tableName);
                    string[] array = (from c in GetColumnInfo(tableName)
                                      select c.Name).ToArray();
                    string[] array2 = array;
                    foreach (string columnName in array2)
                    {
                        dataTable.Columns.Add(columnName);
                    }
                    foreach (string[] allRow in GetAllRows(tableName, array))
                    {
                        DataRowCollection rows = dataTable.Rows;
                        object[] values = allRow;
                        rows.Add(values);
                    }
                    return dataTable;
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, "GetTable " + tableName);
                    return null;
                }
            }
        }

        public void Save(string tableName, DataTable table)
        {
            lock (Locker)
            {
                string[] array = (from DataColumn x in table.Columns
                                  select x.ColumnName).ToArray();
                CreateOrClearTable(tableName, array);
                foreach (DataRow row in table.Rows)
                {
                    Insert(tableName, array, row.ItemArray.Select((object x) => x.ToString()).ToArray());
                }
            }
            PublishTableChangeMessage(tableName);
        }

        public bool ContainsTable(string tableName)
        {
            return GetTableNames().Any((string t) => t == tableName);
        }

        public void PublishTableChangeMessage(string tableName)
        {
            MessagingService.SafePublish(new DataTableModifiedMessage(this, tableName));
        }

        public void DeleteRow(string tableName, string whereColumnName, string whereColumnValue)
        {
            lock (Locker)
            {
                Store.DeleteRow(tableName, whereColumnName, whereColumnValue);
            }
            PublishTableChangeMessage(tableName);
        }

        public void Delete(IDataTableRow row)
        {
            DeleteRow(row.TableName, "rowid", row.rowid);
        }

        public void Resume()
        {
            lock (Locker)
            {
                Store.Resume();
            }
        }

        public void Suspend()
        {
            lock (Locker)
            {
                Store.Suspend();
            }
        }
    }
}
