
// Type: Sagian.Controls.Grid.DateTimeCellValidator




using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class DateTimeCellValidator : CellValidator
  {
    private DateTime _MinimumValue = DateTime.MinValue;
    private DateTime _MaximumValue = DateTime.MaxValue;

    public DateTimeCellValidator()
    {
    }

    public DateTimeCellValidator(DateTime minValue, DateTime maxValue)
    {
      this.MinimumValue = minValue;
      this.MaximumValue = maxValue;
    }

    public DateTime MinimumValue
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

    public DateTime MaximumValue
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

    public bool HasMinimumValue => this.MinimumValue != DateTime.MinValue;

    public bool HasMaximumValue => this.MaximumValue != DateTime.MaxValue;

    public static bool TryParse(string s, out DateTime result)
    {
      result = DateTime.MinValue;
      try
      {
        result = DateTime.Parse(s);
        return true;
      }
      catch
      {
        return false;
      }
    }

    public virtual string NotADateTimeString(string text) => "The cell value must be a date/time";

    public virtual string OutOfRangeString(string text)
    {
      if (!this.HasMaximumValue)
        return string.Format("The cell value must be {0} or later", (object) this.MinimumValue);
      return !this.HasMinimumValue ? string.Format("The cell value must be {0} or earlier", (object) this.MaximumValue) : string.Format("The cell value must be between {0} and {1}", (object) this.MinimumValue, (object) this.MaximumValue);
    }

    public override bool IsValidText(Cell cell, string text, ref string error)
    {
      DateTime result;
      if (!DateTimeCellValidator.TryParse(text, out result))
      {
        error = this.NotADateTimeString(text);
        return false;
      }
      if (!(result < this.MinimumValue) && !(result > this.MaximumValue))
        return true;
      error = this.OutOfRangeString(text);
      return false;
    }
  }
}
