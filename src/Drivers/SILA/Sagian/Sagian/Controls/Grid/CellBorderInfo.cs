
// Type: Sagian.Controls.Grid.CellBorderInfo




using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  [Serializable]
  public class CellBorderInfo : IDisposable
  {
    private static Pen TransparentPen = new Pen(Color.Transparent, 0.0f);
    private static Pen BlackPen = new Pen(Color.Black, 1f);
    private DisposableObjectOverride _Pen;

    public CellBorderInfo() => this._Pen = new DisposableObjectOverride((IDisposable) CellFormatDefaults.Active.BorderPen, false);

    public CellBorderInfo(Color color, float width) => this._Pen = new DisposableObjectOverride((IDisposable) new Pen(color, width), true);

    public static CellBorderInfo None => new CellBorderInfo(CellBorderInfo.TransparentPen, false);

    public static CellBorderInfo BlackLine => new CellBorderInfo(CellBorderInfo.BlackPen, false);

    public static CellBorderInfo Default => new CellBorderInfo();

    public bool IsNone => this.Pen.Color.A == (byte) 0;

    public CellBorderInfo(Pen pen, bool shouldDisposePen) => this._Pen = new DisposableObjectOverride((IDisposable) pen, shouldDisposePen);

    public CellBorderInfo(Pen pen)
      : this(pen, false)
    {
    }

    public Pen Pen
    {
      get => (Pen) this._Pen.Object;
      set
      {
        if (this._Pen.Object == value)
          return;
        this._Pen.Object = (IDisposable) value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public bool ShouldDisposePen
    {
      get => this._Pen.ShouldDispose;
      set => this._Pen.ShouldDispose = value;
    }

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    public void Dispose() => this._Pen.Dispose();
  }
}
