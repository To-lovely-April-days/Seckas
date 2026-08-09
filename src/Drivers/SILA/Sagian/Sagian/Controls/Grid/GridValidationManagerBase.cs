
// Type: Sagian.Controls.Grid.GridValidationManagerBase




using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  public class GridValidationManagerBase : Component
  {
    private GridBase _Grid;

    public GridValidationManagerBase()
      : this((IContainer) null)
    {
    }

    public GridValidationManagerBase(IContainer container) => container?.Add((IComponent) this);

    public GridBase Grid
    {
      get => this._Grid;
      set
      {
        if (this._Grid == value)
          return;
        if (this._Grid != null)
          this.UnhookEvents(this._Grid);
        this._Grid = value;
        if (this._Grid == null)
          return;
        this.HookEvents(this._Grid);
      }
    }

    protected virtual void OnValidateFailed(
      Cell cell,
      string text,
      string error,
      bool supportsOverride)
    {
    }

    protected virtual void OnValidateFailedWithOverride(
      Cell cell,
      ref string text,
      string error,
      ref bool provideOverride)
    {
    }

    protected virtual void OnValidateSucceeded(Cell cell, string text)
    {
    }

    protected virtual void HookEvents(GridBase grid)
    {
      grid.Core.CellValidateSucceeded += new CellTextEventHandler(this.HandleCellValidateSucceeded);
      grid.Core.CellValidateFailed += new CellValidateFailedEventHandler(this.HandleCellValidateFailed);
    }

    protected virtual void UnhookEvents(GridBase grid)
    {
      grid.Core.CellValidateSucceeded -= new CellTextEventHandler(this.HandleCellValidateSucceeded);
      grid.Core.CellValidateFailed -= new CellValidateFailedEventHandler(this.HandleCellValidateFailed);
    }

    private void HandleCellValidateFailed(object sender, CellValidateFailedEventArgs e)
    {
      this.OnValidateFailed(e.Cell, e.NewText, e.Error, e.OverrideSupported);
      if (!e.OverrideSupported)
        return;
      bool provideOverride = false;
      string newText = e.NewText;
      this.OnValidateFailedWithOverride(e.Cell, ref newText, e.Error, ref provideOverride);
      if (!provideOverride)
        return;
      e.OverrideText = newText;
    }

    private void HandleCellValidateSucceeded(object sender, CellTextEventArgs e) => this.OnValidateSucceeded(e.Cell, e.NewText);
  }
}
