using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Controls.Ctrs;
using BioFoundry.LiquidHandler.Sequences.SequenceEditor;
using Prism.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SequenceEditorViewModel : Command, ITeachPendantPage
    {
        private Sequence SelectedSequencePrivate;
        private string _helpText = "";
        private SequenceStep SelectedCommandPrivate;
        private SequenceStep CommandToAddPrivate;
        private string NewNamePrivate;
        private LabwareManager LabwareManagerPrivate;
        private bool RunningPrivate;

        public SequenceManager SequenceManager { get; set; }

        public string Title => "Sequences";

        public object Content
        {
            get
            {
                SequenceEditorView2 content = new SequenceEditorView2();
                content.DataContext = (object)this;
                return (object)content;
            }
        }

        public ObservableCollection<Sequence> Sequences
        {
            get
            {
                if (this.SelectedSequence == null && this.SequenceManager.Sequences != null && this.SequenceManager.Sequences.Count >= 1)
                    this.SelectedSequence = this.SequenceManager.Sequences[0];
                return this.SequenceManager.Sequences;
            }
        }

        public ObservableCollection<SequenceStep> Steps => this.SequenceManager.Steps;

        public Sequence SelectedSequence
        {
            get => this.SelectedSequencePrivate;
            set
            {
                if (this.SelectedSequencePrivate == value)
                    return;
                if (this.SelectedSequencePrivate != null)
                {
                    foreach (Command step in (Collection<SequenceStep>)this.SelectedSequencePrivate.Steps)
                        step.PropertyChanged -= new PropertyChangedEventHandler(this.command_PropertyChanged);
                }
                this.SelectedSequencePrivate = value;
                if (value != null)
                {
                    this.SequenceManager.IgnoreSequenceChanges = true;
                    foreach (Command step in (Collection<SequenceStep>)this.SelectedSequence.Steps)
                        step.PropertyChanged += new PropertyChangedEventHandler(this.command_PropertyChanged);
                    if (this.SelectedSequence.Steps != null)
                        this.SelectedCommand = this.SelectedSequence.Steps.FirstOrDefault<SequenceStep>();
                    this.NewName = this.SelectedSequencePrivate.Name;
                    this.SequenceManager.IgnoreSequenceChanges = false;
                }
                base.OnPropertyChanged(nameof(SelectedSequence));
            }
        }

        private void command_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
        }

        public string HelpText
        {
            get => this._helpText;
            set
            {
                if (!(this._helpText != value))
                    return;
                this._helpText = value;
                base.OnPropertyChanged(nameof(HelpText));
            }
        }

        public SequenceStep SelectedCommand
        {
            get => this.SelectedCommandPrivate;
            set
            {
                if (this.SelectedCommandPrivate == value)
                    return;
                this.SelectedCommandPrivate = value;
                if (value == null)
                    ;
                base.OnPropertyChanged(nameof(SelectedCommand));
                if (this.SelectedCommand != null)
                    this.HelpText = this.SelectedCommandPrivate.HelpText;
            }
        }

        public SequenceStep CommandToAdd
        {
            get
            {
                if (this.CommandToAddPrivate == null && this.SequenceManager != null)
                    this.CommandToAddPrivate = this.Steps.FirstOrDefault<SequenceStep>();
                return this.CommandToAddPrivate;
            }
            set
            {
                if (this.CommandToAddPrivate == value)
                    return;
                this.CommandToAddPrivate = value;
                base.OnPropertyChanged(nameof(CommandToAdd));
            }
        }

        public string NewName
        {
            get => this.NewNamePrivate;
            set
            {
                if (!(this.NewNamePrivate != value))
                    return;
                this.NewNamePrivate = value;
                base.OnPropertyChanged(nameof(NewName));
            }
        }

        public LabwareManager LabwareManager
        {
            get
            {
                if (this.LabwareManagerPrivate == null)
                    this.LabwareManagerPrivate = BootStrapper.GetInstance<LabwareManager>();
                return this.LabwareManagerPrivate;
            }
        }

        public XRelayCommand<object> ChangeName { get; private set; }

        public XRelayCommand<object> NewSequence { get; private set; }

        public XRelayCommand<object> CloneSequence { get; private set; }

        public XRelayCommand<object> DeleteSequence { get; private set; }

        public XRelayCommand<object> MoveCommandUp { get; private set; }

        public XRelayCommand<object> DeleteCommand { get; private set; }

        public XRelayCommand<object> MoveCommandDown { get; private set; }

        public XRelayCommand<object> CloneCommand { get; private set; }

        public XRelayCommand<object> Save { get; private set; }

        public XRelayCommand<object> AddCommand { get; private set; }

        public bool Running
        {
            get => this.RunningPrivate;
            set
            {
                if (this.RunningPrivate == value)
                    return;
                this.RunningPrivate = value;
                base.OnPropertyChanged(nameof(Running));
            }
        }

        public SequenceEditorViewModel(SequenceManager sequenceManager)
        {
            SequenceEditorViewModel sequenceEditorViewModel = this;
            this.SequenceManager = sequenceManager;
            this.CommandToAdd = this.Steps.FirstOrDefault<SequenceStep>();
            if (this.Sequences != null && this.Sequences.Count >= 1)
                this.SelectedSequence = this.Sequences[0];
            this.ChangeName = new XRelayCommand<object>((Action<object>)(o =>
            {
                SequenceNameWindow2 sequenceNameWindow = new SequenceNameWindow2(sequenceEditorViewModel.NewName, sequenceEditorViewModel.SequenceManager);
                ((XWindow)sequenceNameWindow).WindowStartupLocation = WindowStartupLocation.CenterScreen;
                ((Window)sequenceNameWindow).Title = "Rename Sequence";
                bool? nullable = ((Window)sequenceNameWindow).ShowDialog();
                if (!nullable.HasValue || !nullable.Value)
                    return;
                sequenceEditorViewModel.SelectedSequence.Name = sequenceNameWindow.Text;
            }), (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && !sequenceEditorViewModel.Running));
            this.NewSequence = new XRelayCommand<object>((Action<object>)(o =>
            {
                int index = 1;
                while (sequenceEditorViewModel.Sequences.Any<Sequence>((Func<Sequence, bool>)(s => s.Name == "Sequence " + index.ToString())))
                    index++;
                SequenceNameWindow2 sequenceNameWindow = new SequenceNameWindow2("Sequence " + index.ToString(), sequenceEditorViewModel.SequenceManager);
                ((Window)sequenceNameWindow).Title = "Sequence Name";
                ((Window)sequenceNameWindow).WindowStartupLocation = WindowStartupLocation.CenterScreen;
                bool? nullable = ((Window)sequenceNameWindow).ShowDialog();
                if (!nullable.HasValue || !nullable.Value)
                    return;
                Sequence sequence = new Sequence()
                {
                    Name = sequenceNameWindow.Text
                };
                sequence.InstrumentName = sequenceEditorViewModel.SequenceManager.Instrument.InstanceName;
                sequence.Initialize(sequenceManager);
                sequenceEditorViewModel.Sequences.Add(sequence);
                sequenceEditorViewModel.SelectedSequence = sequence;


            }), (Func<object, bool>)(o => !sequenceEditorViewModel.Running));
            this.CloneSequence = new XRelayCommand<object>((Action<object>)(o =>
            {
                int index = 1;
                while (sequenceEditorViewModel.Sequences.Any<Sequence>((Func<Sequence, bool>)(s => s.Name == "Sequence " + index.ToString())))
                    index++;
                SequenceNameWindow2 sequenceNameWindow = new SequenceNameWindow2("Sequence " + index.ToString(), sequenceEditorViewModel.SequenceManager);
                ((Window)sequenceNameWindow).Title = "Clone Sequence";
                ((Window)sequenceNameWindow).WindowStartupLocation = WindowStartupLocation.CenterScreen;
                bool? nullable = ((Window)sequenceNameWindow).ShowDialog();
                if (!nullable.HasValue || !nullable.Value)
                    return;
                Sequence sequence = new Sequence()
                {
                    Name = sequenceNameWindow.Text
                };
                sequence.InstrumentName = sequenceEditorViewModel.SequenceManager.Instrument.InstanceName;
                foreach (SequenceStep step in (Collection<SequenceStep>)sequenceEditorViewModel.SelectedSequence.Steps)
                    sequence.Steps.Add(step.Clone());
                sequenceEditorViewModel.Sequences.Add(sequence);
                sequenceEditorViewModel.SelectedSequence = sequence;
                sequenceEditorViewModel.SelectedCommand = sequence.Steps.FirstOrDefault<SequenceStep>();


            }), (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && !sequenceEditorViewModel.Running));
            this.DeleteSequence = new XRelayCommand<object>((Action<object>)(o =>
            {
                if (MessageBox.Show("Are you sure you want to delete '" + sequenceEditorViewModel.SelectedSequence.Name + "'?", "Delete Sequence?", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;
                Sequence selectedSequence = sequenceEditorViewModel.SelectedSequence;
                sequenceEditorViewModel.SelectedSequence = (Sequence)null;
                sequenceEditorViewModel.Sequences.Remove(selectedSequence);
                sequenceEditorViewModel.SelectedSequence = sequenceEditorViewModel.Sequences.FirstOrDefault<Sequence>();



            }), (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && !sequenceEditorViewModel.Running));
            this.MoveCommandUp = new XRelayCommand<object>((Action<object>)(o =>
            {
                int index = sequenceEditorViewModel.SelectedSequence.Steps.IndexOf(sequenceEditorViewModel.SelectedCommand);
                SequenceStep selectedCommand = sequenceEditorViewModel.SelectedCommand;
                sequenceEditorViewModel.SelectedSequence.Steps.Remove(selectedCommand);
                if (index > 0)
                    --index;
                sequenceEditorViewModel.SelectedSequence.Steps.Insert(index, selectedCommand);
                sequenceEditorViewModel.SelectedCommand = selectedCommand;


            }), (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && sequenceEditorViewModel.SelectedCommand != null && !sequenceEditorViewModel.Running));
            this.MoveCommandDown = new XRelayCommand<object>((Action<object>)(o =>
            {
                int index = sequenceEditorViewModel.SelectedSequence.Steps.IndexOf(sequenceEditorViewModel.SelectedCommand);
                SequenceStep selectedCommand = sequenceEditorViewModel.SelectedCommand;
                sequenceEditorViewModel.SelectedSequence.Steps.Remove(selectedCommand);
                if (index < sequenceEditorViewModel.SelectedSequence.Steps.Count)
                    ++index;
                sequenceEditorViewModel.SelectedSequence.Steps.Insert(index, selectedCommand);
                sequenceEditorViewModel.SelectedCommand = selectedCommand;



            }), (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && sequenceEditorViewModel.SelectedCommand != null && !sequenceEditorViewModel.Running));
            this.CloneCommand = new XRelayCommand<object>((Action<object>)(o =>
            {
                SequenceStep sequenceStep = sequenceEditorViewModel.SelectedCommand.Clone();
                int index = sequenceEditorViewModel.SelectedSequence.Steps.IndexOf(sequenceEditorViewModel.SelectedCommand);
                if (index < sequenceEditorViewModel.SelectedSequence.Steps.Count)
                    ++index;
                sequenceEditorViewModel.SelectedSequence.Steps.Insert(index, sequenceStep);
                sequenceEditorViewModel.SelectedCommand = sequenceStep;


            }), (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && sequenceEditorViewModel.SelectedCommand != null && !sequenceEditorViewModel.Running));
            this.DeleteCommand = new XRelayCommand<object>(
                (Action<object>)(o =>
                {
                    sequenceEditorViewModel.SelectedSequence.Steps.Remove(sequenceEditorViewModel.SelectedCommand);


                })
                , (Func<object, bool>)(o => sequenceEditorViewModel.SelectedSequence != null && sequenceEditorViewModel.SelectedCommand != null && !sequenceEditorViewModel.Running));
            this.AddCommand = new XRelayCommand<object>((Action<object>)(o =>
            {
                if (sequenceEditorViewModel.SelectedCommand == null)
                {
                    SequenceStep sequenceStep = sequenceEditorViewModel.CommandToAdd.CreateNew();
                    sequenceStep.Initialize(sequenceManager);
                    sequenceEditorViewModel.SelectedSequence.Steps.Add(sequenceStep);
                    sequenceEditorViewModel.SelectedCommand = sequenceStep;
                    sequenceStep.PropertyChanged += new PropertyChangedEventHandler(sequenceEditorViewModel.command_PropertyChanged);
                }
                else
                {
                    int num = sequenceEditorViewModel.SelectedSequence.Steps.IndexOf(sequenceEditorViewModel.SelectedCommand);
                    SequenceStep sequenceStep = sequenceEditorViewModel.CommandToAdd.CreateNew();
                    sequenceStep.Initialize(sequenceManager);
                    sequenceEditorViewModel.SelectedSequence.Steps.Insert(num + 1, sequenceStep);
                    sequenceEditorViewModel.SelectedCommand = sequenceStep;
                    sequenceStep.PropertyChanged += new PropertyChangedEventHandler(sequenceEditorViewModel.command_PropertyChanged);
                }

            }),
            (Func<object, bool>)(o =>
            sequenceEditorViewModel.SelectedSequence != null
            &&
            sequenceEditorViewModel.CommandToAdd != null
            && !sequenceEditorViewModel.Running));
            this.Save = new XRelayCommand<object>((Action<object>)(o =>
            {
                sequenceEditorViewModel.SequenceManager.IgnoreSequenceChanges = false;
                sequenceEditorViewModel.SequenceManager.SaveSequences();
            }));
        }


        private void UpdateCanExecute()
        {
            if (this.NewSequence == null)
                return;
            Application.Current.Dispatcher.BeginInvoke((Delegate)(() =>
            {
                this.NewSequence.RaiseCanExecuteChanged();
                this.CloneSequence.RaiseCanExecuteChanged();
                this.DeleteSequence.RaiseCanExecuteChanged();
                this.MoveCommandUp.RaiseCanExecuteChanged();
                this.DeleteCommand.RaiseCanExecuteChanged();
                this.MoveCommandDown.RaiseCanExecuteChanged();
                this.AddCommand.RaiseCanExecuteChanged();
            }));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            base.OnPropertyChanged(propertyName);
            this.UpdateCanExecute();
        }

        public void HookupChanges()
        {
            foreach (Sequence sequence in (Collection<Sequence>)this.SequenceManager.Sequences)
            {
                sequence.PropertyChanged -= new PropertyChangedEventHandler(this.Sequence_PropertyChanged);
                sequence.PropertyChanged += new PropertyChangedEventHandler(this.Sequence_PropertyChanged);
            }
        }

        private void Sequence_PropertyChanged(object sender, PropertyChangedEventArgs e) => base.OnPropertyChanged(string.Empty);
    }
}
