using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TestTcpIpPort.Driver.Processes
{
    public class TestMessageBoxShowProcess : InstrumentProcess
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


        private string ThisCommandName = "TestMessageBoxShow";
        private string GetThisProcedureName()
        {
            return $"{InstrumentInstanceName}.{ThisCommandName}";
        }


        public TestMessageBoxShowProcess()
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
                Instrument instrument = ((IEnumerable<Instrument>)program.Instruments).FirstOrDefault<Instrument>(
                (Func<Instrument, bool>)(i => i is TestTcpIpPortInstrument));

                InstrumentCommand instrumentCommand = base.CreateCommand(ThisCommandName);
                 
                //这种SequentialWorkflow方式可以，  BranchingWorkflow也可以。
                //Procedure procedure = base.CreateProcedure(procedureName); 
                //SequentialWorkflow sequentialWorkflow = new SequentialWorkflow();
                //sequentialWorkflow.AddToSequence((WorkFlow)new WorkflowCommandHandler()
                //{
                //    Command = (Command)instrumentCommand
                //});

                //procedure.AddWorkflow(sequentialWorkflow);


                WhileLoopWorkflow whileLoopWorkflow1 = new WhileLoopWorkflow()
                {
                    LoopType = (TypeOfLoop)0
                };//初始化5次

                whileLoopWorkflow1.Sequence.AddToSequence((WorkFlow)new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                //最简单直接的方式-测试
                base.CreateProcedure(procedureName).AddWorkflow(whileLoopWorkflow1);


                ////最简单直接的方式-测试
                //base.CreateProcedure(procedureName).AddWorkflow(new WorkflowCommandHandler
                //{
                //    Command = instrumentCommand
                //});


                //instrumentCommand.IsAsyncronous = true;----异步
                //instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);---延时
                //同名
                //string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
                //if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
                //{
                //    base.CreateProcedure(startProcedureName).AddWorkflow(new WorkflowCommandHandler
                //    {
                //        Command = instrumentCommand
                //    });
                //}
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
