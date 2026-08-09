
using BioFoundry.ApplicationManager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using BioFoundry.Base.Common;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.LiquidHandler.Sequences.SequenceEditor;
using BioFoundry.Controls.Ctrs;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SequenceManager : Command
    {
        private ObservableCollection<Sequence> SequencesPrivate=new ObservableCollection<Sequence>();
        private ObservableCollection<SequenceStep> StepsPrivate = new ObservableCollection<SequenceStep>();
        private ProgramManager ProgramManagerPrivate;
        private WorkcellProcess SelectedWorkcellProcessPrivate;
        public bool SequencesHaveBeenLoaded;

        public ObservableCollection<Sequence> Sequences
        {
            get => this.SequencesPrivate;
            set
            {
                if (this.SequencesPrivate == value)
                    return;
                this.SequencesPrivate = value;
                this.OnPropertyChanged(nameof(Sequences));
            }
        }

        public ObservableCollection<SequenceStep> Steps
        {
            get => this.StepsPrivate;
            set
            {
                if (this.StepsPrivate == value)
                    return;
                this.StepsPrivate = value;
                this.OnPropertyChanged(nameof(Steps));
            }
        }

        public void AddToListOfStepTypes(SequenceStep newStep)
        {
            if (this.StepsPrivate.Any<SequenceStep>((Func<SequenceStep, bool>)(s => ((object)s).GetType() == ((object)newStep).GetType())))
                return;
            this.StepsPrivate.Add(newStep);
        }

        public ProgramManager ProgramManager
        {
            get
            {
                if (this.ProgramManagerPrivate == null)
                    this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                return this.ProgramManagerPrivate;
            }
        }

        public ObservableCollection<string> WorkcellProcessNames => this.ProgramManager.CurrentProgram == null ? new ObservableCollection<string>() : new ObservableCollection<string>(((IEnumerable<WorkcellProcess>)this.ProgramManager.CurrentProgram.Assays).Select<WorkcellProcess, string>((Func<WorkcellProcess, string>)(a => ((Process)a).Name)));

        public WorkcellProcess SelectedWorkcellProcess
        {
            get => this.SelectedWorkcellProcessPrivate;
            set
            {
                if (this.SelectedWorkcellProcessPrivate == value)
                    return;
                this.SelectedWorkcellProcessPrivate = value;
                this.OnPropertyChanged(nameof(SelectedWorkcellProcess));
            }
        }

        public ObservableCollection<ITeachPendantPage> TeachPendantPages { get; set; }

        public SequenceEditorViewModel SequenceEditorViewModel { get; set; }

        public string SequenceFileName
        {
            get
            {
                Program currentProgram = this.ProgramManager.CurrentProgram;
                return Path.Combine(currentProgram.RootFilePath + currentProgram.DataFolder, this.Instrument.InstanceName + " Sequences.xml");
            }
        }

        public Instrument Instrument { get; set; }

        public SequenceManager(Instrument instrument)
        {
            ObservableCollection<SequenceStep> observableCollection1 = new ObservableCollection<SequenceStep>();
            AddPlateStep addPlateStep = new AddPlateStep();
            addPlateStep.HelpText = "Add a plate to the liquid handler deck.";
            observableCollection1.Add((SequenceStep)addPlateStep);
            RemovePlateStep removePlateStep = new RemovePlateStep();
            removePlateStep.HelpText = "Remove a plate from the liquid handler deck.";
            observableCollection1.Add((SequenceStep)removePlateStep);
            LoadAndRunProtocolStep andRunProtocolStep = new LoadAndRunProtocolStep();
            andRunProtocolStep.HelpText = "Load and run a liquid handler protocol.";
            observableCollection1.Add((SequenceStep)andRunProtocolStep);
            ShufflePlateStep shufflePlateStep = new ShufflePlateStep();
            shufflePlateStep.HelpText = "Transfer plates on the liquid handler deck.";
            observableCollection1.Add((SequenceStep)shufflePlateStep);
            DiscardPlateStep discardPlateStep = new DiscardPlateStep();
            discardPlateStep.HelpText = "Discard a plate from the liquid handler deck.";
            observableCollection1.Add((SequenceStep)discardPlateStep);
            SetVariablesStep setVariablesStep = new SetVariablesStep();
            setVariablesStep.HelpText = "Assign a value to existing liquid handler variables.";
            observableCollection1.Add((SequenceStep)setVariablesStep);
            GetVariableStep getVariableStep = new GetVariableStep();
            getVariableStep.HelpText = "Get the value of a liquid handler variable.";
            observableCollection1.Add((SequenceStep)getVariableStep);
            InstrumentCommandStep instrumentCommandStep = new InstrumentCommandStep();
            instrumentCommandStep.HelpText = "Perform a liquid handler operation.";
            observableCollection1.Add((SequenceStep)instrumentCommandStep);
            LoadProtocolStep loadProtocolStep = new LoadProtocolStep();
            loadProtocolStep.HelpText = "Load a liquid handler protocol.";
            observableCollection1.Add((SequenceStep)loadProtocolStep);
            RunProtocolStep runProtocolStep = new RunProtocolStep();
            runProtocolStep.HelpText = "Run a liquid handler protocol.";
            observableCollection1.Add((SequenceStep)runProtocolStep);
            SetGBGVariableStep setGbgVariableStep = new SetGBGVariableStep();
            setGbgVariableStep.HelpText = "Assign a value to an existing GBG variable.";
            observableCollection1.Add((SequenceStep)setGbgVariableStep);
            RunGBGScriptStep runGbgScriptStep = new RunGBGScriptStep();
            runGbgScriptStep.HelpText = "Run a GBG script.";
            observableCollection1.Add((SequenceStep)runGbgScriptStep);
            this.StepsPrivate = observableCollection1;
            // ISSUE: explicit constructor call
            //base.\u002Ector();
            this.Instrument = instrument;
            ObservableCollection<ITeachPendantPage> observableCollection2 = new ObservableCollection<ITeachPendantPage>();
            observableCollection2.Add((ITeachPendantPage)new SequenceEditorViewModel(this));
            this.TeachPendantPages = observableCollection2;
            this.SequenceEditorViewModel = new SequenceEditorViewModel(this);
        }

        public Sequence GetSequence(string name) => this.Sequences.FirstOrDefault<Sequence>((Func<Sequence, bool>)(s => s.Name == name)) ?? throw new InvalidOperationException("No liquid handler sequence was found named '" + name + "'");

        public ProcessStatus IsProcessReady(
          string sequenceName,
          InstrumentProcess process,
          out string processStatusReason)
        {
            return this.GetSequence(sequenceName).IsProcessReady(process, out processStatusReason);
        }

        public ProcessStatus IsProcessReady(
          InstrumentProcess process,
          out string processStatusReason,
          out string sequenceName)
        {
            List<Sequence> list = this.Sequences.Where<Sequence>((Func<Sequence, bool>)(s => s.OwnsProcess(process))).ToList<Sequence>();
            List<Sequence> running = list.Where<Sequence>((Func<Sequence, bool>)(s => s.CurrentStep > 1)).ToList<Sequence>();
            foreach (Sequence sequence in running)
            {
                string processStatusReason1 = string.Empty;
                if (sequence.IsProcessReady(process, out processStatusReason1) == 0)
                {
                    string str = processStatusReason1 + "; Sequence Name = " + sequence.Name;
                    processStatusReason = str;
                    sequenceName = sequence.Name;
                    return (ProcessStatus)0;
                }
            }
            foreach (Sequence sequence in running)
            {
                string processStatusReason2 = string.Empty;
                if (sequence.IsProcessReady(process, out processStatusReason2) == ProcessStatus.ReadyToGivePlate)
                {
                    string str = processStatusReason2 + "; Sequence Name = " + sequence.Name;
                    processStatusReason = str;
                    sequenceName = sequence.Name;
                    return (ProcessStatus)2;
                }
            }
            IEnumerable<Sequence> sequences = list.Where<Sequence>((Func<Sequence, bool>)(s => !running.Contains(s)));
            foreach (Sequence sequence in sequences)
            {
                string processStatusReason3 = string.Empty;
                if (sequence.IsProcessReady(process, out processStatusReason3) == 0)
                {
                    string str = processStatusReason3 + "; Sequence Name = " + sequence.Name;
                    processStatusReason = str;
                    sequenceName = sequence.Name;
                    return (ProcessStatus)0;
                }
            }
            foreach (Sequence sequence in sequences)
            {
                string processStatusReason4 = string.Empty;
                if (sequence.IsProcessReady(process, out processStatusReason4) == ProcessStatus.ReadyToGivePlate)
                {
                    string str = processStatusReason4 + "; Sequence Name = " + sequence.Name;
                    processStatusReason = str;
                    sequenceName = sequence.Name;
                    return (ProcessStatus)2;
                }
            }
            processStatusReason = "No sequences owning this process reported ready to take or to give";
            sequenceName = list.Count <= 0 ? string.Empty : list.First<Sequence>().Name;
            return (ProcessStatus)1;
        }

        public string GetNestVariableName(string sequenceName, InstrumentProcess process) => this.GetSequence(sequenceName).GetNestVariableName(process);

        public string GetNestVariableName(
          string sequenceName,
          InstrumentProcess process,
          InstrumentProcess.NestVariableNameRequestContex context)
        {
            return this.GetSequence(sequenceName).GetNestVariableName(process, context);
        }

        public MoveStep GetMoveStep(string sequenceName) => this.GetSequence(sequenceName).GetMoveStep();

        public List<SequenceStep> GetNonMoveSteps(string sequenceName) => this.GetSequence(sequenceName).GetNonMoveSteps();

        public void IncrementSequence(string sequenceName) => this.GetSequence(sequenceName).IncrementStep();

        public void IncrementSequenceFrom(string sequenceName, int fromStepNumber) => this.GetSequence(sequenceName).IncrementStepFrom(fromStepNumber);

        private void Sequences_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Sequence newItem in (IEnumerable)e.NewItems)
                {
                    newItem.PropertyChanged += new PropertyChangedEventHandler(this.OnSequencesHaveChanged);
                    newItem.HookupCommands();
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Command oldItem in (IEnumerable)e.OldItems)
                    oldItem.PropertyChanged -= new PropertyChangedEventHandler(this.OnSequencesHaveChanged);
            }
            this.OnSequencesHaveChanged((object)null, (PropertyChangedEventArgs)null);
        }

        public bool IgnoreSequenceChanges { get; set; }

        protected virtual void OnSequencesHaveChanged(object sender, PropertyChangedEventArgs e)
        {
            if (this.IgnoreSequenceChanges)
                return;
            if (string.IsNullOrEmpty(this.SequenceFileName))
                return;
            try
            {
                this.SaveSequences();
            }
            catch (Exception ex)
            {
                int num = (int)MessageBox.Show("Could not save sequence file: " + this.SequenceFileName + " - " + ex.Message);
            }
        }

        public void SaveSequences()
        {
            try
            {
                Serializer.ExplicitlySerializeToXmlFile<ObservableCollection<Sequence>>(this.SequenceFileName, this.Sequences, this.Steps.Select<SequenceStep, Type>((Func<SequenceStep, Type>)(c => ((object)c).GetType())));
            }
            catch (Exception ex)
            {
                int num = (int)MessageBox.Show(this.Instrument.InstanceName + " could not save sequences. Error message: " + ex.Message);
            }
        }

        public void LoadSequences()
        {
            try
            {
                (this.Instrument as SequenceBasedLiquidHandlerInstrument).InitializeAdditionalStepTypes();
                if (File.Exists(this.SequenceFileName))
                {
                    ObservableCollection<Sequence> observableCollection = Serializer.DeserializeFromXmlFile<ObservableCollection<Sequence>>(this.SequenceFileName, this.Steps.Select<SequenceStep, Type>((Func<SequenceStep, Type>)(c => ((object)c).GetType())), false);
                    this.IgnoreSequenceChanges = true;
                    this.Sequences?.Clear();
                    foreach (Sequence sequence in (Collection<Sequence>)observableCollection)
                        this.Sequences.Add(sequence);
                    this.IgnoreSequenceChanges = false;
                    this.InitializeSequences();
                }
                else
                    this.SaveSequences();
                this.SequencesHaveBeenLoaded = true;
            }
            catch (Exception ex)
            {
                this.IgnoreSequenceChanges = false;
                int num = (int)MessageBox.Show("Error loading sequence file. File may be corrupt: " + this.SequenceFileName + " - " + ex.Message);
                if (MessageBox.Show("Rebuild Sequence File?  All existing data will be lost", "Rebuild Sequence File?", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;
                this.SaveSequences();
            }
        }

        public void InitializeSequences()
        {
            foreach (Sequence sequence in (Collection<Sequence>)this.Sequences)
                sequence.Initialize(this);
        }

        public void SetUpSequences()
        {
            this.LoadSequences();
            foreach (Sequence sequence in (Collection<Sequence>)this.Sequences)
                sequence.HookupCommands();
            this.SequenceEditorViewModel.HookupChanges();
            this.IgnoreSequenceChanges = true;

            TeachPendantWindowView2 pendantWindowView = new TeachPendantWindowView2(this);
            pendantWindowView.DataContext = (object)this.SequenceEditorViewModel;
            ((Window)pendantWindowView).Owner = Application.Current.MainWindow;
            ((Window)pendantWindowView).WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ((Window)pendantWindowView).ShowDialog();
 
            this.IgnoreSequenceChanges = false;
            this.LoadSequences();
        }

        public object GetDeckView(SequenceStep step) => (this.Sequences.Where<Sequence>((Func<Sequence, bool>)(s => s.Steps.Contains(step))).FirstOrDefault<Sequence>() ?? throw new InvalidOperationException("Could not find sequence that contains step '" + step.Name + "' to create deck view")).GetDeckView(step);

        public void UpdateGUI()
        {
            foreach (Sequence sequence in (Collection<Sequence>)this.Sequences)
                sequence.UpdateGUI();
        }
    }
}
