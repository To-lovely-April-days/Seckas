
using BeckmanCoulter.NetSILAS.Messages;
using Microsoft.Windows.Controls;
using Sagian.IS.Modules.ServoShuttle.Model;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
namespace Sagian.IS.Modules.ServoShuttle.Controls
{
    public class Config : UserControl, IComponentConnector, IStyleConnector
    {
        protected ConfigModel _Model;
        protected Canvas shuttleAuxCanvas;
        protected Border shuttleBorder;
        protected Image addPositionImage;
        protected ShuttlePosition latestPosition;
        public static RoutedCommand RefreshLengthCommand = new RoutedCommand("Refresh Length", typeof(Config));
        public static RoutedCommand ImportPositionsCommand = new RoutedCommand("Import Positions From Device", typeof(Config));
        public static RoutedCommand ExportPositionsCommand = new RoutedCommand("Export Positions From Device", typeof(Config));
        public static RoutedCommand ToggleTestedCommand = new RoutedCommand("Toggle Mark as Tested", typeof(Config));
        public static RoutedCommand MarkAllAsTestedCommand = new RoutedCommand("Mark All as Tested", typeof(Config));
        public static RoutedCommand GetDevicePositionCommand = new RoutedCommand("Get Device Position", typeof(Config));
        public static RoutedCommand MoveShuttle = new RoutedCommand("Move Shuttle", typeof(Config));
        public static RoutedCommand ReadBarcodeCommand = new RoutedCommand("Read Barcode", typeof(Config));
        public static RoutedCommand SaveToNewPositionCommand = new RoutedCommand("Save Distance to New Position", typeof(Config));
        public static RoutedCommand SaveToPositionCommand = new RoutedCommand("Save Distance to Selected Position", typeof(Config));
        public static RoutedCommand RotateShuttleCommand = new RoutedCommand("Rotate shuttle", typeof(Config));
        public static RoutedCommand HomeDeviceCommand = new RoutedCommand("Home Device", typeof(Config));
        internal Grid settingsGrid;
        internal ComboBox portBox;
        internal DataGrid positionGrid;
        internal ShuttleView positionListView;
        private bool _contentLoaded;

        public ConfigModel Model
        {
            get => this._Model;
            set
            {
                if (this._Model == value)
                    return;
                this._Model = value;
                this.DataContext = (object)this._Model;
            }
        }

        public Config()
        {
            if (Application.Current != null && Application.Current.TryFindResource((object)"PositionTemplate") == null)
                Application.Current.Resources.MergedDictionaries.Add((ResourceDictionary)Application.LoadComponent(new Uri("Resources\\Templates.xaml", UriKind.Relative)));
            this.InitializeComponent();
            this.positionListView.Loaded += new RoutedEventHandler(this.positionListView_Loaded);
            this.MouseMove += new MouseEventHandler(this.Config_MouseMove);
            this.positionListView.MouseMove += new MouseEventHandler(this.positionListView_MouseMove);
            this.positionListView.KeyDown += new KeyEventHandler(this.positionListView_KeyDown);
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.RefreshLengthCommand, new ExecutedRoutedEventHandler(this.RefreshLengthExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.ImportPositionsCommand, new ExecutedRoutedEventHandler(this.ImportPositionsExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.ExportPositionsCommand, new ExecutedRoutedEventHandler(this.ExportPositionsExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.ToggleTestedCommand, new ExecutedRoutedEventHandler(this.ToggleTestedExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.MarkAllAsTestedCommand, new ExecutedRoutedEventHandler(this.MarkAllAsTestedExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.GetDevicePositionCommand, new ExecutedRoutedEventHandler(this.GetDevicePositionExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.MoveShuttle, new ExecutedRoutedEventHandler(this.MoveShuttleExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.ReadBarcodeCommand, new ExecutedRoutedEventHandler(this.ReadBarcodeExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.SaveToNewPositionCommand, new ExecutedRoutedEventHandler(this.SaveToNewPositionExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.SaveToPositionCommand, new ExecutedRoutedEventHandler(this.SaveToPositionExecuted), new CanExecuteRoutedEventHandler(this.SaveToPositionCanExecute)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.RotateShuttleCommand, new ExecutedRoutedEventHandler(this.RotateShuttleExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Config.HomeDeviceCommand, new ExecutedRoutedEventHandler(this.HomeDeviceExecuted)));
            this.CommandBindings.Add(new CommandBinding((ICommand)Position.DeletePositionCommand, new ExecutedRoutedEventHandler(this.DeletePositionExecuted)));
        }

        private void HomeDeviceExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.DataContext is ConfigModel dataContext)
            {
                try
                {
                    this.IsEnabled = false;
                    dataContext.HomeShuttle();
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                finally
                {
                    this.IsEnabled = true;
                }
            }
            e.Handled = true;
        }

        private void SaveToPositionCanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = this.positionListView.SelectedItem != null;

        private void RotateShuttleExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(this.DataContext is ConfigModel dataContext))
                return;
            dataContext.HomeOnLeft = !dataContext.HomeOnLeft;
            e.Handled = true;
        }

        private void positionListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Delete || e.Source != this.positionListView)
                return;
            this.DeletePosition(this.positionListView.SelectedItem as ShuttlePosition);
        }

        private void DeletePosition(ShuttlePosition position)
        {
            if (position != null && !position.IsBarcodeReader)
                this._Model.Positions.Remove(position);
            if (this._Model.Positions.Count <= 0)
                return;
            this._Model.SelectedPosition = this._Model.Positions[0];
        }

        protected void RefreshLengthExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.DataContext is ConfigModel dataContext)
            {
                try
                {
                    this.IsEnabled = false;
                    dataContext.RefreshShuttleLength();
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                finally
                {
                    this.IsEnabled = true;
                }
            }
            e.Handled = true;
        }

        protected void ImportPositionsExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.DataContext is ConfigModel dataContext)
            {
                try
                {
                    this.IsEnabled = false;
                    dataContext.LoadPositionsFromDevice();
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                finally
                {
                    this.IsEnabled = true;
                }
            }
            e.Handled = true;
        }

        protected void ExportPositionsExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.DataContext is ConfigModel dataContext)
            {
                try
                {
                    this.IsEnabled = false;
                    dataContext.SavePositionsToDevice();
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                finally
                {
                    this.IsEnabled = true;
                }
            }
            e.Handled = true;
        }

        protected void ToggleTestedExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.positionListView.SelectedItem != null && this.positionListView.SelectedItem is ShuttlePosition)
            {
                ShuttlePosition selectedItem = this.positionListView.SelectedItem as ShuttlePosition;
                selectedItem.IsTested = !selectedItem.IsTested;
            }
            e.Handled = true;
        }

        protected void MarkAllAsTestedExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            foreach (ShuttlePosition position in (MessageList<ShuttlePosition>)this.Model.Positions)
                position.IsTested = true;
            e.Handled = true;
        }

        protected void MoveShuttleExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            ConfigModel dataContext = this.DataContext as ConfigModel;
            double parameter = (double)(Decimal)e.Parameter;
            if (dataContext != null)
            {
                ShuttlePosition selectedPosition = dataContext.SelectedPosition;
                try
                {
                    this.IsEnabled = false;
                    dataContext.MoveShuttle(parameter);
                }
                finally
                {
                    this.IsEnabled = true;
                    dataContext.SelectedPosition = selectedPosition;
                }
            }
            e.Handled = true;
        }

        protected void ReadBarcodeExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.DataContext is ConfigModel dataContext)
            {
                try
                {
                    this.IsEnabled = false;
                    int num = (int)MessageBox.Show("READ: \"" + dataContext.ReadBarcode() + "\"");
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                finally
                {
                    this.IsEnabled = true;
                }
            }
            e.Handled = true;
        }

        protected void GetDevicePositionExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.DataContext is ConfigModel dataContext)
            {
                try
                {
                    this.IsEnabled = false;
                    //this.positionListView.DeviceDistance = dataContext.GetCurrentShuttlePosition();
                }
                catch (Exception ex)
                {
                    int num = (int)MessageBox.Show(ex.Message, "Device Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                finally
                {
                    this.IsEnabled = true;
                }
            }
            e.Handled = true;
        }

        protected void SaveToNewPositionExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            IInputElement focusedElement = Keyboard.FocusedElement;
            this.portBox.Focus();
            ShuttlePosition shuttlePosition = new ShuttlePosition(this.Model)
            {
                //Distance = this.positionListView.DeviceDistance
            };
            this.Model.Positions.Add(shuttlePosition);
            this.positionListView.SelectedItem = (object)shuttlePosition;
            focusedElement?.Focus();
            e.Handled = true;
        }

        protected void SaveToPositionExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.positionListView.SelectedItem == null || !(this.positionListView.SelectedItem is ShuttlePosition))
                return;
            if (this.positionListView.SelectedItem is ShuttlePosition selectedItem)
            {
                IInputElement focusedElement = Keyboard.FocusedElement;
                this.portBox.Focus();
                //selectedItem.Distance = this.positionListView.DeviceDistance;
                focusedElement?.Focus();
            }
            e.Handled = true;
        }

        protected void DeletePositionExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Parameter == null || !(e.Parameter is ShuttlePosition))
                return;
            this.DeletePosition(e.Parameter as ShuttlePosition);
            e.Handled = true;
        }

        private void positionListView_Loaded(object sender, RoutedEventArgs e)
        {
            this.shuttleBorder = this.positionListView.Template.FindName("shuttleBorder", (FrameworkElement)this.positionListView) as Border;
            this.shuttleAuxCanvas = this.positionListView.Template.FindName("shuttleAuxCanvas", (FrameworkElement)this.positionListView) as Canvas;
            this.addPositionImage = this.positionListView.Template.FindName("addPositionImage", (FrameworkElement)this.positionListView) as Image;
            if (this.shuttleBorder == null)
                throw new Exception("Couldn't find shuttle border...");
            if (this.shuttleAuxCanvas == null)
                throw new Exception("Couldn't find shuttle canvas...");
            if (this.addPositionImage == null)
                throw new Exception("Couldn't find add position image...");
            this.shuttleBorder.MouseMove += new MouseEventHandler(this.shuttleBorder_MouseMove);
            this.shuttleBorder.MouseEnter += new MouseEventHandler(this.shuttleBorder_MouseEnter);
            this.shuttleBorder.MouseLeave += new MouseEventHandler(this.shuttleBorder_MouseLeave);
            this.shuttleBorder.MouseLeftButtonUp += new MouseButtonEventHandler(this.shuttleBorder_MouseLeftButtonUp);
            this.shuttleBorder.MouseLeftButtonDown += new MouseButtonEventHandler(this.shuttleBorder_MouseLeftButtonDown);
            this.shuttleAuxCanvas.MouseMove += new MouseEventHandler(this.shuttleAuxCanvas_MouseMove);
        }

        private void shuttleBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
        }

        private void shuttleBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
        }

        private void shuttleBorder_MouseLeave(object sender, MouseEventArgs e) => this.addPositionImage.Visibility = Visibility.Hidden;

        private void shuttleBorder_MouseEnter(object sender, MouseEventArgs e) => this.addPositionImage.Visibility = Visibility.Visible;

        private void shuttleBorder_MouseMove(object sender, MouseEventArgs e)
        {
            Point position = e.GetPosition((IInputElement)this.shuttleAuxCanvas);
            if (this.addPositionImage != null)
            {
                Canvas.SetTop((UIElement)this.addPositionImage, position.Y + 16.0);
                Canvas.SetLeft((UIElement)this.addPositionImage, position.X + 16.0);
            }
            e.Handled = true;
        }

        private void shuttleAuxCanvas_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void positionListView_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void Config_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void AddPositionButton_Click(object sender, RoutedEventArgs e)
        {
            if (this._Model.AvailableDevices.Count <= 0)
                return;
            DeviceDefinition availableDevice = this._Model.AvailableDevices[0];
            if (availableDevice.AvailableGrips.Count <= 0)
                return;
            this.latestPosition = new ShuttlePosition(this.Model)
            {
                Device = availableDevice,
                IsBarcodeReader = false,
                Distance = 0.0,
                Grip = availableDevice.AvailableGrips[0]
            };
            this._Model.Positions.Add(this.latestPosition);
            this.positionListView.SelectedItem = (object)this.latestPosition;
        }

        private void DataGridCell_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is DataGridCell element) || element.IsEditing || element.IsReadOnly)
                return;
            if (!element.IsFocused)
                element.Focus();
            DataGrid visualParent1 = Config.FindVisualParent<DataGrid>((UIElement)element);
            if (visualParent1 == null)
                return;
            if (visualParent1.SelectionUnit != DataGridSelectionUnit.FullRow)
            {
                if (element.IsSelected)
                    return;
                element.IsSelected = true;
            }
            else
            {
                DataGridRow visualParent2 = Config.FindVisualParent<DataGridRow>((UIElement)element);
                if (visualParent2 == null || visualParent2.IsSelected)
                    return;
                visualParent2.IsSelected = true;
            }
        }

        private static T FindVisualParent<T>(UIElement element) where T : UIElement
        {
            for (UIElement reference = element; reference != null; reference = VisualTreeHelper.GetParent((DependencyObject)reference) as UIElement)
            {
                if (reference is T visualParent)
                    return visualParent;
            }
            return default(T);
        }

        [DebuggerNonUserCode]
        public void InitializeComponent()
        {
            if (this._contentLoaded)
                return;
            this._contentLoaded = true;
            Application.LoadComponent((object)this, new Uri("/ServoShuttle;component/controls/config.xaml", UriKind.Relative));
        }

        [DebuggerNonUserCode]
        internal Delegate _CreateDelegate(Type delegateType, string handler) => Delegate.CreateDelegate(delegateType, (object)this, handler);

        [DebuggerNonUserCode]
        [EditorBrowsable(EditorBrowsableState.Never)]
        void IComponentConnector.Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    this.settingsGrid = (Grid)target;
                    break;
                case 2:
                    this.portBox = (ComboBox)target;
                    break;
                case 3:
                    this.positionGrid = (DataGrid)target;
                    break;
                case 5:
                    this.positionListView = (ShuttleView)target;
                    break;
                default:
                    this._contentLoaded = true;
                    break;
            }
        }

        [DebuggerNonUserCode]
        [EditorBrowsable(EditorBrowsableState.Never)]
        void IStyleConnector.Connect(int connectionId, object target)
        {
            if (connectionId != 4)
                return;
            ((Style)target).Setters.Add((SetterBase)new EventSetter()
            {
                Event = UIElement.PreviewMouseLeftButtonDownEvent,
                Handler = (Delegate)new MouseButtonEventHandler(this.DataGridCell_PreviewMouseLeftButtonDown)
            });
        }
    }
}
