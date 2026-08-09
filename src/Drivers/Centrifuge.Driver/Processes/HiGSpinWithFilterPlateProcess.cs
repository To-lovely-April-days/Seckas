using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centrifuge.Driver.Processes
{
    public class HiGSpinWithFilterPlateProcess : MultiPlateInstrumentProcess
    {
        public bool BalancePlateRequired { get; set; }

        public HiGSpinWithFilterPlateProcess()
        {
            base.Category = ProcessCategory.MultiPlate;
            base.Name = "Spin with Filter";
            base.ImageSource = "pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png";
            ObservableCollection<ProcessExecutionStrategy> observableCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy processExecutionStrategy = new ProcessExecutionStrategy();
            processExecutionStrategy.Name = "Bucket 1 Only";
            processExecutionStrategy.Description = "Loads and spins a single bucket using the specified parameters.  Assumes a balance plate is loaded";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            observableCollection2.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
            {
                HelpText = "The desired Gs: 250-5000."
            });
            observableCollection2.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired acceleration: 1-100%."
            });
            observableCollection2.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired deceleration: 1-100%."
            });
            observableCollection2.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
            {
                HelpText = "The duration of the spin, in seconds."
            });
            observableCollection2.Add(new BooleanVariable("Require Balance Plate")
            {
                HelpText = "If true, will return busy unless the variable value of Bucket 2 Filter is not empty."
            });
            parameters.Variables = observableCollection2;
            processExecutionStrategy.Parameters = parameters;
            observableCollection.Add(processExecutionStrategy);
            ProcessExecutionStrategy processExecutionStrategy2 = new ProcessExecutionStrategy();
            processExecutionStrategy2.Name = "Both Buckets";
            processExecutionStrategy2.Description = "Loads both buckets before spinning using the specified parameters.";
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
            observableCollection3.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
            {
                HelpText = "The desired Gs: 250-5000."
            });
            observableCollection3.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired acceleration: 1-100%."
            });
            observableCollection3.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired deceleration: 1-100%."
            });
            observableCollection3.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
            {
                HelpText = "The duration of the spin, in seconds."
            });
            parameters2.Variables = observableCollection3;
            processExecutionStrategy2.Parameters = parameters2;
            observableCollection.Add(processExecutionStrategy2);
            this.Strategies = observableCollection;
            base.ExecutionTimeSeconds = 30.0;
            base.RobotGetTimeInSeconds = 3.0;
            base.RobotPutTimeInSeconds = 3.0;
        }

        public override void OnAddedToProcess()
        {
            if (((Process)this).Name != "Spin with Filter")
            {
                return;
            }
            string name;
            string text = (name = "Spin with Filter ");
            int num = 2;
            while (((Process)this).Parent.SubProcesses.Any((Process p) => p != this && p.Name == name + "First"))
            {
                name = text + num + " ";
                num++;
            }
        ((Process)this).Name = name + "First";
            string name2 = name + "Second";
            if (((InstrumentProcess)this).SelectedStrategy == null)
            {
                ((InstrumentProcess)this).SelectedStrategy = (((InstrumentProcess)this).Strategies.FirstOrDefault());
            }
            MultiPlateInstrumentProcess val = (MultiPlateInstrumentProcess)((Process)this).Clone(true);
            ((MultiPlateInstrumentProcess)this).IsPrimary = true;
            val.IsPrimary = false;
            val.Key = (((MultiPlateInstrumentProcess)this).Key);
            ((InstrumentProcess)val).Strategies = new ObservableCollection<ProcessExecutionStrategy>();
            ((Process)val).Name = name2;
            ((InstrumentProcess)val).Strategies.Clear();
            ObservableCollection<ProcessExecutionStrategy> strategies = ((InstrumentProcess)val).Strategies;
            ProcessExecutionStrategy val2 = new ProcessExecutionStrategy();
            val2.Name = "None";
            val2.Description = "Parameters can be changed on First plate properties.";
            strategies.Add(val2);
            ((InstrumentProcess)val).SelectedStrategy = (((InstrumentProcess)val).Strategies.FirstOrDefault());
            Process parent = ((Process)this).Parent;
            bool flag = false;
            if (parent is PoolProcess)
            {
                flag = true;
                parent = parent.Parent;
            }
            if (parent.Parent.SubProcesses.Count < 2)
            {
                Process parent2 = parent.Parent;
                ((WorkcellProcess)((parent2 is WorkcellProcess) ? parent2 : null)).NewPlateProcess();
            }
            Process val3 = parent.Parent.SubProcesses.First((Process p) => p != parent);
            PoolProcess val4 = null;
            if (flag)
            {
                if (((Process)this).Parent.SubProcesses.Count((Process p) => p is MultiPlateInstrumentProcess && p != this) > 0)
                {
                    IEnumerable<string> otherProcessKeys = from MultiPlateInstrumentProcess p in from p in ((Process)this).Parent.SubProcesses
                                                                                                 where p is MultiPlateInstrumentProcess
                                                                                                 select p
                                                           select p.Key;
                    val4 = (from PoolProcess p in from p in val3.SubProcesses
                                                  where p is PoolProcess
                                                  select p
                            where ((Process)p).SubProcesses.Any((Process m) => m is MultiPlateInstrumentProcess)
                            select p).FirstOrDefault((PoolProcess p) => (from s in ((Process)p).SubProcesses
                                                                         where s is MultiPlateInstrumentProcess
                                                                         select s).Cast<MultiPlateInstrumentProcess>().Any((MultiPlateInstrumentProcess m) => otherProcessKeys.Contains(m.Key)));
                }
                if (val4 == null)
                {
                    val4 = new PoolProcess();
                    val4.Strategies.Clear();
                    ObservableCollection<ProcessExecutionStrategy> strategies2 = val4.Strategies;
                    ProcessExecutionStrategy val5 = new ProcessExecutionStrategy();
                    val5.Name = "None";
                    val5.Description = "Parameters can be changed on Source plate pool.";
                    strategies2.Add(val5);
                    val4.IsPrimary = false;
                    int num2 = parent.SubProcesses.IndexOf(((Process)this).Parent);
                    if (val3.SubProcesses.Count < num2)
                    {
                        val3.SubProcesses.Add((Process)(object)val4);
                    }
                    else
                    {
                        val3.SubProcesses.Insert(num2, (Process)(object)val4);
                    }
                }
                int num3 = ((Process)this).Parent.SubProcesses.IndexOf((Process)(object)this);
                if (((Process)val4).SubProcesses.Count < num3)
                {
                    ((Process)val4).SubProcesses.Add((Process)(object)val);
                }
                else
                {
                    ((Process)val4).SubProcesses.Insert(num3, (Process)(object)val);
                }
                return;
            }
            int num4 = ((Process)this).Parent.SubProcesses.IndexOf((Process)(object)this);
            if (val3.SubProcesses.Count < num4)
            {
                val3.SubProcesses.Add((Process)(object)val);
                return;
            }
            val3.SubProcesses.Insert(num4, (Process)(object)val);
            if (!parent.Parent.SubProcesses.Any((Process sp) => sp.Name == "Filter"))
            {
                val3.Name = "Filter";
            }
        }
    }
}
