using BioFoundry.ApplicationManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class MultiPlateInstrumentProcess : InstrumentProcess
    { 
        public bool IsPrimary { get; set; } 
        public string Key { get; set; }

        [XmlIgnore]
        public Grid Container { get; set; }

        [XmlIgnore]
        public double _Offset;
        [XmlIgnore]
        public double Offset
        {
            get
            {
                return _Offset;
            }
            set
            {
                if (_Offset != value)
                {
                    _Offset = value;
                    OffsetNeedsRefresh = false;
                    OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public bool OffsetNeedsRefresh { get; set; }

        private double _YPosition;
        [XmlIgnore]
        public double YPosition
        {
            get
            {
                return _YPosition;
            }
            set
            {
                if (_YPosition != value)
                {
                    _YPosition = value;
                    OffsetNeedsRefresh = true;
                    OnPropertyChanged();
                }
            }
        }
         
        private bool _IsSelected;
        [XmlIgnore]
        public override bool IsSelected
        {
            get
            {
                return _IsSelected;
            }
            set
            {
                if (_IsSelected != value)
                {
                    _IsSelected = value;
                    UpdateSelectionOnAllSisterProcesses();
                    OnPropertyChanged();
                }
            }
        }

        public override ProcessExecutionStrategy SelectedStrategy
        {
            get
            {
                if (IsPrimary)
                {
                    return base.SelectedStrategy;
                }

                MultiPlateInstrumentProcess multiPlateInstrumentProcess = GetSisterProcesses()?.FirstOrDefault((MultiPlateInstrumentProcess p) => p.IsPrimary);
                if (multiPlateInstrumentProcess == null)
                {
                    return base.SelectedStrategy;
                }

                return multiPlateInstrumentProcess.SelectedStrategy;
            }
            set
            {
                base.SelectedStrategy = value;
                if (IsPrimary)
                {
                    base.SelectedStrategy = value;
                    OnPropertyChanged("SelectedStrategy");
                    return;
                }

                MultiPlateInstrumentProcess multiPlateInstrumentProcess = GetSisterProcesses()?.FirstOrDefault((MultiPlateInstrumentProcess p) => p.IsPrimary);
                if (multiPlateInstrumentProcess == null)
                {
                    base.SelectedStrategy = value;
                }
                else
                {
                    multiPlateInstrumentProcess.SelectedStrategy = value;
                }

                OnPropertyChanged("SelectedStrategy");
            }
        }

        public override ObservableCollection<ProcessExecutionStrategy> Strategies
        {
            get
            {
                if (IsPrimary)
                {
                    return base.Strategies;
                }

                MultiPlateInstrumentProcess multiPlateInstrumentProcess = GetSisterProcesses()?.FirstOrDefault((MultiPlateInstrumentProcess p) => p.IsPrimary);
                if (multiPlateInstrumentProcess == null)
                {
                    return base.Strategies;
                }

                return multiPlateInstrumentProcess.Strategies;
            }
            set
            {
              SetProperty(ref _Strategies,value);
            }
        }
         
        private object _PropertiesView;
        [XmlIgnore]
        public override object PropertiesView
        {
            get
            {
                GetSisterProcesses().FirstOrDefault((MultiPlateInstrumentProcess p) => p.IsPrimary);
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

                _PropertiesView = new DefaultProcessPropertiesView
                {
                    DataContext = this
                };
                return _PropertiesView;
            }
            set
            {
                _PropertiesView = value;
            }
        }

        public SisterPosition CalculatePosition()
        {
            SisterPosition sisterPosition = new SisterPosition();
            Process parent = base.Parent;
            Process process = this;
            if (base.Parent is PoolProcess)
            {
                sisterPosition.PoolTops++;
                parent = base.Parent.Parent;
                process = base.Parent;
            }

            foreach (Process subProcess in parent.SubProcesses)
            {
                if (subProcess != process)
                {
                    if (subProcess is PoolProcess)
                    {
                        sisterPosition.PoolTops++;
                        sisterPosition.PoolBottoms++;
                        foreach (Process subProcess2 in subProcess.SubProcesses)
                        {
                            sisterPosition.StandardBlocks++;
                            if (subProcess2 is MultiPlateInstrumentProcess)
                            {
                                sisterPosition.Offsets += (subProcess2 as MultiPlateInstrumentProcess).Offset;
                            }
                        }
                    }
                    else
                    {
                        if (subProcess is MultiPlateInstrumentProcess)
                        {
                            sisterPosition.Offsets += (subProcess as MultiPlateInstrumentProcess).Offset;
                        }

                        sisterPosition.StandardBlocks++;
                    }

                    continue;
                }

                return sisterPosition;
            }

            return sisterPosition;
        }

        public void RefreshOffset()
        {
        }

        public override Process Clone(bool isMove)
        {
            MultiPlateInstrumentProcess multiPlateInstrumentProcess = (MultiPlateInstrumentProcess)Activator.CreateInstance(GetType());
            if (isMove)
            {
                base.MarkedForDeletion = true;
                foreach (MultiPlateInstrumentProcess sisterProcess in GetSisterProcesses())
                {
                    sisterProcess.MarkedForDeletion = false;
                }
            }
            else
            {
                foreach (MultiPlateInstrumentProcess sisterProcess2 in GetSisterProcesses())
                {
                    sisterProcess2.MarkedForDeletion = true;
                }
            }

            multiPlateInstrumentProcess.Name = base.Name;
            multiPlateInstrumentProcess.ImageSource = base.ImageSource;
            if (isMove)
            {
                multiPlateInstrumentProcess.Key = Key;
            }
            else
            {
                multiPlateInstrumentProcess.Key = Guid.NewGuid().ToString();
            }

            multiPlateInstrumentProcess.Instrument = base.Instrument;
            foreach (Process subProcess in SubProcesses)
            {
                multiPlateInstrumentProcess.SubProcesses.Add(subProcess.Clone(isMove));
            }

            foreach (ProcessExecutionStrategy strategy in Strategies)
            {
                multiPlateInstrumentProcess.Strategies.Add(strategy.Clone());
            }

            if (SelectedStrategy != null)
            {
                multiPlateInstrumentProcess.SelectedStrategy = multiPlateInstrumentProcess.Strategies.FirstOrDefault((ProcessExecutionStrategy s) => s.Name == SelectedStrategy.Name);
            }

            multiPlateInstrumentProcess.AgeBy = base.AgeBy;
            multiPlateInstrumentProcess.AgePriority = base.AgePriority;
            multiPlateInstrumentProcess.Priority = base.Priority;
            multiPlateInstrumentProcess.IsPrimary = IsPrimary;
            return multiPlateInstrumentProcess;
        }

        public void CloneSisters()
        {
            foreach (MultiPlateInstrumentProcess sisterProcess in GetSisterProcesses())
            {
                MultiPlateInstrumentProcess multiPlateInstrumentProcess = sisterProcess.Clone(isMove: false) as MultiPlateInstrumentProcess;
                multiPlateInstrumentProcess.Key = Key;
                int num = sisterProcess.Parent.SubProcesses.IndexOf(sisterProcess);
                sisterProcess.Parent.SubProcesses.Insert(num + 1, multiPlateInstrumentProcess);
            }
        }

        private void UpdateSelectionOnAllSisterProcesses()
        {
            IEnumerable<MultiPlateInstrumentProcess> sisterProcesses = GetSisterProcesses();
            if (sisterProcesses == null)
            {
                return;
            }

            foreach (MultiPlateInstrumentProcess item in sisterProcesses)
            {
                if (item != null)
                {
                    item.IsSelected = IsSelected;
                }
            }
        }

        public override void Delete(bool confirm)
        {
            IEnumerable<MultiPlateInstrumentProcess> sisterProcesses = GetSisterProcesses();
            DeletePrivate();
            MultiPlateInstrumentProcess[] array = sisterProcesses.ToArray();
            foreach (MultiPlateInstrumentProcess multiPlateInstrumentProcess in array)
            {
                if (!base.MarkedForDeletion)
                {
                    multiPlateInstrumentProcess.DeletePrivate();
                }
            }
        }

        private void DeletePrivate()
        {
            base.Delete(confirm: true);
        }

        public IEnumerable<MultiPlateInstrumentProcess> GetSisterProcesses()
        {
            if (base.Parent == null)
            {
                return new List<MultiPlateInstrumentProcess>();
            }

            PlateProcess plateProcess = ((base.Parent is PoolProcess) ? (base.Parent.Parent as PlateProcess) : (base.Parent as PlateProcess));
            if (plateProcess == null)
            {
                return null;
            }

            WorkcellProcess workcellProcess = plateProcess.Parent as WorkcellProcess;
            if (workcellProcess == null)
            {
                return null;
            }

            IEnumerable<Process> enumerable = workcellProcess.SubProcesses.Where((Process p) => p != plateProcess);
            List<MultiPlateInstrumentProcess> list = new List<MultiPlateInstrumentProcess>();
            foreach (PlateProcess item in enumerable)
            {
                foreach (Process subProcess in item.SubProcesses)
                {
                    if (subProcess is MultiPlateInstrumentProcess)
                    {
                        list.Add(subProcess as MultiPlateInstrumentProcess);
                    }
                    else
                    {
                        if (!(subProcess is PoolProcess))
                        {
                            continue;
                        }

                        foreach (Process subProcess2 in subProcess.SubProcesses)
                        {
                            if (subProcess2 is MultiPlateInstrumentProcess)
                            {
                                list.Add(subProcess2 as MultiPlateInstrumentProcess);
                            }
                        }
                    }
                }
            }

            return list.Where((MultiPlateInstrumentProcess p) => p.Key == Key).ToArray();
        }
    }
}
