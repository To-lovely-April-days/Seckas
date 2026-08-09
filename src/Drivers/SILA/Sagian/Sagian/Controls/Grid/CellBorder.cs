
// Type: Sagian.Controls.Grid.CellBorder




using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  [Serializable]
  public class CellBorder : IDisposable
  {
    private DisposableObjectOverride _Top;
    private DisposableObjectOverride _Left;
    private DisposableObjectOverride _Right;
    private DisposableObjectOverride _Bottom;

    public CellBorder()
      : this(CellBorderInfo.None, CellBorderInfo.None, new CellBorderInfo(), new CellBorderInfo())
    {
    }

    public CellBorder(
      CellBorderInfo left,
      CellBorderInfo top,
      CellBorderInfo right,
      CellBorderInfo bottom)
    {
      this._Top = new DisposableObjectOverride((IDisposable) top, true);
      this._Left = new DisposableObjectOverride((IDisposable) left, true);
      this._Right = new DisposableObjectOverride((IDisposable) right, true);
      this._Bottom = new DisposableObjectOverride((IDisposable) bottom, true);
      this.HookEvents((CellBorderInfo) this._Top.Object);
      this.HookEvents((CellBorderInfo) this._Left.Object);
      this.HookEvents((CellBorderInfo) this._Right.Object);
      this.HookEvents((CellBorderInfo) this._Bottom.Object);
    }

    public CellBorder(Pen left, Pen top, Pen right, Pen bottom, bool shouldDispose)
      : this(new CellBorderInfo(left, shouldDispose), new CellBorderInfo(top, shouldDispose), new CellBorderInfo(right, shouldDispose), new CellBorderInfo(bottom, shouldDispose))
    {
    }

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    private void ChildChanged(object sender, EventArgs e) => this.OnChanged(e);

    protected void HookEvents(CellBorderInfo border)
    {
      if (border == null)
        return;
      border.Changed += new EventHandler(this.ChildChanged);
    }

    protected void UnhookEvents(CellBorderInfo border)
    {
      if (border == null)
        return;
      border.Changed -= new EventHandler(this.ChildChanged);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellBorderInfo Top
    {
      get => (CellBorderInfo) this._Top.Object;
      set
      {
        if (this._Top.Object == value)
          return;
        this.UnhookEvents((CellBorderInfo) this._Top.Object);
        this._Top.Object = (IDisposable) value;
        this.HookEvents(value);
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellBorderInfo Bottom
    {
      get => (CellBorderInfo) this._Bottom.Object;
      set
      {
        if (this._Bottom.Object == value)
          return;
        this.UnhookEvents((CellBorderInfo) this._Bottom.Object);
        this._Bottom.Object = (IDisposable) value;
        this.HookEvents(value);
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellBorderInfo Left
    {
      get => (CellBorderInfo) this._Left.Object;
      set
      {
        if (this._Left.Object == value)
          return;
        this.UnhookEvents((CellBorderInfo) this._Left.Object);
        this._Left.Object = (IDisposable) value;
        this.HookEvents(value);
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellBorderInfo Right
    {
      get => (CellBorderInfo) this._Right.Object;
      set
      {
        if (this._Right.Object == value)
          return;
        this.UnhookEvents((CellBorderInfo) this._Right.Object);
        this._Right.Object = (IDisposable) value;
        this.HookEvents(value);
        this.OnChanged(EventArgs.Empty);
      }
    }

    public virtual CellBorder Copy() => new CellBorder(this.Left.Pen, this.Top.Pen, this.Right.Pen, this.Bottom.Pen, false);

    public void Dispose()
    {
      this.UnhookEvents((CellBorderInfo) this._Top.Object);
      this.UnhookEvents((CellBorderInfo) this._Left.Object);
      this.UnhookEvents((CellBorderInfo) this._Right.Object);
      this.UnhookEvents((CellBorderInfo) this._Bottom.Object);
      this._Top.Dispose();
      this._Left.Dispose();
      this._Right.Dispose();
      this._Bottom.Dispose();
    }

    public static CellBorder Default => new CellBorder();

    public static CellBorder None => new CellBorder(CellBorderInfo.None, CellBorderInfo.None, CellBorderInfo.None, CellBorderInfo.None);
  }
}
