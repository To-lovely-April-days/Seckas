
// Type: Sagian.Controls.AlphaImageList




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class AlphaImageList : Component
  {
    private Container components = (Container) null;
    private AlphaImageCollection _Images;
    private bool _EnforceImageSize = false;
    private Size _ImageSize = new Size(16, 16);
    private AlphaImageListStreamer _Streamer;

    public AlphaImageList(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
      this.CreateCollection();
    }

    public AlphaImageList()
    {
      this.InitializeComponent();
      this.CreateCollection();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.Images.Clear();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    private void CreateCollection()
    {
      this._Images = new AlphaImageCollection(this);
      this._Streamer = new AlphaImageListStreamer(this);
    }

    internal void OnImageAdded(AlphaImage img)
    {
      if (this.EnforceImageSize)
        img.Resize(this.ImageSize);
      this.OnImageAdded(new AlphaImageEventArgs(img));
    }

    [Editor(typeof (AlphaImageUIEditor), typeof (UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public AlphaImageCollection Images => this._Images;

    [DefaultValue(false)]
    public bool EnforceImageSize
    {
      get => this._EnforceImageSize;
      set => this._EnforceImageSize = value;
    }

    public Size ImageSize
    {
      get => this._ImageSize;
      set => this._ImageSize = value;
    }

    protected bool ShouldSerializeImageSize() => this.ImageSize.Width != 16 || this.ImageSize.Height != 16;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    protected AlphaImageListStreamer Streamer
    {
      get => this._Streamer;
      set
      {
        this._Streamer = value;
        this.Images.Clear();
        this.Images.AddRange(this._Streamer.Collection);
      }
    }

    public ImageList CopyToImageList()
    {
      ImageList images = new ImageList();
      this.CopyToImageList(images);
      return images;
    }

    public void CopyToImageList(ImageList images)
    {
      foreach (AlphaImage image in (CollectionBase) this.Images)
        images.Images.Add((Image) image.Image.Clone());
    }

    public event AlphaImageEventHandler ImageAdded;

    protected virtual void OnImageAdded(AlphaImageEventArgs e)
    {
      if (this.ImageAdded == null)
        return;
      this.ImageAdded((object) this, e);
    }
  }
}
