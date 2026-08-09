using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class DataTableRowBase : IDataTableRow, INotifyPropertyChanged
    {
        [DataTableIgnore]
        [DataGridIgnoreColumn]
        public bool Sync { get; set; }

        [DataTableIgnore]
        [DataGridIgnoreColumn]
        public string rowid { get; set; }

        [DataTableIgnore]
        [DataGridIgnoreColumn]
        public DatabaseManager DatabaseManager { get; set; }

        [DataTableIgnore]
        [DataGridIgnoreColumn]
        public string TableName { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public static T New<T>(string tableName, DatabaseManager manager) where T : DataTableRowBase
        {
            T obj = Activator.CreateInstance(typeof(T)) as T;
            obj.DatabaseManager = manager;
            obj.TableName = tableName;
            return obj;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
            if (Sync && ObjectToRowMappingHelper.IsValid(GetType(), propertyName) && DatabaseManager != null && !string.IsNullOrWhiteSpace(TableName))
            {
                DatabaseManager.UpdateRow(TableName, this, propertyName);
            }
        }
    }
}
