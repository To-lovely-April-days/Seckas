using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;

namespace IntegratedSolutionsNet60.UI.WPF.Controls
{
    public class NumericUpDown : Control
    {
        static NumericUpDown()
        {
            //NumericUpDown.ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<decimal>), typeof(NumericUpDown));
            //NumericUpDown.DefaultMinValue = 0m;
            //NumericUpDown.DefaultValue = 0m;
            //NumericUpDown.DefaultMaxValue = 100m;
            //NumericUpDown.DefaultChange = 1m;
            NumericUpDown.InitializeCommands();
            EventManager.RegisterClassHandler(typeof(NumericUpDown), Mouse.MouseDownEvent, new MouseButtonEventHandler(NumericUpDown.OnMouseLeftButtonDown), true);
            FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(typeof(NumericUpDown)));
        }


        public NumericUpDown()
        {
            this.updateValueString();
            base.PreviewTextInput += this.NumericUpDown_PreviewTextInput;
        }

        private void NumericUpDown_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[\\d\\.]+");
            if (!regex.IsMatch(e.Text))
            {
                e.Handled = true;
            }
        }


        public bool IsUpdatingBinding
        {
            get
            {
                return this._IsUpdatingBinding;
            }
        }


        public decimal Value
        {
            get
            {
                return (decimal)base.GetValue(NumericUpDown.ValueProperty);
            }
            set
            {
                base.SetValue(NumericUpDown.ValueProperty, value);
            }
        }


        private static void OnValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            NumericUpDown numericUpDown = (NumericUpDown)obj;
            decimal oldValue = (decimal)args.OldValue;
            decimal num = (decimal)args.NewValue;
            decimal num2 = Math.Round(num, numericUpDown.DecimalPlaces, MidpointRounding.AwayFromZero);
            if (num != num2)
            {
                numericUpDown.Value = num2;
            }
            else if (num <= numericUpDown.Maximum && num >= numericUpDown.Minimum)
            {
                NumericUpDownAutomationPeer numericUpDownAutomationPeer = UIElementAutomationPeer.FromElement(numericUpDown) as NumericUpDownAutomationPeer;
                if (numericUpDownAutomationPeer != null)
                {
                    numericUpDownAutomationPeer.RaiseValueChangedEvent(oldValue, num);
                }
                //RoutedPropertyChangedEventArgs<decimal> args2 = new RoutedPropertyChangedEventArgs<decimal>(oldValue, num, NumericUpDown.ValueChangedEvent);
                //numericUpDown.OnValueChanged(args2);
                numericUpDown.updateValueString();
            }
            else if (num > numericUpDown.Maximum)
            {
                numericUpDown.Value = numericUpDown.Maximum;
            }
            else
            {
                numericUpDown.Value = numericUpDown.Minimum;
            }
        }


        protected virtual void OnValueChanged(RoutedPropertyChangedEventArgs<decimal> args)
        {
            base.RaiseEvent(args);
        }


        private static object CoerceValue(DependencyObject element, object value)
        {
            decimal num = (decimal)value;
            NumericUpDown numericUpDown = (NumericUpDown)element;
            num = Math.Max(numericUpDown.Minimum, Math.Min(numericUpDown.Maximum, num));
            num = decimal.Round(num, numericUpDown.DecimalPlaces);
            return num;
        }


        public decimal Minimum
        {
            get
            {
                return (decimal)base.GetValue(NumericUpDown.MinimumProperty);
            }
            set
            {
                base.SetValue(NumericUpDown.MinimumProperty, value);
            }
        }


        private static void OnMinimumChanged(DependencyObject element, DependencyPropertyChangedEventArgs args)
        {
            element.CoerceValue(NumericUpDown.MaximumProperty);
            element.CoerceValue(NumericUpDown.ValueProperty);
        }


        private static object CoerceMinimum(DependencyObject element, object value)
        {
            decimal d = (decimal)value;
            NumericUpDown numericUpDown = (NumericUpDown)element;
            return decimal.Round(d, numericUpDown.DecimalPlaces);
        }


        public decimal Maximum
        {
            get
            {
                return (decimal)base.GetValue(NumericUpDown.MaximumProperty);
            }
            set
            {
                base.SetValue(NumericUpDown.MaximumProperty, value);
            }
        }


        private static void OnMaximumChanged(DependencyObject element, DependencyPropertyChangedEventArgs args)
        {
            element.CoerceValue(NumericUpDown.ValueProperty);
        }


        private static object CoerceMaximum(DependencyObject element, object value)
        {
            NumericUpDown numericUpDown = (NumericUpDown)element;
            decimal val = (decimal)value;
            return decimal.Round(Math.Max(val, numericUpDown.Minimum), numericUpDown.DecimalPlaces);
        }


        public decimal Change
        {
            get
            {
                return (decimal)base.GetValue(NumericUpDown.ChangeProperty);
            }
            set
            {
                base.SetValue(NumericUpDown.ChangeProperty, value);
            }
        }


        private static bool ValidateChange(object value)
        {
            decimal d = (decimal)value;
            return d > 0m;
        }


        private static void OnChangeChanged(DependencyObject element, DependencyPropertyChangedEventArgs args)
        {
        }


        private static object CoerceChange(DependencyObject element, object value)
        {
            decimal num = (decimal)value;
            NumericUpDown numericUpDown = (NumericUpDown)element;
            decimal num2 = decimal.Round(num, numericUpDown.DecimalPlaces);
            if (num2 < num)
            {
                num2 = NumericUpDown.smallestForDecimalPlaces(numericUpDown.DecimalPlaces);
            }
            return num2;
        }


        private static decimal smallestForDecimalPlaces(int decimalPlaces)
        {
            if (decimalPlaces < 0)
            {
                throw new ArgumentException("decimalPlaces");
            }
            decimal num = 1m;
            for (int i = 0; i < decimalPlaces; i++)
            {
                num /= 10m;
            }
            return num;
        }


        public int DecimalPlaces
        {
            get
            {
                return (int)base.GetValue(NumericUpDown.DecimalPlacesProperty);
            }
            set
            {
                base.SetValue(NumericUpDown.DecimalPlacesProperty, value);
            }
        }


        private static void OnDecimalPlacesChanged(DependencyObject element, DependencyPropertyChangedEventArgs args)
        {
            NumericUpDown numericUpDown = (NumericUpDown)element;
            numericUpDown.CoerceValue(NumericUpDown.ChangeProperty);
            numericUpDown.CoerceValue(NumericUpDown.MinimumProperty);
            numericUpDown.CoerceValue(NumericUpDown.MaximumProperty);
            numericUpDown.CoerceValue(NumericUpDown.ValueProperty);
            numericUpDown.updateValueString();
        }


        private static bool ValidateDecimalPlaces(object value)
        {
            int num = (int)value;
            return num >= 0;
        }


        public string ValueString
        {
            get
            {
                return (string)base.GetValue(NumericUpDown.ValueStringProperty);
            }
        }


        private void updateValueString()
        {
            this._numberFormatInfo.NumberDecimalDigits = this.DecimalPlaces;
            string value = this.Value.ToString("f", this._numberFormatInfo);
            base.SetValue(NumericUpDown.ValueStringPropertyKey, value);
        }


        //public event RoutedPropertyChangedEventHandler<decimal> ValueChanged
        //{
        //    add
        //    {
        //        base.AddHandler(NumericUpDown.ValueChangedEvent, value);
        //    }
        //    remove
        //    {
        //        base.RemoveHandler(NumericUpDown.ValueChangedEvent, value);
        //    }
        //}


        public static RoutedCommand IncreaseCommand
        {
            get
            {
                return NumericUpDown._increaseCommand;
            }
        }


        public static RoutedCommand DecreaseCommand
        {
            get
            {
                return NumericUpDown._decreaseCommand;
            }
        }


        private static void InitializeCommands()
        {
            NumericUpDown._increaseCommand = new RoutedCommand("IncreaseCommand", typeof(NumericUpDown));
            CommandManager.RegisterClassCommandBinding(typeof(NumericUpDown), new CommandBinding(NumericUpDown._increaseCommand, new ExecutedRoutedEventHandler(NumericUpDown.OnIncreaseCommand)));
            CommandManager.RegisterClassInputBinding(typeof(NumericUpDown), new InputBinding(NumericUpDown._increaseCommand, new KeyGesture(Key.Up)));
            NumericUpDown._decreaseCommand = new RoutedCommand("DecreaseCommand", typeof(NumericUpDown));
            CommandManager.RegisterClassCommandBinding(typeof(NumericUpDown), new CommandBinding(NumericUpDown._decreaseCommand, new ExecutedRoutedEventHandler(NumericUpDown.OnDecreaseCommand)));
            CommandManager.RegisterClassInputBinding(typeof(NumericUpDown), new InputBinding(NumericUpDown._decreaseCommand, new KeyGesture(Key.Down)));
        }


        private static void OnIncreaseCommand(object sender, ExecutedRoutedEventArgs e)
        {
            NumericUpDown numericUpDown = sender as NumericUpDown;
            if (numericUpDown != null)
            {
                numericUpDown.OnIncrease();
            }
        }


        private static void OnDecreaseCommand(object sender, ExecutedRoutedEventArgs e)
        {
            NumericUpDown numericUpDown = sender as NumericUpDown;
            if (numericUpDown != null)
            {
                numericUpDown.OnDecrease();
            }
        }


        protected virtual void OnIncrease()
        {
            this.Value += this.Change;
        }


        protected virtual void OnDecrease()
        {
            this.Value -= this.Change;
        }


        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new NumericUpDownAutomationPeer(this);
        }


        private static void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            NumericUpDown numericUpDown = (NumericUpDown)sender;
            if (!numericUpDown.IsKeyboardFocusWithin)
            {
                e.Handled = (numericUpDown.Focus() || e.Handled);
            }
        }


        private const decimal DefaultMinValue = 0m;


        private const decimal DefaultValue = 0m;


        private const decimal DefaultMaxValue = 100m;


        private const decimal DefaultChange = 1m;


        private const int DefaultDecimalPlaces = 0;

 
        protected bool _IsUpdatingBinding = false;


        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(decimal), typeof(NumericUpDown), new FrameworkPropertyMetadata(0m, new PropertyChangedCallback(NumericUpDown.OnValueChanged))
        {
            BindsTwoWayByDefault = true
        });


        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register("Minimum", typeof(decimal), typeof(NumericUpDown), new FrameworkPropertyMetadata(0m, new PropertyChangedCallback(NumericUpDown.OnMinimumChanged), new CoerceValueCallback(NumericUpDown.CoerceMinimum)));


        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register("Maximum", typeof(decimal), typeof(NumericUpDown), new FrameworkPropertyMetadata(100m, new PropertyChangedCallback(NumericUpDown.OnMaximumChanged), new CoerceValueCallback(NumericUpDown.CoerceMaximum)));


        public static readonly DependencyProperty ChangeProperty = DependencyProperty.Register("Change", typeof(decimal), typeof(NumericUpDown), new FrameworkPropertyMetadata(1m, new PropertyChangedCallback(NumericUpDown.OnChangeChanged), new CoerceValueCallback(NumericUpDown.CoerceChange)), new ValidateValueCallback(NumericUpDown.ValidateChange));


        public static readonly DependencyProperty DecimalPlacesProperty = DependencyProperty.Register("DecimalPlaces", typeof(int), typeof(NumericUpDown), new FrameworkPropertyMetadata(0, new PropertyChangedCallback(NumericUpDown.OnDecimalPlacesChanged)), new ValidateValueCallback(NumericUpDown.ValidateDecimalPlaces));


        private static readonly DependencyPropertyKey ValueStringPropertyKey = DependencyProperty.RegisterAttachedReadOnly("ValueString", typeof(string), typeof(NumericUpDown), new PropertyMetadata());


        public static readonly DependencyProperty ValueStringProperty = NumericUpDown.ValueStringPropertyKey.DependencyProperty;


        private NumberFormatInfo _numberFormatInfo = new NumberFormatInfo();


        private static RoutedCommand _increaseCommand;


        private static RoutedCommand _decreaseCommand;
    }
}
