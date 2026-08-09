
// Type: Sagian.Controls.Grid.CellBackground




using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  [Serializable]
  public class CellBackground
  {
    private CellBackground _InheritedFrom;
    public CellBackground InheritedFrom = (CellBackground) null;
    public static readonly Color DefaultColor = SystemColors.Window;
    private Brush CachedBrush = (Brush) null;
    private Rectangle CachedRectangle = Rectangle.Empty;
    private bool OverrideGradientMode = false;
    private LinearGradientMode _GradientMode = LinearGradientMode.Horizontal;
    private Color _Color1 = Color.Empty;
    private Color _Color2 = Color.Empty;
    private Brush _CustomBrush = (Brush) null;

    public CellBackground(CellBackground inheritFrom)
    {
      this._InheritedFrom = inheritFrom;
      if (inheritFrom == null)
        return;
      this._CustomBrush = inheritFrom._CustomBrush;
    }

    public CellBackground()
    {
    }

    public CellBackground(Color color) => this._Color1 = this._Color2 = color;

    public CellBackground(Color color1, Color color2, LinearGradientMode mode)
    {
      this._Color1 = color1;
      this._Color2 = color2;
      this._GradientMode = mode;
    }

    public CellBackground(Brush customBrush) => this._CustomBrush = customBrush;

    public virtual CellBackground Copy() => new CellBackground(this);

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      this.UpdateCachedBrush();
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    [Description("Defines the linear gradient mode.  This is only relevant if both colors are different.")]
    [DefaultValue(LinearGradientMode.Horizontal)]
    public LinearGradientMode GradientMode
    {
      get => !this.OverrideGradientMode && this._InheritedFrom != null ? this._InheritedFrom.GradientMode : this._GradientMode;
      set
      {
        if (this._GradientMode == value && this.OverrideGradientMode)
          return;
        this._GradientMode = value;
        this.OverrideGradientMode = true;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public Color Color1
    {
      get
      {
        if (this._Color1 == Color.Empty && this._InheritedFrom != null)
          return this._InheritedFrom.Color1;
        return this._Color1 == Color.Empty ? CellBackground.DefaultColor : this._Color1;
      }
      set
      {
        if (!(this._Color1 != value))
          return;
        this._Color1 = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    protected bool ShouldSerializeColor1() => this._Color1 != Color.Empty;

    public Color Color2
    {
      get
      {
        if (this._Color2 == Color.Empty && this._InheritedFrom != null)
          return this._InheritedFrom.Color2;
        return this._Color2 == Color.Empty ? CellBackground.DefaultColor : this._Color2;
      }
      set
      {
        if (!(this._Color2 != value))
          return;
        this._Color2 = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    protected bool ShouldSerializeColor2() => this._Color2 != Color.Empty;

    public Brush CustomBrush
    {
      get => this._CustomBrush;
      set
      {
        if (this._CustomBrush == value)
          return;
        this._CustomBrush = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    protected virtual bool ShouldDisposeBrush => this.CustomBrush == null;

    protected virtual void UpdateCachedBrush()
    {
      if (this.CachedBrush != null && this.ShouldDisposeBrush)
      {
        this.CachedBrush.Dispose();
        this.CachedBrush = (Brush) null;
      }
      this.CachedBrush = this.CreateBrush(this.CachedRectangle);
    }

    public virtual Brush CreateBrush(Rectangle rect)
    {
      if (this.CustomBrush != null)
        return this.CustomBrush;
      if (this.Color1 == this.Color2)
        return (Brush) new SolidBrush(this.Color1);
      return rect != Rectangle.Empty ? (Brush) new LinearGradientBrush(rect, this.Color1, this.Color2, this.GradientMode) : (Brush) new SolidBrush(this.Color1);
    }

    public virtual Brush ToBrush(Rectangle rect)
    {
      if (this.CachedBrush == null || !this.CachedRectangle.Equals((object) rect))
      {
        this.CachedRectangle = rect;
        this.UpdateCachedBrush();
      }
      return this.CachedBrush;
    }
  }
}
