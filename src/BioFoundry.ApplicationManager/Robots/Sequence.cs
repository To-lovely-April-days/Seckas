using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class Sequence : BindableBase
    { 
        private volatile bool StopRequested; 
        private int ExecutionIndex; 
        private int index;

        private string _Name;
        [XmlAttribute]
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (value.Contains(","))
                {
                    MessageBox.Show("Sequence Names cannot contain commas.");
                }
                SetProperty(ref _Name, value);
            }
        }

        private ObservableCollection<RobotCommand> _Commands = new ObservableCollection<RobotCommand>();
        public ObservableCollection<RobotCommand> Commands
        {
            get
            {
                return _Commands;
            }
            set
            {
                if (_Commands != value)
                {
                    UnhookCommands();
                    SetProperty(ref _Commands, value);
                    HookupCommands(); 
                }
            }
        }

        public Sequence()
        {
            HookupCommands();
            BootStrapper.GetInstance<IMessagingService>();
        }

        public void RenameTeachPoint(string oldName, string newName)
        {
            foreach (RobotCommand command in Commands)
            {
                command.RenameTeachPoint(oldName, newName);
            }
        }

        public void Execute(IRobot robot, LabwareDefinition labwareDefinition)
        {
            robot.CurrentLabware = labwareDefinition;
            Execute(robot, 0, labwareDefinition);
            ExecutionIndex = 0;
        }

        public void Execute(IRobot robot, int startIndex, LabwareDefinition labwareDefinition)
        {
            robot.CurrentLabware = labwareDefinition;
            for (index = startIndex; index < Commands.Count; index++)
            {
                ExecutionIndex = index;
                if (robot.StopIsRequested)
                {
                    break;
                }
                Commands[index].Execute(robot, labwareDefinition);
            }
        }

        public void ExecuteFromTeachPendant(IRobot robot, int startIndex, Action<RobotCommand> selectCommand, LabwareDefinition labwareDefinition, Action callBack)
        {
            robot.CurrentLabware = labwareDefinition;
            StopRequested = false;
            Task.Factory.StartNew(delegate
            {
                bool flag = false;
                for (int i = startIndex; i < Commands.Count; i++)
                {
                    if (StopRequested)
                    {
                        return;
                    }
                    if (selectCommand != null)
                    {
                        selectCommand(Commands[i]);
                    }
                    try
                    {
                        Commands[i].Execute(robot, labwareDefinition);
                    }
                    catch (Exception ex2)
                    {
                        flag = true;
                        MessageBox.Show(LanguageManager.Instance.GetLangValue("Execution failed:") + ex2.Message);
                        break;
                    }
                }
                if (!flag)
                {
                    selectCommand(Commands[startIndex]);
                }
            }).ContinueWith(delegate (Task t)
            {
                if (t.IsFaulted)
                {
                    t.Exception.Handle(delegate (Exception ex)
                    {
                        Log.LogException(ex, "sequence execution from teach pendant.");
                        return true;
                    });
                }
                callBack();
            });
        }

        public void Stop()
        {
            StopRequested = true;
        }

        private void UnhookCommands()
        {
            if (_Commands == null)
            {
                return;
            }
            _Commands.CollectionChanged -= CommandsPrivate_CollectionChanged;
            foreach (RobotCommand item in _Commands)
            {
                item.PropertyChanged -= command_PropertyChanged;
            }
        }

        private void command_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            RaisePropertyChanged("Command." + e.PropertyName);
        }

        private void CommandsPrivate_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (RobotCommand newItem in e.NewItems)
                {
                    newItem.PropertyChanged += command_PropertyChanged;
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (RobotCommand oldItem in e.OldItems)
                {
                    oldItem.PropertyChanged -= command_PropertyChanged;
                }
            }
            RaisePropertyChanged("Commands.Collection");
        }

        public void HookupCommands()
        {
            if (_Commands == null)
            {
                return;
            }
            _Commands.CollectionChanged += CommandsPrivate_CollectionChanged;
            foreach (RobotCommand item in _Commands)
            {
                item.PropertyChanged -= command_PropertyChanged;
                item.PropertyChanged += command_PropertyChanged;
            }
        }

        
    }
}
