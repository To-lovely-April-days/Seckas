
using Sagian.IS.Modules.ServoShuttle.Model;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace Sagian.IS.Modules.ServoShuttle.Controls
{
  public class Position : UserControl, IComponentConnector
  {
    private UIElement dragElement;
    private bool _isMouseDown;
    private Point _StartDragPoint;
    private Point _CurrentDragPoint;
    private Dispatcher _dispatcher;
    public static RoutedCommand DeletePositionCommand = new RoutedCommand(nameof (DeletePositionCommand), typeof (Position));
    public static readonly DependencyProperty IsDraggingProperty = DependencyProperty.Register(nameof (IsDragging), typeof (bool), typeof (Position), (PropertyMetadata) new FrameworkPropertyMetadata((object) false, new PropertyChangedCallback(Position.OnIsDraggingChanged)));
    public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(nameof (IsReadOnly), typeof (bool), typeof (Position), (PropertyMetadata) new FrameworkPropertyMetadata((object) false, new PropertyChangedCallback(Position.OnIsReadOnlyChanged)));
    public static readonly DependencyProperty IsUpsideDownProperty = DependencyProperty.Register(nameof (IsUpsideDown), typeof (bool), typeof (Position), (PropertyMetadata) new FrameworkPropertyMetadata((object) false, new PropertyChangedCallback(Position.OnIsUpsideDownChanged)));
    internal Position positionControl;
    private bool _contentLoaded;

    public bool IsDragging
    {
      get
      {
        try
        {
          //return this._dispatcher != Dispatcher.CurrentDispatcher ? (bool) this._dispatcher.Invoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  return this.GetValue(Position.IsDraggingProperty);
          //}, (object) null) : (bool) this.GetValue(Position.IsDraggingProperty);
          return (bool)this.GetValue(Position.IsDraggingProperty);
        }
        catch
        {
          return (bool) Position.IsDraggingProperty.DefaultMetadata.DefaultValue;
        }
      }
      set
      {
        if (this._dispatcher != Dispatcher.CurrentDispatcher)
          //this._dispatcher.BeginInvoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  this.SetValue(Position.IsDraggingProperty, (object) value);
          //}, (object) null);
          this.SetValue(Position.IsDraggingProperty, (object) value);
        else
          this.SetValue(Position.IsDraggingProperty, (object) value);
      }
    }

    private static void OnIsDraggingChanged(
      DependencyObject o,
      DependencyPropertyChangedEventArgs e)
    {
    }

    public bool IsReadOnly
    {
      get
      {
        try
        {
          //return this._dispatcher != Dispatcher.CurrentDispatcher ? (bool) this._dispatcher.Invoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  return this.GetValue(Position.IsReadOnlyProperty);
          //}, (object) null) : (bool) this.GetValue(Position.IsReadOnlyProperty);
          return (bool)this.GetValue(Position.IsReadOnlyProperty);
        }
        catch
        {
          return (bool) Position.IsReadOnlyProperty.DefaultMetadata.DefaultValue;
        }
      }
      set
      {
        if (this._dispatcher != Dispatcher.CurrentDispatcher)
          //this._dispatcher.BeginInvoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  this.SetValue(Position.IsReadOnlyProperty, (object) value);
          //}, (object) null);
          this.SetValue(Position.IsReadOnlyProperty, (object) value);
        else
          this.SetValue(Position.IsReadOnlyProperty, (object) value);
      }
    }

    private static void OnIsReadOnlyChanged(
      DependencyObject o,
      DependencyPropertyChangedEventArgs e)
    {
    }

    public bool IsUpsideDown
    {
      get
      {
        try
        {
          //return this._dispatcher != Dispatcher.CurrentDispatcher ? (bool) this._dispatcher.Invoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  return this.GetValue(Position.IsUpsideDownProperty);
          //}, (object) null) : (bool) this.GetValue(Position.IsUpsideDownProperty);
          return (bool)this.GetValue(Position.IsUpsideDownProperty);
        }
        catch
        {
          return (bool) Position.IsUpsideDownProperty.DefaultMetadata.DefaultValue;
        }
      }
      set
      {
        if (this._dispatcher != Dispatcher.CurrentDispatcher)
          //this._dispatcher.BeginInvoke(DispatcherPriority.Background, (Delegate) delegate
          //{
          //  this.SetValue(Position.IsUpsideDownProperty, (object) value);
          //}, (object) null);
          this.SetValue(Position.IsUpsideDownProperty, (object) value);
        else
          this.SetValue(Position.IsUpsideDownProperty, (object) value);
      }
    }

    private static void OnIsUpsideDownChanged(
      DependencyObject o,
      DependencyPropertyChangedEventArgs e)
    {
    }

    public Position()
    {
      this.InitializeComponent();
      this.MouseEnter += new MouseEventHandler(this.Position_MouseEnter);
    }

    private void Position_MouseEnter(object sender, MouseEventArgs e)
    {
    }

    public override void OnApplyTemplate()
    {
      base.OnApplyTemplate();
      this.Focusable = false;
      this._dispatcher = Dispatcher.CurrentDispatcher;
      this.dragElement = this.GetTemplateChild("PART_Draggable") as UIElement;
      if (this.dragElement == null)
        throw new Exception("No PART_Draggable element found in Position template.");
      this.dragElement.PreviewMouseLeftButtonDown += new MouseButtonEventHandler(this.dragElement_PreviewMouseLeftButtonDown);
      this.dragElement.PreviewMouseMove += new MouseEventHandler(this.dragElement_PreviewMouseMove);
      this.dragElement.PreviewMouseLeftButtonUp += new MouseButtonEventHandler(this.dragElement_PreviewMouseLeftButtonUp);
      this.dragElement.MouseLeftButtonUp += new MouseButtonEventHandler(this.dragElement_MouseLeftButtonUp);
    }

    private void dragElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => e.Handled = true;

    private void dragElement_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
      ShuttleView parent1 = this.GetParent<ShuttleView>();
      Canvas parent2 = this.GetParent<Canvas>();
      if (parent1 == null)
        throw new Exception("Couldn't find parent ShuttleView for Position.");
      this.MoveToTop();
      this.SetSelected(true);
      if (this.IsReadOnly)
        return;
      this._isMouseDown = true;
      this._CurrentDragPoint = e.GetPosition((IInputElement) parent2);
      this.dragElement.CaptureMouse();
      e.Handled = true;
    }

    private void dragElement_PreviewMouseMove(object sender, MouseEventArgs e)
    {
      ShuttleView parent1 = this.GetParent<ShuttleView>();
      Canvas parent2 = this.GetParent<Canvas>();
      if (parent1 == null)
        throw new Exception("Couldn't find parent ShuttleView for Position.");
      if (this.IsReadOnly || !this._isMouseDown)
        return;
      this.IsDragging = true;
      Point position = e.GetPosition((IInputElement) parent2);
      double num = position.X - this._CurrentDragPoint.X;
      if (!(this.DataContext is ShuttlePosition dataContext))
        return;
      double distance = dataContext.Distance;
      dataContext.Distance += num;
      if (dataContext.Distance == distance)
        return;
      this._CurrentDragPoint = position;
    }

    private void dragElement_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
      if (this.GetParent<ShuttleView>() == null)
        throw new Exception("Couldn't find parent ShuttleView for Position.");
      if (this.IsReadOnly)
        return;
      Mouse.Capture((IInputElement) null);
      this._isMouseDown = false;
      this.IsDragging = false;
      e.Handled = true;
    }

    private ParentType GetParent<ParentType>() where ParentType : class
    {
      DependencyObject parent1 = VisualTreeHelper.GetParent((DependencyObject) this);
      ParentType parent2 = default (ParentType);
      for (; parent1 != null; parent1 = VisualTreeHelper.GetParent(parent1))
      {
        if (parent1 is ParentType)
        {
          parent2 = parent1 as ParentType;
          break;
        }
      }
      return parent2;
    }

    private void MoveToTop()
    {
      Canvas parent1 = this.GetParent<Canvas>();
      ListViewItem parent2 = this.GetParent<ListViewItem>();
      if (parent1 == null)
        throw new Exception("Unable to find parent Canvas.  Unable to initialize Position.");
      foreach (object child in parent1.Children)
      {
        if (child is UIElement element)
          Panel.SetZIndex(element, 0);
      }
      if (parent2 == null)
        return;
      Panel.SetZIndex((UIElement) parent2, 1);
    }

    private bool SetSelected(bool isSelected)
    {
      this.GetParent<ListView>()?.Focus();
      ShuttlePosition dataContext = this.DataContext as ShuttlePosition;
      ShuttleView.SelectPositionCommand.Execute((object) dataContext, (IInputElement) this);
      return true;
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
      if (this._contentLoaded)
        return;
      this._contentLoaded = true;
      Application.LoadComponent((object) this, new Uri("/ServoShuttle;component/controls/position.xaml", UriKind.Relative));
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
      if (connectionId == 1)
        this.positionControl = (Position) target;
      else
        this._contentLoaded = true;
    }
  }
}
