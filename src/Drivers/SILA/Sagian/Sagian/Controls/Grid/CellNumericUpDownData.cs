
// Type: Sagian.Controls.Grid.CellNumericUpDownData




using System;
using System.Globalization;

namespace Sagian.Controls.Grid
{
  public class CellNumericUpDownData : CellRendererData
  {
    private Decimal _DefaultValue = 0M;
    private Decimal _MinimumValue = Decimal.MinValue;
    private Decimal _MaximumValue = Decimal.MaxValue;
    private int _NumberOfDecimalDigits = 0;
    private Decimal _Increment = 1M;

    public CellNumericUpDownData(Cell cell)
      : base(cell)
    {
    }

    public Decimal DefaultValue
    {
      get => this._DefaultValue;
      set => this._DefaultValue = value;
    }

    public Decimal MinimumValue
    {
      get => this._MinimumValue;
      set => this._MinimumValue = value;
    }

    public Decimal MaximumValue
    {
      get => this._MaximumValue;
      set => this._MaximumValue = value;
    }

    public int NumberOfDecimalDigits
    {
      get => this._NumberOfDecimalDigits;
      set
      {
        this._NumberOfDecimalDigits = value;
        this.NotifyDataChanged();
      }
    }

    public Decimal Increment
    {
      get => this._Increment;
      set => this._Increment = value;
    }

    public Decimal Bound(Decimal value) => Math.Max(Math.Min(value, this.MaximumValue), this.MinimumValue);

    public void ChangeValue(Decimal newValue) => this.DecimalValue = newValue;

    public void IncrementValue() => this.ChangeValue(this.DecimalValue + this.Increment);

    public void DecrementValue() => this.ChangeValue(this.DecimalValue - this.Increment);

    public string Format(Decimal value) => value.ToString("f", (IFormatProvider) new NumberFormatInfo()
    {
      NumberDecimalDigits = this.NumberOfDecimalDigits
    });

    public Decimal Parse(string value) => this.Parse(value, out bool _);

    public Decimal Parse(string value, out bool isNumber)
    {
      try
      {
        isNumber = true;
        return Math.Round(Convert.ToDecimal(value), this.NumberOfDecimalDigits);
      }
      catch
      {
        isNumber = false;
        return this.Bound(this.DefaultValue);
      }
    }

    public Decimal DecimalValue
    {
      get => this.Parse(this.Cell.Text);
      set
      {
        this.Cell.Text = this.Format(this.Bound(value));
        this.Cell.Value = this.GetCellValue(this.Cell);
      }
    }

    public override object GetCellValue(Cell cell) => (object) this.DecimalValue;

    public override void SetCellValue(Cell cell, object value)
    {
      if (value == null)
        throw new ArgumentNullException("Value");
      if (value is Decimal num1)
      {
        cell.Text = this.Format(num1);
      }
      else
      {
        bool isNumber;
        Decimal num = this.Parse(value.ToString(), out isNumber);
        if (!isNumber)
          return;
        cell.Text = this.Format(num);
      }
    }
  }
}
