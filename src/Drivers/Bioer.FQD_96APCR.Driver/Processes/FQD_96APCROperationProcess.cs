using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using BioFoundry.Controls.Languages;

namespace Bioer.FQd_96APCR.Driver.Processes
{
    public class FQD_96APCROperationProcess : InstrumentProcess
    {
        public string operationPCRName => InstrumentInstanceName + "." + LanguageManager.Instance.GetLangValue("Operation PCR");
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public FQD_96APCROperationProcess()
        {
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = LanguageManager.Instance.GetLangValue("Operation PCR");
            base.ImageSource = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                 new ProcessExecutionStrategy
                    {
                        Name = LanguageManager.Instance.GetLangValue("Operation PCR"),
                        Description = LanguageManager.Instance.GetLangValue("make sure the door of PCR is opened"),
                        Parameters = new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {

                                new BooleanVariable("Need Open", initialValue: true)
                                {
                                    HelpText = "If true, system must check the door was opened"
                                }

                            }
                        }
                    }

            };

        }

        public override void OnBeginProgramUpdate(Program program)
        {
            if (!program.Procedures.Any((Procedure p) => p.Title == operationPCRName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Operation PCR")).CreateNewInstance() as InstrumentCommand;


                Procedure procedure = base.CreateProcedure(operationPCRName);


                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

            }

        }

        public override List<string> GetRunProcedureNames()
        {
            return new List<string>
            {
                operationPCRName
            };
        }

    }

    #region 废弃

    //   public class FQD_96APCROperationProcess : InstrumentProcess
    //{  
    //       public FQD_96APCROperationProcess()
    //	{

    //           base.Category = 0;
    //		base.Name = "Operation";
    //		base.ImageSource = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR.png";
    //		this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
    //		{
    //			new ProcessExecutionStrategy
    //			{
    //				Name = "Current Setting",
    //				Description = "Operations the current plate.",
    //				Parameters = new Parameters
    //				{
    //					Variables = new ObservableCollection<VariableBase>
    //					{
    //						new NumberVariable("Timeout (sec)", false, 30.0, double.MaxValue)
    //						{
    //							HelpText = "The amount of time in seconds that is allotted to the Operation command before a timeout error is thrown."
    //						}
    //					}
    //				}
    //			},
    //			new ProcessExecutionStrategy
    //			{
    //				Name = "Fixed Time and Temp",
    //				Description = "Operations a plate using the time and temp specified.",
    //				Parameters = new Parameters
    //				{
    //					Variables = new ObservableCollection<VariableBase>
    //					{
    //						new NumberVariable("Time in Seconds", false, 0.5, 12.0, 1.2)
    //						{
    //							HelpText = "The time in seconds to Operation the plate for."
    //						},
    //						new NumberVariable("Temperature in Celsius", true, 20.0, 235.0, 172.0)
    //						{
    //							HelpText = "The temperature in Celsius at which to Operation the plate."
    //						},
    //						new NumberVariable("Timeout (sec)", false, 30.0, double.MaxValue)
    //						{
    //							HelpText = "The amount of time in seconds that is allotted to the Operation command before a timeout error is thrown."
    //						}
    //					}
    //				}
    //			}
    //		};
    //	}

    //	public override void OnBeginProgramUpdate(Program program)
    //	{
    //		base.OnBeginProgramUpdate(program);
    //		//if (!program.Variables.Any((VariableBase v) => v.Name == "Timeout (sec)"))
    //		//{
    //		//	program.Variables.Add(new NumberVariable("Timeout (sec)", true));
    //		//}
    //		//if (!program.Variables.Any((VariableBase v) => v.Name == "Time in Seconds"))
    //		//{
    //		//	program.Variables.Add(new NumberVariable("Time in Seconds", false, 0.5, 12.0, 1.2)
    //		//	{
    //		//		InitialValue = 1.2.ToString()
    //		//	});
    //		//}
    //		//if (!program.Variables.Any((VariableBase v) => v.Name == "Temperature in Celsius"))
    //		//{
    //		//	program.Variables.Add(new NumberVariable("Temperature in Celsius", true, 20.0, 235.0, 172.0)
    //		//	{
    //		//		InitialValue = 172.ToString()
    //		//	});
    //		//}

    //           //string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
    //           //if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
    //           //{
    //           //    //InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Set Temperature").CreateNewInstance() as InstrumentCommand;
    //           //    //instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Temp").BaseValue = "{Temperature in Celsius}";
    //           //    //InstrumentCommand instrumentCommand2 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Set Operation Time").CreateNewInstance() as InstrumentCommand;
    //           //    //instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Time").BaseValue = "{Time in Seconds}";
    //           //    BranchingWorkflow branchingWorkflow = new BranchingWorkflow
    //           //    {
    //           //        Evaluation = new VariableEvaluation
    //           //        {
    //           //            Left = "Strategy",
    //           //            Right = "Fixed Time and Temp",
    //           //            Evaluator = 0,
    //           //            LeftType = Identifier.Variable,
    //           //            RightType = 0
    //           //        }
    //           //    };
    //               InstrumentCommand instrumentCommand3 = base.CreateCommand("Operation PCR");
    //               instrumentCommand3.IsAsyncronous = true;
    //		//instrumentCommand3.InputParameters.SetValue<string>("Timeout (sec)", "{Timeout (sec)}");
    //		//instrumentCommand3.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);
    //		//this.SetUseEstimatedProcessTime(instrumentCommand3);

    //		// InstrumentCommand closeDoorCommand = base.CreateCommand(LanguageManager.Instance.GetLangValue("Close Door"));
    //		//// closeDoorCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(8);

    //		// InstrumentCommand openDoorCommand = base.CreateCommand(LanguageManager.Instance.GetLangValue("Open Door"));
    //		//// openDoorCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(8);

    //		//branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
    //		//{
    //		//    Command = instrumentCommand
    //		//});
    //		//branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
    //		//{
    //		//    Command = instrumentCommand2
    //		//});
    //		Procedure procedure = base.CreateProcedure(startProcedureName);
    //		procedure.AddWorkflow(branchingWorkflow);


    //		//procedure.AddWorkflow(new WorkflowCommandHandler
    //		//{
    //		//    Command = closeDoorCommand
    //		//});
    //		procedure.AddWorkflow(new WorkflowCommandHandler
    //			{
    //				Command = instrumentCommand3
    //			});

    //			//procedure.AddWorkflow(new WorkflowCommandHandler
    //   //            {
    //   //                Command = openDoorCommand
    //   //            });
    //           }
    //       }

    //	//protected override ProcessStatus GetStatusInternal()
    //	//{
    //	//	return base.GetStatusInternal();
    //	//}

    //	//private void SetUseEstimatedProcessTime(Command command)
    //	//{
    //	//	PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
    //	//	if (propertyInfo != null)
    //	//	{
    //	//		propertyInfo.SetValue(command, true, null);
    //	//	}
    //	//}

    //	//public override void OnAddedToProcess()
    //	//{
    //	//	base.OnAddedToProcess();
    //	//	InstrumentProcess openDoorProcess = new FQD_96APCROpenDoorProcess();
    //	//	openDoorProcess.Instrument = Instrument;
    //	//	WorkcellProcess workcellProcess = Parent as WorkcellProcess;
    //	//	if (workcellProcess == null && Parent != null)
    //	//	{
    //	//		workcellProcess = Parent.Parent as WorkcellProcess;
    //	//	}
    //	//	if (workcellProcess != null)
    //	//	{
    //	//		InstrumentProcess instProcess = null;
    //	//		if (!workcellProcess.StartupProcess.SubProcesses.Any((p) => (instProcess = p as InstrumentProcess) != null && instProcess.Instrument == Instrument))
    //	//		{
    //	//			workcellProcess.StartupProcess.SubProcesses.Insert(0, openDoorProcess);
    //	//		}
    //	//	}

    //	//}


    //}
    #endregion


}
