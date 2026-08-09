
// Type: Sagian.Controls.Grid.DoubleCellValidator




using Sagian.TestingFramework;
using System;
using System.Globalization;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class DoubleCellValidator : CellValidator, IBoundedNumericValue
  {
    private double _MinimumValue = double.MinValue;
    private double _MaximumValue = double.MaxValue;

    public DoubleCellValidator()
    {
    }

    public DoubleCellValidator(double minValue, double maxValue)
    {
      this.MinimumValue = minValue;
      this.MaximumValue = maxValue;
    }

    public double MinimumValue
    {
      get => this._MinimumValue;
      set
      {
        if (this._MinimumValue == value)
          return;
        this._MinimumValue = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public double MaximumValue
    {
      get => this._MaximumValue;
      set
      {
        if (this._MaximumValue == value)
          return;
        this._MaximumValue = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public bool HasMinimumValue => this.MinimumValue != double.MinValue;

    public bool HasMaximumValue => this.MaximumValue != double.MaxValue;

    public virtual string NotANumberString(string text) => "The cell value must be a number";

    public virtual string OutOfRangeString(string text)
    {
      if (!this.HasMaximumValue)
        return string.Format("The cell value must be at least {0}", (object) this.MinimumValue);
      return !this.HasMinimumValue ? string.Format("The cell value must be {0} or smaller", (object) this.MaximumValue) : string.Format("The cell value must be between {0} and {1}", (object) this.MinimumValue, (object) this.MaximumValue);
    }

    public override bool IsValidText(Cell cell, string text, ref string error)
    {
      double result;
      if (!double.TryParse(text, NumberStyles.Float, (IFormatProvider) null, out result))
      {
        error = this.NotANumberString(text);
        return false;
      }
      if (double.IsInfinity(result) || double.IsNaN(result))
      {
        error = this.NotANumberString(text);
        return false;
      }
      if (result >= this.MinimumValue && result <= this.MaximumValue)
        return true;
      error = this.OutOfRangeString(text);
      return false;
    }

    Decimal IBoundedNumericValue.MinimumValue
    {
      get => (Decimal) this.MinimumValue;
      set => this.MinimumValue = (double) value;
    }

    Decimal IBoundedNumericValue.MaximumValue
    {
      get => (Decimal) this.MaximumValue;
      set => this.MaximumValue = (double) value;
    }

    private class Tester : TestSet
    {
      private bool HasChanged = false;

      public void TestProperties()
      {
        DoubleCellValidator doubleCellValidator = new DoubleCellValidator(4.0, 5.0);
        doubleCellValidator.Changed += new EventHandler(this.ValidatorContentsChanged);
        TestSet.Assert(doubleCellValidator.MinimumValue == 4.0);
        TestSet.Assert(doubleCellValidator.MaximumValue == 5.0);
        TestSet.Assert(!this.HasChanged);
        doubleCellValidator.MinimumValue = 2.0;
        TestSet.Assert(this.HasChanged);
        this.HasChanged = false;
        doubleCellValidator.MaximumValue = 3.0;
        TestSet.Assert(this.HasChanged);
        this.HasChanged = false;
        TestSet.Assert(doubleCellValidator.MinimumValue == 2.0);
        TestSet.Assert(doubleCellValidator.MaximumValue == 3.0);
      }

      private void ValidatorContentsChanged(object sender, EventArgs e) => this.HasChanged = true;
    }
  }
}
