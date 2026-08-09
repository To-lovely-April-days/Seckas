
using BioFoundry.ApplicationManager.Commands;
//using BioFoundry.ApplicationManager.Data;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.LiquidHandler.Deck;
using BioFoundry.LiquidHandler.Sequences;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
//using BioFoundry.ApplicationManager.ProcessManagement;
//using BioFoundry.ApplicationManager.RobotCore.v2;
using BioFoundry.ApplicationManager.Variables;
//using BioFoundry.ApplicationManager.Utilities.IO;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Services;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.Base.Common;
using Prism.Commands;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Processes;
using Sequence = BioFoundry.LiquidHandler.Sequences.Sequence;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;
using System.Diagnostics;
using Process = BioFoundry.ApplicationManager.Processes.Process;

namespace BioFoundry.LiquidHandler
{
    public class SequenceBasedLiquidHandlerInstrument : Instrument, ISequenceInstrument
    {
        public RuntimeDeckView2Model RuntimeDeckViewModel = new RuntimeDeckView2Model();
        public DeckLayout DeckLayout = new DeckLayout();
        public List<DeckLayout> DefaultDeckLayouts = new List<DeckLayout>();
        public const string RunSequenceActivitiesCommandName = "Run Sequence Activities";
        public const string MoveParametersCommandName = "Get Move Parameters";
        public const string SequenceNameVariableName = "Sequence Name";
        public const string ArmSequenceVariableName = "Arm Sequence";
        public const string NestVariableNameVariableName = "Nest Variable Name";
        public const string TimeoutMinVariableName = "Timeout (min)";
        public const string ProtocolNameVariableName = "Protocol Name";
        private SequenceErrorCorrectionWindow _seqErrorCorrectionWindow;
        private SequenceManager SequenceManagerPrivate;
        private ProgramManager ProgramManagerPrivate;
        private string ErrorMessagePrivate;
        private string MessagePrivate;
        private bool RestartStepOnContinuePrivate;
        private ObservableCollection<SequenceStep> SequenceStepsPrivate;
        private int StepOnContinuePrivate;
        private string NameOfSequenceBeingRecoveredPrivate;
        private RuntimeDataManager RuntimeDataManagerPrivate;

        public string GetDeckLayoutFileName(string instanceName) => this.ProgramManager.CurrentProgram.RootFilePath + this.ProgramManager.CurrentProgram.DataFolder + "\\" + instanceName + "_Deck.xml";

        private void LoadDeck()
        {
            string deckLayoutFileName = this.GetDeckLayoutFileName(this.InstanceName);
            if (!File.Exists(deckLayoutFileName))
            {
                this.BuildDefaultDeck();
                this.SaveDeck();
            }
            try
            {
                this.DeckLayout = Serializer.DataContractDeserialize<DeckLayout>(deckLayoutFileName);
                this.OnDeckModified();
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Deserializing Deck Layout");
                int num = (int)MessageBox.Show("Error loading Deck Layout: " + ex.Message);
            }
        }

        private void SaveDeck()
        {
            try
            {
                Serializer.DataContractSerialize<DeckLayout>(this.DeckLayout, this.GetDeckLayoutFileName(this.InstanceName));
                this.OnDeckModified();
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Serializing Deck Layout");
                int num = (int)MessageBox.Show("Error saving Deck Layout: " + ex.Message);
            }
        }

        private void OnDeckModified()
        {
            this.TopDownImage = this.DeckLayout.DeckImageUri;
            ((WorkcellItem)this).WidthInMillimeters = this.DeckLayout.WidthInMM;
            ((WorkcellItem)this).HeightInMillimeters = this.DeckLayout.HeightInMM;
            this.Nests.Clear();
            foreach (Nest nest in (Collection<Nest>)this.DeckLayout.Nests)
                this.Nests.Add(nest.Name);
            this.BuildNestVariables();
            this.InitializeActiveView();
        }

        public void EditDeck()
        {
            DeckEditorViewModel deckEditorViewModel = new DeckEditorViewModel();
            this.LoadDeck();
            deckEditorViewModel.DeckLayout = this.DeckLayout;
            deckEditorViewModel.DefaultDeckLayouts = new ObservableCollection<DeckLayout>(this.DefaultDeckLayouts);
            if (!this.DefaultDeckLayouts.Any<DeckLayout>((Func<DeckLayout, bool>)(d => d.DeckImageUri == this.DeckLayout.DeckImageUri)))
                deckEditorViewModel.DefaultDeckLayouts.Add(new DeckLayout()
                {
                    Name = "Custom",
                    HeightInMM = this.DeckLayout.HeightInMM,
                    WidthInMM = this.DeckLayout.WidthInMM,
                    DeckImageUri = this.DeckLayout.DeckImageUri,
                    NestHeight = this.DeckLayout.NestHeight,
                    NestWidth = this.DeckLayout.NestWidth
                });
            deckEditorViewModel.UpdateDeckParameters = false;
            deckEditorViewModel.SelectedDeckBackground = deckEditorViewModel.DefaultDeckLayouts.FirstOrDefault<DeckLayout>((Func<DeckLayout, bool>)(i => i.DeckImageUri == this.DeckLayout.DeckImageUri));
            deckEditorViewModel.UpdateDeckParameters = true;
            DeckEditorWindow2 deckEditorWindow = new DeckEditorWindow2();
            deckEditorWindow.DataContext = (object)deckEditorViewModel;
            ((Window)deckEditorWindow).Owner = Application.Current.MainWindow;
            ((Window)deckEditorWindow).WindowStartupLocation = WindowStartupLocation.CenterOwner;
            bool? nullable = ((Window)deckEditorWindow).ShowDialog();
            if (nullable.HasValue && nullable.Value)
            {
                this.SaveDeck();
                CompositionManager instance = BootStrapper.GetInstance<CompositionManager>();
                instance.BuildTeachPoints();
                instance.BuildSequences();
            }
            else
                this.LoadDeck();
            this.OnPropertyChanged("");
        }

        public void BuildNestVariables()
        {
            foreach (Nest nest in (Collection<Nest>)this.DeckLayout.Nests)
            {
                string name = "Plate On " + this.InstanceName + " " + nest.Name;
                if (!((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).Any<VariableBase>((Func<VariableBase, bool>)(v => v.Name == name)))
                    this.ProgramManager.CurrentProgram.Variables.Add((VariableBase)new StringVariable(name));
            }
        }

        public virtual void BuildDefaultDeck()
        {
            DeckLayout deckLayout = this.DefaultDeckLayouts.FirstOrDefault<DeckLayout>();
            if (deckLayout != null)
                this.DeckLayout = new DeckLayout()
                {
                    DeckImageUri = deckLayout.DeckImageUri,
                    HeightInMM = deckLayout.HeightInMM,
                    WidthInMM = deckLayout.WidthInMM,
                    NestHeight = deckLayout.NestHeight,
                    NestWidth = deckLayout.NestWidth,
                    Nests = new ObservableCollection<Nest>((IEnumerable<Nest>)deckLayout.Nests)
                };
            else
                this.DeckLayout = new DeckLayout();
        }

        public override void OnInstrumentRenamed(
          string oldName,
          string newName,
          bool variables,
          bool sequences,
          bool teachPoints,
          bool procedures,
          bool commands,
          bool processes,
          bool tables)
        {
            base.OnInstrumentRenamed(oldName, newName, variables, sequences, teachPoints, procedures, commands, processes, tables);
            try
            {
                string deckLayoutFileName1 = this.GetDeckLayoutFileName(oldName);
                string deckLayoutFileName2 = this.GetDeckLayoutFileName(newName);
                File.Copy(deckLayoutFileName1, deckLayoutFileName2, true);
                File.Delete(deckLayoutFileName1);
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Renaming Sequence Based Liquid Handler.");
            }
            this.HandleRenamingOfDynamicStringOptionsProviderForSequences(oldName, newName);
        }

        public void InitializeActiveView()
        {
            this.RuntimeDeckViewModel.Nests.Clear();
            foreach (Nest nest in (Collection<Nest>)this.DeckLayout.Nests)
            {
                ObservableCollection<RuntimeNestInfo> nests = this.RuntimeDeckViewModel.Nests;
                RuntimeNestInfo runtimeNestInfo = new RuntimeNestInfo();
                runtimeNestInfo.Name = nest.Name;
                runtimeNestInfo.Barcode = "";
                runtimeNestInfo.Height = nest.Height;
                runtimeNestInfo.Width = nest.Width;
                runtimeNestInfo.X = nest.X;
                runtimeNestInfo.Y = nest.Y;
                nests.Add(runtimeNestInfo);
            }
            this.RuntimeDeckViewModel.DeckImageUri = this.DeckLayout.DeckImageUri;
            this.SubscribeToDeckBarcodeVariableChanges();
            this.ActiveTopDownView = (UserControl)new RuntimeDeckView2();
            this.ActiveTopDownView.DataContext = (object)this.RuntimeDeckViewModel;
        }

        public void SubscribeToDeckBarcodeVariableChanges()
        {
            foreach (RuntimeNestInfo nest in (Collection<RuntimeNestInfo>)this.RuntimeDeckViewModel.Nests)
            {
                string variableName = "Plate On " + this.InstanceName + " " + nest.Name;
                VariableBase variableBase = ((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == variableName));
                if (variableBase != null)
                {
                    nest.Variable = variableBase;
                    variableBase.PropertyChanged -= new PropertyChangedEventHandler(this.NestVariable_PropertyChanged);
                    variableBase.PropertyChanged += new PropertyChangedEventHandler(this.NestVariable_PropertyChanged);
                }
                nest.Barcode = this.ProgramManager.CurrentProgram.Parameters.GetOrDefault<string>(variableName, "");
            }
        }

        private void NestVariable_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            VariableBase variable = sender as VariableBase;
            if (variable == null || !(e.PropertyName == "BaseValue"))
                return;
            RuntimeNestInfo runtimeNestInfo = this.RuntimeDeckViewModel.Nests.FirstOrDefault<RuntimeNestInfo>((Func<RuntimeNestInfo, bool>)(n => n.Variable == variable));
            if (runtimeNestInfo != null)
                runtimeNestInfo.Barcode = variable.BaseValue;
        }

        public ISequenceDriver Driver { get; set; }

        [XmlIgnore]
        public SequenceManager SequenceManager
        {
            get
            {
                if (this.SequenceManagerPrivate == null)
                    this.SequenceManagerPrivate = new SequenceManager((Instrument)this);
                return this.SequenceManagerPrivate;
            }
            set
            {
                if (this.SequenceManagerPrivate == value)
                    return;
                this.SequenceManagerPrivate = value;
                this.OnPropertyChanged(nameof(SequenceManager));
            }
        }

        [XmlIgnore]
        public bool IsNotSimulated => !this.IsSelectivelySimulated && (this.ProgramManager.CurrentProgram == null || !this.ProgramManager.CurrentProgram.IsInSimulationMode);

        public ProgramManager ProgramManager
        {
            get
            {
                if (this.ProgramManagerPrivate == null)
                    this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                return this.ProgramManagerPrivate;
            }
        }

        public string ErrorMessage
        {
            get => this.ErrorMessagePrivate;
            set
            {
                if (!(this.ErrorMessagePrivate != value))
                    return;
                this.ErrorMessagePrivate = value;
                this.OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        public string Message
        {
            get => this.MessagePrivate;
            set
            {
                if (!(this.MessagePrivate != value))
                    return;
                this.MessagePrivate = value;
                this.OnPropertyChanged(nameof(Message));
            }
        }

        public string SequenceChosenByProcess { get; set; }

        [XmlIgnore]
        public bool RestartStepOnContinue
        {
            get => this.RestartStepOnContinuePrivate;
            set
            {
                if (this.RestartStepOnContinuePrivate == value)
                    return;
                this.RestartStepOnContinuePrivate = value;
                this.OnPropertyChanged(nameof(RestartStepOnContinue));
            }
        }

        public ObservableCollection<SequenceStep> SequenceSteps
        {
            get => this.SequenceStepsPrivate;
            set
            {
                if (this.SequenceStepsPrivate == value)
                    return;
                this.SequenceStepsPrivate = value;
                this.OnPropertyChanged(nameof(SequenceSteps));
            }
        }

        [XmlIgnore]
        public int StepOnContinue
        {
            get => this.StepOnContinuePrivate;
            set
            {
                if (this.StepOnContinuePrivate == value)
                    return;
                this.StepOnContinuePrivate = value;
                this.OnPropertyChanged(nameof(StepOnContinue));
            }
        }

        [XmlIgnore]
        public string NameOfSequenceBeingRecovered
        {
            get => this.NameOfSequenceBeingRecoveredPrivate;
            set
            {
                if (!(this.NameOfSequenceBeingRecoveredPrivate != value))
                    return;
                this.NameOfSequenceBeingRecoveredPrivate = value;
                this.OnPropertyChanged(nameof(NameOfSequenceBeingRecovered));
            }
        }

        public DelegateCommand<object> Continue { get; set; }

        [XmlIgnore]
        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
      
                if (this.RuntimeDataManagerPrivate == null)
                    this.RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                return this.RuntimeDataManagerPrivate;
            }
        }

        public SequenceBasedLiquidHandlerInstrument()
        {
            this.Description = "Sequence based liquid handling logic";
            this.Category = (InstrumentCategory)3;
            this.PropertiesButtons.Add(new PropertiesButton()
            {
                Name = "Sequences",
                ToolTip = "Define sequences for this liquid handler",
                Command = new XRelayCommand<object>((Action<object>)(o =>
                {
                    this.InitializeAdditionalStepTypes();
                    this.SequenceManager.SetUpSequences();
                }))
            });
            this.PropertiesButtons.Add(new PropertiesButton()
            {
                Name = "Edit Deck Layout",
                ToolTip = "Opens the deck layout editor.",
                Command = new XRelayCommand<object>((Action<object>)(o => this.EditDeck()))
            });
            this.RunTimeButton = new PropertiesButton()
            {
                Name = "Deck View",
                ToolTip = "Launch deck view window",
                Command = new XRelayCommand<object>((Action<object>)(o =>
                {
                    DeckLayoutWindow deckLayoutWindow = new DeckLayoutWindow();
                    deckLayoutWindow.Owner = Application.Current.MainWindow;
                    deckLayoutWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    deckLayoutWindow.Initialize(BootStrapCache.ProgramManager.CurrentProgram, (Instrument)this);
                    deckLayoutWindow.Show();
                }))
            };
            this.Nests.Clear();
            this.Nests.Add("Position 1");
            this.Nests.Add("Position 2");
            this.Nests.Add("Position 3");
            this.Nests.Add("Position 4");
            this.Nests.Add("Position 5");
            this.Nests.Add("Position 6");
            this.Nests.Add("Position 7");
            this.Nests.Add("Position 8");
            this.Nests.Add("Position 9");
            this.Continue = new DelegateCommand<object>((Action<object>)(c =>
            {
                Sequence sequence = this.SequenceManager.GetSequence(this.NameOfSequenceBeingRecovered);
                if (sequence != null && (this.StepOnContinue <= 0 || this.StepOnContinue > sequence.Steps.Count))
                {
                    int num = (int)MessageBox.Show(string.Format("The step number specified is '{0}', which is outside the acceptable range of 0 to {1} for sequence {2}.", (object)this.StepOnContinue, (object)sequence.Steps.Count, (object)this.NameOfSequenceBeingRecovered));
                }
                else
                    ((Window)this._seqErrorCorrectionWindow)?.Close();
            }));
        }

        public string CheckForCompatibilityWithAnySequence(string sequence)
        {
            if (sequence == "ANY")
            {
                sequence = this.SequenceChosenByProcess;
                if (string.IsNullOrWhiteSpace(sequence))
                    throw new InvalidOperationException("Chosen sequence is marked as ANY but no sequence was chosen by the process. To continue the Sequence property must be assigned correctly");
            }
            return !string.IsNullOrWhiteSpace(sequence) ? sequence : throw new InvalidOperationException("Chosen sequence is empty. The Sequence property must be assigned correctly");
        }

        public override void Initialize()
        {
            base.Initialize();
            this.SharedInitialize();
        }

        public virtual void InitializeAdditionalStepTypes()
        {
        }

        public override void SimulateInitialization()
        {
            base.SimulateInitialization();
            this.SharedInitialize();
        }

        private void SharedInitialize()
        {
            base.StopIsRequested = false;
            this.PauseHasBeenRequested = false;
            if (this.ProgramManager.CurrentProgram == null)
                return;
            this.InitializeActiveView();
            this.InitializeAdditionalStepTypes();
            this.SequenceManager.LoadSequences();
            this.SequenceManager.InitializeSequences();
        }
        /// <summary>
        /// StopIsRequested 只有按了停止，才会为true，为true则调用driver上的停止方法【自己写的--接口约束为stop函数---driver自己要实现】
        /// </summary>
        public override bool StopIsRequested
        {
            get => base.StopIsRequested;
            set
            {
                base.StopIsRequested = value;
                if (!value || this.Driver == null)
                    return;
                this.Driver.Stop();
            }
        }

        public override void Shutdown()
        {
            base.Shutdown();
            this.Driver.ShutDown();
        }

        public override IEnumerable<Procedure> BuildProcedures( Program program,  IRobotInstrument robotInstrument)
        {
            //Program program1;
            if (!((IEnumerable<VariableBase>)program.Variables).Any<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Arm Sequence")))
                program.Variables.Add((VariableBase)new StringVariable("Arm Sequence"));
            if (!((IEnumerable<VariableBase>)program.Variables).Any<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Sequence Name")))
                program.Variables.Add((VariableBase)new StringVariable("Sequence Name"));
            if (!((IEnumerable<VariableBase>)program.Variables).Any<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Nest Variable Name")))
                program.Variables.Add((VariableBase)new StringVariable("Nest Variable Name"));
            string getProcedureName = "Get Plate From " + this.InstanceName;
            //IRobotInstrument irobotInstrument;
            if (!((IEnumerable<Procedure>)program.Procedures).Any<Procedure>((Func<Procedure, bool>)(p => p.Title == getProcedureName)))
            {
                Procedure procedure = Procedure.Create(getProcedureName, program, false);
                Command sequenceMove = ((Command)this.Commands.First<InstrumentCommand>((Func<InstrumentCommand, bool>)(c => ((Command)c).Name == "Get Move Parameters"))).CreateNewInstance();
                ((IEnumerable<VariableBase>)sequenceMove.InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Sequence Name")).BaseValue = "{Sequence Name}";
                sequenceMove.OutputParameters.Get("Arm Sequence").OutputMappedToGlobalVariable = "{Arm Sequence}";
                sequenceMove.OutputParameters.Get("Nest Variable Name").OutputMappedToGlobalVariable = "{Nest Variable Name}";
                Command armCommand = ((Command)(robotInstrument as Instrument).Commands.First<InstrumentCommand>((Func<InstrumentCommand, bool>)(c => ((Command)c).Name == "Execute Sequence"))).CreateNewInstance();
                armCommand.InputParameters.SetValue<string>("Sequence", "{Arm Sequence}");
                ((IEnumerable<VariableBase>)armCommand.InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Current Labware")).BaseValue = "{Current Labware}";
                armCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                this.SetUseEstimatedProcessTime(armCommand);
                string plateOnArmName = "Plate On " + robotInstrument.InstanceName;
                RecordPlateMoveCommand recordPlateMove = new RecordPlateMoveCommand();
                ((IEnumerable<VariableBase>)((Command)recordPlateMove).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Source Nest")).BaseValue = "{Nest Variable Name}";
                ((IEnumerable<VariableBase>)((Command)recordPlateMove).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Destination Nest")).BaseValue = plateOnArmName;
                procedure.AddWorkflow((WorkFlow)new WorkflowCommandHandler()
                {
                    Command = sequenceMove
                });
                procedure.AddWorkflow((WorkFlow)new WorkflowCommandHandler()
                {
                    Command = armCommand
                });
                procedure.AddWorkflow((WorkFlow)new WorkflowCommandHandler()
                {
                    Command = (Command)recordPlateMove
                });
                yield return procedure;
                procedure = (Procedure)null;
                sequenceMove = (Command)null;
                armCommand = (Command)null;
                plateOnArmName = (string)null;
                recordPlateMove = (RecordPlateMoveCommand)null;
            }
            string putProcedureName = "Put Plate On " + this.InstanceName;
            if (!((IEnumerable<Procedure>)program.Procedures).Any<Procedure>((Func<Procedure, bool>)(p => p.Title == putProcedureName)))
            {
                Procedure procedure = Procedure.Create(putProcedureName, program, false);
                Command sequenceMove = ((Command)this.Commands.First<InstrumentCommand>((Func<InstrumentCommand, bool>)(c => ((Command)c).Name == "Get Move Parameters"))).CreateNewInstance();
                ((IEnumerable<VariableBase>)sequenceMove.InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Sequence Name")).BaseValue = "{Sequence Name}";
                sequenceMove.OutputParameters.Get("Arm Sequence").OutputMappedToGlobalVariable = "{Arm Sequence}";
                sequenceMove.OutputParameters.Get("Nest Variable Name").OutputMappedToGlobalVariable = "{Nest Variable Name}";
                //Execute Sequence
                Command armCommand = ((Command)(robotInstrument as Instrument).Commands.First<InstrumentCommand>((Func<InstrumentCommand, bool>)(c => ((Command)c).Name == "Execute Sequence"))).CreateNewInstance();
                armCommand.InputParameters.SetValue<string>("Sequence", "{Arm Sequence}");
                ((IEnumerable<VariableBase>)armCommand.InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Current Labware")).BaseValue = "{Current Labware}";
                armCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                this.SetUseEstimatedProcessTime(armCommand);
                string plateOnArmName = "Plate On " + robotInstrument.InstanceName;

                RecordPlateMoveCommand recordPlateMove = new RecordPlateMoveCommand();
                ((IEnumerable<VariableBase>)((Command)recordPlateMove).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Source Nest")).BaseValue = plateOnArmName;
                ((IEnumerable<VariableBase>)((Command)recordPlateMove).InputParameters.Variables).First<VariableBase>((Func<VariableBase, bool>)(v => v.Name == "Destination Nest")).BaseValue = "{Nest Variable Name}";
                procedure.AddWorkflow((WorkFlow)new WorkflowCommandHandler()
                {
                    Command = sequenceMove
                });
                procedure.AddWorkflow((WorkFlow)new WorkflowCommandHandler()
                {
                    Command = armCommand
                });
                procedure.AddWorkflow((WorkFlow)new WorkflowCommandHandler()
                {
                    Command = (Command)recordPlateMove
                });
                yield return procedure;
                procedure = (Procedure)null;
                sequenceMove = (Command)null;
                armCommand = (Command)null;
                plateOnArmName = (string)null;
                recordPlateMove = (RecordPlateMoveCommand)null;
            }
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
            if (this.ProgramManager.CurrentProgram == null)
                return;
            this.LoadDeck();
            this.BuildDynamicSequenceProvider();
            BootStrapper.GetInstance<IMessagingService>().Subscribe<ProgramErrorMessage>((Action<ProgramErrorMessage>)(m => this.SetErrorMessageForContinue(m)));
        }

        private void SetErrorMessageForContinue(ProgramErrorMessage message)
        {
            if (message.Instrument == null || !(message.Instrument.InstanceName == this.InstanceName))
                return;
            this.ErrorMessage = message.Error;
        }

        private void BuildDynamicSequenceProvider()
        {
            if (((object)ProgramManager.CurrentProgram).GetType().GetProperties().Any((PropertyInfo p) => p.Name == "DynamicStringOptionsProvider"))
            {
                dynamic currentProgram = ProgramManager.CurrentProgram;
                Func<IEnumerable<string>> func = GetSequences;
                currentProgram.DynamicStringOptionsProvider.RegisterOptions(base.InstanceName + " Sequences", func);
            }
        }

        private void HandleRenamingOfDynamicStringOptionsProviderForSequences(
          string oldName,
          string newName)
        {
            foreach (Process assay in (Collection<WorkcellProcess>)this.ProgramManager.CurrentProgram.Assays)
            {
                foreach (PlateProcess subProcess in (Collection<Process>)assay.SubProcesses)
                {
                    foreach (InstrumentProcess instrumentProcess in ((IEnumerable<InstrumentProcess>)subProcess.GetAllInstrumentProcesses()).Where<InstrumentProcess>((Func<InstrumentProcess, bool>)(ip => ip.Instrument == this)))
                    {
                        foreach (StringVariable stringVariable in ((IEnumerable)((IEnumerable<ProcessExecutionStrategy>)instrumentProcess.Strategies).SelectMany<ProcessExecutionStrategy, VariableBase>((Func<ProcessExecutionStrategy, IEnumerable<VariableBase>>)(s => ((IEnumerable<VariableBase>)s.Parameters.Variables).Where<VariableBase>((Func<VariableBase, bool>)(v => v is StringVariable))))).Cast<StringVariable>().Where<StringVariable>((Func<StringVariable, bool>)(s => s.Options != null)))
                        {
                            for (int index = 0; index < stringVariable.Options.Count; ++index)
                            {
                                if (stringVariable.Options[index] == "[" + oldName + " Sequences]")
                                    stringVariable.Options[index] = "[" + newName + " Sequences]";
                            }
                        }
                    }
                }
            }
        }

        private IEnumerable<string> GetSequences() => this.SequenceManager.Sequences.Select<Sequence, string>((Func<Sequence, string>)(s => s.Name));

        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = ((IEnumerable<PropertyInfo>)((object)command).GetType().GetProperties()).FirstOrDefault<PropertyInfo>((Func<PropertyInfo, bool>)(p => p.Name == "UseProcessTimeForEstimatedDuration"));
            if (!(propertyInfo != (PropertyInfo)null))
                return;
            propertyInfo.SetValue((object)command, (object)true, (object[])null);
        }

        public virtual InstrumentCommand GetMoveParametersCommand()
        {
            InstrumentCommand parametersCommand1 = new InstrumentCommand();
            ((Command)parametersCommand1).Name = "Get Move Parameters";
            parametersCommand1.AlwaysRunLocal = true;
            parametersCommand1.HelpText = "Used by the Run Sequence process to determine the next movement in a sequence and output the data required to execute it";
            ((Command)parametersCommand1).ImageLocation = this.ImageLocation;
            Parameters parameters1 = new Parameters();
            ObservableCollection<VariableBase> observableCollection1 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable1 = new StringVariable("Sequence Name");
            ((VariableBase)stringVariable1).HelpText = "The name of the liquid handler Sequence defined in the sequence editor that is being run";
            observableCollection1.Add((VariableBase)stringVariable1);
            parameters1.Variables = observableCollection1;
            ((Command)parametersCommand1).InputParameters = parameters1;
            //Arm Sequence
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable2 = new StringVariable("Arm Sequence");
            ((VariableBase)stringVariable2).HelpText = "The name of the arm sequence defined in the Teach Pendant that the arm should execute in order to move the appropriate plate";
            observableCollection2.Add((VariableBase)stringVariable2);
            //Nest Variable Name
            StringVariable stringVariable3 = new StringVariable("Nest Variable Name");
            ((VariableBase)stringVariable3).HelpText = "Identifies which 'Plate On' variable the barcode will be put into or pulled from";
            observableCollection2.Add((VariableBase)stringVariable3);
            parameters2.Variables = observableCollection2;
            ((Command)parametersCommand1).OutputParameters = parameters2;
            ((Command)parametersCommand1).IsSimulatable = false;
            parametersCommand1.Action = (Func<Parameters, Parameters>)(p =>
            {
                string str = this.CheckForCompatibilityWithAnySequence(p.GetValue<string>("Sequence Name"));
                this.SequenceManager.GetSequence(str);
                //获取到第一个movestep--一般是loadplate
                MoveStep moveStep = this.SequenceManager.GetMoveStep(str);
                //拿对应的机械臂的postion 对应的location
                string sequenceFromSetPosition = moveStep.GetArmSequenceFromSetPosition();
                string nestVariableName = moveStep.GetNestVariableName();



                this.SequenceManager.IncrementSequence(str);
                Parameters parametersCommand2 = new Parameters();
                ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
                StringVariable stringVariable4 = new StringVariable("Arm Sequence");
                ((VariableBase)stringVariable4).BaseValue = sequenceFromSetPosition;
                observableCollection3.Add((VariableBase)stringVariable4);
                StringVariable stringVariable5 = new StringVariable("Nest Variable Name");
                ((VariableBase)stringVariable5).BaseValue = nestVariableName;
                observableCollection3.Add((VariableBase)stringVariable5);
                parametersCommand2.Variables = observableCollection3;
                return parametersCommand2;
            });
            return parametersCommand1;
        }

        public InstrumentCommand GetRunSequenceActivitiesCommand()
        {
            InstrumentCommand activitiesCommand = new InstrumentCommand();
            ((Command)activitiesCommand).Name = "Run Sequence Activities";
            activitiesCommand.HelpText = "Used by the Run Sequence process to execute all non-movement steps defined in the sequence previous to the next plate movement";
            ((Command)activitiesCommand).ImageLocation = this.ImageLocation;
            activitiesCommand.AlwaysRunLocal = true;
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection = new ObservableCollection<VariableBase>();
            StringVariable stringVariable = new StringVariable("Sequence Name");
            ((VariableBase)stringVariable).HelpText = "The name of the liquid handler Sequence defined in the sequence editor that is being run";
            observableCollection.Add((VariableBase)stringVariable);
            parameters.Variables = observableCollection;
            ((Command)activitiesCommand).InputParameters = parameters;
            activitiesCommand.Action = (Func<Parameters, Parameters>)(p =>
            {
                this.RunSequenceActivity(false, p.GetValue<string>("Sequence Name"), false);
                return Parameters.Empty();
            });
            activitiesCommand.SimulatedAction = (Func<Parameters, Parameters>)(p =>
            {
                this.RunSequenceActivity(true, p.GetValue<string>("Sequence Name"), false);
                return Parameters.Empty();
            });
            activitiesCommand.ContinueAction = (Func<Parameters, Parameters>)(p =>
            {
                bool isContinue = !this.RestartStepOnContinue;
                this.RestartStepOnContinue = true;
                this.RunSequenceActivity(false, p.GetValue<string>("Sequence Name"), isContinue);
                return Parameters.Empty();
            });
            return activitiesCommand;
        }

        private void ContinueSequenceActivity()
        {
        }

        private void RunSequenceActivity(bool simulate, string sequenceName, bool isContinue)
        {
            Program currentProgram = BootStrapCache.ProgramManager.CurrentProgram;
            sequenceName = this.CheckForCompatibilityWithAnySequence(sequenceName);
            this.SequenceChosenByProcess = string.Empty;
            Sequence sequence = this.SequenceManager.GetSequence(sequenceName);
            for (int currentStep = sequence.CurrentStep; currentStep <= sequence.Steps.Count; ++currentStep)
            {
                SequenceStep step = sequence.Steps[currentStep - 1];
                if (step is MoveStep && step.ShouldExecute())
                { 
                    break; 
                }
                if (step.ShouldExecute())
                {
                    step.ExecuteStep(this.SequenceManager, sequenceName, isContinue, simulate, currentProgram, this);
                    isContinue = false;
                }
                if (base.StopIsRequested)
                    break;
                sequence.IncrementStep();
            }
        }

        public virtual InstrumentCommand GetLoadProtocolCommand()
        {
#if Ma
//todo 调试方便-进入断点
            throw new NotImplementedException();
#endif

            InstrumentCommand loadProtocolCommand = new InstrumentCommand();
            ((Command)loadProtocolCommand).Name = "Load Protocol";
            loadProtocolCommand.HelpText = "Loads the specified protocol.";
            loadProtocolCommand.InstrumentInstanceName = this.InstanceName;
            ((Command)loadProtocolCommand).ImageLocation = this.ImageLocation;
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection = new ObservableCollection<VariableBase>();
            StringVariable stringVariable = new StringVariable("Protocol Name");
            ((VariableBase)stringVariable).HelpText = "The protocol to run";
            observableCollection.Add((VariableBase)stringVariable);
            observableCollection.Add((VariableBase)new NumberVariable("Timeout (min)", false, 0.0, double.MaxValue, 3.0));
            parameters.Variables = observableCollection;
            ((Command)loadProtocolCommand).InputParameters = parameters;
            loadProtocolCommand.Action = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                this.Driver.LoadProtocol(p.GetValue<string>("Protocol Name"), p.GetValue<double>("Timeout (min)"));
                return Parameters.Empty();
            });
            return loadProtocolCommand;
        }

        public virtual InstrumentCommand GetRunProtocolCommand()
        {
            InstrumentCommand runProtocolCommand = new InstrumentCommand();
            ((Command)runProtocolCommand).Name = "Run Protocol";
            runProtocolCommand.InstrumentInstanceName = this.InstanceName;
            ((Command)runProtocolCommand).ImageLocation = this.ImageLocation;
            runProtocolCommand.HelpText = "Runs the protocol that was set using the Load Protocol command";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection = new ObservableCollection<VariableBase>();
            NumberVariable numberVariable = new NumberVariable("Timeout (min)", false, 0.0, double.MaxValue, 45.0);
            ((VariableBase)numberVariable).HelpText = "Time in minutes to allow the protocol to run before throwing a timeout error";
            observableCollection.Add((VariableBase)numberVariable);
            parameters.Variables = observableCollection;
            ((Command)runProtocolCommand).InputParameters = parameters;
            runProtocolCommand.Action = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                this.Driver.RunProtocol(p.GetValue<double>("Timeout (min)"));
                return Parameters.Empty();
            });
            runProtocolCommand.ContinueAction = (Func<Parameters, Parameters>)(p =>
            {
                this.Driver.ContinueOnProtocolError(p.GetValue<double>("Timeout (min)"));
                return Parameters.Empty();
            });
            runProtocolCommand.SimulatedAction = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                Log.Debug("TESTING!!!! " + p.GetValue<double>("Timeout (min)").ToString());
                return Parameters.Empty();
            });
            return runProtocolCommand;
        }

        public virtual InstrumentCommand GetLoadAndRunProtocolCommand()
        {
            InstrumentCommand runProtocolCommand = new InstrumentCommand();
            ((Command)runProtocolCommand).Name = "Load and Run Protocol";
            runProtocolCommand.InstrumentInstanceName = this.InstanceName;
            ((Command)runProtocolCommand).ImageLocation = this.ImageLocation;
            runProtocolCommand.HelpText = "Loads and runs the specified protocol";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection = new ObservableCollection<VariableBase>();
            StringVariable stringVariable = new StringVariable("Protocol Name");
            ((VariableBase)stringVariable).HelpText = "The protocol to run";
            observableCollection.Add((VariableBase)stringVariable);
            observableCollection.Add((VariableBase)new NumberVariable("Timeout (min)", false, 0.0, double.MaxValue, 45.0));
            parameters.Variables = observableCollection;
            ((Command)runProtocolCommand).InputParameters = parameters;
            ((Command)runProtocolCommand).OutputParameters = new Parameters()
            {
                Variables = new ObservableCollection<VariableBase>()
            };
            runProtocolCommand.Action = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                this.Driver.LoadAndRunProtocol(p.GetValue<string>("Protocol Name"), p.GetValue<double>("Timeout (min)"));
                return new Parameters();
            });
            runProtocolCommand.ContinueAction = (Func<Parameters, Parameters>)(p =>
            {
                this.Driver.ContinueOnProtocolError(p.GetValue<double>("Timeout (min)"));
                return new Parameters();
            });
            return runProtocolCommand;
        }

        public virtual InstrumentCommand GetSetVariablesCommand()
        {
            InstrumentCommand variablesCommand = new InstrumentCommand();
            ((Command)variablesCommand).Name = "Set Variables";
            ((Command)variablesCommand).ImageLocation = this.ImageLocation;
            variablesCommand.InstrumentInstanceName = this.InstanceName;
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection = new ObservableCollection<VariableBase>();
            StringVariable stringVariable = new StringVariable("Variables and Values");
            ((VariableBase)stringVariable).HelpText = "Example: Count=3,Volume=75,Type=Plate Type A";
            observableCollection.Add((VariableBase)stringVariable);
            parameters.Variables = observableCollection;
            ((Command)variablesCommand).InputParameters = parameters;
            variablesCommand.Action = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                this.Driver.SetVariables(this.ParseVariablesToSet(p.GetValue<string>("Variables and Values")));
                return Parameters.Empty();
            });
            variablesCommand.ContinueAction = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                this.Driver.SetVariables(this.ParseVariablesToSet(p.GetValue<string>("Variables and Values")));
                return Parameters.Empty();
            });
            return variablesCommand;
        }

        public virtual InstrumentCommand GetGetVariablesCommand()
        {
            InstrumentCommand variablesCommand1 = new InstrumentCommand();
            ((Command)variablesCommand1).Name = "Get Variables";
            variablesCommand1.InstrumentInstanceName = this.InstanceName;
            ((Command)variablesCommand1).ImageLocation = this.ImageLocation;
            Parameters parameters1 = new Parameters();
            ObservableCollection<VariableBase> observableCollection1 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable1 = new StringVariable("Variables");
            ((VariableBase)stringVariable1).HelpText = "Example: Count,Volume,Type";
            observableCollection1.Add((VariableBase)stringVariable1);
            parameters1.Variables = observableCollection1;
            ((Command)variablesCommand1).InputParameters = parameters1;
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            observableCollection2.Add((VariableBase)new StringVariable("Variables and Values"));
            parameters2.Variables = observableCollection2;
            ((Command)variablesCommand1).OutputParameters = parameters2;
            variablesCommand1.Action = (Func<Parameters, Parameters>)(p =>
            {
                this.ErrorMessage = "Error Message...";
                string str = this.CondenseVariablesAndValuesFromOutput(this.Driver.GetVariables(((IEnumerable<string>)p.GetValue<string>("Variables").Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)).ToList<string>()));
                Parameters variablesCommand2 = new Parameters();
                ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
                StringVariable stringVariable2 = new StringVariable("Variables and Values");
                ((VariableBase)stringVariable2).BaseValue = str;
                observableCollection3.Add((VariableBase)stringVariable2);
                variablesCommand2.Variables = observableCollection3;
                return variablesCommand2;
            });
            return variablesCommand1;
        }

        public Dictionary<string, string> ParseVariablesToSet(string rawInput)
        {
            List<string> list1 = ((IEnumerable<string>)rawInput.Split(new string[2]
            {
        ",",
        Environment.NewLine
            }, StringSplitOptions.RemoveEmptyEntries)).ToList<string>();
            Dictionary<string, string> variablesToSet = new Dictionary<string, string>();
            foreach (string str1 in list1)
            {
                List<string> list2 = ((IEnumerable<string>)str1.Split("=".ToCharArray())).ToList<string>();
                string key = list2.Count == 2 ? list2[0].Trim() : throw new InvalidOperationException("Input format was invalid for property 'Variables and Values'. Correct format separates variable and value by an '=' symbol and comma separates each pair. Example: Count=3,Volume=75,Type=Plate Type A");
                string str2 = list2[1].Trim();
                variablesToSet.Add(key, str2);
            }
            return variablesToSet;
        }

        public string CondenseVariablesAndValuesFromOutput(
          Dictionary<string, string> variableValueDictionary)
        {
            string str = string.Empty;
            foreach (string key in variableValueDictionary.Keys)
                str = str + key + "=" + variableValueDictionary[key] + ",";
            str.TrimEnd(",".ToCharArray());
            return str;
        }

        public override void HandleErrorAfterUserNotification( InstrumentCommand commandThatErrored, ProgramManager.RuntimeExceptionResponse userResponse)
        {
            base.HandleErrorAfterUserNotification(commandThatErrored, userResponse);
            if (userResponse != RuntimeExceptionResponse.Continue || !(((Command)commandThatErrored).Name == "Run Sequence Activities"))
                return;
            string str = Variable.ReplaceVariablesInText(((Command)commandThatErrored).InputParameters.GetValue<string>("Sequence Name"), (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            this.SequenceSteps = new ObservableCollection<SequenceStep>(this.SequenceManager.GetNonMoveSteps(str));
            this.RestartStepOnContinue = !this.IsNotSimulated;
            Sequence sequence = this.SequenceManager.GetSequence(str);
            this.StepOnContinue = sequence.CurrentStep;
            this.NameOfSequenceBeingRecovered = str;
            this.Message = this.InstanceName + " errored while running sequence " + str + ". Please resolve the error on the instrument, set the properties below, and hit 'Continue' to continue the run.";
            bool open = true;
            Application.Current.Dispatcher.Invoke((Delegate)(() =>
            {
                this._seqErrorCorrectionWindow = new SequenceErrorCorrectionWindow();
                ((Window)this._seqErrorCorrectionWindow).Closed += (EventHandler)((s, o) => open = false);
                ((Window)this._seqErrorCorrectionWindow).Topmost = true;
                ((Window)this._seqErrorCorrectionWindow).Owner = Application.Current.MainWindow;
                ((FrameworkElement)this._seqErrorCorrectionWindow).DataContext = (object)this;
                ((Window)this._seqErrorCorrectionWindow).Show();
                ((FrameworkElement)this._seqErrorCorrectionWindow).BringIntoView();
            }));
            BootStrapper.GetInstance<IMessagingService>().Subscribe<ProgramRunMessage>((Action<ProgramRunMessage>)(m => Application.Current.Dispatcher.Invoke((Delegate)(() =>
            {
                if (this._seqErrorCorrectionWindow == null)
                    return;
                ((Window)this._seqErrorCorrectionWindow).Close();
            }))));
            while (open)
                Thread.Sleep(1000);
            if (this.StepOnContinue > sequence.CurrentStep)
            {
                for (int currentStep = sequence.CurrentStep; currentStep < this.StepOnContinue; ++currentStep)
                {
                    if (currentStep > 0)
                        sequence.Steps[currentStep - 1].OnSkip();
                }
            }
            sequence.CurrentStep = this.StepOnContinue;
        }
    }
}
