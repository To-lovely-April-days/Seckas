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


namespace Liconic.Storage.Driver.Processes
{
    public class HoldProcess : InstrumentProcess
    {
        /// <summary>
        /// 必须要写
        /// </summary>
        /// <returns></returns>
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }


        private string ThisCommandName = "IncubatorProcess";
        private string GetThisProcedureName()
        {
            return $"{InstrumentInstanceName}.{ThisCommandName}";
        }


        public HoldProcess()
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
                (Func<Instrument, bool>)(i => i is IncubatorInstrument));

                //创建指定的command
                InstrumentCommand instrumentCommand = base.CreateCommand(ThisCommandName);

                base.CreateProcedure(procedureName).AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                //instrumentCommand.IsAsyncronous = true;----异步
                //instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(1000 * 5.0);//延时 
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