using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Controls.Ctrs;
using BioFoundry.Controls.Languages;
using DocumentFormat.OpenXml.ExtendedProperties;
using HandyControl.Tools.Extension;
using Microsoft.Win32;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{   
    public partial class LabwareEditor : XWindow, INotifyPropertyChanged  
    {
        private DataTable DataTablePrivate; 

        private int _maxInitialColumnWidth = 500;

        public DatabaseManager DatabaseManager { get; set; }

        public string DataTableName { get; set; }

        public DataTable DataTable
        {
            get
            {
                return DataTablePrivate;
            }
            set
            {
                if (DataTablePrivate != value)
                {
                    DataTablePrivate = value;
                    OnPropertyChanged("DataTable");
                }
            }
        }
 

        public XRelayCommand Save { get; private set; }

        public XRelayCommand Cancel { get; private set; }


        public XRelayCommand<object> DeleteCommand { get; private set; }

        public XRelayCommand Export { get; private set; }

        public XRelayCommand<string> SearchCommand { get; set; }

        public XRelayCommand Import { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public LabwareEditor()
        {
            InitializeComponent();
            base.DataContext = this;
            Save = new XRelayCommand(delegate
            { 
                DatabaseManager.Save(DataTableName, DataTable);
                Close();
            });
            Cancel = new XRelayCommand(delegate
            {
                Close();
            });

            SearchCommand = new XRelayCommand<string>(t =>
            {
                //string strTemp = string.Empty;
                //DataRow[] drArr1 = new DataRow[10];
                //if (!string.IsNullOrEmpty(t))
                //{
                //    strTemp = "Name like '%" + t + "%'";
                //    drArr1 = DataTable.Select(strTemp);

                //    DataTable dtNew = DataTable.Clone();

                //    for (int i = 0; i < drArr1.Length; i++)
                //    {
                //        dtNew.ImportRow(drArr1[i]);
                //    }

                //    DataTable = dtNew;
                //}
            });

            Export = new XRelayCommand(delegate
            {
                try
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
                    };
                    bool? flag2 = saveFileDialog.ShowDialog();
                    if (flag2.HasValue && flag2.Value)
                    {
                        CsvFileParser.WriteDataTableToCsvFile(saveFileDialog.FileName, DataTable);
                    }
                }
                catch (Exception ex2)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not export data table:") + ex2.Message);
                }
            });
            List<string> importedColumnNames = default(List<string>);
            Import = new XRelayCommand(delegate
            {
                try
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog
                    {
                        Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
                    };
                    bool? flag = openFileDialog.ShowDialog();
                    if (flag.HasValue && flag.Value)
                    {
                        DataTable dataTable = CsvFileParser.ParseToDataTable(openFileDialog.FileName);
                        List<string> list = new List<string>();
                        foreach (DataColumn column in DataTable.Columns)
                        {
                            if (column != null)
                            {
                                list.Add(column.ToString());
                            }
                        }
                        importedColumnNames = new List<string>();
                        foreach (DataColumn column2 in dataTable.Columns)
                        {
                            if (column2 != null)
                            {
                                importedColumnNames.Add(column2.ToString());
                            }
                        }
                        Dictionary<string, DataRow> dictionary = new Dictionary<string, DataRow>();
                        foreach (DataRow row in dataTable.Rows)
                        {
                            object obj = row[importedColumnNames[0]];
                            string text = ((obj != null) ? obj.ToString() : "");
                            if (!string.IsNullOrEmpty(text))
                            {
                                dictionary[text] = row;
                            }
                        }
                        List<string> list2 = list.Where((string k) => importedColumnNames.Contains(k)).ToList();
                        foreach (DataRow row2 in DataTable.Rows)
                        {
                            object obj2 = row2[list[0]];
                            string key;
                            if (obj2 != null && dictionary.ContainsKey(key = obj2.ToString()))
                            {
                                foreach (string item in list2)
                                {
                                    row2[item] = dictionary[key][item];
                                }
                                dictionary.Remove(key);
                            }
                        }
                        foreach (KeyValuePair<string, DataRow> item2 in dictionary)
                        {
                            DataRow dataRow3 = DataTable.NewRow();
                            foreach (string item3 in list2)
                            {
                                dataRow3[item3] = item2.Value[item3];
                            }
                            DataTable.Rows.Add(dataRow3);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not import data table:") + ex.Message);
                }
            });

            DeleteCommand = new XRelayCommand<object>((o) =>
            {
                var rowView = o as DataRowView;
                if (rowView == null) return;

                var name = rowView.Row["Name"]?.ToString();


                DatabaseManager.DeleteRow(DataTableName, "Name",name);
                DataTable = DatabaseManager.GetTable(DataTableName);

            });
        }

        public LabwareEditor(DatabaseManager manager, string tableName, int maxInitialColumnWidth = 500)
            : this()
        {
            _maxInitialColumnWidth = maxInitialColumnWidth;
            DatabaseManager = manager;
            DataTableName = tableName;
            DataTable = manager.GetTable(tableName);
            base.Title = "Data Table Editor - " + tableName;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            e.Column.MaxWidth = 500.0;
        }


    }
}
