
// Type: Sagian.Controls.Grid.CellValidator




using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public abstract class CellValidator
  {
    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    public abstract bool IsValidText(Cell cell, string text, ref string error);
  }
}
