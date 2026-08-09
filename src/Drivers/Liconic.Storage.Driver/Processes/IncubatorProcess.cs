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
    public class IncubatorProcess : InstrumentProcess 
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


        private string ThisCommandName = "ExecIncubator";
        private string GetThisProcedureName()
        {
            return $"{InstrumentInstanceName}.{ThisCommandName}";
        }



        private const string StrategyTimeName = "Time (min)";

        private const string StrategyShelfName = "Shelf";

        private const string StrategyBarcodeName = "Barcode";

        private const string StrategyGotPlateName = "Got Plate"; 

        public override bool ProvidesBarcode => true;

        public IncubatorProcess()
        {
            //必须初始化为 ProcessCategory.NonPlateProcess;
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = $"{ThisCommandName}";
            base.ImageSource = "pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Startegy",
                    Description = $"Executes the {ThisCommandName} process.",
                  Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Time (min)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Time in minutes to hold the plate"
                            },
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in which to hold the plate. Blank indicates 'any zone'"
                            },
                            new NumberVariable("Acceptable Deviation (min)", isInteger: false, 0.0, double.MaxValue, 5.0)
                            {
                                HelpText = "Number of minutes after desired end of incubation before plate is considered invalid. No effect if Cancel Deviant Plates is unchecked"
                            },
                            new BooleanVariable("Cancel Deviant Plates", initialValue: false)
                            {
                                HelpText = "If true then plates that go over incubation time by more than the 'acceptable deviation' amount will be canceled"
                            }
                        }
                    }
                }
            };
        }

        public override TimeSpan GetIncubationTime()
        {
            return TimeSpan.FromMinutes(SelectedStrategy.Parameters.GetValue<double>("Time (min)"));
        }



        public override void OnBeginProgramUpdate(Program program)
        {

            //3步走
            //1.load 进来
            //2.register palte in incubator
            //3.get出去 


            if (!program.Variables.Any((v) => v.Name == "Hotel Name"))
            {
                program.Variables.Add(new StringVariable("Hotel Name"));
            }
            if (!program.Variables.Any((v) => v.Name == "Zone"))
            {
                program.Variables.Add(new StringVariable("Zone"));
            }
            if (!program.Variables.Any((v) => v.Name == "Shelf"))
            {
                program.Variables.Add(new NumberVariable("Shelf"));
            }
            if (!program.Variables.Any((v) => v.Name == "Barcode"))
            {
                program.Variables.Add(new StringVariable("Barcode"));
            }
            if (!program.Variables.Any((v) => v.Name == "Time (min)"))
            {
                program.Variables.Add(new NumberVariable("Time (min)"));
            }

            //base.OnBeginProgramUpdate(program);

            string procedureName = GetThisProcedureName(); //必须要同名--特别尴尬  
                                                           //最简单直接的方式-测试
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                //找到指定的 instrument仪器

                Instrument instrument = ((IEnumerable<Instrument>)program.Instruments).FirstOrDefault<Instrument>(
                (Func<Instrument, bool>)(i => i is IncubatorInstrument));
                Procedure procedure = CreateProcedure(procedureName);
                {
                    //Load Plate
                    InstrumentCommand cmdLoad = Instrument.Commands.First((InstrumentCommand c) => c.Name == "Load Plate")
                        .CreateNewInstance() as InstrumentCommand;
                    cmdLoad.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel Name").BaseValue = "{Hotel Name}";
                    cmdLoad.InputParameters.Variables.First((VariableBase v) => v.Name == "Shelf").BaseValue = "{Shelf}";
                    cmdLoad.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{Barcode}";
                    cmdLoad.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "Barcode";
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = cmdLoad
                    });
                }

                {
                    InstrumentCommand cmdincu = Instrument.Commands.First((c) => c.Name == "Register Incubation").CreateNewInstance()
                        as InstrumentCommand;
                    cmdincu.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{Barcode}";
                    cmdincu.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                    cmdincu.InputParameters.Variables.First((v) => v.Name == "Incubation Time (min)").BaseValue = "{Time (min)}";
                    cmdincu.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                    cmdincu.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";

                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = cmdincu
                    });
                }

                {
                    InstrumentCommand cmdGetOut = Instrument.Commands.First((c) => c.Name == "Get Plate").CreateNewInstance()
                 as InstrumentCommand;
                    cmdGetOut.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel Name").BaseValue = "{Hotel Name}";
                    cmdGetOut.InputParameters.Variables.First((VariableBase v) => v.Name == "Shelf").BaseValue = "{Shelf}";
                    cmdGetOut.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "Barcode";

                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = cmdGetOut
                    });
                }

                 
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
 