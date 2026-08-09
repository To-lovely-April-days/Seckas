using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class LabwareManager : BindableBase, IPartImportsSatisfiedNotification
    {
        [Import]
        private IMessagingService MessagingService;

        public const string LabwareTableName = "LabwareTable";

        private DatabaseManager LabwareDatabase;

        private string[] Columns = new string[10] { "Name", "PartNumber", "Wells", "HeightInMm", "StackHeightInMm", "LiddedStackHeight", "GripOffset", "LidGripOffset", "LidPlacementOffset", "SealThickness" };

        private ObservableCollection<LabwareDefinition> LabwarePrivate = new ObservableCollection<LabwareDefinition>();

        public ObservableCollection<LabwareDefinition> Labware
        {
            get
            {
                return LabwarePrivate;
            }
            set
            {
                SetProperty(ref LabwarePrivate, value);
            }
        }

        public LabwareManager()
        {
            LabwareDatabase = new DatabaseManager();
        }

        public string GetValue(string labwareName, string column)
        {
            return LabwareDatabase.GetValue2("LabwareTable", "Name", labwareName, column);
        }

        public void SetValue(string labwareName, string column, string value)
        {
            LabwareDatabase.UpdateRow("LabwareTable", "Name", labwareName, column, value);
        }

        public bool ContainsColumn(string name)
        {
            return LabwareDatabase.GetColumnInfo("LabwareTable").Any((ColumnInfo c) => c.Name == name);
        }

        public void CreateColumn(string name)
        {
            LabwareDatabase.AddColumn("LabwareTable", name, "text");
        }

        public void UpdateLabware()
        {
            if (!LabwareDatabase.ContainsTable("LabwareTable"))
            {
                BuildDefaultLabwareTable();
            }
            List<ColumnInfo> source = LabwareDatabase.GetColumnInfo("LabwareTable").ToList();
            foreach (string col in new List<string> { "LiddedStackHeight", "LidGripOffset", "LidPlacementOffset", "SealThickness" })
            {
                if (!source.Any((ColumnInfo c) => c.Name == col))
                {
                    LabwareDatabase.AddColumn("LabwareTable", col, "TEXT");
                }
            }
            try
            {
                DataTable table = LabwareDatabase.GetTable("LabwareTable");
                List<LabwareDefinition> list = Labware.ToList();
                foreach (DataRow item in table.AsEnumerable())
                {
                    string name = item["Name"].ToString();
                    LabwareDefinition labwareDefinition = Labware.FirstOrDefault((LabwareDefinition l) => l.Name == name);
                    if (labwareDefinition == null)
                    {
                        labwareDefinition = new LabwareDefinition();
                        labwareDefinition.Name = name;
                        Labware.Add(labwareDefinition);
                    }
                    else
                    {
                        list.Remove(labwareDefinition);
                    }
                    labwareDefinition.PartNumber = item["PartNumber"].ToString();
                    labwareDefinition.Wells = (int)ParseOrDefault(item["Wells"].ToString(), 0.0);
                    labwareDefinition.HeightInMm = ParseOrDefault(item["HeightInMm"].ToString(), 0.0);
                    labwareDefinition.StackHeightInMm = ParseOrDefault(item["StackHeightInMm"].ToString(), 0.0);
                    labwareDefinition.LiddedStackHeight = ParseOrDefault(item["LiddedStackHeight"].ToString(), 0.0);
                    labwareDefinition.GripOffset = LabwareGripOffset.Parse(item["GripOffset"].ToString());
                    labwareDefinition.LidGripOffset = ParseOrDefault(item["LidGripOffset"].ToString(), 0.0);
                    labwareDefinition.LidPlacementOffset = ParseOrDefault(item["LidPlacementOffset"].ToString(), 0.0);
                    labwareDefinition.SealThickness = ParseOrDefault(item["SealThickness"].ToString(), 0.0);
                }
                foreach (LabwareDefinition item2 in list)
                {
                    Labware.Remove(item2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error updating labware database:") + ex.Message);
            }
        }

        private double ParseOrDefault(string text, double defaultValue)
        {
            double result = 0.0;
            if (double.TryParse(text, out result))
            {
                return result;
            }
            return defaultValue;
        }

        public string CleanName(string name)
        {
            return LabwareDatabase.CleanName(name);
        }

        public LabwareGripOffset GetGripOffset(string labwareName)
        {
            return (Labware.FirstOrDefault((LabwareDefinition l) => l.Name == labwareName) ?? throw new ArgumentException("Labware not found. Table does not contain a definition for " + labwareName + ".")).GripOffset;
        }

        public double GetStackHeightInMm(string labwareName)
        {
            return (Labware.FirstOrDefault((LabwareDefinition l) => l.Name == labwareName) ?? throw new ArgumentException("Labware not found. Table does not contain a definition for " + labwareName + ".")).StackHeightInMm;
        }

        public LabwareDefinition GetLabwareDefinition(string labwareName)
        {
            return Labware.FirstOrDefault((LabwareDefinition l) => l.Name == labwareName) ?? throw new ArgumentException("Labware not found. Table does not contain a definition for " + labwareName + ".");
        }

        public void OnImportsSatisfied()
        {
            try
            {
                string fileName = ConfigurationManager.AppDataFolder + "\\LabwareDatabase.db";
                LabwareDatabase.Connect(fileName);
                UpdateLabware();
                MessagingService.Subscribe<ApplicationClosingMessage>(delegate
                {
                    LabwareDatabase.Shutdown();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error loading/creating labware database:") + ex.Message);
            }
        }

        private void BuildDefaultLabwareTable()
        {
            LabwareDatabase.CreateOrClearTable("LabwareTable", Columns);
            foreach (LabwareDefinition item in BuildDefaultLabware())
            {
                LabwareDatabase.Insert("LabwareTable", new string[1] { "Name" }, new string[1] { item.Name });
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "PartNumber", item.PartNumber);
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "Wells", item.Wells.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "HeightInMm", item.HeightInMm.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "StackHeightInMm", item.StackHeightInMm.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "LiddedStackHeight", item.LiddedStackHeight.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "GripOffset", item.GripOffset.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "LidGripOffset", item.LidGripOffset.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "LidPlacementOffset", item.LidPlacementOffset.ToString());
                LabwareDatabase.UpdateRow("LabwareTable", "Name", item.Name, "SealThickness", item.SealThickness.ToString());
            }
        }

        public void ClearLabwareTable()
        {
            LabwareDatabase.CreateOrClearTable("LabwareTable", Columns);
        }

        public void ClearLabwareInMemory()
        {
            Labware.Clear();
        }

        public void Insert(LabwareDefinition labware)
        {
            LabwareDatabase.Insert("LabwareTable", Columns, new string[10]
            {
                labware.Name,
                labware.PartNumber,
                labware.Wells.ToString(),
                labware.HeightInMm.ToString(),
                labware.StackHeightInMm.ToString(),
                labware.LiddedStackHeight.ToString(),
                labware.GripOffset.ToString(),
                labware.LidGripOffset.ToString(),
                labware.LidPlacementOffset.ToString(),
                labware.SealThickness.ToString()
            });
            UpdateLabware();
        }

        public void AddDefinitionToMemory(LabwareDefinition labware)
        {
            Labware.Add(labware);
        }

        public void SaveAll()
        {
            ClearLabwareTable();
            LabwareDefinition[] array = Labware.ToArray();
            foreach (LabwareDefinition labware in array)
            {
                Insert(labware);
            }
        }

        private IEnumerable<LabwareDefinition> BuildDefaultLabware()
        {
            yield return new LabwareDefinition
            {
                Name = "Default",
                PartNumber = "None",
                GripOffset = new LabwareGripOffset
                {
                    Z = 0.0
                },
                HeightInMm = 14.4,
                StackHeightInMm = 13.0,
                Wells = 384,
                LiddedStackHeight = 15.0,
                LidGripOffset = 0.0,
                LidPlacementOffset = 5.0,
                SealThickness = 1.0
            };
        }

        public void EditLabware()
        {
            //  if (BootStrapCache.ProgramManager.User != null && BootStrapCache.ProgramManager.User.HasPermission(new EditLabwarePermission()))
            {
                LabwareEditor dataTableEditor = new LabwareEditor(LabwareDatabase, "LabwareTable");
                dataTableEditor.Title = LanguageManager.Instance.GetLangValue("Labware Editor");
                dataTableEditor.Owner = Application.Current.MainWindow;
                dataTableEditor.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                dataTableEditor.Width = 1200.0;
                dataTableEditor.Height = 700.0;
                dataTableEditor.Show();
                dataTableEditor.Closed += editor_Closed;
            }
            //else
            //{
            //    MessageBox.Show("Current User does not have permission to edit labware.");
            //}
        }

        private void editor_Closed(object sender, EventArgs e)
        {
            (sender as LabwareEditor).Closed -= editor_Closed;
            UpdateLabware();
        }
    }
}
