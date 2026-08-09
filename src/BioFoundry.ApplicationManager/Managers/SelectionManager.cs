
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace BioFoundry.ApplicationManager.Managers
{ 
    [Export(typeof(SelectionManager))]
    public class SelectionManager : IPartImportsSatisfiedNotification
    {
        [Import(typeof(IMessagingService))]
        private MessagingService MessagingService;

        [Import]
        private UndoRedoService UndoRedoService;

        private List<object> _CurrentlySelectedItems = new List<object>(); 
        public List<object> CurrentlySelectedItems => _CurrentlySelectedItems; 

        public Func<bool> ClearSelectionOnDocumentOpened { get; set; } = () => true;
         
 
        public void AddToSelection(object sender, object item)
        {
            if (item != null)
            {
                if (_CurrentlySelectedItems.Contains(item))
                {
                    _CurrentlySelectedItems.Remove(item);
                    if (item is ISelectable)
                    {
                        (item as ISelectable).IsSelected = false;
                    }
                }
                else
                {
                    _CurrentlySelectedItems.Add(item);
                    if (item is ISelectable)
                    {
                        (item as ISelectable).IsSelected = true;
                    }
                }
            }
            else
            {
                ClearSelecedItems();
            }

            bool isMultiSelect = _CurrentlySelectedItems.Count > 1;
            if (_CurrentlySelectedItems.Count == 1)
            {
                PublishMessages(_CurrentlySelectedItems.First(), isMultiSelect);
            }
            else
            {
                PublishMessages(item, isMultiSelect);
            }
        }

        public void ClearSelecedItems()
        {
            foreach (object currentlySelectedItem in CurrentlySelectedItems)
            {
                if (currentlySelectedItem is ISelectable)
                {
                    (currentlySelectedItem as ISelectable).IsSelected = false;
                }
            } 
            _CurrentlySelectedItems.Clear();
            PublishMessages(null, _CurrentlySelectedItems.Count > 1);
            Log.ProgramChangeLogContext = "";
        }

        public void Select(object sender, object item)
        {
            if (item != null)
            {
                ClearSelecedItems();
                _CurrentlySelectedItems.Add(item);
                if (item is ISelectable)
                {
                    (item as ISelectable).IsSelected = true;
                }
            }

            ResolveProgramChangeContext(item);
            PublishMessages(item, _CurrentlySelectedItems.Count > 1);
        }

        private void ResolveProgramChangeContext(object item)
        {
            if (item == null)
            {
                Log.ProgramChangeLogContext = "";
            }

            if (item is VariableBase)
            {
                Log.ProgramChangeLogContext = "Program Variable " + (item as VariableBase).Name;
            }
            else if (item is WorkFlow)
            {
                WorkFlow workflow = item as WorkFlow;
                List<string> list = new List<string>();
                list.Add(workflow.Name);
                while (workflow.Parent != null)
                {
                    workflow = workflow.Parent;
                    if (!string.IsNullOrEmpty(workflow.Name))
                    {
                        list.Insert(0, workflow.Name);
                    }
                }

                Procedure procedure = BootStrapCache.ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.WorkFlow == workflow);
                if (procedure != null)
                {
                    list.Insert(0, procedure.Title);
                }

                Log.ProgramChangeLogContext = "Workflow: " + string.Join(" - ", list);
            }
            else if (item is Instrument)
            {
                Log.ProgramChangeLogContext = "Instrument: " + (item as Instrument).InstanceName;
            }
            //else if (item is Screen)
            //{
            //    Log.ProgramChangeLogContext = "Screen: " + (item as Screen).DisplayName;
            //}
            //else if (item is Control)
            //{
            //    Control control = item as Control;
            //    Log.ProgramChangeLogContext = "Screen: " + control.GetScreen().DisplayName + " - " + control.Name;
            //}
            else if (item is Process)
            {
                Process process = item as Process;
                string text = process.Name;
                while (process.Parent != null)
                {
                    text = process.Parent.Name + " - " + text;
                    process = process.Parent;
                }

                Log.ProgramChangeLogContext = text;
            }
            else
            {
                Log.ProgramChangeLogContext = ((item != null) ? item.ToString() : "");
            }
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe<DocumentOpenedMessage>(delegate
            {
                if (ClearSelectionOnDocumentOpened())
                {
                    ClearSelecedItems();
                    PublishMessages(null, CurrentlySelectedItems.Count > 1);
                }
            });
            MessagingService.Subscribe<DocumentClosedMessage>(delegate
            {
                ClearSelecedItems();
                PublishMessages(null, CurrentlySelectedItems.Count > 1);
            });
        }

        public void DeleteAllSelected()
        {
            UndoRedoService.BeginGroupAction();
            if (CurrentlySelectedItems.Count == 0)
            {
                return;
            }

            foreach (IDeletable item in CurrentlySelectedItems.Where((object i) => i is IDeletable).Cast<IDeletable>())
            {
                if (item is WorkFlow)
                {
                    DeleteWorkflowOperation deleteWorkflowOperation = new DeleteWorkflowOperation(item as WorkFlow);
                    UndoRedoService.Add(deleteWorkflowOperation);
                    deleteWorkflowOperation.Do();
                }
                else
                {
                    item.Delete();
                }
            }

            UndoRedoService.EndGroupAction();
            ClearSelecedItems();
            PublishMessages(null, CurrentlySelectedItems.Count > 1);
        }

        public static IEnumerable<WorkFlow> Clone(IEnumerable<object> items)
        {
            UIHelper.SetWait();
            try
            {
                IEnumerable<WorkFlow> source = (from WorkFlow c in items.Where((object i) => i is WorkFlow)
                                                group c by c.Parent).SelectMany((IGrouping<WorkFlow, WorkFlow> g) => g.OrderBy((WorkFlow w) => (w.Parent != null) ? w.Parent.GetChildren().ToList().IndexOf(w) : (-1)));
                IEnumerable<WorkFlow> allChildren = source.SelectMany((WorkFlow i) => i.GetChildrenRecursive());
                return (from i in source
                        where !allChildren.Contains(i)
                        select i.Clone()).ToList();
            }
            finally
            {
                UIHelper.RemoveWait();
            }
        }

        public IEnumerable<WorkFlow> CloneSelectedWorkflows()
        {
            IEnumerable<WorkFlow> enumerable = Clone(CurrentlySelectedItems);
            if ((from WorkFlow w in CurrentlySelectedItems
                 group w by w.Parent).Count() > 1)
            {
                foreach (WorkFlow item in enumerable)
                {
                    GetRidOfUnselectedBranches(item);
                }

                return enumerable;
            }

            return enumerable;
        }

        public bool TryCloneSelectedWorkflows(out IEnumerable<WorkFlow> workFlowCollection)
        {
            workFlowCollection = null;
            IEnumerable<WorkFlow> enumerable = Clone(CurrentlySelectedItems);
            if (!CurrentlySelectedItems.Any((object w) => w is WorkFlow))
            {
                return false;
            }

            if ((from WorkFlow w in CurrentlySelectedItems
                 group w by w.Parent).Count() > 1)
            {
                foreach (WorkFlow item in enumerable)
                {
                    GetRidOfUnselectedBranches(item);
                }
            }

            workFlowCollection = enumerable;
            if (enumerable != null)
            {
                return true;
            }

            return false;
        }

        private void GetRidOfUnselectedBranches(WorkFlow workflow)
        {
            WorkFlow[] array = workflow.GetChildren().ToArray();
            foreach (WorkFlow workFlow in array)
            {
                IEnumerable<WorkFlow> childrenRecursive = workFlow.GetChildrenRecursive();
                if (!workFlow.WasSelectedBeforeCloneing && !childrenRecursive.Any((WorkFlow c) => c.WasSelectedBeforeCloneing))
                {
                    workFlow.Delete();
                }
                else
                {
                    GetRidOfUnselectedBranches(workFlow);
                }
            }
        }

        public void Delete(object item)
        {
            if (CurrentlySelectedItems.Contains(item) && CurrentlySelectedItems.Count > 1)
            {
                DeleteAllSelected();
            }
            else if (item is IDeletable)
            {
                (item as IDeletable).Delete();
                if (CurrentlySelectedItems.Contains(item))
                {
                    CurrentlySelectedItems.Remove(item);
                }

                PublishMessages(CurrentlySelectedItems.FirstOrDefault(), CurrentlySelectedItems.Count > 1);
            }
        }

        public void PublishMessages(object item, bool isMultiSelect)
        {
            MessagingService.SafePublish(new SelectedItemChangedMessage(this, item, isMultiSelect));
            string name;
            string imageUrl;
            if (!isMultiSelect)
            {
                (name, imageUrl) = GetItemNameAndImageUrl(item);
            }
            else
            {
                name = null;
                imageUrl = null;
            }

            MessagingService.SafePublish(new AdvancedPropertiesChangedMessage(this, name, imageUrl));
        }

        private (string name, string imageUrl) GetItemNameAndImageUrl(object item)
        {
            string text = null;
            string item2 = null;
            if (item == null)
            {
                return (item2, text);
            }

            //Control control = item as Control;
            //if (control != null)
            //{
            //    item2 = control.Name;
            //    text = control.ImageLocation;
            //}
            //else
            {
                DataTableDescription dataTableDescription = item as DataTableDescription;
                if (dataTableDescription != null)
                {
                    item2 = dataTableDescription.Name;
                    text = Path.Combine("/BioFoundry.ApplicationManager;component/Images", "DataTable2.png");
                }
                else
                {
                    Instrument instrument = item as Instrument;
                    if (instrument != null)
                    {
                        item2 = instrument.InstanceName;
                        text = instrument.ImageLocation;
                    }
                    else
                    {
                        Procedure procedure = item as Procedure;
                        if (procedure != null)
                        {
                            item2 = procedure.Title;
                            text = Path.Combine("/BioFoundry.ApplicationManager;component/Images", "NewProcedureStar.png");
                        }
                        else
                        {
                            //Screen screen = item as Screen;
                            //if (screen != null)
                            //{
                            //    item2 = screen.DisplayName;
                            //    text = Path.Combine("/BioFoundry.ApplicationManager;component/Images", "NewScreenStar.png");
                            //}
                            //else
                            {
                                Script script = item as Script;
                                if (script != null)
                                {
                                    item2 = script.Title;
                                    text = Path.Combine("/BioFoundry.ApplicationManager;component/Images", "NewScriptStar.png");
                                }
                                else
                                {
                                    WorkFlow workFlow = item as WorkFlow;
                                    if (workFlow != null)
                                    {
                                        item2 = workFlow.Description;
                                        text = workFlow.ImageLocation;
                                    }
                                    else
                                    {
                                        VariableBase variableBase = item as VariableBase;
                                        if (variableBase != null)
                                        {
                                            item2 = variableBase.Name;
                                            string path = null;
                                            if (item is StringVariable)
                                            {
                                                path = "SmallT.png";
                                            }
                                            else if (item is NumberVariable)
                                            {
                                                path = "Smalln.png";
                                            }
                                            else if (item is BooleanVariable)
                                            {
                                                path = "SmallCheck16.png";
                                            }

                                            text = Path.Combine("BioFoundry.Controls;component/Images", path);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(text))
            {
                return (null, null);
            }

            return (item2, text.StartsWith("pack:") ? text : ("pack://application:,,," + text));
        }
    }
}
