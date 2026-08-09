using BioFoundry.ApplicationManager.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class ObservableDataTableCollection<T> : ObservableCollection<T>
    {
        private DatabaseManager DatabaseManager;

        private string TableName;

        public bool Sync { get; set; }

        public ObservableDataTableCollection(DatabaseManager manager, string tableName)
        {
            TableName = tableName;
            DatabaseManager = manager;
            CollectionChanged += ObservableDatabaseCollection_CollectionChanged;
        }

        public void RemoveRange(IEnumerable<T> items)
        {
            bool sync = Sync;
            Sync = false;
            T[] array = items.ToArray();
            foreach (T val in array)
            {
                Remove(val);
                if (val is DataTableRowBase)
                {
                    DataTableRowBase dataTableRowBase = val as DataTableRowBase;
                    dataTableRowBase.Sync = false;
                    DatabaseManager.DeleteRow(DatabaseManager.CleanName(dataTableRowBase.TableName), "rowid", dataTableRowBase.rowid);
                }
            }
            BootStrapCache.MessagingService.SafePublish(new DataTableModifiedMessage(this, TableName));
            Sync = sync;
        }

        private void ObservableDatabaseCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (!Sync)
            {
                return;
            }
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (DataTableRowBase item in e.NewItems.Cast<DataTableRowBase>())
                {
                    item.TableName = TableName;
                    item.DatabaseManager = DatabaseManager;
                    string text2 = item.rowid = DatabaseManager.Insert(item);
                    item.Sync = true;
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                DataTableRowBase[] array = e.OldItems.Cast<DataTableRowBase>().ToArray();
                foreach (DataTableRowBase dataTableRowBase in array)
                {
                    DatabaseManager.Delete(dataTableRowBase);
                    dataTableRowBase.Sync = false;
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                DatabaseManager.ClearTable(TableName);
            }
        }
    }
}
