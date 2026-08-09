using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ISelectable = BioFoundry.Base.Common.ISelectable;

namespace BioFoundry.ApplicationManager.Views
{ 
    public partial class WorkFlowView : UserControl
    { 
        private enum Directons
        {
            None = 0,
            Left = 2,
            Right = 4,
            Top = 8,
            Bottom = 0x10
        }

        private ProgramManager ProgramManager;

        private SelectionManager SelectionManager;

        private bool MouseIsDown;

        private Point MouseDownPoint;

        private bool SecondClick;

        private Directons ScrollDirections;

        private IMessagingService MessagingService;

        public static readonly DependencyProperty IsEditableProperty = DependencyProperty.Register("IsEditable", typeof(bool), typeof(WorkFlowView), new PropertyMetadata(true, OnIsEditableChanged));

        private DispatcherTimer ScrollTimer;

        private List<DependencyObject> HitTestResults = new List<DependencyObject>();

        private Point MainTemplateMouseDownPoint;

        private bool MainTemplateMouseDown;

        private bool DoingMainTemplateDrag;

        private PasteTargetPosition PasteTargetPosition;

        private object PasteTargetPrivate;

        private UndoRedoService UndoRedoService;

        public bool IsEditable
        {
            get
            {
                return (bool)GetValue(IsEditableProperty);
            }
            set
            {
                SetValue(IsEditableProperty, value);
            }
        }

        public object PasteTarget
        {
            get
            {
                return PasteTargetPrivate;
            }
            set
            {
                if (PasteTargetPrivate != value)
                {
                    if (value == null)
                    {
                        PasteTargetPrivate = value;
                    }
                    else
                    {
                        PasteTargetPrivate = value;
                    }
                }
            }
        }

        private ContentControl DragDropContainer => BootStrapCache.DragDropContainer;

        private static void OnIsEditableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((WorkFlowView)d).OnIsEditableChanged(e);
        }

        protected virtual void OnIsEditableChanged(DependencyPropertyChangedEventArgs e)
        {
        }

        public WorkFlowView()
        {
            UndoRedoService = BootStrapper.GetInstance<UndoRedoService>();
            MessagingService = BootStrapper.GetInstance<IMessagingService>();
            InitializeComponent();
        }

        public Grid GetWorkflowGrid()
        {
            return WorkflowGrid;
        }

        public void ScrollToTop()
        {
            ScrollView.ScrollToTop();
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainPanel.CaptureMouse();
            MouseIsDown = true;
            MouseDownPoint = e.GetPosition(MainPanel);
            SetRectanglePosition(MouseDownPoint);
            SelectionRectangle.Visibility = Visibility.Visible;
            SecondClick = e.ClickCount == 2;
            if (ScrollTimer == null)
            {
                ScrollTimer = new DispatcherTimer();
            }
            if (ScrollTimer.IsEnabled)
            {
                ScrollTimer.Stop();
            }
            ScrollTimer.Interval = TimeSpan.FromSeconds(0.05);
            ScrollTimer.Tick += ScrollTimer_Tick;
            ScrollDirections = Directons.None;
            ScrollTimer.Start();
        }

        private void ScrollTimer_Tick(object sender, EventArgs e)
        {
            if (!MouseIsDown)
            {
                ScrollTimer.Stop();
                return;
            }
            base.Dispatcher.Invoke(delegate
            {
                double num = 10.0;
                if ((ScrollDirections & Directons.Right) > Directons.None)
                {
                    ScrollView.ScrollToHorizontalOffset(ScrollView.HorizontalOffset + num);
                }
                if ((ScrollDirections & Directons.Left) > Directons.None)
                {
                    ScrollView.ScrollToHorizontalOffset(ScrollView.HorizontalOffset - num);
                }
                if ((ScrollDirections & Directons.Top) > Directons.None)
                {
                    ScrollView.ScrollToVerticalOffset(ScrollView.VerticalOffset + num);
                }
                if ((ScrollDirections & Directons.Bottom) > Directons.None)
                {
                    ScrollView.ScrollToVerticalOffset(ScrollView.VerticalOffset - num);
                }
            });
        }

        private void MainGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseIsDown)
            {
                ScrollDirections = Directons.None;
                Point position = e.GetPosition(ScrollView);
                if (position.X > ScrollView.ActualWidth)
                {
                    ScrollDirections |= Directons.Right;
                }
                if (position.X < 0.0)
                {
                    ScrollDirections |= Directons.Left;
                }
                if (position.Y < 0.0)
                {
                    ScrollDirections |= Directons.Bottom;
                }
                if (position.Y > ScrollView.ActualHeight)
                {
                    ScrollDirections |= Directons.Top;
                }
                SetRectanglePosition(e.GetPosition(MainPanel));
            }
        }

        private void SetRectanglePosition(Point mousePosition)
        {
            RectangleGeometry mouseDownRectangle = GetMouseDownRectangle(mousePosition);
            SelectionRectangle.Width = mouseDownRectangle.Bounds.Width;
            SelectionRectangle.Height = mouseDownRectangle.Bounds.Height;
            SelectionRectangle.Margin = new Thickness(mouseDownRectangle.Bounds.Left, mouseDownRectangle.Bounds.Top, 0.0, 0.0);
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

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            MainPanel.ReleaseMouseCapture();
            if (!MouseIsDown && !MainTemplateMouseDown)
            {
                return;
            }
            MouseIsDown = false;
            SelectionRectangle.Visibility = Visibility.Collapsed;
            if (MainTemplateMouseDown)
            {
                MouseDownPoint = e.GetPosition(MainPanel);
            }
            HitTestResults.Clear();
            VisualTreeHelper.HitTest(MainPanel, null, HitTestCallback, new GeometryHitTestParameters(GetMouseDownRectangle(e.GetPosition(MainPanel))));
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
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

        private bool IsEmptyCommand(WorkFlow workflow)
        {
            if (workflow is WorkflowCommandHandler)
            {
                return (workflow as WorkflowCommandHandler).Command is EmptyCommand;
            }
            return false;
        }

        private void SelectItem(object item)
        {
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.Select(this, item);
        }

        private void Grid_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            CommandManager.InvalidateRequerySuggested();
        }

        private void ContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            HitTestResults.Clear();
            Point position = Mouse.GetPosition(MainPanel);
            Point point = new Point(position.X + 1.0, position.Y + 1.0);
            VisualTreeHelper.HitTest(MainPanel, null, HitTestCallback, new GeometryHitTestParameters(new RectangleGeometry(new Rect(position, point))));
            List<ISelectable> source = (from FrameworkElement f in HitTestResults.Where((DependencyObject i) => i is FrameworkElement)
                                        where f.Tag is ISelectable
                                        select f.Tag as ISelectable).Distinct().ToList();
            ISelectable selectable = null;
            if (source.Any())
            {
                selectable = source.First();
                if (SelectionManager == null)
                {
                    SelectionManager = BootStrapper.GetInstance<SelectionManager>();
                }
                if (!SelectionManager.CurrentlySelectedItems.Contains(selectable))
                {
                    SelectionManager.Select(this, selectable);
                }
            }
            IEnumerable<Grid> source2 = from Grid g in HitTestResults.Where((DependencyObject i) => i is Grid)
                                        where g.Name == "TopDropTarget"
                                        select g;
            IEnumerable<Grid> source3 = from Grid g in HitTestResults.Where((DependencyObject i) => i is Grid)
                                        where g.Name == "BottomDropTarget"
                                        select g;
            if (source2.Any())
            {
                PasteTargetPosition = PasteTargetPosition.Top;
                PasteTarget = selectable;
            }
            else if (source3.Any())
            {
                PasteTargetPosition = PasteTargetPosition.Bottom;
                PasteTarget = selectable;
            }
            else
            {
                PasteTarget = null;
            }
        }

        private void ContextMenu_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (!IsEditable)
            {
                e.Handled = true;
            }
            HitTestResults.Clear();
            Point position = Mouse.GetPosition(MainPanel);
            Point point = new Point(position.X + 1.0, position.Y + 1.0);
            VisualTreeHelper.HitTest(MainPanel, null, HitTestCallback, new GeometryHitTestParameters(new RectangleGeometry(new Rect(position, point))));
            List<ISelectable> source = (from FrameworkElement f in HitTestResults.Where((DependencyObject i) => i is FrameworkElement)
                                        where f.Tag is ISelectable
                                        select f.Tag as ISelectable).ToList();
            if (source.Any())
            {
                source.First();
            }
        }

        private void CommandBindingCopy_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ClipboardService instance = BootStrapper.GetInstance<ClipboardService>();
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            if (SelectionManager.CurrentlySelectedItems.Where((object i) => i is WorkFlow).Cast<WorkFlow>().ToList()  .Any())
            {
                IEnumerable<WorkFlow> items = SelectionManager.CloneSelectedWorkflows();
                instance.AddItems(items);
            }
        }

        private void CommandBindingCut_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ClipboardService instance = BootStrapper.GetInstance<ClipboardService>();
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            if (SelectionManager.CurrentlySelectedItems.Where((object i) => i is WorkFlow).Cast<WorkFlow>().ToList()  .Any())
            {
                IEnumerable<WorkFlow> items = SelectionManager.CloneSelectedWorkflows();
                instance.AddItems(items);
                SelectionManager.DeleteAllSelected();
            }
        }

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (!IsEditable)
            {
                e.CanExecute = false;
                return;
            }
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.UIEnabled)
            {
                if (SelectionManager == null)
                {
                    SelectionManager = BootStrapper.GetInstance<SelectionManager>();
                }
                List<WorkFlow> source = SelectionManager.CurrentlySelectedItems.Where((object i) => i is WorkFlow).Cast<WorkFlow>().ToList();
                if (source.Count() == 1 && source.First() is WorkflowCommandHandler && (source.First() as WorkflowCommandHandler).Command is EmptyCommand)
                {
                    e.CanExecute = false;
                }
                else
                {
                    e.CanExecute = true;
                }
            }
            else
            {
                e.CanExecute = false;
            }
        }

        private void CommandBindingPaste_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (PasteTargetPosition == PasteTargetPosition.Top)
            {
                DoTopDrop(PasteTarget as WorkFlow, new WorkflowDragContainer
                {
                    Workflows = GetWorkflowsToPaste()
                });
            }
            if (PasteTargetPosition == PasteTargetPosition.Bottom)
            {
                DoBottomDrop(PasteTarget as WorkFlow, new WorkflowDragContainer
                {
                    Workflows = GetWorkflowsToPaste()
                });
            }
        }

        private void CommandBindingPaste_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (!IsEditable)
            {
                e.CanExecute = false;
                return;
            }
            ClipboardService instance = BootStrapper.GetInstance<ClipboardService>();
            IEnumerable<WorkFlow> workflowsSelectedInClipboard = GetWorkflowsSelectedInClipboard();
            bool flag2 = (e.CanExecute = PasteTarget != null && (workflowsSelectedInClipboard.Any() || instance.LastAddedItems.Any()));
        }

        private void CommandBindingSelectAll_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.ClearSelecedItems();
            Procedure procedure = BootStrapper.GetInstance<DocumentManager>().CurrentDocument as Procedure;
            if (procedure == null)
            {
                return;
            }
            foreach (WorkFlow item in procedure.WorkFlow.GetChildrenRecursive())
            {
                SelectionManager.AddToSelection(this, item);
            }
        }

        private IEnumerable<WorkFlow> GetWorkflowsSelectedInClipboard()
        {
            return from w in BootStrapper.GetInstance<ClipboardService>().Items.SelectMany((WorkFlow i) => i.GetChildrenRecursive())
                   where w is ISelectable && (w as ISelectable).IsSelected
                   select w;
        }

        private IEnumerable<WorkFlow> GetWorkflowsToPaste()
        {
            ClipboardService instance = BootStrapper.GetInstance<ClipboardService>();
            if (GetWorkflowsSelectedInClipboard().Any())
            {
                return SelectionManager.CloneSelectedWorkflows();
            }
            return SelectionManager.Clone(instance.LastAddedItems);
        }

        private void MainTemplateGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            MainTemplateMouseDown = true;
            DoingMainTemplateDrag = false;
            MainTemplateMouseDownPoint = e.GetPosition(this);
            SecondClick = e.ClickCount == 2;
        }

        private void MainTemplateGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (MainTemplateMouseDown && !DoingMainTemplateDrag && !DoingMainTemplateDrag && IsEditable)
            {
                Point position = e.GetPosition(this);
                double num = Math.Abs(MainTemplateMouseDownPoint.X - position.X);
                double num2 = Math.Abs(MainTemplateMouseDownPoint.Y - position.Y);
                if (num > 5.0 || num2 > 5.0)
                {
                    (sender as Grid).ReleaseMouseCapture();
                    DoDrag(  ((sender as Grid).Tag as WorkFlow ) !, position);
                }
            }
        }

        private void MainTemplateGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Grid_MouseLeftButtonUp(sender, e);
            (sender as Grid).ReleaseMouseCapture();
            MainTemplateMouseDown = false;
        }

        private void DoDrag(WorkFlow sender, Point mousePosition)
        {
            if (!IsEditable)
            {
                return;
            }
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (!ProgramManager.CurrentProgram.UIEnabled || DoingMainTemplateDrag)
            {
                return;
            }
            DoingMainTemplateDrag = true;
            if (sender == null)
            {
                return;
            }
            try
            {
                DragDropContainer.Content = new Image
                {
                    Source = new BitmapImage(new Uri(sender.ImageLocation, UriKind.RelativeOrAbsolute)),
                    Width = 48.0,
                    Height = 48.0,
                    Opacity = 0.6,
                    Margin = new Thickness(-24.0, -24.0, 0.0, 0.0)
                };
                WorkFlow item = sender.Clone();
                WorkflowDragContainer workflowDragContainer = new WorkflowDragContainer
                {
                    Workflows = new List<WorkFlow> { item },
                    Callback = delegate
                    {
                        if (!Keyboard.IsKeyDown(Key.LeftCtrl) && !Keyboard.IsKeyDown(Key.RightCtrl))
                        {
                            DeleteWorkflowOperation deleteWorkflowOperation = new DeleteWorkflowOperation(sender);
                            UndoRedoService.Add(deleteWorkflowOperation);
                            deleteWorkflowOperation.Do();
                        }
                    }
                };
                workflowDragContainer.IsValidDropTarget = (WorkFlow w) => !sender.GetChildrenRecursive().Any((WorkFlow wf) => wf == w);
                DataObject data = new DataObject(typeof(WorkflowDragContainer), workflowDragContainer);
                DragDrop.DoDragDrop(this, data, DragDropEffects.Copy);
                Trace.WriteLine("Doing Drag...");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not do drag and drop. Error:") + ex.Message);
            }
        }

        private void Undo_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (UndoRedoService.UndoCommand.CanExecute())
            {
                e.CanExecute = true;
            }
            else
            {
                e.CanExecute = false;
            }
        }

        private void Undo_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            UndoRedoService.UndoCommand.Execute();
        }

        private void Redo_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (UndoRedoService.RedoCommand.CanExecute())
            {
                e.CanExecute = true;
            }
            else
            {
                e.CanExecute = false;
            }
        }

        private void Redo_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            UndoRedoService.RedoCommand.Execute();
        }

        private double GetVerticalOffsetOfElement(FrameworkElement element)
        {
            return element.TransformToAncestor(WorkflowGrid).Transform(new Point(0.0, 0.0)).Y;
        }

        private double GetHorizontalOffsetOfElement(FrameworkElement element)
        {
            return element.TransformToAncestor(WorkflowGrid).Transform(new Point(0.0, 0.0)).X;
        }

        public void ScrollWorkflowIntoView(WorkFlow workflow)
        {
            try
            {
                if (workflow == null)
                {
                    return;
                }
                DependencyObject dependencyObject = null;
                dependencyObject = RootItemsControl.ItemContainerGenerator.ContainerFromItem(workflow);
                if (dependencyObject == null)
                {
                    dependencyObject = (from ic in FindVisualChildren<ItemsControl>(RootItemsControl)
                                        select ic.ItemContainerGenerator.ContainerFromItem(workflow)).FirstOrDefault((DependencyObject v) => v != null);
                }
                if (dependencyObject != null)
                {
                    double verticalOffsetOfElement = GetVerticalOffsetOfElement(dependencyObject as FrameworkElement);
                    double horizontalOffsetOfElement = GetHorizontalOffsetOfElement(dependencyObject as FrameworkElement);
                    if (verticalOffsetOfElement > ScrollView.VerticalOffset + ScrollView.ActualHeight - 150.0)
                    {
                        ScrollView.ScrollToVerticalOffset(verticalOffsetOfElement - ScrollView.ActualHeight + 150.0);
                    }
                    else if (verticalOffsetOfElement < ScrollView.VerticalOffset)
                    {
                        ScrollView.ScrollToVerticalOffset(verticalOffsetOfElement);
                    }
                    if (horizontalOffsetOfElement > ScrollView.HorizontalOffset + ScrollView.ActualWidth - 0.0)
                    {
                        ScrollView.ScrollToHorizontalOffset(horizontalOffsetOfElement - ScrollView.ActualWidth + 0.0);
                    }
                    else if (horizontalOffsetOfElement < ScrollView.HorizontalOffset)
                    {
                        ScrollView.ScrollToHorizontalOffset(horizontalOffsetOfElement);
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null)
            {
                yield break;
            }
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                if (child != null && child is T)
                {
                    yield return (T)child;
                }
                IEnumerable<T> enumerable = FindVisualChildren<T>(child !);
                if (enumerable == null || !enumerable.Any())
                {
                    continue;
                }
                foreach (T item in enumerable)
                {
                    yield return item;
                }
            }
        }

        private void DoBottomDrop(WorkFlow existingCommand, WorkflowDragContainer data)
        {
            if (!IsEditable)
            {
                return;
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.ClearSelecedItems();
            if (existingCommand.Parent != null && existingCommand.Parent is SequentialWorkflow)
            {
                SequentialWorkflow sequentialWorkflow = existingCommand.Parent as SequentialWorkflow;
                int num = sequentialWorkflow.Sequence.IndexOf(existingCommand);
                num++;
                UndoRedoService.BeginGroupAction();
                foreach (WorkFlow workflow in data.Workflows)
                {
                    if (num >= sequentialWorkflow.Sequence.Count)
                    {
                        AddWorkflowOperation addWorkflowOperation = new AddWorkflowOperation(workflow, sequentialWorkflow);
                        UndoRedoService.Add(addWorkflowOperation);
                        addWorkflowOperation.Do();
                    }
                    else
                    {
                        InsertWorkflowOperation insertWorkflowOperation = new InsertWorkflowOperation(workflow, sequentialWorkflow, num);
                        UndoRedoService.Add(insertWorkflowOperation);
                        insertWorkflowOperation.Do();
                    }
                    SelectionManager.AddToSelection(this, workflow);
                    workflow.GetChildren().ForEach(delegate (WorkFlow c)
                    {
                        if (!IsEmptyCommand(c) && c is ISelectable)
                        {
                            SelectionManager.AddToSelection(this, c);
                        }
                    });
                    num++;
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
            else if (existingCommand.Parent == null)
            {
                SequentialWorkflow sequence = existingCommand as SequentialWorkflow;
                int num2 = 0;
                UndoRedoService.BeginGroupAction();
                foreach (WorkFlow workflow2 in data.Workflows)
                {
                    InsertWorkflowOperation insertWorkflowOperation2 = new InsertWorkflowOperation(workflow2, sequence !, num2);
                    UndoRedoService.Add(insertWorkflowOperation2);
                    insertWorkflowOperation2.Do();
                    SelectionManager.AddToSelection(this, workflow2);
                    workflow2.GetChildren().ForEach(delegate (WorkFlow c)
                    {
                        if (!IsEmptyCommand(c) && c is ISelectable)
                        {
                            SelectionManager.AddToSelection(this, c);
                        }
                    });
                    num2++;
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
            SendWorkflowUpdateMessage();
        }

        private void DropTarget_DragOver(object sender, DragEventArgs e)
        {
            if (IsEditable)
            {
                Grid grid = sender as Grid;
                WorkFlow workFlow = grid.Tag as WorkFlow;
                if (grid.Tag is Procedure)
                {
                    workFlow = (grid.Tag as Procedure).WorkFlow;
                }
                WorkflowDragContainer workflowDragContainer = e.Data.GetData(typeof(WorkflowDragContainer)) as WorkflowDragContainer;
                if (workFlow != null && workflowDragContainer != null && !workflowDragContainer.IsValidDropTarget(workFlow))
                {
                    e.Effects = DragDropEffects.None;
                }
            }
        }

        private void BottomDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (IsEditable)
            {
                Grid grid = sender as Grid;
                WorkFlow workFlow = grid.Tag as WorkFlow;
                if (grid.Tag is Procedure)
                {
                    workFlow = (grid.Tag as Procedure).WorkFlow;
                }
                WorkflowDragContainer workflowDragContainer = e.Data.GetData(typeof(WorkflowDragContainer)) as WorkflowDragContainer;
                if (workflowDragContainer != null && workflowDragContainer.IsValidDropTarget(workFlow))
                {
                    DoBottomDrop(workFlow, workflowDragContainer);
                }
            }
        }

        private void BottomOfLoopDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (!IsEditable)
            {
                return;
            }
            WorkFlow workFlow = (sender as Grid).Tag as WorkFlow;
            WorkflowDragContainer workflowDragContainer = e.Data.GetData(typeof(WorkflowDragContainer)) as WorkflowDragContainer;
            if (workflowDragContainer == null || !workflowDragContainer.IsValidDropTarget(workFlow !) || !(workFlow is IWorkFlowLoop))
            {
                return;
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.ClearSelecedItems();
            IWorkFlowLoop workFlowLoop = workFlow as IWorkFlowLoop;
            UndoRedoService.BeginGroupAction();
            foreach (WorkFlow workflow in workflowDragContainer.Workflows)
            {
                AddWorkflowOperation addWorkflowOperation = new AddWorkflowOperation(workflow, workFlowLoop.Sequence);
                UndoRedoService.Add(addWorkflowOperation);
                addWorkflowOperation.Do();
                SelectionManager.AddToSelection(this, workflow);
                workflow.GetChildren().ForEach(delegate (WorkFlow c)
                {
                    if (!IsEmptyCommand(c) && c is ISelectable)
                    {
                        SelectionManager.AddToSelection(this, c);
                    }
                });
            }
            workflowDragContainer.Callback();
            UndoRedoService.EndGroupAction();
            SendWorkflowUpdateMessage();
        }

        private void BelowLoopDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (!IsEditable)
            {
                return;
            }
            WorkFlow workFlow = (sender as Grid).Tag as WorkFlow;
            WorkflowDragContainer workflowDragContainer = e.Data.GetData(typeof(WorkflowDragContainer)) as WorkflowDragContainer;
            if (workflowDragContainer == null || !workflowDragContainer.IsValidDropTarget(workFlow) || !(workFlow is IWorkFlowLoop))
            {
                return;
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.ClearSelecedItems();
            IWorkFlowLoop workFlowLoop = workFlow as IWorkFlowLoop;
            if (workFlowLoop.Parent == null || !(workFlowLoop.Parent is SequentialWorkflow))
            {
                return;
            }
            SequentialWorkflow sequentialWorkflow = workFlowLoop.Parent as SequentialWorkflow;
            int num = sequentialWorkflow.Sequence.IndexOf(workFlowLoop as WorkFlow);
            num++;
            UndoRedoService.BeginGroupAction();
            foreach (WorkFlow workflow in workflowDragContainer.Workflows)
            {
                if (num >= sequentialWorkflow.Sequence.Count)
                {
                    AddWorkflowOperation addWorkflowOperation = new AddWorkflowOperation(workflow, sequentialWorkflow);
                    UndoRedoService.Add(addWorkflowOperation);
                    addWorkflowOperation.Do();
                }
                else
                {
                    InsertWorkflowOperation insertWorkflowOperation = new InsertWorkflowOperation(workflow, sequentialWorkflow, num);
                    UndoRedoService.Add(insertWorkflowOperation);
                    insertWorkflowOperation.Do();
                }
                num++;
                SelectionManager.AddToSelection(this, workflow);
                workflow.GetChildren().ForEach(delegate (WorkFlow c)
                {
                    if (!IsEmptyCommand(c) && c is ISelectable)
                    {
                        SelectionManager.AddToSelection(this, c);
                    }
                });
            }
            workflowDragContainer.Callback();
            UndoRedoService.EndGroupAction();
            SendWorkflowUpdateMessage();
        }

        private void BottomOfBranchDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (!IsEditable)
            {
                return;
            }
            WorkFlow workFlow = (sender as Grid).Tag as WorkFlow;
            WorkflowDragContainer workflowDragContainer = e.Data.GetData(typeof(WorkflowDragContainer)) as WorkflowDragContainer;
            if (workflowDragContainer == null || !workflowDragContainer.IsValidDropTarget(workFlow) || !(workFlow is BranchingWorkflow))
            {
                return;
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.ClearSelecedItems();
            BranchingWorkflow branchingWorkflow = workFlow as BranchingWorkflow;
            if (branchingWorkflow.Parent == null || !(branchingWorkflow.Parent is SequentialWorkflow))
            {
                return;
            }
            SequentialWorkflow sequentialWorkflow = branchingWorkflow.Parent as SequentialWorkflow;
            int num = sequentialWorkflow.Sequence.IndexOf(branchingWorkflow);
            num++;
            UndoRedoService.BeginGroupAction();
            foreach (WorkFlow workflow in workflowDragContainer.Workflows)
            {
                if (num >= sequentialWorkflow.Sequence.Count)
                {
                    AddWorkflowOperation addWorkflowOperation = new AddWorkflowOperation(workflow, sequentialWorkflow);
                    UndoRedoService.Add(addWorkflowOperation);
                    addWorkflowOperation.Do();
                }
                else
                {
                    InsertWorkflowOperation insertWorkflowOperation = new InsertWorkflowOperation(workflow, sequentialWorkflow, num);
                    UndoRedoService.Add(insertWorkflowOperation);
                    insertWorkflowOperation.Do();
                }
                num++;
                SelectionManager.AddToSelection(this, workflow);
                workflow.GetChildren().ForEach(delegate (WorkFlow c)
                {
                    if (!IsEmptyCommand(c) && c is ISelectable)
                    {
                        SelectionManager.AddToSelection(this, c);
                    }
                });
            }
            workflowDragContainer.Callback();
            UndoRedoService.EndGroupAction();
            SendWorkflowUpdateMessage();
        }

        private void DoTopDrop(WorkFlow existingCommand, WorkflowDragContainer data)
        {
            if (!IsEditable || existingCommand == null || data == null)
            {
                return;
            }
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.ClearSelecedItems();
            if (existingCommand.Parent != null && existingCommand.Parent is SequentialWorkflow)
            {
                SequentialWorkflow sequentialWorkflow = existingCommand.Parent as SequentialWorkflow;
                int num = sequentialWorkflow.Sequence.IndexOf(existingCommand);
                UndoRedoService.BeginGroupAction();
                foreach (WorkFlow workflow in data.Workflows)
                {
                    if (num >= sequentialWorkflow.Sequence.Count)
                    {
                        AddWorkflowOperation addWorkflowOperation = new AddWorkflowOperation(workflow, sequentialWorkflow);
                        UndoRedoService.Add(addWorkflowOperation);
                        addWorkflowOperation.Do();
                    }
                    else
                    {
                        InsertWorkflowOperation insertWorkflowOperation = new InsertWorkflowOperation(workflow, sequentialWorkflow, num);
                        UndoRedoService.Add(insertWorkflowOperation);
                        insertWorkflowOperation.Do();
                    }
                    num++;
                    SelectionManager.AddToSelection(this, workflow);
                    workflow.GetChildren().ForEach(delegate (WorkFlow c)
                    {
                        if (!IsEmptyCommand(c) && c is ISelectable)
                        {
                            SelectionManager.AddToSelection(this, c);
                        }
                    });
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
            else if (existingCommand.Parent == null)
            {
                UndoRedoService.BeginGroupAction();
                foreach (WorkFlow workflow2 in data.Workflows)
                {
                    SequentialWorkflow sequence = existingCommand as SequentialWorkflow;
                    AddWorkflowOperation addWorkflowOperation2 = new AddWorkflowOperation(workflow2, sequence);
                    UndoRedoService.Add(addWorkflowOperation2);
                    addWorkflowOperation2.Do();
                    SelectionManager.AddToSelection(this, workflow2);
                    workflow2.GetChildren().ForEach(delegate (WorkFlow c)
                    {
                        if (!IsEmptyCommand(c) && c is ISelectable)
                        {
                            SelectionManager.AddToSelection(this, c);
                        }
                    });
                }
                data.Callback();
                UndoRedoService.EndGroupAction();
            }
            SendWorkflowUpdateMessage();
        }

        private void TopDropTarget_Drop(object sender, DragEventArgs e)
        {
            if (IsEditable)
            {
                Grid grid = sender as Grid;
                WorkFlow workFlow = grid.Tag as WorkFlow;
                if (grid.Tag is Procedure)
                {
                    workFlow = (grid.Tag as Procedure).WorkFlow;
                }
                WorkflowDragContainer workflowDragContainer = e.Data.GetData(typeof(WorkflowDragContainer)) as WorkflowDragContainer;
                if (workflowDragContainer != null && workflowDragContainer.IsValidDropTarget(workFlow))
                {
                    DoTopDrop(workFlow, workflowDragContainer);
                }
            }
        }

        private void DropTargetContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            if (!this.IsEditable)
            {
                return;
            }
            try
            {
                this.HitTestResults.Clear();
                Point position = Mouse.GetPosition(this.MainPanel);
                Point point = new Point(position.X + 1.0, position.Y + 1.0);
                VisualTreeHelper.HitTest(this.MainPanel, null, new HitTestResultCallback(this.HitTestCallback), new GeometryHitTestParameters(new RectangleGeometry(new Rect(position, point))));
                Grid grid = (from i in this.HitTestResults
                             where i is Grid
                             select i).Cast<Grid>().FirstOrDefault<Grid>();
                if (grid != null)
                {
                    WorkFlow workFlow = grid.Tag as WorkFlow;
                    if (workFlow == null)
                    {
                        if (grid.Name == "TopDropTarget")
                        {
                            if (grid.Tag is Procedure)
                            {
                                this.PasteTarget = ((grid.Tag as Procedure).WorkFlow as SequentialWorkflow).Sequence.Last<WorkFlow>();
                                this.PasteTargetPosition = PasteTargetPosition.Bottom;
                                return;
                            }
                        }
                        else
                        {
                            if (!(grid.Name == "BottomDropTarget"))
                            {
                                this.PasteTarget = null;
                                return;
                            }
                            if (grid.Tag is Procedure)
                            {
                                this.PasteTarget = ((grid.Tag as Procedure).WorkFlow as SequentialWorkflow).Sequence.First<WorkFlow>();
                                this.PasteTargetPosition = PasteTargetPosition.Top;
                                return;
                            }
                        }
                    }
                    this.PasteTarget = workFlow !;
                    string name = grid.Name;
                    if (name == "BottomOfLoopDropTarget")
                    {
                        IWorkFlowLoop workFlowLoop = workFlow as IWorkFlowLoop;
                        this.PasteTarget = workFlowLoop.Sequence.Sequence.Last<WorkFlow>();
                        this.PasteTargetPosition = PasteTargetPosition.Bottom;
                    }
                    if (name == "BottomOfBranchDropTarget")
                    {
                        this.PasteTarget = workFlow !;
                        this.PasteTargetPosition = PasteTargetPosition.Bottom;
                    }
                    if (name == "BelowLoopDropTarget")
                    {
                        this.PasteTarget = workFlow !;
                        this.PasteTargetPosition = PasteTargetPosition.Bottom;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Error opening right click menu:") + ex.Message);
                Log.WriteLine(EventType.Error, ex.Message);
            }
        }

        private void SendWorkflowUpdateMessage()
        {
            MessagingService.SafePublish(new DocumentUpdatedMessage(this, base.DataContext as IDocument));
        }


    }

}
