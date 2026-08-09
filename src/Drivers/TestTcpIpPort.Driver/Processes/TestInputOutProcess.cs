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
    public class TestInputOutProcess : InstrumentProcess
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


        private string ThisCommandName = "TestInputOut";
        private string GetThisProcedureName()
        {
            return $"{InstrumentInstanceName}.{ThisCommandName}";
        }


        public TestInputOutProcess()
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
                        //在run 界面上显示的 参数--可以手动输入的---此Strategy的参数后面被“同名”拿来给command的参数赋值。
                        Variables = new ObservableCollection<VariableBase>
                        {

                            //入参--Strategy的参数---手动输入的位置---------------如果不需要手动输入，这里不需要填写。
                              new StringVariable("param1")
                                {
                                    HelpText="第一个参数"
                                },
                                new StringVariable("param2")
                                {
                                    HelpText="第二个参数"
                                }
                        }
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
                instrumentCommand.IsAsyncronous = true;

                #region 入参


                //先验证参数----统一的参数内存位置

                if (!program.Variables.Any((v) => v.Name == "param1"))
                {
                    program.Variables.Add(new StringVariable("param1"));
                }
                if (!program.Variables.Any((v) => v.Name == "param2"))
                {
                    program.Variables.Add(new StringVariable("param2"));
                }



                //构造参数-----占位符--------注意---{param1} 最终主程序会 替换掉这个{},同时更新里面具体的值，--这里只是一个占位符号 --会被替换具体的值
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => { return v.Name == "param1"; }).BaseValue = "{param1}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => { return v.Name == "param2"; }).BaseValue = "{param2}";

                #endregion


                #region 出参


                //若要返回值被放入到engine统一的变量内存中，这里一定要设置映射关系。 依靠映射关系来找到的。
                //主程序写法：循环返回值，根据这里的映射关系，把第1个Get("resp")当做返回值item，然后得到item的OutputMappedToGlobalVariable匹配关系---找到对应的{resp}，去掉{}后为resp--然后把engine统一的变量内存中key为resp的basevalue值赋值上去。
                instrumentCommand.OutputParameters.Get("resp").OutputMappedToGlobalVariable = "{resp}";
                instrumentCommand.OutputParameters.Get("success").OutputMappedToGlobalVariable = "{success}";


                //既然主程序要存储这个返回值，那必须有对应的key才行。
                if (!program.Variables.Any((v) => v.Name == "resp"))
                {
                    program.Variables.Add(new StringVariable("resp"));
                }
                if (!program.Variables.Any((v) => v.Name == "success"))
                {
                    program.Variables.Add(new BooleanVariable("success"));
                }

                #endregion 



                //WhileLoopWorkflow whileLoopWorkflow1 = new WhileLoopWorkflow()
                //{
                //    LoopType = (TypeOfLoop)2
                //};




                //最简单直接的方式-测试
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
