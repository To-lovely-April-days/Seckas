
// Type: Sagian.Controls.Grid.Cell




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class Cell
  {
    private GridCore _Core;
    private int _Row;
    private int _Column;
    private bool HasQueriedForCellInternals = false;
    private CellInternals _Internals = (CellInternals) null;

    protected internal Cell(GridCore core, int row, int column)
    {
      this._Core = core;
      this._Row = row;
      this._Column = column;
    }

    protected internal Cell(CellInternals internals)
    {
      this.HasQueriedForCellInternals = true;
      this._Internals = internals;
      this._Core = internals.Core;
      this._Row = internals.Row;
      this._Column = internals.Column;
    }

    public GridCore Core => this._Core;

    public int Row => this._Row;

    public int Column => this._Column;

    public CellCoordinates Coordinates => new CellCoordinates(this._Row, this._Column);

    internal void Reseat(CellCoordinates coords) => this.Reseat(coords.Row, coords.Column);

    internal void Reseat(int row, int column) => this.Reseat(row, column, false);

    internal void Reseat(int row, int column, bool hasBeenQueried)
    {
      this._Row = row;
      this._Column = column;
      this._Internals = (CellInternals) null;
      this.HasQueriedForCellInternals = hasBeenQueried;
    }

    internal void Reseat(CellInternals internals)
    {
      this._Row = internals.Row;
      this._Column = internals.Column;
      this._Internals = internals;
      this.HasQueriedForCellInternals = true;
    }

    public override bool Equals(object obj)
    {
      if ((object) (obj as Cell) == null)
        return false;
      Cell cell = (Cell) obj;
      return cell.Core == this.Core && cell.Row == this.Row && cell.Column == this.Column;
    }

    public override int GetHashCode() => this.Coordinates.GetHashCode();

    public int GetBaseHashCode() => base.GetHashCode();

    public static bool operator ==(Cell c1, Cell c2)
    {
      if (object.ReferenceEquals((object) c1, (object) null))
        return object.ReferenceEquals((object) c2, (object) null);
      return object.ReferenceEquals((object) c2, (object) null) ? object.ReferenceEquals((object) c1, (object) null) : c1.Equals((object) c2);
    }

    public static bool operator !=(Cell c1, Cell c2)
    {
      if (object.ReferenceEquals((object) c1, (object) null))
        return !object.ReferenceEquals((object) c2, (object) null);
      return object.ReferenceEquals((object) c2, (object) null) ? !object.ReferenceEquals((object) c1, (object) null) : !c1.Equals((object) c2);
    }

    public void ApplyTemplate(CellTemplate template) => this.EnsureCellExists().ApplyTemplate(template);

    public void RefreshData()
    {
      this._Internals = (CellInternals) null;
      this.HasQueriedForCellInternals = false;
    }

    public bool SetText(string text) => this.EnsureCellExists().SetText(text);

    public CellInternals Internals
    {
      get
      {
        if (!this.HasQueriedForCellInternals)
        {
          this._Internals = this._Core.Cells.GetCellInternals(this.Row, this.Column, false);
          this.HasQueriedForCellInternals = true;
        }
        return this._Internals;
      }
    }

    public CellInternals EnsureCellExists()
    {
      this._Internals = this._Core.Cells.GetOrCreateCellInternals(this.Row, this.Column, false);
      this.HasQueriedForCellInternals = true;
      return this._Internals;
    }

    public Cell ParentCell
    {
      get
      {
        if (this.Internals == null)
          return (Cell) null;
        return this.Internals.ParentCell != null ? this.Internals.ParentCell.Wrapper : (Cell) null;
      }
    }

    public int RowSpan => this.Internals == null ? 1 : this.Internals.RowSpan;

    public int ColumnSpan => this.Internals == null ? 1 : this.Internals.ColumnSpan;

    public CellRendererData RendererData
    {
      get
      {
        this.EnsureCellExists();
        return this.Internals.RendererData;
      }
      set => this.EnsureCellExists().RendererData = value;
    }

    public virtual string FormattedText => this.Internals == null ? this.BaseFormat.TextFormatter.Format(this.Core.GetBaseText(this)) : this.Internals.FormattedText;

    public virtual string Text
    {
      get => this.Internals == null ? this.Core.GetBaseText(this) : this.Internals.Text;
      set => this.EnsureCellExists().Text = value;
    }

    public virtual object Value
    {
      get => this.Internals == null ? this.Renderer.GetDefaultCellValue() : this.Internals.Value;
      set => this.EnsureCellExists().Value = value;
    }

    internal void SetValue(object value, bool propogateToText) => this.EnsureCellExists().SetValue(value, propogateToText);

    protected CellFormat BaseFormat => this.Core.GetBaseFormat(this.Row, this.Column);

    [Browsable(false)]
    public virtual CellRenderer Renderer
    {
      get => this.Internals == null ? this.Core.GetBaseRenderer(this.Row, this.Column) : this.Internals.Renderer;
      set => this.EnsureCellExists().Renderer = value;
    }

    [Browsable(false)]
    public virtual CellValidator Validator
    {
      get => this.Internals == null ? this.Core.GetBaseTemplate(this.Row, this.Column).Validator : this.Internals.Validator;
      set => this.EnsureCellExists().Validator = value;
    }

    public CellBackground Background
    {
      get => this.Internals == null ? this.BaseFormat.Background : this.Internals.Format.Background;
      set => this.EnsureCellExists().Format.Background = value;
    }

    public Font Font
    {
      get => this.Internals == null ? this.BaseFormat.Font : this.Internals.Format.Font;
      set => this.EnsureCellExists().Format.Font = value;
    }

    public CellVerticalAlignment VerticalAlignment
    {
      get => this.Internals == null ? this.BaseFormat.VerticalAlignment : this.Internals.Format.VerticalAlignment;
      set => this.EnsureCellExists().Format.VerticalAlignment = value;
    }

    public CellHorizontalAlignment HorizontalAlignment
    {
      get => this.Internals == null ? this.BaseFormat.HorizontalAlignment : this.Internals.Format.HorizontalAlignment;
      set => this.EnsureCellExists().Format.HorizontalAlignment = value;
    }

    public Color TextColor
    {
      get => this.Internals == null ? this.BaseFormat.TextColor : this.Internals.Format.TextColor;
      set => this.EnsureCellExists().Format.TextColor = value;
    }

    public StringTrimming Trimming
    {
      get => this.Internals == null ? this.BaseFormat.Trimming : this.Internals.Format.Trimming;
      set => this.EnsureCellExists().Format.Trimming = value;
    }

    public CellBorder Border
    {
      get => this.Internals == null ? this.BaseFormat.Border : this.Internals.Format.Border;
      set => this.EnsureCellExists().Format.Border = value;
    }

    public bool Enabled
    {
      get => this.Internals == null ? this.BaseFormat.Enabled : this.Internals.Format.Enabled;
      set => this.EnsureCellExists().Format.Enabled = value;
    }

    public bool Clickable
    {
      get => this.Internals == null ? this.BaseFormat.Enabled : this.Internals.Format.Enabled;
      set => this.EnsureCellExists().Format.Clickable = value;
    }

    public bool ReadOnly
    {
      get => this.Internals == null ? this.BaseFormat.ReadOnly : this.Internals.Format.ReadOnly;
      set => this.EnsureCellExists().Format.ReadOnly = value;
    }

    public bool AllowEnter
    {
      get => this.Internals == null ? this.BaseFormat.AllowEnter : this.Internals.Format.AllowEnter;
      set => this.EnsureCellExists().Format.AllowEnter = value;
    }

    public CellAppearance Appearance
    {
      get => this.Internals == null ? this.BaseFormat.Appearance : this.Internals.Format.Appearance;
      set => this.EnsureCellExists().Format.Appearance = value;
    }

    public bool WrapText
    {
      get => this.Internals == null ? this.BaseFormat.WrapText : this.Internals.Format.WrapText;
      set => this.EnsureCellExists().Format.WrapText = value;
    }

    public Size TextMargin
    {
      get => this.Internals == null ? this.BaseFormat.TextMargin : this.Internals.Format.TextMargin;
      set => this.EnsureCellExists().Format.TextMargin = value;
    }

    public CellImage ImageInfo
    {
      get => this.Internals == null ? this.BaseFormat.ImageInfo : this.Internals.Format.ImageInfo;
      set => this.EnsureCellExists().Format.ImageInfo = value;
    }

    public string ActiveText => this.Renderer.GetActiveCellText(this);

    public CellTextFormatter TextFormatter
    {
      get => this.Internals == null ? this.BaseFormat.TextFormatter : this.Internals.Format.TextFormatter;
      set => this.EnsureCellExists().Format.TextFormatter = value;
    }

    [Browsable(false)]
    public object Tag
    {
      get => this.Internals == null ? (object) null : this.Internals.Tag;
      set => this.EnsureCellExists().Tag = value;
    }

    public CellChoiceList ChoiceList
    {
      get => this.RendererData is ISupportChoiceList ? ((ISupportChoiceList) this.RendererData).Items : new CellChoiceList();
      set
      {
        this.EnsureCellExists();
        if (!(this.RendererData is ISupportChoiceList))
          throw new NotSupportedException("The cell's renderer does not support a ChoiceList");
        ((ISupportChoiceList) this.RendererData).Items = value;
      }
    }

    public CheckState CheckState
    {
      get => this.RendererData is CellCheckBoxData ? ((CellCheckBoxData) this.RendererData).CheckState : CheckState.Unchecked;
      set
      {
        this.EnsureCellExists();
        if (!(this.RendererData is CellCheckBoxData))
          throw new NotSupportedException("The cell's renderer does not support a CheckBox");
        ((CellCheckBoxData) this.RendererData).CheckState = value;
      }
    }

    public bool ShouldCacheStringFormat
    {
      get => this.Internals == null ? this.BaseFormat.ShouldCacheStringFormat : this.Internals.Format.ShouldCacheStringFormat;
      set => this.EnsureCellExists().Format.ShouldCacheStringFormat = value;
    }

    public StringFormat StringFormat
    {
      get => this.Internals == null ? this.BaseFormat.StringFormat : this.Internals.Format.StringFormat;
      set
      {
        if (this.Internals == null)
          this.BaseFormat.StringFormat = value;
        else
          this.Internals.Format.StringFormat = value;
      }
    }

    public bool AcceptsFocus(FocusChangeReason reason) => this.Renderer.CellAcceptsFocus(this, reason);
  }
}
