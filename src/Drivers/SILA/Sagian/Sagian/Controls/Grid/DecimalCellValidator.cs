
// Type: Sagian.Controls.Grid.DecimalCellValidator




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class DecimalCellValidator : CellValidator, IBoundedNumericValue
  {
    private Decimal _MinimumValue = Decimal.MinValue;
    private Decimal _MaximumValue = Decimal.MaxValue;

    public DecimalCellValidator()
    {
    }

    public DecimalCellValidator(Decimal minValue, Decimal maxValue)
    {
      this.MinimumValue = minValue;
      this.MaximumValue = maxValue;
    }

    public Decimal MinimumValue
    {
      get => this._MinimumValue;
      set
      {
        if (!(this._MinimumValue != value))
          return;
        this._MinimumValue = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public Decimal MaximumValue
    {
      get => this._MaximumValue;
      set
      {
        if (!(this._MaximumValue != value))
          return;
        this._MaximumValue = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public bool HasMinimumValue => this.MinimumValue != Decimal.MinValue;

    public bool HasMaximumValue => this.MaximumValue != Decimal.MaxValue;

    public static bool TryParse(string s, out Decimal result)
    {
      result = 0M;
      try
      {
        result = Decimal.Parse(s);
        return true;
      }
      catch
      {
        return false;
      }
    }

    public virtual string NotANumberString(string text) => "The cell value must be a number";

    public virtual string OutOfRangeString(string text)
    {
      if (!this.HasMaximumValue)
        return string.Format("The cell value must be at least {0}", (object) this.MinimumValue);
      return !this.HasMinimumValue ? string.Format("The cell value must be {0} or smaller", (object) this.MaximumValue) : string.Format("The cell value must be between {0} and {1}", (object) this.MinimumValue, (object) this.MaximumValue);
    }

    public override bool IsValidText(Cell cell, string text, ref string error)
    {
      Decimal result;
      if (!DecimalCellValidator.TryParse(text, out result))
      {
        error = this.NotANumberString(text);
        return false;
      }
      if (!(result < this.MinimumValue) && !(result > this.MaximumValue))
        return true;
      error = this.OutOfRangeString(text);
      return false;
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
