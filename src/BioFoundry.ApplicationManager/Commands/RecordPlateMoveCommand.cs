using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Commands
{
    [Export(typeof(Command))]
    public class RecordPlateMoveCommand : Command
    {
        private IMessagingService MessagingService;

        private ProgramManager ProgramManagerPrivate;

        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public RecordPlateMoveCommand()
        {
            base.Name = "Record Plate Move";
            PaletteIndex = 5.0;
            base.Info = "Moves a barcode between variables and sends a PlateMovementMessage. If 'Only Send Message' is checked, then the move message will be published but no changes will be made to the variables";
            base.ImageLocation = "/BioFoundry.ApplicationManager;component/Images/MovePlate64.png";
            base.InputParameters.Variables.Add(new StringVariable("Source Nest"));
            base.InputParameters.Variables.Add(new StringVariable("Destination Nest"));
            base.ViewKey = GetType().ToString();
            BootStrapper.GetInstance<ViewProvider>().RegisterViewBuilder(base.ViewKey, delegate (ViewContext v, object c)
            {
                if (v == ViewContext.Properties)
                {
                    MovePlateParametersView movePlateParametersView = new MovePlateParametersView();
                    MovePlateParametersViewModel movePlateParametersViewModel2 = (MovePlateParametersViewModel)(movePlateParametersView.DataContext = new MovePlateParametersViewModel(c as RecordPlateMoveCommand));
                    return new CommandPropertiesTabControlView(movePlateParametersView, c as Command);
                }
                return (c as Command).Name;
            });
        }

        public override void Execute()
        {
            string sourceNest = base.InputParameters.GetValue<string>("Source Nest");
            string destinationNest = base.InputParameters.GetValue<string>("Destination Nest");
            StringVariable obj = (ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == sourceNest).FirstOrDefault() as StringVariable) ?? throw new InvalidOperationException("Source nest variable named '" + sourceNest + "' could not be found");
            StringVariable stringVariable = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == destinationNest).FirstOrDefault() as StringVariable;
            if (stringVariable == null)
            {
                throw new InvalidOperationException("Destination nest variable named '" + destinationNest + "' could not be found");
            }
            string baseValue = obj.BaseValue;
            if (string.IsNullOrEmpty(baseValue))
            {
                throw new InvalidOperationException("Source nest variable was blank");
            }
            stringVariable.BaseValue = baseValue;
            obj.BaseValue = string.Empty;
            try
            {
                VariableBase workcellProcessVariable = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
                if (workcellProcessVariable == null)
                {
                    throw new InvalidOperationException("Record Plate Move Command could not find a variable named '" + VariableNameHelper.CurrentWorkcellProcessVariableName + "'");
                }
                VariableBase plateProcessVariable = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
                if (plateProcessVariable == null)
                {
                    throw new InvalidOperationException("Record Plate Move Command could not find a variable named '" + VariableNameHelper.CurrentPlateProcessVariableName + "'");
                }
                WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.Where((WorkcellProcess a) => a.Name == workcellProcessVariable.BaseValue).FirstOrDefault();
                if (workcellProcess == null)
                {
                    throw new InvalidOperationException("Record Plate Move Command could not find a workcell process named '" + workcellProcessVariable.BaseValue + "'");
                }
                Process process = workcellProcess.SubProcesses.Where((Process p) => p.Name == plateProcessVariable.BaseValue).FirstOrDefault();
                if (process == null && workcellProcess.StartupProcess.Name == plateProcessVariable.Name)
                {
                    process = workcellProcess.StartupProcess;
                }
                if (process == null && workcellProcess.ShutdownProcess.Name == plateProcessVariable.Name)
                {
                    process = workcellProcess.ShutdownProcess;
                }
                if (process == null)
                {
                    throw new InvalidOperationException("Record Plate Move Command could not find a plate process named '" + plateProcessVariable.BaseValue + "'");
                }
                Instrument instrument = null;
                Instrument instrument2 = null;
                List<Instrument> list = new List<Instrument>();
                foreach (Instrument instrument3 in ProgramManager.CurrentProgram.Instruments)
                {
                    if (instrument3 is IRobotInstrument)
                    {
                        list.Add(instrument3);
                    }
                }
                if (!TryGetInstrumentAsRobot(sourceNest, list, out instrument) && !TryGetInstrumentFromNestName(sourceNest, process, out instrument) && !TryGetInstrumentFromCurrentInstrumentProcess(usePreviousProcess: true, process, out instrument))
                {
                    throw new InvalidOperationException("Record Plate Move Command could not find the source instrument with a nest named '" + sourceNest + "' in the plate process '" + process.Name + ". Also failed to identify it as a robot or from the current instrument process variable.");
                }
                if (!TryGetInstrumentAsRobot(destinationNest, list, out instrument2) && !TryGetInstrumentFromNestName(destinationNest, process, out instrument2) && !TryGetInstrumentFromCurrentInstrumentProcess(usePreviousProcess: false, process, out instrument2))
                {
                    throw new InvalidOperationException("Record Plate Move Command could not find the source instrument with a nest named '" + destinationNest + "' in the plate process '" + process.Name + ". Also failed to identify it as a robot or from the current instrument process variable.");
                }
                PlateMoveMessage message = new PlateMoveMessage(this, instrument.InstanceName, sourceNest, instrument2.InstanceName, destinationNest, baseValue, workcellProcessVariable.BaseValue, plateProcessVariable.BaseValue);
                Log.Trace("Plate Move: " + baseValue + "," + instrument.InstanceName + "," + sourceNest + "," + instrument2.InstanceName + "," + destinationNest);
                if (MessagingService == null)
                {
                    MessagingService = BootStrapper.GetInstance<IMessagingService>();
                }
                MessagingService.SafePublish(message);
            }
            catch (Exception ex)
            {
                Log.Trace(LanguageManager.Instance.GetLangValue("Could not publish PlateMoveMessage during Record Plate Move Command:") + ex.Message);
            }
        }

        private bool TryGetInstrumentAsRobot(string nest, List<Instrument> robots, out Instrument instrument)
        {
            if (robots.Any((Instrument r) => "Plate On " + r.InstanceName == nest))
            {
                instrument = robots.Where((Instrument r) => "Plate On " + r.InstanceName == nest).First();
                return true;
            }
            instrument = null;
            return false;
        }

        private bool TryGetInstrumentFromNestName(string nest, Process plateProcess, out Instrument instrument)
        {
            InstrumentProcess instrumentProcess = (from p in plateProcess.SubProcesses.Concat(plateProcess.SubProcesses.Where((Process p) => p is PoolProcess).SelectMany((Process p) => p.SubProcesses))
                                                   where p.GetNestVariableName() == nest
                                                   select p).FirstOrDefault() as InstrumentProcess;
            if (instrumentProcess != null)
            {
                instrument = instrumentProcess.Instrument;
                return true;
            }
            instrument = null;
            return false;
        }

        private bool TryGetInstrumentFromCurrentInstrumentProcess(bool usePreviousProcess, Process plateProcess, out Instrument instrument)
        {
            VariableBase currentProcessVariable = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Current Instrument Process").FirstOrDefault();
            if (currentProcessVariable != null)
            {
                InstrumentProcess instrumentProcess = (from p in plateProcess.SubProcesses.Concat(plateProcess.SubProcesses.Where((Process p) => p is PoolProcess).SelectMany((Process p) => p.SubProcesses))
                                                       where p.Name == currentProcessVariable.BaseValue
                                                       select p).FirstOrDefault() as InstrumentProcess;
                if (instrumentProcess != null)
                {
                    if (!usePreviousProcess)
                    {
                        instrument = instrumentProcess.Instrument;
                        return true;
                    }
                    List<Process> list = (from o in plateProcess.SubProcesses.Concat(plateProcess.SubProcesses.Where((Process p) => p is PoolProcess).SelectMany((Process p) => p.SubProcesses))
                                          where o is InstrumentProcess
                                          select o).ToList();
                    int num = list.IndexOf(instrumentProcess) - 1;
                    if (num >= 0)
                    {
                        InstrumentProcess instrumentProcess2 = list[num] as InstrumentProcess;
                        if (instrumentProcess2 != null)
                        {
                            instrument = instrumentProcess2.Instrument;
                            return true;
                        }
                    }
                }
            }
            instrument = null;
            return false;
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            base.RenameVariableReferences(oldName, newName);
            foreach (VariableBase item in base.InputParameters.Variables.Where((VariableBase v) => v.BaseValue.Contains(oldName)))
            {
                item.BaseValue = item.BaseValue.Replace(oldName, newName);
            }
        }

        public override void SimulateExecution()
        {
            Execute();
        }

        public override Command CreateNewInstance()
        {
            return new RecordPlateMoveCommand();
        }

        public override string ToString()
        {
            string value = base.InputParameters.GetValue<string>("Source Nest");
            string value2 = base.InputParameters.GetValue<string>("Destination Nest");
            return "Record plate move from " + value + " to " + value2;
        }
    }
}
