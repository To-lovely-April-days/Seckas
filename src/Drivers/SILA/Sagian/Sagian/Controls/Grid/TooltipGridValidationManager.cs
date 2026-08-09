
// Type: Sagian.Controls.Grid.TooltipGridValidationManager




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class TooltipGridValidationManager : GridValidationManagerBase
  {
    private Timer _Timer;
    private ErrorToolTip _Tooltip;
    private Cell ShowingErrorForCell = (Cell) null;
    private bool _ShowToolTipOnFailure = true;
    private double _TimeSpanInSeconds = 4.0;
    private bool _ShowOnDeleteText = false;

    protected ErrorToolTip Tooltip
    {
      get
      {
        if (this._Tooltip == null)
          this._Tooltip = this.CreateToolTip();
        return this._Tooltip;
      }
    }

    [DefaultValue(true)]
    public bool ShowToolTipOnFailure
    {
      get => this._ShowToolTipOnFailure;
      set => this._ShowToolTipOnFailure = value;
    }

    [DefaultValue(4.0)]
    public double TimeSpanInSeconds
    {
      get => this._TimeSpanInSeconds;
      set => this._TimeSpanInSeconds = value;
    }

    [DefaultValue(false)]
    public bool ShowOnDeleteText
    {
      get => this._ShowOnDeleteText;
      set => this._ShowOnDeleteText = value;
    }

    protected virtual void DisposeToolTip()
    {
      if (this._Tooltip == null)
        return;
      this._Tooltip.Hide();
      this._Tooltip.Dispose();
      this._Tooltip = (ErrorToolTip) null;
    }

    protected virtual ErrorToolTip CreateToolTip()
    {
      ErrorToolTip toolTip = new ErrorToolTip();
      toolTip.Click += new EventHandler(this.OnTooltipClicked);
      return toolTip;
    }

    private void DisposeTimer()
    {
      if (this._Timer == null)
        return;
      this._Timer.Enabled = false;
      this._Timer.Dispose();
      this._Timer = (Timer) null;
    }

    protected void StartTimer()
    {
      this._Timer = new Timer();
      this._Timer.Tick += new EventHandler(this.Timer_Tick);
      this._Timer.Interval = (int) (this.TimeSpanInSeconds * 1000.0);
      this._Timer.Start();
    }

    protected override void OnValidateFailed(
      Cell cell,
      string text,
      string error,
      bool supportsOverride)
    {
      GridView activeView = this.Grid.ActiveView;
      if (activeView == null || !this.ShowOnDeleteText && !(text != ""))
        return;
      this.HideTooltip();
      this.ShowingErrorForCell = cell;
      this.DisposeTimer();
      Rectangle rectangle = activeView.RelativeCellBounds(cell);
      rectangle.Offset(activeView.AbsoluteWindowBounds.Location);
      Point location = new Point(rectangle.X + rectangle.Width / 2, rectangle.Y);
      if (!double.IsPositiveInfinity(this.TimeSpanInSeconds))
        this.StartTimer();
      this.Tooltip.Show((Control) this.Grid, location, error);
    }

    protected override void OnValidateSucceeded(Cell cell, string text)
    {
      if (!(cell == this.ShowingErrorForCell))
        return;
      this.HideTooltip();
    }

    protected override void Dispose(bool disposing)
    {
      base.Dispose(disposing);
      if (!disposing)
        return;
      this.DisposeTimer();
      this.DisposeToolTip();
    }

    protected virtual void HideTooltip()
    {
      this.ShowingErrorForCell = (Cell) null;
      this.Tooltip.Hide();
      this.Tooltip.IsActive = false;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
      this._Timer.Stop();
      this.HideTooltip();
    }

    private void OnTooltipClicked(object sender, EventArgs e)
    {
      if (this._Timer != null)
        this._Timer.Stop();
      this.HideTooltip();
    }
  }
}
