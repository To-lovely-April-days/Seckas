using BioFoundry.ApplicationManager.Commands;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Engine
{
    public class ClipboardWorkflow : SequentialWorkflow
    {
        public ClipboardWorkflow()
        {
            base.Sequence.Clear();
        }

        protected override void Sequence_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (WorkFlow newItem in e.NewItems)
                {
                    newItem.Parent = this;
                    if (!base.IgnoreChanged)
                    {
                        newItem.Changed += base.workflow_Changed;
                    }
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (WorkFlow oldItem in e.OldItems)
                {
                    oldItem.Changed -= base.workflow_Changed;
                }
            }
            if (base.Sequence.Count > 1)
            {
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    WorkFlow[] array = base.Sequence.Where((WorkFlow c) => c is WorkflowCommandHandler && (c as WorkflowCommandHandler).Command is EmptyCommand).ToArray();
                    foreach (WorkFlow item in array)
                    {
                        if (base.Sequence.Count > 1)
                        {
                            base.Sequence.Remove(item);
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
}
