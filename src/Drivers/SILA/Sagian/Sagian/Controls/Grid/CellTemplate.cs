
// Type: Sagian.Controls.Grid.CellTemplate




using System;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  public class CellTemplate
  {
    private string _Name = "";
    private CellFormat _Format = new CellFormat();
    private CellValidator _Validator = (CellValidator) DefaultCellValidator.Value;
    private CellRenderer _Renderer = CellRenderer.Default;
    private CellTextFunction _TextAssigner = (CellTextFunction) null;
    private CellPropertyAssigner _PropertyAssigner = (CellPropertyAssigner) null;

    public CellTemplate()
    {
    }

    public CellTemplate(string name) => this._Name = name;

    public CellTemplate(CellTemplate copy)
    {
      this.Format = copy.Format.Copy();
      this.Validator = copy.Validator;
      this.Renderer = copy.Renderer;
      this.TextAssigner = copy.TextAssigner;
      this.PropertyAssigner = copy.PropertyAssigner;
    }

    public event EventHandler RendererChanged;

    protected virtual void OnRendererChanged(EventArgs e)
    {
      if (this.RendererChanged == null)
        return;
      this.RendererChanged((object) this, e);
    }

    public string Name
    {
      get => this._Name;
      set => this._Name = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellFormat Format
    {
      get => this._Format;
      set => this._Format = value != null ? value : throw new ArgumentNullException(nameof (Format));
    }

    public CellValidator Validator
    {
      get => this._Validator;
      set => this._Validator = value;
    }

    public CellRenderer Renderer
    {
      get => this._Renderer;
      set
      {
        if (value == null)
          throw new ArgumentNullException(nameof (Renderer));
        if (this._Renderer == value)
          return;
        this._Renderer = value;
        this.OnRendererChanged(EventArgs.Empty);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CellTextFunction TextAssigner
    {
      get => this._TextAssigner;
      set => this._TextAssigner = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CellPropertyAssigner PropertyAssigner
    {
      get => this._PropertyAssigner;
      set => this._PropertyAssigner = value;
    }

    public CellTemplate Copy() => this.Copy("");

    public virtual CellTemplate Copy(string newName) => new CellTemplate(newName)
    {
      Format = this.Format.Copy(),
      Renderer = this.Renderer,
      TextAssigner = this.TextAssigner,
      PropertyAssigner = this.PropertyAssigner
    };
  }
}
