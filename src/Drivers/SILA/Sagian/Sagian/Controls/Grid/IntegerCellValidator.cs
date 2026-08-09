
// Type: Sagian.Controls.Grid.IntegerCellValidator




using Sagian.TestingFramework;
using System;
using System.Globalization;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class IntegerCellValidator : CellValidator, IBoundedNumericValue
  {
    private int _MinimumValue = int.MinValue;
    private int _MaximumValue = int.MaxValue;

    public IntegerCellValidator()
    {
    }

    public IntegerCellValidator(int minValue, int maxValue)
    {
      this.MinimumValue = minValue;
      this.MaximumValue = maxValue;
    }

    public int MinimumValue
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

    public int MaximumValue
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

    public bool HasMinimumValue => this.MinimumValue != int.MinValue;

    public bool HasMaximumValue => this.MaximumValue != int.MaxValue;

    public virtual string NotANumberString(string text) => "The cell value must be an integer";

    public virtual string OutOfRangeString(string text)
    {
      if (!this.HasMaximumValue)
        return string.Format("The cell value must be at least {0}", (object) this.MinimumValue);
      return !this.HasMinimumValue ? string.Format("The cell value must be {0} or smaller", (object) this.MaximumValue) : string.Format("The cell value must be between {0} and {1}", (object) this.MinimumValue, (object) this.MaximumValue);
    }

    public override bool IsValidText(Cell cell, string text, ref string error)
    {
      double result;
      if (!double.TryParse(text, NumberStyles.Integer, (IFormatProvider) null, out result))
      {
        error = this.NotANumberString(text);
        return false;
      }
      if ((int) result >= this.MinimumValue && (int) result <= this.MaximumValue)
        return true;
      error = this.OutOfRangeString(text);
      return false;
    }

    Decimal IBoundedNumericValue.MinimumValue
    {
      get => (Decimal) this.MinimumValue;
      set => this.MinimumValue = (int) value;
    }

    Decimal IBoundedNumericValue.MaximumValue
    {
      get => (Decimal) this.MaximumValue;
      set => this.MaximumValue = (int) value;
    }

    private class Tester : TestSet
    {
      private bool HasChanged = false;

      public void TestProperties()
      {
        IntegerCellValidator integerCellValidator = new IntegerCellValidator(4, 5);
        integerCellValidator.Changed += new EventHandler(this.ValidatorContentsChanged);
        TestSet.Assert(integerCellValidator.MinimumValue == 4);
        TestSet.Assert(integerCellValidator.MaximumValue == 5);
        TestSet.Assert(!this.HasChanged);
        integerCellValidator.MinimumValue = 2;
        TestSet.Assert(this.HasChanged);
        this.HasChanged = false;
        integerCellValidator.MaximumValue = 3;
        TestSet.Assert(this.HasChanged);
        this.HasChanged = false;
        TestSet.Assert(integerCellValidator.MinimumValue == 2);
        TestSet.Assert(integerCellValidator.MaximumValue == 3);
      }

      private void ValidatorContentsChanged(object sender, EventArgs e) => this.HasChanged = true;
    }
  }
}
