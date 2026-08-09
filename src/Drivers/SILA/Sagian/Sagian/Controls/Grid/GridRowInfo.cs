
// Type: Sagian.Controls.Grid.GridRowInfo




using System;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class GridRowInfo
  {
    public const int DefaultRowHeight = 18;
    private int _Index;
    private GridCore _Core;
    private GridRowInfoCollection _Owner;
    private int _Height = 18;
    private int _MinHeight = 10;
    private int _MaxHeight = int.MaxValue;
    private bool _Resizable = true;
    private bool _Selectable = true;
    private int _YOffset;
    private bool _Visible = true;
    private bool _Selected = false;
    private object _Tag;

    public GridRowInfo(GridCore core, int index)
    {
      this._Core = core;
      this._Index = index;
    }

    public int Index => this._Index;

    internal void SetIndex(int i) => this._Index = i;

    protected GridCore Core => this._Core;

    internal GridRowInfoCollection Owner
    {
      get => this._Owner;
      set => this._Owner = value;
    }

    [DefaultValue(18)]
    public int Height
    {
      get => !this.Visible ? 0 : this._Height;
      set
      {
        if (this._Height == value || !this.CanChangeHeight(this._Height, value))
          return;
        this._Height = value;
        this.OnHeightChanged(new RowHeightChangedEventArgs(this, value));
      }
    }

    public CellTemplate RowTemplate
    {
      get => this.Core.RowTemplates[this.Index];
      set => this.Core.RowTemplates[this.Index] = value;
    }

    [DefaultValue(10)]
    public int MinHeight
    {
      get => this._MinHeight;
      set => this._MinHeight = value;
    }

    [DefaultValue(2147483647)]
    public int MaxHeight
    {
      get => this._MaxHeight;
      set => this._MaxHeight = value;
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

    public int YOffset => this._YOffset;

    public int BottomEdgeY => this.YOffset + this.Height;

    internal void SetYOffset(int y) => this._YOffset = y;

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

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public event RowHeightChangingEventHandler HeightChanging;

    public event RowHeightChangedEventHandler HeightChanged;

    public event GridIndexCancelEventHandler SelectionChanging;

    public event GridIndexEventHandler SelectionChanged;

    public event GridIndexEventHandler VisibleChanged;

    protected virtual void OnVisibleChanged(GridIndexEventArgs e)
    {
      if (this._Owner != null)
        this._Owner.OnVisibleChanged((object) this, e);
      if (this.VisibleChanged == null)
        return;
      this.VisibleChanged((object) this, e);
    }

    protected virtual void OnHeightChanged(RowHeightChangedEventArgs e)
    {
      if (this._Owner != null)
        this._Owner.OnChildHeightChanged((object) this, e);
      if (this.HeightChanged == null)
        return;
      this.HeightChanged((object) this, e);
    }

    protected virtual void OnHeightChanging(RowHeightChangingEventArgs e)
    {
      if (this._Owner != null)
        this._Owner.OnChildHeightChanging((object) this, e);
      if (this.HeightChanging == null)
        return;
      this.HeightChanging((object) this, e);
    }

    protected virtual void OnSelectionChanging(GridIndexCancelEventArgs e)
    {
      if (this._Owner != null)
        this._Owner.OnChildSelectionChanging((object) this, e);
      if (this.SelectionChanging == null)
        return;
      this.SelectionChanging((object) this, e);
    }

    protected virtual void OnSelectionChanged(GridIndexEventArgs e)
    {
      if (this._Owner != null)
        this._Owner.OnChildSelectionChanged((object) this, e);
      if (this.SelectionChanged == null)
        return;
      this.SelectionChanged((object) this, e);
    }

    protected bool CanChangeHeight(int oldHeight, int newHeight)
    {
      RowHeightChangingEventArgs e = new RowHeightChangingEventArgs(this, oldHeight, newHeight);
      this.OnHeightChanging(e);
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

    public void AutoSize() => this.Height = this.Core.CalculateOptimalRowHeight(this.Index);
  }
}
