
// Type: Sagian.Controls.Grid.CellValidateFailedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class CellValidateFailedEventArgs : CellTextEventArgs
  {
    private string _Error;
    private bool _HasOverride = false;
    private string _OverrideText = "";
    private bool _OverrideSupported = false;

    public string Error => this._Error;

    public bool HasOverride => this._HasOverride;

    public string OverrideText
    {
      get => this._OverrideText;
      set
      {
        if (!this.OverrideSupported)
          throw new NotSupportedException("An override is not supported");
        this._OverrideText = value;
        this._HasOverride = true;
      }
    }

    public bool OverrideSupported => this._OverrideSupported;

    public CellValidateFailedEventArgs(
      Cell cell,
      string newText,
      string reason,
      bool allowOverride)
      : base(cell, newText)
    {
      this._Error = reason;
      this._OverrideSupported = allowOverride;
    }
  }
}
