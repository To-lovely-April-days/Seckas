using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.ViewModels
{

    public class SequenceEditorViewModel : BindableBase, ITeachPendantPage
    {
        private Sequence SelectedSequencePrivate;

        private RobotCommand SelectedCommandPrivate;

        private RobotCommand CommandToAddPrivate;

        private string NewNamePrivate;

        private bool RenameIsActivePrivate;

        private LabwareManager LabwareManagerPrivate;

        private bool RunningPrivate;

        public TeachPendantViewModel MasterTeachPendantViewModel { get; set; }

        public IRobot Robot { get; private set; }

        public string Title => LanguageManager.Instance.GetLangValue("Sequences");

        public object Content => new SequenceEditorView
        {
            DataContext = this
        };

        public ObservableCollection<Sequence> Sequences
        {
            get
            {
                if (SelectedSequence == null && Robot.Sequences != null && Robot.Sequences.Count >= 1)
                {
                    SelectedSequence = Robot.Sequences[0];
                }
                return Robot.Sequences;
            }
        }

        public ObservableCollection<Location> Locations => Robot.Locations;

        public Sequence SelectedSequence
        {
            get
            {
                return SelectedSequencePrivate;
            }
            set
            {
                if (SelectedSequencePrivate == value)
                {
                    return;
                }
                if (SelectedSequencePrivate != null)
                {
                    foreach (RobotCommand command in SelectedSequencePrivate.Commands)
                    {
                        command.PropertyChanged -= command_PropertyChanged;
                    }
                }
                SelectedSequencePrivate = value;
                if (value != null)
                {
                    if (Robot is RobotBase)
                    {
                        (Robot as RobotBase).IgnoreSequenceChanges = true;
                    }
                    value.Commands.ForEach(delegate (RobotCommand c)
                    {
                        c.Initialize(Robot);
                    });
                    foreach (RobotCommand command2 in SelectedSequence.Commands)
                    {
                        command2.PropertyChanged += command_PropertyChanged;
                    }
                    if (SelectedSequence.Commands != null)
                    {
                        SelectedCommand = SelectedSequence.Commands.FirstOrDefault();
                    }
                    NewName = SelectedSequencePrivate.Name;
                    RenameIsActive = false;
                    if (ShowRename != null)
                    {
                        ShowRename.RaiseCanExecuteChanged();
                    }
                    if (Robot is RobotBase)
                    {
                        (Robot as RobotBase).IgnoreSequenceChanges = false;
                    }
                }
                OnPropertyChanged("SelectedSequence");
            }
        }

        public RobotCommand SelectedCommand
        {
            get
            {
                return SelectedCommandPrivate;
            }
            set
            {
                if (SelectedCommandPrivate != value)
                {
                    SelectedCommandPrivate = value;
                    value?.Initialize(Robot);
                    OnPropertyChanged("SelectedCommand");
                }
            }
        }

        public RobotCommand CommandToAdd
        {
            get
            {
                if (CommandToAddPrivate == null && Robot != null)
                {
                    CommandToAddPrivate = Robot.Commands.FirstOrDefault();
                }
                return CommandToAddPrivate;
            }
            set
            {
                if (CommandToAddPrivate != value)
                {
                    CommandToAddPrivate = value;
                    OnPropertyChanged("CommandToAdd");
                }
            }
        }

        public string NewName
        {
            get
            {
                return NewNamePrivate;
            }
            set
            {
                if (NewNamePrivate != value)
                {
                    NewNamePrivate = value;
                    OnPropertyChanged("NewName");
                }
            }
        }

        public bool RenameIsActive
        {
            get
            {
                return RenameIsActivePrivate;
            }
            set
            {
                if (RenameIsActivePrivate != value)
                {
                    RenameIsActivePrivate = value;
                    OnPropertyChanged("RenameIsActive");
                }
            }
        }

        public LabwareManager LabwareManager
        {
            get
            {
                if (LabwareManagerPrivate == null)
                {
                    LabwareManagerPrivate = BootStrapper.GetInstance<LabwareManager>();
                }
                return LabwareManagerPrivate;
            }
        }

        public XRelayCommand ChangeName { get; private set; }

        public XRelayCommand NewSequence { get; private set; }

        public XRelayCommand CloneSequence { get; private set; }

        public XRelayCommand DeleteSequence { get; private set; }

        public XRelayCommand ShowRename { get; private set; }

        public XRelayCommand CancelRename { get; private set; }

        public XRelayCommand MoveCommandUp { get; private set; }

        public XRelayCommand DeleteCommand { get; private set; }

        public XRelayCommand MoveCommandDown { get; private set; }

        public XRelayCommand CloneCommand { get; private set; }

        public XRelayCommand Run { get; private set; }

        public XRelayCommand Step { get; private set; }

        public XRelayCommand Stop { get; private set; }

        public XRelayCommand AddCommand { get; private set; }

        public bool Running
        {
            get
            {
                return RunningPrivate;
            }
            set
            {
                if (RunningPrivate != value)
                {
                    RunningPrivate = value;
                    OnPropertyChanged("Running");
                }
            }
        }

        private void command_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(string.Empty);
        }

        public SequenceEditorViewModel(IRobot robot)
        {
            ShowRename = new XRelayCommand(delegate
            {
                RenameIsActive = true;
                ShowRename.RaiseCanExecuteChanged();
            }, () => !RenameIsActive);
            Robot = robot;
            if (Sequences != null && Sequences.Count >= 1)
            {
                SelectedSequence = Sequences[0];
            }
            ChangeName = new XRelayCommand(delegate
            {
                bool flag3 = false;
                string messageBoxText = string.Empty;
                if (SelectedSequence == null)
                {
                    flag3 = true;
                    messageBoxText = "Cannot rename without choosing a sequence.";
                }
                if (Sequences.Any((Sequence s) => s.Name == NewName))
                {
                    flag3 = true;
                    messageBoxText = "This name cannot be used since it is used by an existing sequence.";
                }
                if (flag3)
                {
                    System.Windows.MessageBox.Show(messageBoxText, "Cannot Rename", MessageBoxButton.OK);
                }
                else
                {
                    RenameIsActive = false;
                    SelectedSequence.Name = NewName;
                    ShowRename.RaiseCanExecuteChanged();
                }
            }, () => SelectedSequence != null && !Running);
            CancelRename = new XRelayCommand(delegate
            {
                RenameIsActive = false;
                ShowRename.RaiseCanExecuteChanged();
            });
            NewSequence = new XRelayCommand(delegate
            {
                UserInputWindow userInputWindow2 = new UserInputWindow
                {
                    Title = "Sequence Name"
                };
                int index2 = 1;
                while (Sequences.Any((Sequence s) => s.Name == "Sequence " + index2))
                {
                    index2++;
                }
                userInputWindow2.Value = "Sequence " + index2;
                userInputWindow2.Text = "Enter Sequence Name";
                userInputWindow2.Validation = (string name) => !string.IsNullOrEmpty(name) && !name.Contains(",") && !Sequences.Any((Sequence s) => s.Name == name);
                userInputWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                bool? flag2 = userInputWindow2.ShowDialog();
                if (flag2.HasValue && flag2.Value)
                {
                    Sequence sequence2 = new Sequence
                    {
                        Name = userInputWindow2.Value
                    };
                    Sequences.Add(sequence2);
                    SelectedSequence = sequence2;
                }
            }, () => !Running);
            CloneSequence = new XRelayCommand(delegate
            {
                UserInputWindow userInputWindow = new UserInputWindow
                {
                    Title = "Clone Sequence"
                };
                int index = 1;
                while (Sequences.Any((Sequence s) => s.Name == "Sequence " + index))
                {
                    index++;
                }
                userInputWindow.Value = "Sequence " + index;
                userInputWindow.Text = "Enter New Sequence Name";
                userInputWindow.Validation = (string name) => !string.IsNullOrEmpty(name) && !Sequences.Any((Sequence s) => s.Name == name);
                userInputWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                bool? flag = userInputWindow.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    Sequence sequence = new Sequence
                    {
                        Name = userInputWindow.Value
                    };
                    foreach (RobotCommand command in SelectedSequence.Commands)
                    {
                        sequence.Commands.Add(command.Clone());
                    }
                    Sequences.Add(sequence);
                    SelectedSequence = sequence;
                    SelectedCommand = sequence.Commands.FirstOrDefault();
                }
            }, () => SelectedSequence != null && !Running);
            DeleteSequence = new XRelayCommand(delegate
            {
                if (System.Windows.MessageBox.Show("Delete selected sequence?", "Delete Sequence?", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    Sequence selectedSequence = SelectedSequence;
                    SelectedSequence = null;
                    Sequences.Remove(selectedSequence);
                    SelectedSequence = Sequences.FirstOrDefault();
                }
            }, () => SelectedSequence != null && !Running);
            MoveCommandUp = new XRelayCommand(delegate
            {
                int num5 = SelectedSequence.Commands.IndexOf(SelectedCommand);
                RobotCommand selectedCommand3 = SelectedCommand;
                SelectedSequence.Commands.Remove(selectedCommand3);
                if (num5 > 0)
                {
                    num5--;
                }
                SelectedSequence.Commands.Insert(num5, selectedCommand3);
                SelectedCommand = selectedCommand3;
            }, () => SelectedSequence != null && SelectedCommand != null && !Running);
            MoveCommandDown = new XRelayCommand(delegate
            {
                int num4 = SelectedSequence.Commands.IndexOf(SelectedCommand);
                RobotCommand selectedCommand2 = SelectedCommand;
                SelectedSequence.Commands.Remove(selectedCommand2);
                if (num4 < SelectedSequence.Commands.Count)
                {
                    num4++;
                }
                SelectedSequence.Commands.Insert(num4, selectedCommand2);
                SelectedCommand = selectedCommand2;
            }, () => SelectedSequence != null && SelectedCommand != null && !Running);
            CloneCommand = new XRelayCommand(delegate
            {
                RobotCommand robotCommand3 = SelectedCommand.Clone();
                int num3 = SelectedSequence.Commands.IndexOf(SelectedCommand);
                if (num3 < SelectedSequence.Commands.Count)
                {
                    num3++;
                }
                SelectedSequence.Commands.Insert(num3, robotCommand3);
                SelectedCommand = robotCommand3;
            }, ( )=> SelectedSequence != null && SelectedCommand != null && !Running);
            DeleteCommand = new XRelayCommand(delegate
            {
                RobotCommand selectedCommand = SelectedCommand;
                SelectedSequence.Commands.Remove(selectedCommand);
            }, () => SelectedSequence != null && SelectedCommand != null && !Running);
            Run = new XRelayCommand(delegate
            {
                string text2 = "Run";
                Running = true;
                UIHelper.ForceUIToUpdate();
                try
                {
                    LabwareDefinition currentLabware2 = MasterTeachPendantViewModel.CurrentLabware;
                    Action<RobotCommand> selectCommand = delegate (RobotCommand rc)
                    {
                        SelectedCommand = rc;
                    };
                    SelectedSequence.ExecuteFromTeachPendant(Robot, SelectedSequence.Commands.IndexOf(SelectedCommand), selectCommand, currentLabware2, delegate
                    {
                        Running = false;
                    });
                }
                catch (Exception ex2)
                {
                    System.Windows.MessageBox.Show(text2 + " failed: " + ex2.Message);
                    Running = false;
                }
            }, ( ) => SelectedSequence != null && SelectedCommand != null && !Running && Robot.HasBeenInitialized && !MasterTeachPendantViewModel.InFreeMode);
            Step = new XRelayCommand(delegate
            {
                Running = true;
                string text = "Step";
                try
                {
                    LabwareDefinition currentLabware = MasterTeachPendantViewModel.CurrentLabware;
                    int num2 = SelectedSequence.Commands.IndexOf(SelectedCommand);
                    SelectedCommand.Execute(Robot, currentLabware);
                    SelectedCommand = null;
                    if (SelectedSequence.Commands.Count - 1 > num2)
                    {
                        num2++;
                    }
                    SelectedCommand = SelectedSequence.Commands[num2];
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(text + " failed: " + ex.Message);
                }
                finally
                {
                    Running = false;
                }
            }, ( ) => SelectedSequence != null && SelectedCommand != null && !Running && Robot.HasBeenInitialized && !MasterTeachPendantViewModel.InFreeMode);
            Stop = new XRelayCommand(delegate
            {
                Running = true;
                try
                {
                    SelectedSequence.Stop();
                }
                finally
                {
                    Running = false;
                }
            }, ( ) => Running && Robot.HasBeenInitialized);
            AddCommand = new XRelayCommand(delegate
            {
                if (SelectedCommand == null)
                {
                    RobotCommand robotCommand = CommandToAdd.CreateNew();
                    SelectedSequence.Commands.Add(robotCommand);
                    SelectedCommand = robotCommand;
                    robotCommand.PropertyChanged += command_PropertyChanged;
                }
                else
                {
                    int num = SelectedSequence.Commands.IndexOf(SelectedCommand);
                    RobotCommand robotCommand2 = CommandToAdd.CreateNew();
                    SelectedSequence.Commands.Insert(num + 1, robotCommand2);
                    SelectedCommand = robotCommand2;
                    robotCommand2.PropertyChanged += command_PropertyChanged;
                }
            }, ( ) => SelectedSequence != null && CommandToAdd != null && !Running);
        }

        private void UpdateCanExecute()
        {
            if (NewSequence != null)
            {
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    NewSequence.RaiseCanExecuteChanged();
                    CloneSequence.RaiseCanExecuteChanged();
                    DeleteSequence.RaiseCanExecuteChanged();
                    MoveCommandUp.RaiseCanExecuteChanged();
                    DeleteCommand.RaiseCanExecuteChanged();
                    MoveCommandDown.RaiseCanExecuteChanged();
                    Run.RaiseCanExecuteChanged();
                    Step.RaiseCanExecuteChanged();
                    Stop.RaiseCanExecuteChanged();
                    AddCommand.RaiseCanExecuteChanged();
                });
            }
        }

        protected  void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            UpdateCanExecute();
        }
    }
}
