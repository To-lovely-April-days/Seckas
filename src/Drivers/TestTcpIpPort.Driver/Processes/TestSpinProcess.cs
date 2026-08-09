using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using DocumentFormat.OpenXml.InkML;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace TestTcpIpPort.Driver.Processes
{

    public class TestSpinProcess : InstrumentProcess
    {
       

        private string ThisCommandName = "TestSpinProcess";
        private string GetThisProcedureName()
        {
            return $"{InstrumentInstanceName}.{ThisCommandName}";
        }


        public TestSpinProcess()
        {
            //必须初始化为 ProcessCategory.NonPlateProcess;
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = $"{ThisCommandName} Process";
            base.ImageSource = "pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Startegy",
                    Description = $"Executes the {ThisCommandName} process.",
                    Parameters = new Parameters
                    { 
                        //本命令无参
                    }
                }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            //base.OnBeginProgramUpdate(program);

            string procedureName = GetThisProcedureName(); //必须要同名--特别尴尬  
                                                           //最简单直接的方式-测试
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                //找到指定的 instrument仪器
                Instrument instrument = ((IEnumerable<Instrument>)program.Instruments).FirstOrDefault<Instrument>(
                (Func<Instrument, bool>)(i => i is TestTcpIpPortInstrument));

                //创建指定的command
                InstrumentCommand instrumentCommand = base.CreateCommand(ThisCommandName);
                instrumentCommand.IsAsyncronous = true;//----异步
                SetUseEstimatedProcessTime(instrumentCommand);
                instrumentCommand.UseProcessTimeForEstimatedDuration = true;

                base.CreateProcedure(procedureName).AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

             
                //instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(1000 * 5.0);//延时 
            }
        }
        public bool BalancePlateRequired { get; set; }


        ///// <summary>
        ///// 必须要写
        ///// </summary>
        ///// <returns></returns>
        //protected override ProcessStatus GetStatusInternal()
        //{
        //    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
        //    return ProcessStatus.NotApplicable;
        //}

        //protected override ProcessStatus GetStatusInternal()
        //{  
        //    ProcessStatus statusInternal = base.GetStatusInternal();
        //    BalancePlateRequired = false;
        //    if (statusInternal == ProcessStatus.ReadyToTakeOrGivePlate || statusInternal == ProcessStatus.ReadyToTakePlate || statusInternal == ProcessStatus.ReadyToGivePlate)
        //    {
        //        VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
        //        VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
        //        if (variableBase == null)
        //        {
        //            throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
        //        }
        //        if (variableBase2 == null)
        //        {
        //            throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
        //        }
        //        if (SelectedStrategy.Name == "Bucket 1 Only")
        //        {
        //            bool orDefault = SelectedStrategy.Parameters.GetOrDefault("Require Balance Plate", value: false);
        //            if (string.IsNullOrEmpty(variableBase.BaseValue))
        //            {
        //                if (orDefault && string.IsNullOrEmpty(variableBase2.BaseValue))
        //                {
        //                    BalancePlateRequired = true;
        //                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for balance plate.");
        //                    return ProcessStatus.Busy;
        //                }
        //                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, nest variable Empty");
        //                return ProcessStatus.ReadyToTakePlate;
        //            }
        //            if (IsInProcess(variableBase.BaseValue) && CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue))
        //            {
        //                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, nest variable occupied by '" + variableBase.BaseValue + "'");
        //                return ProcessStatus.ReadyToGivePlate;
        //            }
        //            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
        //            return ProcessStatus.Busy;
        //        }
        //        if (!string.IsNullOrEmpty(variableBase.BaseValue) && !IsInProcess(variableBase.BaseValue))
        //        {
        //            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate on Bucket 1 does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
        //            return ProcessStatus.Busy;
        //        }
        //        if (!string.IsNullOrEmpty(variableBase.BaseValue))
        //        {
        //            if (!string.IsNullOrEmpty(variableBase2.BaseValue))
        //            {
        //                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, both buckets full");
        //                return ProcessStatus.ReadyToGivePlate;
        //            }
        //            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, bucket 2 Empty");
        //            return ProcessStatus.ReadyToTakePlate;
        //        }
        //        if (!string.IsNullOrEmpty(variableBase2.BaseValue))
        //        {
        //            if (!IsInProcess(variableBase2.BaseValue))
        //            {
        //                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate on Bucket 2 does not belong to this process. Barcode: '" + variableBase2.BaseValue + "'");
        //                return ProcessStatus.Busy;
        //            }
        //            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, ready to unload bucket 2");
        //            return ProcessStatus.ReadyToGivePlate;
        //        }
        //        //if (base.Parent is PoolProcess)
        //        //{
        //        //    foreach (HiGSpinProcess item in (base.Parent as PoolProcess).SubProcesses.Where((Process p) => p.Name != base.Name && p is HiGSpinProcess).Cast<HiGSpinProcess>())
        //        //    {
        //        //        if (item.Instrument.Status != InstrumentStatus.Error && item.Instrument.Status != InstrumentStatus.Locked)
        //        //        {
        //        //            Tuple<string, string> platesOnNests = item.GetPlatesOnNests();
        //        //            if (!string.IsNullOrEmpty(platesOnNests.Item1) && string.IsNullOrEmpty(platesOnNests.Item2) && item.GetStatus() == ProcessStatus.ReadyToTakePlate)
        //        //            {
        //        //                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Other centrifuge is waiting for second plate. Instrument reports ready, bucket 1 Empty");
        //        //                return ProcessStatus.Busy;
        //        //            }
        //        //        }
        //        //    }
        //        //}
        //        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, bucket 1 Empty");
        //        return ProcessStatus.ReadyToTakePlate;
        //    }
        //    return statusInternal;
        //}


        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }

        /// <summary>
        /// 必须要写，而且要同名
        /// </summary>
        /// <returns></returns>
        public override List<string> GetRunProcedureNames()
        {
            string item = GetThisProcedureName();
            return new List<string>
            {
                item
            };
        }

        public override void OnAddedToProcess()
        {
            //base.OnAddedToProcess();
        }
    }
}
