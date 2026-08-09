using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Engine
{
    [Export(typeof(WorkFlow))]
    public class SequentialWorkflow : WorkFlow
    {
        private object IndexLock = new object();
         
        [XmlIgnore]
        private int Index;

        private ObservableCollection<WorkFlow>_Sequence;
        [XmlArray]
        public ObservableCollection<WorkFlow> Sequence
        {
            get
            {
                return _Sequence;
            }
            set
            {
                _Sequence = value;
                InitializeSequence();
            }
        }

        public SequentialWorkflow()  : this(ignoreChange: false)
        {
        }

        public SequentialWorkflow(bool ignoreChange)  : base(ignoreChange)
        {
            Sequence = new ObservableCollection<WorkFlow>();
            Sequence.CollectionChanged += Sequence_CollectionChanged;
            if (ProgramManager.ProgramLoaded)
            {
                Sequence.Add(new WorkflowCommandHandler
                {
                    Command = new EmptyCommand()
                });
            }

            Index = 0;
            PaletteIndex = -1.0;
        }

        protected virtual void Sequence_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            lock (IndexLock)
            {
                if (e.Action == NotifyCollectionChangedAction.Add)
                {
                    foreach (WorkFlow newItem in e.NewItems)
                    {
                        if (Sequence.IndexOf(newItem) < Index)
                        {
                            Index++;
                        }

                        newItem.Parent = this;
                        newItem.Changed += workflow_Changed;
                    }
                }

                if (e.Action == NotifyCollectionChangedAction.Remove)
                {
                    foreach (WorkFlow oldItem in e.OldItems)
                    {
                        if (Sequence.IndexOf(oldItem) < Index)
                        {
                            Index--;
                        }

                        oldItem.Changed -= workflow_Changed;
                    }
                }

                if (Sequence.Count == 0 && ProgramManager.ProgramLoaded)
                {
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        Sequence.Add(new WorkflowCommandHandler
                        {
                            Command = new EmptyCommand()
                        });
                    });
                }

                if (Sequence.Count > 1)
                {
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        if (ProgramManager.ProgramLoaded)
                        {
                            WorkFlow[] array = Sequence.Where((WorkFlow c) => c is WorkflowCommandHandler && (c as WorkflowCommandHandler).Command is EmptyCommand).ToArray();
                            foreach (WorkFlow item in array)
                            {
                                if (Sequence.Count > 1)
                                {
                                    Sequence.Remove(item);
                                }
                            }
                        }
                    });
                }

                if ((e.NewItems == null || e.NewItems.Count != 1 || !(e.NewItems[0] is WorkflowCommandHandler) || !((e.NewItems[0] as WorkflowCommandHandler).Command is EmptyCommand)) && (e.OldItems == null || e.OldItems.Count != 1 || !(e.OldItems[0] is WorkflowCommandHandler) || !((e.OldItems[0] as WorkflowCommandHandler).Command is EmptyCommand)))
                {
                    OnChanged();
                }
            }
        }

        public void AddToSequence(WorkFlow workflow)
        {
            if (Application.Current.Dispatcher.CheckAccess())
            {
                Sequence.Add(workflow);
                return;
            }

            Application.Current.Dispatcher.Invoke(delegate
            {
                Sequence.Add(workflow);
            });
        }

        protected void workflow_Changed(object sender, EventArgs e)
        {
            OnChanged();
        }

        public override void Initialize()
        {
            lock (IndexLock)
            {
                Index = 0;
                base.Initialize();
                WorkFlow[] array = Sequence.ToArray();
                for (int i = 0; i < array.Length; i++)
                {
                    array[i]?.Initialize();
                }
            }
        }

        private void InitializeSequence()
        {
            OnPropertyChanged("Sequence");
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            try
            {
                lock (IndexLock)
                {
                    if (Index < 0)
                    {
                        Index = 0;
                    }

                    if (Index < Sequence.Count)
                    {
                        engine.Push(Sequence[Index]);
                        Index++;
                        return true;
                    }

                    Initialize();
                    return false;
                }
            }
            catch (Exception exception)
            {
                Log.LogError("Sequential Workflow", base.Guid, LanguageManager.Instance.GetLangValue("Operate handled error, potential thread conflict"));
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("SequentialWorkflow - Operate handled error, potential thread conflict"));
                return false;
            }
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return Sequence;
        }

        public override bool StepBack(WorkFlowEngine engine)
        {
            lock (IndexLock)
            {
                if (Index > 1)
                {
                    Index--;
                    engine.Push(Sequence[Index - 1]);
                    return true;
                }

                Initialize();
                return false;
            }
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            bool result = true;
            foreach (WorkFlow item in Sequence)
            {
                if (!item.IsValid(program, errors))
                {
                    result = false;
                }
            }

            return result;
        }

        public override WorkFlow Create()
        {
            return new SequentialWorkflow();
        }

        public override void Remove(WorkFlow child)
        {
            if (Sequence.Contains(child))
            {
                Sequence.Remove(child);
            }
        }
    }
}
