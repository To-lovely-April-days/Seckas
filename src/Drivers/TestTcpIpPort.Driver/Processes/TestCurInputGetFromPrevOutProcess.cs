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
   
    public class TestCurInputGetFromPrevOutProcess : InstrumentProcess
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


        private string ThisCommandName = "TestCurInputGetFromPrevOut";
        private string GetThisProcedureName()
        {
            return $"{InstrumentInstanceName}.{ThisCommandName}";
        }


        public TestCurInputGetFromPrevOutProcess()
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
                        //本命令无参，只是直接从参数统一的内存中获取到上一次返回值得输出参数，作为本次的计算参数。
                        //将上一次输出 和这一次的输入 通过统一内存 连接在一起。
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


                #region 入参

                //构造参数-----占位符--------注意---{param1} 最终主程序会 替换掉这个{},同时更新里面具体的值，--这里只是一个占位符号 --会被替换具体的值
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => { return v.Name == "resp"; }).BaseValue = "{resp}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => { return v.Name == "success"; }).BaseValue = "{success}";

                #endregion


                #region 出参


                #endregion

               
                base.CreateProcedure(procedureName).AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                //instrumentCommand.IsAsyncronous = true;----异步
                //instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);---延时 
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
