using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class PoolProcess : PlateProcess
    {
        public const string PoolReleaseOptionByPriority = "Priority"; 
        public const string PoolReleaseOptionFirstFinished = "First Finished First Out"; 
        public const string ReleaseCriteriaPropertyName = "Release Criteria";


        private object PropertiesViewPrivate;

        [XmlIgnore]
        private InstrumentProcess PromisedReadyToGiveInstrument;

        private int IndexOfLastInstrumentToTakePlate = -1;

        private Dictionary<InstrumentProcess, DateTime> ReadyToGiveTimes = new Dictionary<InstrumentProcess, DateTime>();

        public new bool IsPrimary { get; set; }

        [XmlIgnore]
        public ObservableCollection<ProcessExecutionStrategy> Strategies { get; set; }

        private ProcessExecutionStrategy _SelectedStrategy;
        public ProcessExecutionStrategy SelectedStrategy
        {
            get
            {
                if (_SelectedStrategy == null && Strategies != null)
                {
                    _SelectedStrategy = Strategies.FirstOrDefault();
                }
                UpdateDescription();
                return _SelectedStrategy;
            }
            set
            {
                if (_SelectedStrategy != value && value != null)
                {
                    _SelectedStrategy = value;
                    UpdateDescription();
                    OnPropertyChanged();
                }
            }
        }
         
        private string _PoolStrategeyDescription;
        public string PoolStrategeyDescription
        {
            get
            {
                UpdateDescription();
                return _PoolStrategeyDescription;
            }
            set
            {
                if (_PoolStrategeyDescription != value)
                {
                    _PoolStrategeyDescription = value;
                    OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public override object PropertiesView
        {
            get
            {
                ProcessExecutionStrategy selectedStrategy = SelectedStrategy;
                ProcessExecutionStrategy[] array = Strategies.ToArray();
                Strategies.Clear();
                ProcessExecutionStrategy[] array2 = array;
                foreach (ProcessExecutionStrategy strategy in array2)
                {
                    if (!Strategies.Any((ProcessExecutionStrategy s) => s.Name == strategy.Name))
                    {
                        Strategies.Add(strategy);
                    }
                }
                if (Strategies.Contains(selectedStrategy))
                {
                    SelectedStrategy = selectedStrategy;
                }
                else
                {
                    ProcessExecutionStrategy processExecutionStrategy = Strategies.FirstOrDefault((ProcessExecutionStrategy s) => s.Name == selectedStrategy.Name);
                    if (processExecutionStrategy == null)
                    {
                        Strategies.Add(selectedStrategy);
                    }
                    else
                    {
                        int index = Strategies.IndexOf(processExecutionStrategy);
                        Strategies.Remove(processExecutionStrategy);
                        Strategies.Insert(index, selectedStrategy);
                    }
                }
                PropertiesViewPrivate = new DefaultProcessPropertiesView
                {
                    DataContext = this
                };
                return PropertiesViewPrivate;
            }
            set
            {
                PropertiesViewPrivate = value;
            }
        }

        [XmlIgnore]
        public XRelayCommand RenameInstrumentProcess { get; set; }

        public PoolProcess()
        {
            base.Name = "Instrument Pool";
            base.ImageSource = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/pool.png"; // "/Images/pool.png";
            SubProcesses.Add(new EmptyProcess());
            Strategies = new ObservableCollection<ProcessExecutionStrategy>();
            base.ExecutionTimeMinutes = 1.5;
            Strategies.Add(new ProcessExecutionStrategy
            {
                Name = "First Available",
                Description = "Provides preference in the order listed in pool.  If the first instrument is available, it will be used.",
                Parameters = new Parameters
                {
                    Variables = new ObservableCollection<VariableBase>
                    {
                        new StringVariable("Release Criteria", "First Finished First Out")
                        {
                            ConstrainToOptions = true,
                            Options = new ObservableCollection<string> { "First Finished First Out", "Priority" }
                        }
                    }
                }
            });
            Strategies.Add(new ProcessExecutionStrategy
            {
                Name = "Even Distribution",
                Description = "Will attempt to distribute use of instruments evenly over all instruments in pool sequentially.",
                Parameters = new Parameters
                {
                    Variables = new ObservableCollection<VariableBase>
                    {
                        new StringVariable("Release Criteria", "First Finished First Out")
                        {
                            ConstrainToOptions = true,
                            Options = new ObservableCollection<string> { "First Finished First Out", "Priority" }
                        }
                    }
                }
            });
            IsPrimary = true;
            base.DeleteProcess = new XRelayCommand(delegate
            {
                Delete(confirm: true);
            });
            RenameInstrumentProcess = new XRelayCommand(delegate
            {
                List<Process> source = base.Parent.SubProcesses.Where((Process p) => p != this).ToList();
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
        }

        private void UpdateDescription()
        {
            _PoolStrategeyDescription = "Selection based on " + ((_SelectedStrategy == null) ? "?" : _SelectedStrategy.Name.ToLower()) + ".";
        }

        public override Process Clone(bool isMove)
        {
            PoolProcess poolProcess = new PoolProcess
            {
                Name = base.Name,
                ImageSource = base.ImageSource
            };
            foreach (Process subProcess in SubProcesses)
            {
                poolProcess.SubProcesses.Add(subProcess.Clone(isMove));
            }
            poolProcess.AgeBy = base.AgeBy;
            poolProcess.AgePriority = base.AgePriority;
            poolProcess.Priority = base.Priority;
            poolProcess.LimitPlates = base.LimitPlates;
            poolProcess.MaxNumberOfPlates = base.MaxNumberOfPlates;
            poolProcess.IsPrimary = IsPrimary;
            poolProcess.BasicScreenLoadInstructions = base.BasicScreenLoadInstructions;
            poolProcess.SelectedStrategy = SelectedStrategy;
            return poolProcess;
        }

        public override bool Finished()
        {
            return SubProcesses.All((Process p) => p.Finished());
        }

        protected override ProcessStatus GetStatusInternal()
        {
            bool flag = false;
            bool flag2 = false;
            foreach (Process subProcess in SubProcesses)
            {
                if (!(subProcess is InstrumentProcess))
                {
                    continue;
                }
                InstrumentProcess instrumentProcess = subProcess as InstrumentProcess;
                ProcessStatus status = instrumentProcess.GetStatus();
                if (status == ProcessStatus.ReadyToGivePlate || status == ProcessStatus.ReadyToTakeOrGivePlate)
                {
                    flag2 = true;
                    DateTime now = Clock.Get().Now;
                    if (!ReadyToGiveTimes.ContainsKey(instrumentProcess))
                    {
                        ReadyToGiveTimes.Add(instrumentProcess, now);
                    }
                    if (ReadyToGiveTimes[instrumentProcess] > now)
                    {
                        ReadyToGiveTimes[instrumentProcess] = now;
                    }
                }
                else if (ReadyToGiveTimes.ContainsKey(instrumentProcess))
                {
                    ReadyToGiveTimes[instrumentProcess] = DateTime.MaxValue;
                }
                if (status == ProcessStatus.ReadyToTakePlate || status == ProcessStatus.ReadyToTakeOrGivePlate)
                {
                    flag = true;
                }
            }
            if (flag2 && flag)
            {
                return ProcessStatus.ReadyToTakeOrGivePlate;
            }
            if (flag)
            {
                return ProcessStatus.ReadyToTakePlate;
            }
            if (flag2)
            {
                return ProcessStatus.ReadyToGivePlate;
            }
            return ProcessStatus.Busy;
        }

        public virtual InstrumentProcess GetReadyToGiveInstrumentProcess()
        {
            List<InstrumentProcess> list = new List<InstrumentProcess>();
            list = ((!(SelectedStrategy.Parameters.GetOrDefault("Release Criteria", "First Finished First Out") == "First Finished First Out") || 1 == 0) ? (from p in SubProcesses.Where((Process p) => p is InstrumentProcess).Cast<InstrumentProcess>().Where(delegate (InstrumentProcess p)
            {
                ProcessStatus status2 = p.GetStatus();
                return status2 == ProcessStatus.ReadyToGivePlate || status2 == ProcessStatus.ReadyToTakeOrGivePlate;
            })
                                                                                                                                                             orderby p.AgedPriority
                                                                                                                                                             select p).ToList() : (from p in SubProcesses.Where((Process p) => p is InstrumentProcess).Cast<InstrumentProcess>().Where(delegate (InstrumentProcess p)
                                                                                                                                                             {
                                                                                                                                                                 ProcessStatus status = p.GetStatus();
                                                                                                                                                                 return status == ProcessStatus.ReadyToGivePlate || status == ProcessStatus.ReadyToTakeOrGivePlate;
                                                                                                                                                             })
                                                                                                                                                                                   orderby p.MostRecentInstrumentCompletion
                                                                                                                                                                                   select p).ToList());
            foreach (InstrumentProcess item in list)
            {
                if (item.AgePriority)
                {
                    item.AgedPriority -= item.AgeBy;
                }
            }
            InstrumentProcess instrumentProcess = list.FirstOrDefault();
            if (instrumentProcess != null && instrumentProcess.AgePriority)
            {
                instrumentProcess.AgedPriority = instrumentProcess.Priority;
            }
            PromisedReadyToGiveInstrument = instrumentProcess;
            return instrumentProcess;
        }

        public void ClearPromisedReadyToGiveInstrument()
        {
            PromisedReadyToGiveInstrument = null;
        }

        public virtual InstrumentProcess GetReadyToTakeInstrumentProcess(string barcodeToMove)
        {
            if (SelectedStrategy.Name == "First Available")
            {
                foreach (Process subProcess in SubProcesses)
                {
                    if (subProcess is InstrumentProcess && ((subProcess as InstrumentProcess).GetStatus(barcodeToMove) == ProcessStatus.ReadyToTakePlate || (subProcess as InstrumentProcess).GetStatus(barcodeToMove) == ProcessStatus.ReadyToTakeOrGivePlate))
                    {
                        return subProcess as InstrumentProcess;
                    }
                }
                return null;
            }
            IEnumerable<InstrumentProcess> source = SubProcesses.Where((Process p) => p is InstrumentProcess).Cast<InstrumentProcess>().Where(delegate (InstrumentProcess p)
            {
                ProcessStatus status = p.GetStatus(barcodeToMove);
                return status == ProcessStatus.ReadyToTakePlate || status == ProcessStatus.ReadyToTakeOrGivePlate;
            });
            if (source.Count() > 1)
            {
                for (int i = IndexOfLastInstrumentToTakePlate + 1; i != IndexOfLastInstrumentToTakePlate; i++)
                {
                    if (i >= source.Count())
                    {
                        i = 0;
                    }
                    if (source.Contains(SubProcesses[i]))
                    {
                        return SubProcesses[i] as InstrumentProcess;
                    }
                }
            }
            return source.FirstOrDefault();
        }
 
        public override void Delete(bool confirm)
        {
            base.Delete(confirm);
        }

        public override string GetBarcodeOfPlate()
        {
            InstrumentProcess instrumentProcess = ((PromisedReadyToGiveInstrument != null) ? PromisedReadyToGiveInstrument : GetReadyToGiveInstrumentProcess());
            if (instrumentProcess != null)
            {
                string variableName = instrumentProcess.GetNestVariableName();
                if (!string.IsNullOrWhiteSpace(variableName))
                {
                    return (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault() ?? throw new InvalidOperationException("Process was asked for barcode of plate, but the variable '" + variableName + "' was not found.")).BaseValue;
                }
                return string.Empty;
            }
            return string.Empty;
        }

        public virtual void RegisterProcessAcceptingPlate(Process process)
        {
            if (SubProcesses.Contains(process))
            {
                IndexOfLastInstrumentToTakePlate = SubProcesses.IndexOf(process);
            }
        }

        public virtual void RegisterProcessGivingPlate(Process process)
        {
        }
    }
}
