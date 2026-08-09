
// Type: Sagian.Controls.Grid.CellProgressBarData




using System;

namespace Sagian.Controls.Grid
{
  public class CellProgressBarData : CellRendererData
  {
    private int _Minimum = 0;
    private int _Maximum = 100;
    private int _Value = 0;

    public CellProgressBarData(Cell cell)
      : base(cell)
    {
    }

    public int Minimum
    {
      get => this._Minimum;
      set
      {
        if (this._Minimum == value)
          return;
        this._Minimum = value;
        this.NotifyDataChanged();
      }
    }

    public int Maximum
    {
      get => this._Maximum;
      set
      {
        if (this._Maximum == value)
          return;
        this._Maximum = value;
        this.NotifyDataChanged();
      }
    }

    public int Value
    {
      get => this._Value;
      set
      {
        if (this._Value == value)
          return;
        this._Value = value;
        this.NotifyDataChanged();
      }
    }

    public double Percent
    {
      get => (double) (this.Value - this.Minimum) / (double) (this.Maximum - this.Minimum);
      set => this.SetPercent(value);
    }

    protected void SetPercent(double percent)
    {
      this.Minimum = 0;
      this.Maximum = 1000;
      this.Value = (int) Math.Round(percent * 1000.0);
    }
  }
}
