
// Type: Sagian.Controls.Grid.SingleGridSelectionManager




using Sagian.Collections;
using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [ProvideProperty("ManageSelection", typeof (GridBase))]
  public class SingleGridSelectionManager : Component, IExtenderProvider
  {
    private GridCore CurrentGridCore;
    private Hashtable RegisteredGridCores;

    public SingleGridSelectionManager()
    {
      this.CurrentGridCore = (GridCore) null;
      this.RegisteredGridCores = new Hashtable();
    }

    bool IExtenderProvider.CanExtend(object extendee) => extendee is GridBase;

    [DefaultValue(false)]
    public bool GetManageSelection(GridBase grid) => this.RegisteredGridCores.ContainsKey((object) grid.Core);

    public void SetManageSelection(GridBase grid, bool manage)
    {
      if (manage)
        this.Register(grid);
      else
        this.Unregister(grid);
    }

    public void Register(GridBase grid)
    {
      if (grid == null)
        return;
      GridCore core = grid.Core;
      if (this.RegisteredGridCores.ContainsKey((object) core))
        return;
      this.RegisteredGridCores[(object) core] = (object) core.Selection;
      grid.Enter += new EventHandler(this.Grid_Enter);
      core.SelectionChanged += new GridSelectionChangedEventHandler(this.GridCore_SelectionChanged);
      grid.Disposed += new EventHandler(this.Grid_Disposed);
    }

    public void Unregister(GridBase grid)
    {
      if (grid == null)
        return;
      GridCore core = grid.Core;
      if (!this.RegisteredGridCores.ContainsKey((object) core))
        return;
      grid.Enter -= new EventHandler(this.Grid_Enter);
      core.SelectionChanged -= new GridSelectionChangedEventHandler(this.GridCore_SelectionChanged);
      grid.Disposed -= new EventHandler(this.Grid_Disposed);
      this.RegisteredGridCores.Remove((object) core);
    }

    private void Grid_Enter(object sender, EventArgs e)
    {
      if (!(sender is GridBase gridBase))
        return;
      GridCore core = gridBase.Core;
      if (!this.RegisteredGridCores.ContainsKey((object) core))
        return;
      object registeredGridCore = this.RegisteredGridCores[(object) core];
      if (registeredGridCore is SingleGridSelectionManager.SelectionInfo)
        ((SingleGridSelectionManager.SelectionInfo) registeredGridCore).ApplyToGrid(core);
      this.CurrentGridCore = core;
      foreach (object key in (IEnumerable) this.RegisteredGridCores.Keys)
      {
        if (key is GridCore gridCore && gridCore != this.CurrentGridCore)
          gridCore.ClearSelection();
      }
    }

    private void GridCore_SelectionChanged(object sender, GridSelectionChangedEventArgs e)
    {
      if (!(sender is GridCore gridCore) || !this.RegisteredGridCores.ContainsKey((object) gridCore) || gridCore != this.CurrentGridCore)
        return;
      this.RegisteredGridCores[(object) gridCore] = (object) SingleGridSelectionManager.SelectionInfo.ExtractFromGrid(gridCore);
    }

    private void Grid_Disposed(object sender, EventArgs e) => this.Unregister(sender as GridBase);

    protected class SelectionInfo
    {
      private Range Range;
      private Set SelectedRows = new Set();
      private Set SelectedColumns = new Set();
      private bool WholeGridSelected;
      private Cell FocusedCell;

      private SelectionInfo()
      {
      }

      public static SingleGridSelectionManager.SelectionInfo ExtractFromGrid(
        GridCore core)
      {
        SingleGridSelectionManager.SelectionInfo fromGrid = new SingleGridSelectionManager.SelectionInfo();
        fromGrid.Create(core);
        return fromGrid;
      }

      private void Create(GridCore core)
      {
        this.FocusedCell = core.ActiveCell;
        this.Range = core.Selection;
        this.SelectedRows.AddRange((ICollection) core.SelectedRows);
        this.SelectedColumns.AddRange((ICollection) core.SelectedColumns);
        this.WholeGridSelected = core.WholeGridSelected;
      }

      public void ApplyToGrid(GridCore core)
      {
        core.ClearSelection();
        core.ActiveCell = this.FocusedCell;
        core.Selection = this.Range;
        foreach (GridRowInfo selectedRow in this.SelectedRows)
          selectedRow.Selected = true;
        foreach (GridColumnInfo selectedColumn in this.SelectedColumns)
          selectedColumn.Selected = true;
        core.WholeGridSelected = this.WholeGridSelected;
      }
    }
  }
}
