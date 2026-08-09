using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using BioFoundry.ProcessModule.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BioFoundry.ProcessModule.Views
{
    public partial class ProcessListView : UserControl, INotifyPropertyChanged
    {
        private ConfigurationManager GlobalConfigurationManagerPrivate;


        private SelectionManager SelectionManagerPrivate;

        private UndoRedoService UndoRedoServicePrivate;

        private Point MainTemplateMouseDownPoint;

        private bool MainTemplateMouseDown;

        private bool DoingMainTemplateDrag;

        private bool MouseIsDown;

        private Point MouseDownPoint;

        private bool SecondClick;

        private List<DependencyObject> HitTestResults = new List<DependencyObject>();

        private IMessagingService MessagingService => BootStrapCache.MessagingService;

        private ProgramManager ProgramManager => BootStrapCache.ProgramManager;

        private ConfigurationManager GlobalConfigurationManager => GlobalConfigurationManagerPrivate;


        public SelectionManager SelectionManager
        {
            get
            {
                if (SelectionManagerPrivate == null)
                {
                    SelectionManagerPrivate = BootStrapper.GetInstance<SelectionManager>();
                }
                return SelectionManagerPrivate;
            }
            set
            {
                if (SelectionManagerPrivate != value)
                {
                    SelectionManagerPrivate = value;
                }
            }
        }

        public UndoRedoService UndoRedoService
        {
            get
            {
                if (UndoRedoServicePrivate == null)
                {
                    UndoRedoServicePrivate = BootStrapper.GetInstance<UndoRedoService>();
                }
                return UndoRedoServicePrivate;
            }
            set
            {
                if (UndoRedoServicePrivate != value)
                {
                    UndoRedoServicePrivate = value;
                }
            }
        }

        private ContentControl DragDropContainer => BootStrapCache.ProcessDragDropContainer;

        public event PropertyChangedEventHandler PropertyChanged;

        public ProcessListView()
        {
            InitializeComponent();
            base.Loaded += ProcessListView_Loaded;
            
        }

        private void ProcessListView_Loaded(object sender, RoutedEventArgs e)
        {
            if (BootStrapper.HasBeenInitialized)
            {
                GlobalConfigurationManagerPrivate = BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager;
            }
        }

        private bool CanDragDrop()
        {
            if (ProgramManager.CurrentProgram.IsRunning && !ProgramManager.CurrentProgram.IsPaused)
            {
                return false;
            }
            return true;
        }

        private void DropTarget_DragOver(object sender, DragEventArgs e)
        {
            if (!CanDragDrop())
            {
                e.Effects = DragDropEffects.None;
                return;
            }
            Process process = (sender as Grid).Tag as Process;
            ProcessDragContainer processDragContainer = e.Data.GetData(typeof(ProcessDragContainer)) as ProcessDragContainer;
            if (process != null && processDragContainer != null && !processDragContainer.IsValidDropTarget(process))
            {
                e.Effects = DragDropEffects.None;
            }
        }

        private void BottomDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (CanDragDrop())
            {
                Process process = (sender as Grid).Tag as Process;
                ProcessDragContainer processDragContainer = e.Data.GetData(typeof(ProcessDragContainer)) as ProcessDragContainer;
                if (processDragContainer != null && processDragContainer.IsValidDropTarget(process))
                {
                    DoBottomDrop(process, processDragContainer);
                }
            }
        }

        private void DoBottomDrop(Process existingCommand, ProcessDragContainer data)
        {
            if (!CanDragDrop())
            {
                return;
            }
            SelectionManager.ClearSelecedItems();
            if (existingCommand.Parent != null)
            {
                Process parent = existingCommand.Parent;
                int num = parent.SubProcesses.IndexOf(existingCommand);
                num++;
                UndoRedoService.BeginGroupAction();
                foreach (Process workflow in data.Workflows)
                {
                    Process process = workflow.Clone(data.DragType == DragType.Move);
                    workflow.MarkedForDeletion = true;
                    if (num >= parent.SubProcesses.Count)
                    {
                        AddProcessOperation addProcessOperation = new AddProcessOperation(process, parent);
                        UndoRedoService.Add(addProcessOperation);
                        addProcessOperation.Do();
                    }
                    else
                    {
                        InsertProcessOperation insertProcessOperation = new InsertProcessOperation(process, parent, num);
                        UndoRedoService.Add(insertProcessOperation);
                        insertProcessOperation.Do();
                    }
                    SelectionManager.AddToSelection(this, process);
                    process.SubProcesses.ForEach(delegate (Process c)
                    {
                        SelectionManager.AddToSelection(this, c);
                    });
                    num++;
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
            else
            {
                int num2 = 0;
                UndoRedoService.BeginGroupAction();
                foreach (Process workflow2 in data.Workflows)
                {
                    Process process2 = workflow2.Clone(data.DragType == DragType.Move);
                    workflow2.MarkedForDeletion = true;
                    InsertProcessOperation insertProcessOperation2 = new InsertProcessOperation(process2, existingCommand, num2);
                    UndoRedoService.Add(insertProcessOperation2);
                    insertProcessOperation2.Do();
                    SelectionManager.AddToSelection(this, process2);
                    process2.SubProcesses.ForEach(delegate (Process c)
                    {
                        SelectionManager.AddToSelection(this, c);
                    });
                    num2++;
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
        }

        private void DoTopDrop(Process existingCommand, ProcessDragContainer data)
        {
            if (!CanDragDrop() || existingCommand == null || data == null)
            {
                return;
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }

            SelectionManager.ClearSelecedItems();
            if (existingCommand.Parent != null && existingCommand.Parent != null)
            {
                Process parent = existingCommand.Parent;
                int num = parent.SubProcesses.IndexOf(existingCommand);
                UndoRedoService.BeginGroupAction();
                foreach (Process workflow in data.Workflows)
                {
                    Process process = workflow.Clone(data.DragType == DragType.Move);
                    if (num >= parent.SubProcesses.Count)
                    {
                        AddProcessOperation addProcessOperation = new AddProcessOperation(process, parent);
                        UndoRedoService.Add(addProcessOperation);
                        addProcessOperation.Do();
                    }
                    else
                    {
                        InsertProcessOperation insertProcessOperation = new InsertProcessOperation(process, parent, num);
                        UndoRedoService.Add(insertProcessOperation);
                        insertProcessOperation.Do();
                    }
                    num++;
                    SelectionManager.AddToSelection(this, process);
                    process.SubProcesses.ForEach(delegate (Process c)
                    {
                        SelectionManager.AddToSelection(this, c);
                    });
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
            else
            {
                if (existingCommand.Parent != null)
                {
                    return;
                }
                UndoRedoService.BeginGroupAction();
                foreach (Process workflow2 in data.Workflows)
                {
                    Process process2 = workflow2.Clone(data.DragType == DragType.Move);
                    AddProcessOperation addProcessOperation2 = new AddProcessOperation(process2, existingCommand);
                    UndoRedoService.Add(addProcessOperation2);
                    addProcessOperation2.Do();
                    SelectionManager.AddToSelection(this, process2);
                    process2.SubProcesses.ForEach(delegate (Process c)
                    {
                        SelectionManager.AddToSelection(this, c);
                    });
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
        }

        private void TopDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (CanDragDrop())
            {
                Process process = (sender as Grid).Tag as Process;
                ProcessDragContainer processDragContainer = e.Data.GetData(typeof(ProcessDragContainer)) as ProcessDragContainer;
                if (processDragContainer != null && processDragContainer.IsValidDropTarget(process))
                {
                    DoTopDrop(process, processDragContainer);
                }
            }
        }

        private void MainTemplateGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            DoingMainTemplateDrag = false;
            MainTemplateMouseDownPoint = e.GetPosition(this);
            SecondClick = e.ClickCount == 2;
            MainTemplateMouseDown = true;
        }

        private void MainTemplateGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (MainTemplateMouseDown && !DoingMainTemplateDrag)
            {
                Point position = e.GetPosition(this);
                double num = Math.Abs(MainTemplateMouseDownPoint.X - position.X);
                double num2 = Math.Abs(MainTemplateMouseDownPoint.Y - position.Y);
                if (num > 5.0 || num2 > 5.0)
                {
                    (sender as Grid).ReleaseMouseCapture();
                    DoDrag((sender as Grid).Tag as Process, position);
                }
            }
        }
        private void DoDrag(Process sender, Point mousePosition)
        {
            if (!CanDragDrop() || DoingMainTemplateDrag || sender is EmptyProcess || sender == null)
            {
                return;
            }
            DoingMainTemplateDrag = true;

            if (DragDropContainer == null)
            {
                BootStrapper.SatisfyImports(this);
            }
            try
            {
                if (string.IsNullOrEmpty(sender.ImageSource))
                {
                    DragDropContainer.Content = sender.Name;
                }
                else
                {
                    DragDropContainer.Content = new Image
                    {
                        Source = new BitmapImage(new Uri(sender.ImageSource, UriKind.RelativeOrAbsolute)),
                        Width = 48.0,
                        Height = 48.0,
                        Opacity = 0.6,
                        Margin = new Thickness(-24.0, -24.0, 0.0, 0.0)
                    };
                }
                bool flag = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
                Process workflow = sender.Clone(!flag);
                sender.MarkedForDeletion = !flag;
                ProcessDragContainer processDragContainer = new ProcessDragContainer
                {
                    DragType = (flag ? DragType.Copy : DragType.Move),
                    Workflows = new List<Process> { workflow },
                    Callback = delegate
                    {
                        if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                        {
                            if (workflow is MultiPlateInstrumentProcess)
                            {
                                (workflow as MultiPlateInstrumentProcess).CloneSisters();
                            }
                        }
                        else
                        {
                            DeleteProcessOperation deleteProcessOperation = new DeleteProcessOperation(sender);
                            UndoRedoService.Add(deleteProcessOperation);
                            deleteProcessOperation.Do();
                        }
                    }
                };
                processDragContainer.IsValidDropTarget = (Process w) => !sender.SubProcesses.Any((Process wf) => wf == w);
                DataObject data = new DataObject(typeof(ProcessDragContainer), processDragContainer);
                DragDrop.DoDragDrop(this, data, DragDropEffects.Copy);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Could not do drag and drop. Error: " + ex.Message);
            }
        }

        //主要功能是选中 一个 Process 
        private void MainTemplateGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Grid_MouseLeftButtonUp(sender, e);
            (sender as Grid).ReleaseMouseCapture();
            MainTemplateMouseDown = false;
        }
        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!MouseIsDown && !MainTemplateMouseDown)
            {
                return;
            }
            MouseIsDown = false;
            if (MainTemplateMouseDown)
            {
                MouseDownPoint = e.GetPosition(MainPanel);
            }
            HitTestResults.Clear();
            VisualTreeHelper.HitTest(MainPanel, null, HitTestCallback, new GeometryHitTestParameters(GetMouseDownRectangle(e.GetPosition(MainPanel))));
            List<ISelectable> list = (from FrameworkElement f in HitTestResults.Where((DependencyObject i) => i is FrameworkElement)
                                      where f.Tag is ISelectable && f.Name != "BelowLoopDropTarget" && f.Name != "BottomOfLoopDropTarget" && f.Name != "BottomOfBranchDropTarget"
                                      select f.Tag as ISelectable).ToList();
            List<ISelectable> list2 = new List<ISelectable>();
            foreach (ISelectable item in list)
            {
                if (!list2.Contains(item))
                {
                    list2.Add(item);
                }
            }
            if (list2.Count > 1)
            {
                if (Keyboard.IsKeyUp(Key.LeftCtrl) && Keyboard.IsKeyUp(Key.RightCtrl))
                {
                    SelectionManager.ClearSelecedItems();
                }
                foreach (ISelectable item2 in list2)
                {
                    SelectionManager.AddToSelection(this, item2);
                }
            }
            else if (list2.Count == 1)
            {
                ISelectable selectable = list2.First();
                if (Keyboard.IsKeyUp(Key.LeftCtrl) && Keyboard.IsKeyUp(Key.RightCtrl))
                {
                    SelectionManager.Select(this, selectable);
                }
                else
                {
                    SelectionManager.AddToSelection(this, selectable);
                }
                if (selectable is IDoubleClickable && SecondClick)
                {
                    (selectable as IDoubleClickable).OnDoubleClick();
                }
            }
            e.Handled = true;
        }

        private IEnumerable<T> FindChilddren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj is T && ((FrameworkElement)depObj).Tag is ISelectable)
            {
                yield return depObj as T;
            }
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                foreach (T item in FindChilddren<T>(child))
                {
                    yield return item;
                }
            }
        }

        private RectangleGeometry GetMouseDownRectangle(Point mousePosition)
        {
            double num = Math.Min(mousePosition.X, MouseDownPoint.X);
            double num2 = Math.Min(mousePosition.Y, MouseDownPoint.Y);
            double width = Math.Max(Math.Max(mousePosition.X, MouseDownPoint.X) - num, 1.0);
            double height = Math.Max(Math.Max(mousePosition.Y, MouseDownPoint.Y) - num2, 1.0);
            return new RectangleGeometry(new Rect(num, num2, width, height));
        }

        public HitTestResultBehavior HitTestCallback(HitTestResult htrResult)
        {
            switch (((GeometryHitTestResult)htrResult).IntersectionDetail)
            {
                case IntersectionDetail.FullyContains:
                    if (!HitTestResults.Contains(htrResult.VisualHit))
                    {
                        HitTestResults.Add(htrResult.VisualHit);
                    }
                    return HitTestResultBehavior.Continue;
                case IntersectionDetail.Intersects:
                    if (!HitTestResults.Contains(htrResult.VisualHit))
                    {
                        HitTestResults.Add(htrResult.VisualHit);
                    }
                    return HitTestResultBehavior.Continue;
                case IntersectionDetail.FullyInside:
                    if (!HitTestResults.Contains(htrResult.VisualHit))
                    {
                        HitTestResults.Add(htrResult.VisualHit);
                    }
                    return HitTestResultBehavior.Continue;
                case IntersectionDetail.Empty:
                    return HitTestResultBehavior.Continue;
                default:
                    return HitTestResultBehavior.Stop;
            }
        }

        private void ItemsControl_LayoutUpdated(object sender, EventArgs e)
        {
            List<MultiPlateInstrumentProcess> list = new List<MultiPlateInstrumentProcess>();
            if (control == null)
            {
                return;
            }
            foreach (Grid item in (from d in control.Descendants()
                                   where d is Grid && (d as Grid).Tag is Process && (d as Grid).Parent == null
                                   select d).Cast<Grid>())
            {
                if (!(item.Tag is MultiPlateInstrumentProcess))
                {
                    continue;
                }
                MultiPlateInstrumentProcess multiPlateInstrumentProcess = item.Tag as MultiPlateInstrumentProcess;
                if (multiPlateInstrumentProcess.Container == null || multiPlateInstrumentProcess.Container == item)
                {
                    if (!list.Contains(multiPlateInstrumentProcess))
                    {
                        list.Add(multiPlateInstrumentProcess);
                    }
                    multiPlateInstrumentProcess.Container = item;
                    Point point = item.TransformToAncestor(control).Transform(new Point(0.0, 0.0));
                    if (point.Y > 0.0)
                    {
                        multiPlateInstrumentProcess.YPosition = point.Y;
                    }
                }
            }
        }



        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }
}
