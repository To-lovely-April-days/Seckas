
// Type: Sagian.Controls.Grid.UndoGridDataManager




using System;
using System.Collections;

namespace Sagian.Controls.Grid
{
  public class UndoGridDataManager : GridDataManagerBase
  {
    private GridActionBlockStack UndoStack = new GridActionBlockStack();
    private GridActionBlockStack RedoStack = new GridActionBlockStack();
    private int _BlockCount = 0;
    private bool _IsUndoing = false;
    private bool _IsRedoing = false;
    private int _SuspendCount = 0;

    public UndoGridDataManager()
    {
      this.UndoStack.ItemAdded += new EventHandler(this.UndoStack_ItemAdded);
      this.UndoStack.ItemRemoved += new EventHandler(this.UndoStack_ItemRemoved);
      this.UndoStack.ItemsCleared += new EventHandler(this.UndoStack_ItemsCleared);
      this.RedoStack.ItemAdded += new EventHandler(this.RedoStack_ItemAdded);
      this.RedoStack.ItemRemoved += new EventHandler(this.RedoStack_ItemRemoved);
      this.RedoStack.ItemsCleared += new EventHandler(this.RedoStack_ItemsCleared);
    }

    public bool CurrentlyInBlock => this._BlockCount > 0;

    public bool IsUndoing => this._IsUndoing;

    public bool IsRedoing => this._IsRedoing;

    public bool IsUndoingOrRedoing => this.IsUndoing || this.IsRedoing;

    public bool UndoIsSuspended => this._SuspendCount > 0;

    public void Undo()
    {
      this.Owner.EndInPlaceEdit(true);
      this._IsUndoing = true;
      try
      {
        if (!this.CanUndo)
          return;
        GridActionBlock action = this.UndoStack.Pop();
        action.UndoAll(this.Owner);
        this.RedoStack.Push(action);
      }
      finally
      {
        this._IsUndoing = false;
      }
    }

    public void Redo()
    {
      this.Owner.EndInPlaceEdit(false);
      this._IsRedoing = true;
      try
      {
        if (!this.CanRedo)
          return;
        GridActionBlock action = this.RedoStack.Pop();
        action.RedoAll(this.Owner);
        this.UndoStack.Push(action);
      }
      finally
      {
        this._IsRedoing = false;
      }
    }

    public bool CanUndo => this.UndoStack.Count > 0;

    public bool CanRedo => this.RedoStack.Count > 0;

    public event EventHandler CanUndoChanged;

    public event EventHandler CanRedoChanged;

    protected virtual void OnCanUndoChanged(EventArgs e)
    {
      if (this.CanUndoChanged == null)
        return;
      this.CanUndoChanged((object) this, e);
    }

    protected virtual void OnCanRedoChanged(EventArgs e)
    {
      if (this.CanRedoChanged == null)
        return;
      this.CanRedoChanged((object) this, e);
    }

    public void Clear()
    {
      this.UndoStack.Clear();
      this.RedoStack.Clear();
    }

    public void SuspendUndo() => ++this._SuspendCount;

    public void RestoreUndo() => --this._SuspendCount;

    public virtual GridActionBlock BeginActionBlock()
    {
      ++this._BlockCount;
      if (this._BlockCount != 1)
        return this.UndoStack.Peek();
      GridActionBlock action = new GridActionBlock();
      this.UndoStack.Push(action);
      return action;
    }

    public virtual void EndActionBlock()
    {
      if (this._BlockCount <= 0)
        return;
      --this._BlockCount;
    }

    public void AddAction(GridAction action)
    {
      if (this.UndoIsSuspended)
        return;
      this.RedoStack.Clear();
      if (this.CurrentlyInBlock)
        this.UndoStack.Peek().Actions.Add(action);
      else
        this.UndoStack.Push(new GridActionBlock(new GridAction[1]
        {
          action
        }));
    }

    public void AddActions(GridActionCollection actions)
    {
      foreach (GridAction action in (CollectionBase) actions)
        this.AddAction(action);
    }

    public void AddActionsAsBlock(GridActionCollection actions)
    {
      this.BeginActionBlock();
      this.AddActions(actions);
      this.EndActionBlock();
    }

    protected override void UpdateGridState()
    {
    }

    protected override void HookGridEvents(GridBase grid)
    {
      base.HookGridEvents(grid);
      grid.Core.BeforeDeleteSelectedCellText += new EventHandler(this.Core_BeforeDeleteSelectedCellText);
      grid.Core.DeletedSelectedCellText += new EventHandler(this.Core_DeletedSelectedCellText);
      grid.ClipboardManager.PasteAccepted += new GridClipboardEventHandler(this.ClipboardManager_PasteAccepted);
      grid.ClipboardManager.AfterPaste += new GridClipboardEventHandler(this.ClipboardManager_AfterPaste);
    }

    protected override void UnhookGridEvents(GridBase grid)
    {
      base.UnhookGridEvents(grid);
      grid.Core.BeforeDeleteSelectedCellText -= new EventHandler(this.Core_BeforeDeleteSelectedCellText);
      grid.Core.DeletedSelectedCellText -= new EventHandler(this.Core_DeletedSelectedCellText);
      grid.ClipboardManager.PasteAccepted -= new GridClipboardEventHandler(this.ClipboardManager_PasteAccepted);
      grid.ClipboardManager.AfterPaste -= new GridClipboardEventHandler(this.ClipboardManager_AfterPaste);
    }

    protected override void OnCellTextChanged(Cell cell, string oldValue)
    {
      base.OnCellTextChanged(cell, oldValue);
      if (this.IsUndoingOrRedoing)
        return;
      this.AddAction((GridAction) new UndoGridDataManager.TextChangedAction(cell.Coordinates, oldValue, cell.Text));
    }

    private void Core_BeforeDeleteSelectedCellText(object sender, EventArgs e) => this.BeginActionBlock();

    private void Core_DeletedSelectedCellText(object sender, EventArgs e) => this.EndActionBlock();

    private void ClipboardManager_PasteAccepted(object sender, GridClipboardEventArgs e) => this.BeginActionBlock();

    private void ClipboardManager_AfterPaste(object sender, GridClipboardEventArgs e) => this.EndActionBlock();

    private void UndoStack_ItemAdded(object sender, EventArgs e)
    {
      if (this.UndoStack.Count != 1)
        return;
      this.OnCanUndoChanged(EventArgs.Empty);
    }

    private void UndoStack_ItemRemoved(object sender, EventArgs e)
    {
      if (this.UndoStack.Count != 0)
        return;
      this.OnCanUndoChanged(EventArgs.Empty);
    }

    private void UndoStack_ItemsCleared(object sender, EventArgs e) => this.OnCanUndoChanged(EventArgs.Empty);

    private void RedoStack_ItemAdded(object sender, EventArgs e)
    {
      if (this.RedoStack.Count != 1)
        return;
      this.OnCanRedoChanged(EventArgs.Empty);
    }

    private void RedoStack_ItemRemoved(object sender, EventArgs e)
    {
      if (this.RedoStack.Count != 0)
        return;
      this.OnCanRedoChanged(EventArgs.Empty);
    }

    private void RedoStack_ItemsCleared(object sender, EventArgs e) => this.OnCanRedoChanged(EventArgs.Empty);

    public class TextChangedAction : GridAction
    {
      private string _OldValue;
      private string _NewValue;
      private CellCoordinates _CellCoordinates;

      public TextChangedAction(CellCoordinates cell, string oldvalue, string newvalue)
      {
        this._CellCoordinates = cell;
        this._OldValue = oldvalue;
        this._NewValue = newvalue;
      }

      public string OldValue => this._OldValue;

      public string NewValue => this._NewValue;

      public CellCoordinates CellCoordinates => this._CellCoordinates;

      public override void Undo(GridBase grid) => grid.Core.Cells[this.CellCoordinates].Text = this.OldValue;

      public override void Redo(GridBase grid) => grid.Core.Cells[this.CellCoordinates].Text = this.NewValue;
    }
  }
}
