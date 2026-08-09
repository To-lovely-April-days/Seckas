using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    [Serializable]
    public class PlateProcess : Process
    {
        #region 属性字段
        private List<string> PropertiesToIgnore = new List<string> { "HasWarnings", "HasErrors", "IsSelected" };
        private bool _IsPrimary;

        private LabwareDefinition _SelectedLabware;
        [XmlIgnore]
        public LabwareDefinition SelectedLabware
        {
            get
            {
                return _SelectedLabware;
            }
            set
            {
                if (_SelectedLabware != value)
                {
                    _SelectedLabware = value;
                    OnPropertyChanged();
                    if (value != null)
                    {
                        _LabwareName = value.Name;
                        OnPropertyChanged("LabwareName");
                    }
                }
            }
        }

        private string _BasicScreenLoadInstructions;
        public string BasicScreenLoadInstructions
        {
            get
            {
                return _BasicScreenLoadInstructions;
            }
            set
            {
                if (_BasicScreenLoadInstructions != value)
                {
                    _BasicScreenLoadInstructions = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _MaxNumberOfPlates = 1;
        public int MaxNumberOfPlates
        {
            get
            {
                return _MaxNumberOfPlates;
            }
            set
            {
                if (_MaxNumberOfPlates != value)
                {
                    _MaxNumberOfPlates = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _LimitPlates;
        public bool LimitPlates
        {
            get
            {
                return _LimitPlates;
            }
            set
            {
                if (_LimitPlates != value)
                {
                    _LimitPlates = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _PromptForPlatesInBasicScreen;
        public bool PromptForPlatesInBasicScreen
        {
            get
            {
                return _PromptForPlatesInBasicScreen;
            }
            set
            {
                if (_PromptForPlatesInBasicScreen != value)
                {
                    _PromptForPlatesInBasicScreen = value;
                    OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public new bool HasWarnings => base.ValidationResults.Any((ValidationResult v) => v.Level == ValidationLevel.Warning);

        [XmlIgnore]
        public new bool HasErrors => base.ValidationResults.Any((ValidationResult v) => v.Level == ValidationLevel.Error);

        private string _LabwareName;
        public string LabwareName
        {
            get
            {
                return _LabwareName;
            }
            set
            {
                if (!(_LabwareName != value))
                {
                    return;
                }

                _LabwareName = value;
                OnPropertyChanged();
                if (value == null)
                {
                    SelectedLabware = null;
                    return;
                }
                SelectedLabware = AvailableLabware.FirstOrDefault((LabwareDefinition l) => l.Name == value);
            }
        }

        public bool IsPrimary
        {
            get
            {
                return _IsPrimary;
            }
            set
            {
                _IsPrimary = value;
                OnPropertyChanged("IsPrimary");
                OnIsPrimaryChanged();
            }
        }

        public override object PropertiesView => new PlateProcessPropertiesView
        {
            DataContext = this
        };

        [XmlIgnore]
        public ObservableCollection<LabwareDefinition> AvailableLabware => BootStrapper.GetInstance<LabwareManager>().Labware;

        [XmlIgnore]
        public XRelayCommand RenamePlateProcess { get; private set; }

        [XmlIgnore]
        public XRelayCommand DeletePlateProcess { get; private set; }

        [XmlIgnore]
        public XRelayCommand EditLabware { get; private set; }

        [XmlIgnore]
        public XRelayCommand ShiftRight { get; private set; }

        [XmlIgnore]
        public XRelayCommand ShiftLeft { get; private set; }

        [XmlIgnore]
        public XRelayCommand CloneCommand { get; private set; } 
        #endregion

        public PlateProcess()
        {
            RenamePlateProcess = new XRelayCommand(delegate
            {
                List<Process> source = (base.Parent as WorkcellProcess).SubProcesses.Where((Process p) => p != this).ToList();
                GenericPromptWithFilterVM genericPromptWithFilterVM = new GenericPromptWithFilterVM("Rename '" + base.Name + "'", base.Name, source.Select((Process s) => s.Name).ToArray(), dontAllowEmptyInput: true, filterInvalidCharInput: false);
                bool? flag = new GenericRenameMetroView
                {
                    DataContext = genericPromptWithFilterVM,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = Application.Current.MainWindow
                }.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    base.Name = genericPromptWithFilterVM.UserInput.Trim();
                }
            });
            DeletePlateProcess = new XRelayCommand(delegate
            {
                Delete(confirm: true);
            });
            EditLabware = new XRelayCommand(delegate
            {
                BootStrapper.GetInstance<LabwareManager>().EditLabware();
            });
            ShiftRight = new XRelayCommand(delegate
            {
                int num3 = 0;
                WorkcellProcess workcellProcess3 = base.Parent as WorkcellProcess;
                num3 = workcellProcess3.SubProcesses.IndexOf(this);
                if (num3 != workcellProcess3.SubProcesses.Count - 1)
                {
                    workcellProcess3.SubProcesses.RemoveAt(num3);
                    workcellProcess3.SubProcesses.Insert(num3 + 1, this);
                }
            });
            ShiftLeft = new XRelayCommand(delegate
            {
                int num2 = 0;
                WorkcellProcess workcellProcess2 = base.Parent as WorkcellProcess;
                num2 = workcellProcess2.SubProcesses.IndexOf(this);
                if (num2 != 0)
                {
                    workcellProcess2.SubProcesses.RemoveAt(num2);
                    workcellProcess2.SubProcesses.Insert(num2 - 1, this);
                }
            });
            CloneCommand = new XRelayCommand(delegate
            {
                PlateProcess plateProcess = Clone(isMove: false) as PlateProcess;
                WorkcellProcess workcellProcess = base.Parent as WorkcellProcess;
                int num = 0;
                foreach (Process subProcess in workcellProcess.SubProcesses)
                {
                    if (subProcess.Name.StartsWith(plateProcess.Name))
                    {
                        num++;
                    }
                }

                if (num != 0)
                {
                    plateProcess.Name = plateProcess.Name + " (" + (num + 1) + ")";
                }

                workcellProcess.SubProcesses.Add(plateProcess);
            });
            base.ExecutionTimeHours = 1.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
        }

        public static PlateProcess New(string name)
        {
            PlateProcess obj = new PlateProcess
            {
                Name = name
            };
            obj.SelectedLabware = obj.AvailableLabware.FirstOrDefault();
            obj.PromptForPlatesInBasicScreen = true;
            obj.HandleEmptyAndMultiPlateProcesses();
            return obj;
        }

        public override Process Clone(bool isMove)
        {
            PlateProcess plateProcess = new PlateProcess
            {
                Name = base.Name,
                ImageSource = base.ImageSource,
                SelectedLabware = SelectedLabware
            };
            foreach (Process subProcess in SubProcesses)
            {
                plateProcess.SubProcesses.Add(subProcess.Clone(isMove));
            }

            plateProcess.AgeBy = base.AgeBy;
            plateProcess.AgePriority = base.AgePriority;
            plateProcess.Priority = base.Priority;
            plateProcess.LimitPlates = LimitPlates;
            plateProcess.MaxNumberOfPlates = MaxNumberOfPlates;
            plateProcess.IsPrimary = IsPrimary;
            plateProcess.BasicScreenLoadInstructions = BasicScreenLoadInstructions;
            plateProcess.PromptForPlatesInBasicScreen = PromptForPlatesInBasicScreen;
            return plateProcess;
        }

        public string GetDataTableName()
        {
            return DatabaseManager.CleanNameStatic(base.Parent.Name + " " + base.Name + " Runtime");
        }

        protected override void SubProcesses_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            base.SubProcesses_CollectionChanged(sender, e);
            Application.Current.Dispatcher.BeginInvoke((Action)delegate
            {
                HandleEmptyAndMultiPlateProcesses();
            });
        }

        protected void HandleEmptyAndMultiPlateProcesses()
        {
            if (!SubProcesses.Any())
            {
                SubProcesses.Add(new EmptyProcess());
            }

            if (SubProcesses.Count > 1 && SubProcesses.Any((Process p) => p is EmptyProcess))
            {
                Process[] array = SubProcesses.Where((Process p) => p is EmptyProcess).ToArray();
                foreach (Process item in array)
                {
                    SubProcesses.Remove(item);
                }
            }

            IEnumerable<MultiPlateInstrumentProcess> enumerable = SubProcesses.Where((Process p) => p is MultiPlateInstrumentProcess).Concat(SubProcesses.Where((Process p) => p is PoolProcess).SelectMany((Process p) => p.SubProcesses.Where((Process s) => s is MultiPlateInstrumentProcess))).Cast<MultiPlateInstrumentProcess>();
            foreach (MultiPlateInstrumentProcess item2 in enumerable)
            {
                item2.YPosition = 0.0;
                item2.Offset = 0.0;
            }

            UIHelper.ForceUIToUpdate();
            foreach (MultiPlateInstrumentProcess multi in enumerable)
            {
                Task.Factory.StartNew(delegate
                {
                    multi.RefreshOffset();
                });
            }

            foreach (MultiPlateInstrumentProcess item3 in enumerable.Reverse())
            {
                item3.RefreshOffset();
            }
        }

        public override bool Finished()
        {
            bool flag = true;
            foreach (Process subProcess in SubProcesses)
            {
                if (!subProcess.Finished())
                {
                    flag = false;
                }

                if (flag && subProcess is InstrumentProcess && !(subProcess is EmptyProcess) && (subProcess as InstrumentProcess).Category != ProcessCategory.GetPlate && (subProcess as InstrumentProcess).Category != ProcessCategory.ReturnPlate && (subProcess as InstrumentProcess).Category != ProcessCategory.NonPlateProcess)
                {
                    string barcodeOfPlate = (subProcess as InstrumentProcess).GetBarcodeOfPlate();
                    if (!string.IsNullOrWhiteSpace(barcodeOfPlate) && (subProcess as InstrumentProcess).GetNestVariableName() != VariableNameHelper.BarcodeOfPlateInProcess)
                    {
                        flag = false;
                        LogSchedulerTrace("Instrument process '" + subProcess.Name + "' reported finished, but also reports a barcode still on the nest. Barcode: '" + barcodeOfPlate + "'. Switching finished value to false.");
                    }
                }
            }

            return flag;
        }

        public bool Finished(bool checkForOrphanedPlates)
        {
            if (checkForOrphanedPlates)
            {
                return Finished();
            }

            bool result = true;
            foreach (Process subProcess in SubProcesses)
            {
                if (!subProcess.Finished())
                {
                    result = false;
                }
            }

            return result;
        }

        public int GetNumberOfPlatesToProcess()
        {
            return 0;
        }

        public int GetNumberOfPlatesCompleted()
        {
            return 0;
        }

        public int GetNumberOfPlatesStarted()
        {
            return 0;
        }

        public TimeSpan GetAveragePlateProcessingTime()
        {
            return TimeSpan.Zero;
        }

        public override void Delete(bool confirm)
        {
            MessageBoxResult messageBoxResult = MessageBoxResult.Yes;
            if (confirm)
            {
                messageBoxResult = System.Windows.MessageBox.Show("Are you sure you want to delete '" + base.Name + "'?", "Delete Tile?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            }

            if (messageBoxResult == MessageBoxResult.Yes)
            {
                base.Delete(confirm);
            }
        }

        protected  void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            base.RaisePropertyChanged(propertyName);
            if (!PropertiesToIgnore.Contains(propertyName))
            {
                Unsave();
            }
        }

        public List<InstrumentProcess> GetAllInstrumentProcesses()
        {
            List<InstrumentProcess> list = new List<InstrumentProcess>();
            foreach (Process subProcess in SubProcesses)
            {
                if (subProcess is PoolProcess)
                {
                    foreach (Process subProcess2 in subProcess.SubProcesses)
                    {
                        if (subProcess2 is InstrumentProcess)
                        {
                            list.Add(subProcess2 as InstrumentProcess);
                        }
                    }
                }
                else if (subProcess is InstrumentProcess)
                {
                    list.Add(subProcess as InstrumentProcess);
                }
            }

            return list;
        }

        public bool IsUpAgainstPlateLimit()
        {
            if (LimitPlates && GetNumberOfPlatesInProcess() >= MaxNumberOfPlates)
            {
                return true;
            }

            return false;
        }

        public int GetNumberOfPlatesInProcess()
        {
            List<string> list = new List<string>();
            foreach (InstrumentProcess allInstrumentProcess in GetAllInstrumentProcesses())
            {
                string barcodeOfPlate = allInstrumentProcess.GetBarcodeOfPlate();
                if (!string.IsNullOrEmpty(barcodeOfPlate))
                {
                    list.Add(barcodeOfPlate);
                }
            }

            return list.Distinct().Count();
        }

        public override void SyncEstimatedTimeWithIntrumentCommands()
        {
            foreach (Process subProcess in SubProcesses)
            {
                subProcess.SyncEstimatedTimeWithIntrumentCommands();
            }
        }

        public override bool CanAddToSubProcesses(Process process)
        {
            if (process is MultiPlateInstrumentProcess && (base.Name == "Startup" || base.Name == "Shutdown"))
            {
                return false;
            }

            return base.CanAddToSubProcesses(process);
        }

        public string GetRuntimeTableName()
        {
            return DatabaseManager.CleanNameStatic(base.Parent.Name + " " + base.Name + "_Runtime");
        }

        private void OnIsPrimaryChanged()
        {
            if (base.Parent == null || !_IsPrimary)
            {
                return;
            }

            foreach (Process subProcess in base.Parent.SubProcesses)
            {
                if (subProcess != this && subProcess is PlateProcess)
                {
                    (subProcess as PlateProcess).IsPrimary = false;
                }
            }
        }

        public static double GetPlateProcessDuration(PlateProcess plateProcess)
        {
            double num = 0.0;
            foreach (Process subProcess in plateProcess.SubProcesses)
            {
                double num2 = 0.0;
                double num3 = 0.0;
                double num4 = 0.0;
                PoolProcess poolProcess = subProcess as PoolProcess;
                if (poolProcess != null && poolProcess.SubProcesses != null)
                {
                    num2 = poolProcess.SubProcesses.Max((Process e) => e.ExecutionTimeSeconds);
                    num3 = poolProcess.SubProcesses.Max((Process e) => e.RobotGetTimeInSeconds);
                    num4 = poolProcess.SubProcesses.Max((Process e) => e.RobotPutTimeInSeconds);
                }
                else
                {
                    num2 = subProcess.ExecutionTimeSeconds;
                    num3 = subProcess.RobotGetTimeInSeconds;
                    num4 = subProcess.RobotPutTimeInSeconds;
                }

                num += num2;
                num += num3;
                num += num4;
            }

            return num;
        }
    }
}
