

using Sagian.IS.Modules.CustomLengthShuttle;
using Sagian.IS.Modules.ServoShuttle.Model;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Sagian.IS.Modules.ServoShuttle.Controls
{
  public class ShuttleView : ListView
  {
    public static RoutedCommand SelectPositionCommand = new RoutedCommand("Select Position", typeof (ShuttleView));
    public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(nameof (IsReadOnly), typeof (bool), typeof (ShuttleView), (PropertyMetadata) new FrameworkPropertyMetadata((object) false, new PropertyChangedCallback(ShuttleView.OnIsReadOnlyChanged)));
    private Dispatcher _dispatcher;
    //private NumericUpDown _deviceDistance;

    public bool IsReadOnly
    {
      get
      {
        try
        {
          //return this._dispatcher != Dispatcher.CurrentDispatcher ? (bool) this._dispatcher.Invoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  return this.GetValue(ShuttleView.IsReadOnlyProperty);
          //}, (object) null) : (bool) this.GetValue(ShuttleView.IsReadOnlyProperty);
          return (bool)this.GetValue(ShuttleView.IsReadOnlyProperty);
                }
        catch
        {
          return (bool) ShuttleView.IsReadOnlyProperty.DefaultMetadata.DefaultValue;
        }
      }
      set
      {
        if (this._dispatcher != Dispatcher.CurrentDispatcher) this.SetValue(ShuttleView.IsReadOnlyProperty, (object) value);
          //this._dispatcher.BeginInvoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  this.SetValue(ShuttleView.IsReadOnlyProperty, (object) value);
          //}, (object) null);

        else
          this.SetValue(ShuttleView.IsReadOnlyProperty, (object) value);
      }
    }

    private static void OnIsReadOnlyChanged(
      DependencyObject o,
      DependencyPropertyChangedEventArgs e)
    {
    }

    //public double DeviceDistance
    //{
    //  get => this._deviceDistance != null ? (double) this._deviceDistance.Value : 0.0;
    //  set
    //  {
    //    if (this._deviceDistance == null)
    //      throw new Exception("No control was found for the device distance.  Unable to set new device distance value.");
    //    this._deviceDistance.Value = (Decimal) value;
    //  }
    //}

    public ShuttleView()
    {
      this._dispatcher = Dispatcher.CurrentDispatcher;
      this.SelectionChanged += new SelectionChangedEventHandler(this.ShuttleView_SelectionChanged);
    }

    private void ShuttleView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      ShuttlePosition selectedItem = this.SelectedItem as ShuttlePosition;
      //if (this._deviceDistance != null && selectedItem != null)
      //{
      //  selectedItem.PropertyChanged += new PropertyChangedEventHandler(this.position_PropertyChanged);
      //  this._deviceDistance.Value = (Decimal) selectedItem.Distance;
      //}
      foreach (ShuttlePosition shuttlePosition in e.RemovedItems.OfType<ShuttlePosition>())
      {
        try
        {
          if (shuttlePosition != null)
            shuttlePosition.PropertyChanged -= new PropertyChangedEventHandler(this.position_PropertyChanged);
        }
        catch (Exception ex)
        {
        }
      }
    }

    private void position_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
      ShuttlePosition selectedItem = this.SelectedItem as ShuttlePosition;
      //if (!(e.PropertyName == "Distance") || selectedItem == null || this._deviceDistance == null)
      //  return;
      //this._deviceDistance.Value = (Decimal) selectedItem.Distance;
    }

    public override void OnApplyTemplate()
    {
      base.OnApplyTemplate();
      this.CommandBindings.Add(new CommandBinding((ICommand) ShuttleView.SelectPositionCommand, new ExecutedRoutedEventHandler(this.SelectPositionExecuted)));
      //this._deviceDistance = this.FindNameRecursive("PART_DeviceDistance") as NumericUpDown;
    }

    protected void SelectPositionExecuted(object sender, ExecutedRoutedEventArgs e) => this.SelectedItem = e.Parameter;

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
      base.OnMouseLeftButtonDown(e);
      this.Focus();
      if (!(this.DataContext is ConfigModel dataContext))
        return;
      Point point = this.GetTemplateChild("PART_RelativePosition") is UIElement templateChild ? e.GetPosition((IInputElement) templateChild) : throw new Exception("Could not find element with name 'PART_RelativePosition' in ShuttleView template.");
      DeviceDefinition deviceDefinition = dataContext.AvailableDevices.FirstOrDefault<DeviceDefinition>((Func<DeviceDefinition, bool>) (device => device.AvailableGrips.Any<string>()));
      if (deviceDefinition != null)
      {
        ShuttlePosition shuttlePosition = new ShuttlePosition(dataContext)
        {
          Device = deviceDefinition,
          IsBarcodeReader = false,
          Distance = point.X,
          Grip = deviceDefinition.AvailableGrips[0],
          Index = dataContext.Positions.Where<ShuttlePosition>((Func<ShuttlePosition, bool>) (pos => !pos.IsBarcodeReader)).Count<ShuttlePosition>()
        };
        dataContext.Positions.Add(shuttlePosition);
        dataContext.SelectedPosition = shuttlePosition;
      }
      else
      {
        int num = (int) MessageBox.Show("To add a new position, please make sure you have at least one transporter installed and that it has at least one grip defined.");
      }
      e.Handled = true;
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
      base.OnItemsChanged(e);
      if (e.Action != NotifyCollectionChangedAction.Add || e.NewItems.Count <= 0)
        return;
      this.SelectedItem = e.NewItems[0];
    }
  }
}
