
// Type: Sagian.Controls.Grid.GridColumnInfo




using System;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class GridColumnInfo
  {
    public const int DefaultColumnWidth = 80;
    private int _Index;
    private GridCore _Core;
    private int _Width = 80;
    private int _MinWidth = 24;
    private int _MaxWidth = int.MaxValue;
    private bool _Resizable = true;
    private bool _Selectable = true;
    private object _Tag;
    private int _XOffset;
    private bool _Visible = true;
    private bool _Selected = false;

    public GridColumnInfo(GridCore core, int index)
    {
      this._Core = core;
      this._Index = index;
    }

    public int Index => this._Index;

    internal void SetIndex(int i) => this._Index = i;

    protected GridCore Core => this._Core;

    [DefaultValue(80)]
    public int Width
    {
      get => !this.Visible ? 0 : this._Width;
      set
      {
        if (this._Width == value || !this.CanChangeWidth(this._Width, value))
          return;
        this._Width = value;
        this.OnWidthChanged(new ColumnWidthChangedEventArgs(this, value));
      }
    }

    public CellTemplate ColumnTemplate
    {
      get => this.Core.ColumnTemplates[this.Index];
      set => this.Core.ColumnTemplates[this.Index] = value;
    }

    [DefaultValue(24)]
    public int MinWidth
    {
      get => this._MinWidth;
      set => this._MinWidth = value;
    }

    [DefaultValue(2147483647)]
    public int MaxWidth
    {
      get => this._MaxWidth;
      set => this._MaxWidth = value;
    }

    public bool Resizable
    {
      get => this._Resizable;
      set => this._Resizable = value;
    }

    public bool Selectable
    {
      get => this._Selectable;
      set
      {
        this._Selectable = value;
        if (value)
          return;
        this.Selected = false;
      }
    }

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public int RightEdgeX => this.XOffset + this.Width;

    public int XOffset => this._XOffset;

    internal void SetXOffset(int x) => this._XOffset = x;

    public bool Visible
    {
      get => this._Visible;
      set
      {
        if (this._Visible == value)
          return;
        this._Visible = value;
        if (!value)
          this.Selected = false;
        this.OnVisibleChanged(new GridIndexEventArgs(this.Index));
      }
    }

    public bool Selected
    {
      get => this.Core.WholeGridSelected || this._Selected;
      set
      {
        if (this._Selected == value || !this.CanChangeSelection())
          return;
        this._Selected = value;
        this.OnSelectionChanged(new GridIndexEventArgs(this.Index));
      }
    }

    public event ColumnWidthChangingEventHandler WidthChanging;

    public event ColumnWidthChangedEventHandler WidthChanged;

    public event GridIndexCancelEventHandler SelectionChanging;

    public event GridIndexEventHandler SelectionChanged;

    public event GridIndexEventHandler VisibleChanged;

    protected virtual void OnVisibleChanged(GridIndexEventArgs e)
    {
      if (this.VisibleChanged == null)
        return;
      this.VisibleChanged((object) this, e);
    }

    protected virtual void OnWidthChanged(ColumnWidthChangedEventArgs e)
    {
      if (this.WidthChanged == null)
        return;
      this.WidthChanged((object) this, e);
    }

    protected virtual void OnWidthChanging(ColumnWidthChangingEventArgs e)
    {
      if (this.WidthChanging == null)
        return;
      this.WidthChanging((object) this, e);
    }

    protected virtual void OnSelectionChanging(GridIndexCancelEventArgs e)
    {
      if (this.SelectionChanging == null)
        return;
      this.SelectionChanging((object) this, e);
    }

    protected virtual void OnSelectionChanged(GridIndexEventArgs e)
    {
      if (this.SelectionChanged == null)
        return;
      this.SelectionChanged((object) this, e);
    }

    protected bool CanChangeWidth(int oldWidth, int newWidth)
    {
      ColumnWidthChangingEventArgs e = new ColumnWidthChangingEventArgs(this, oldWidth, newWidth);
      this.OnWidthChanging(e);
      return !e.Cancel;
    }

    protected bool CanChangeSelection()
    {
      if (!this.Selectable && !this.Selected)
        return false;
      GridIndexCancelEventArgs e = new GridIndexCancelEventArgs(this.Index);
      this.OnSelectionChanging(e);
      return !e.Cancel;
    }

    public void AutoSize() => this.Width = this.Core.CalculateOptimalColumnWidth(this.Index);
  }
}
