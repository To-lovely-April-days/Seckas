using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Automation;

namespace IntegratedSolutionsNet60.UI.WPF.Controls
{
    public class NumericUpDownAutomationPeer : FrameworkElementAutomationPeer, IRangeValueProvider
    {
        public NumericUpDownAutomationPeer(NumericUpDown control) : base(control)
        {
        }

        protected override string GetClassNameCore()
        {
            return "NumericUpDown";
        }


        protected override AutomationControlType GetAutomationControlTypeCore()
        {
            return AutomationControlType.Spinner;
        }


        public override object GetPattern(PatternInterface patternInterface)
        {
            object result;
            if (patternInterface == PatternInterface.RangeValue)
            {
                result = this;
            }
            else
            {
                result = base.GetPattern(patternInterface);
            }
            return result;
        }


        internal void RaiseValueChangedEvent(decimal oldValue, decimal newValue)
        {
            base.RaisePropertyChangedEvent(RangeValuePatternIdentifiers.ValueProperty, (double)oldValue, (double)newValue);
        }


        bool IRangeValueProvider.IsReadOnly
        {
            get
            {
                return !base.IsEnabled();
            }
        }


        double IRangeValueProvider.LargeChange
        {
            get
            {
                return (double)this.MyOwner.Change;
            }
        }


        double IRangeValueProvider.Maximum
        {
            get
            {
                return (double)this.MyOwner.Maximum;
            }
        }


        double IRangeValueProvider.Minimum
        {
            get
            {
                return (double)this.MyOwner.Minimum;
            }
        }


        void IRangeValueProvider.SetValue(double value)
        {
            if (!base.IsEnabled())
            {
                throw new ElementNotEnabledException();
            }
            decimal num = (decimal)value;
            if (num < this.MyOwner.Minimum || num > this.MyOwner.Maximum)
            {
                throw new ArgumentOutOfRangeException("value");
            }
            this.MyOwner.Value = num;
        }


        double IRangeValueProvider.SmallChange
        {
            get
            {
                return (double)this.MyOwner.Change;
            }
        }


        double IRangeValueProvider.Value
        {
            get
            {
                return (double)this.MyOwner.Value;
            }
        }


        private NumericUpDown MyOwner
        {
            get
            {
                return (NumericUpDown)base.Owner;
            }
        }
    }
}
