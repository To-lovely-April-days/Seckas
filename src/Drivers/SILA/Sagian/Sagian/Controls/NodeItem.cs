
// Type: Sagian.Controls.NodeItem




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeItem
  {
    private NodeItemCollection _Owner;
    private string _Text;
    private int _ImageIndex;
    private Image _Image;
    private object _Tag;

    public NodeItem()
    {
    }

    public NodeItem(string text, int imageIndex)
    {
      this._Text = text;
      this._ImageIndex = imageIndex;
      this._Image = (Image) null;
    }

    public NodeItem(string text, Image image)
    {
      this._Text = text;
      this._ImageIndex = -1;
      this._Image = image;
    }

    internal void SetOwner(NodeItemCollection owner) => this._Owner = owner;

    public string Text
    {
      get => this._Text;
      set
      {
        if (!(this._Text != value))
          return;
        this._Text = value;
        if (this._Owner != null)
          this._Owner.NodeItemTextChanged(this);
        this.Invalidate();
      }
    }

    public int ImageIndex
    {
      get => this._ImageIndex;
      set
      {
        if (this._ImageIndex == value)
          return;
        this._ImageIndex = value;
        this.Invalidate();
      }
    }

    public Image Image
    {
      get => this._Image;
      set
      {
        if (this._Image == value)
          return;
        this._Image = value;
        this.Invalidate();
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    protected void Invalidate()
    {
      if (this._Owner == null)
        return;
      this._Owner.Invalidate(this);
    }

    public void CopyTo(NodeItem item)
    {
      if (item == null)
        return;
      item.ImageIndex = this.ImageIndex;
      item.Image = this.Image;
      item.Text = this.Text;
      item.Tag = this.Tag;
    }
  }
}
