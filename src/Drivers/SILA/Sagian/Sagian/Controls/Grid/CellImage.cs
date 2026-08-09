
// Type: Sagian.Controls.Grid.CellImage




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  public class CellImage : IDisposable
  {
    private Image _Image;
    private int _ImageIndex = -1;
    private AlphaImageList _AlphaImageList;
    private ImageList _ImageList;
    private CellImageSizeMode _SizeMode = CellImageSizeMode.Stretch;
    private ContentAlignment _Align = ContentAlignment.MiddleLeft;
    private Size _Margin = new Size(2, 2);
    private bool _ShowWhileEditing = false;

    public CellImage()
    {
    }

    public CellImage(Image img) => this.Image = img;

    public CellImage(ImageList list, int imageIndex)
    {
      this.ImageList = list;
      this.ImageIndex = imageIndex;
    }

    public CellImage(AlphaImageList list, int imageIndex)
    {
      this.AlphaImageList = list;
      this.ImageIndex = imageIndex;
    }

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    public Image Image
    {
      get
      {
        if (this._Image != null)
          return this._Image;
        if (this._ImageIndex >= 0)
        {
          if (this._AlphaImageList != null)
            return this._AlphaImageList.Images[this._ImageIndex].Image;
          if (this._ImageList != null)
            return this._ImageList.Images[this._ImageIndex];
        }
        return (Image) null;
      }
      set
      {
        this._Image = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [Description("If AlphaImageList is not null, this is an index into the AlphaImageList collection. \r\n      Otherwise it is an index into the ImageList collection.")]
    [DefaultValue(-1)]
    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        if (this._ImageIndex == value)
          return;
        this._ImageIndex = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [Description("Takes precedence over the ImageList property.\r\n       It is used if it is not null and ImageIndex is a non-negative number.")]
    public AlphaImageList AlphaImageList
    {
      get => this._AlphaImageList;
      set
      {
        this._AlphaImageList = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [Description("This is only used if it is not null and ImageIndex is a non-negative number.\r\n      If the AlphaImageList property is not null, it will be used instead.")]
    public ImageList ImageList
    {
      get => this._ImageList;
      set
      {
        this._ImageList = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(CellImageSizeMode.Stretch)]
    public CellImageSizeMode SizeMode
    {
      get => this._SizeMode;
      set
      {
        if (this._SizeMode == value)
          return;
        this._SizeMode = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(ContentAlignment.MiddleLeft)]
    public ContentAlignment Align
    {
      get => this._Align;
      set
      {
        if (this._Align == value)
          return;
        this._Align = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public Size Margin
    {
      get => this._Margin;
      set
      {
        if (!(this._Margin != value))
          return;
        this._Margin = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(false)]
    public bool ShowWhileEditing
    {
      get => this._ShowWhileEditing;
      set
      {
        this._ShowWhileEditing = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public virtual CellImage Copy() => (CellImage) this.MemberwiseClone();

    public void Dispose()
    {
    }
  }
}
