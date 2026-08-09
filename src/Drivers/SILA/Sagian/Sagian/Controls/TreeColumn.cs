
// Type: Sagian.Controls.TreeColumn




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls
{
  [TypeConverter(typeof (TreeColumnConverter))]
  [Owner("Nate Terpstra")]
  public class TreeColumn
  {
    private TreeColumnCollection _Owner;
    private string _Text = "Column";
    private StringTrimming _Trimming = StringTrimming.EllipsisCharacter;
    private int _Width = 100;
    private StringAlignment _Alignment = StringAlignment.Near;

    public TreeColumn()
    {
    }

    public TreeColumn(string text, int width)
    {
      this._Text = text;
      this._Width = width;
    }

    public TreeColumn(string text, int width, StringTrimming trimming)
    {
      this._Text = text;
      this._Width = width;
      this._Trimming = trimming;
    }

    internal void SetOwner(TreeColumnCollection owner) => this._Owner = owner;

    [DefaultValue("Column")]
    public string Text
    {
      get => this._Text;
      set
      {
        if (!(value != this._Text))
          return;
        this._Text = value;
        this.Invalidate();
      }
    }

    [DefaultValue(StringTrimming.EllipsisCharacter)]
    public StringTrimming Trimming
    {
      get => this._Trimming;
      set
      {
        if (value == this._Trimming)
          return;
        this._Trimming = value;
        this.Invalidate();
      }
    }

    [DefaultValue(100)]
    public int Width
    {
      get => this._Width;
      set
      {
        value = Math.Max(value, 0);
        if (value != this._Width && this._Owner != null)
          this._Owner.WidthChanging(this, ref value);
        if (value == this._Width)
          return;
        this._Width = value;
        if (this._Owner == null)
          return;
        this._Owner.WidthChanged(this);
        this.Invalidate();
      }
    }

    [DefaultValue(StringAlignment.Near)]
    public StringAlignment Alignment
    {
      get => this._Alignment;
      set
      {
        if (value == this._Alignment)
          return;
        this._Alignment = value;
        this.Invalidate();
      }
    }

    public void Invalidate()
    {
      if (this._Owner == null)
        return;
      this._Owner.Invalidate(this);
    }
  }
}
