
// Type: Sagian.Controls.Grid.CellInternals




using System;

namespace Sagian.Controls.Grid
{
  public class CellInternals
  {
    private GridCore _Core;
    private CellCoordinates _Coordinates;
    private CellRendererData _RendererData = (CellRendererData) null;
    private CellFormat _Format = new CellFormat();
    private int _ColumnSpan = 1;
    private int _RowSpan = 1;
    private CellInternals _ParentCell = (CellInternals) null;
    private string _Text = "";
    private object _Value = (object) null;
    private CellValidator _Validator = (CellValidator) DefaultCellValidator.Value;
    private CellRenderer _Renderer = CellRenderer.Default;
    private object _Tag;

    public CellInternals(GridCore grid, int row, int column)
    {
      this._Core = grid;
      this._Coordinates = new CellCoordinates(row, column);
      this.HookFormatterEvents(this.Format);
    }

    internal CellInternals()
    {
    }

    internal void UnhookFromCore()
    {
      if (this._Format != null)
      {
        this.UnhookFormatterEvents(this._Format);
        this._Format.Dispose();
        this._Format = (CellFormat) null;
      }
      this._Core = (GridCore) null;
    }

    public int Row => this._Coordinates.Row;

    public int Column => this._Coordinates.Column;

    public CellCoordinates Coordinates => this._Coordinates;

    public GridCore Core => this._Core;

    public Cell Wrapper => this.Core.CreateCellWrapper(this);

    public CellRendererData RendererData
    {
      get => this._RendererData;
      set
      {
        if (this._RendererData != null)
          this._RendererData.Changed -= new EventHandler(this.HandleRendererDataChanged);
        this._RendererData = value;
        if (this._RendererData != null)
          this._Value = this._RendererData.GetCellValue(this.Wrapper);
        if (this._RendererData == null)
          return;
        this._RendererData.Changed += new EventHandler(this.HandleRendererDataChanged);
      }
    }

    public CellFormat Format => this._Format;

    public int ColumnSpan => this._ColumnSpan;

    public int RowSpan => this._RowSpan;

    public CellInternals ParentCell => this._ParentCell;

    public bool IsSpannedCell => this._RowSpan > 1 || this._ColumnSpan > 1 || this._ParentCell != null;

    public string Text
    {
      get => this._Text;
      set => this.SetText(value);
    }

    public object Value
    {
      get => this._Value;
      set
      {
        if (CellInternals.ValuesEqual(this._Value, value))
          return;
        this.SetValue(value, true);
      }
    }

    internal void SetValue(object value, bool propogateToText)
    {
      object oldValue = this._Value;
      this._Value = value;
      if (this.RendererData != null)
        this.RendererData.SetCellValue(this.Wrapper, value);
      else if (propogateToText)
      {
        if (value == null)
          this.SetText("");
        else
          this.SetText(value.ToString());
      }
      this.OnValueChanged(new CellValueEventArgs(this.Wrapper, value, oldValue));
    }

    public CellValidator Validator
    {
      get => this._Validator;
      set
      {
        if (this._Validator == value || !this.CanValidatorChange(value))
          return;
        if (this._Validator != null && this._Validator != DefaultCellValidator.Value)
          this._Validator.Changed -= new EventHandler(this.ValidatorContentsChanged);
        this._Validator = value;
        if (this._Validator != null && this._Validator != DefaultCellValidator.Value)
          this._Validator.Changed += new EventHandler(this.ValidatorContentsChanged);
        this.OnValidatorChanged(new CellValidatorChangedEventArgs(this.Wrapper, value));
      }
    }

    public CellRenderer Renderer
    {
      get => this._Renderer;
      set
      {
        if (this._Renderer == value)
          return;
        if (value == null)
          throw new ArgumentNullException(nameof (Renderer));
        if (!this.CanRendererChange(value))
          return;
        this._Renderer = value;
        this.RendererData = value.CreateCellData(this.Wrapper);
        this.OnRendererChanged(new CellRendererChangedEventArgs(this.Wrapper, value));
      }
    }

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public int IntegerValue => Convert.ToInt32(this.Value);

    public double DoubleValue => Convert.ToDouble(this.Value);

    public string FormattedText => this.Format.TextFormatter.Format(this.ActiveText);

    public string ActiveText => this.Renderer != null ? this.Renderer.GetActiveCellText(this.Wrapper) : this.Text;

    public void FireCellButtonClicked() => this.OnCellButtonClicked(new CellEventArgs(this.Wrapper));

    public void FireCellCheckStateChanged() => this.OnCellCheckStateChanged(new CellEventArgs(this.Wrapper));

    public void FireCellSelectedIndexChanged(int index) => this.OnCellSelectedIndexChanged(new CellSelectedIndexEventArgs(this.Wrapper, index));

    public event CellTextChangingEventHandler TextChanging;

    public event CellTextEventHandler TextChanged;

    public event CellValueEventHandler ValueChanged;

    public event CellValidatorChangingEventHandler ValidatorChanging;

    public event CellValidatorChangedEventHandler ValidatorChanged;

    public event CellRendererChangingEventHandler RendererChanging;

    public event CellRendererChangedEventHandler RendererChanged;

    public event CellValidateFailedEventHandler ValidateFailed;

    public event CellTextEventHandler ValidateSucceeded;

    public event CellTextEventHandler BeforeValidate;

    public event CellFormatChangedEventHandler FormatChanged;

    public event CellFormatChangingEventHandler FormatChanging;

    public event CellEventHandler RendererDataChanged;

    public event CellEventHandler CellButtonClicked;

    public event CellEventHandler CellCheckStateChanged;

    public event CellSelectedIndexEventHandler CellSelectedIndexChanged;

    public event CellSpanChangedEventHandler SpanChanged;

    protected virtual void OnSpanChanged(CellSpanChangedEventArgs e)
    {
      if (this.SpanChanged == null)
        return;
      this.SpanChanged((object) this, e);
    }

    protected virtual void OnCellButtonClicked(CellEventArgs e)
    {
      if (this.CellButtonClicked == null)
        return;
      this.CellButtonClicked((object) this, e);
    }

    protected virtual void OnCellCheckStateChanged(CellEventArgs e)
    {
      if (this.CellCheckStateChanged == null)
        return;
      this.CellCheckStateChanged((object) this, e);
    }

    protected virtual void OnCellSelectedIndexChanged(CellSelectedIndexEventArgs e)
    {
      if (this.CellSelectedIndexChanged == null)
        return;
      this.CellSelectedIndexChanged((object) this, e);
    }

    protected virtual void OnRendererDataChanged(CellEventArgs e)
    {
      if (this.RendererDataChanged == null)
        return;
      this.RendererDataChanged((object) this, e);
    }

    protected virtual void OnTextChanging(CellTextChangingEventArgs e)
    {
      if (this.TextChanging == null)
        return;
      this.TextChanging((object) this, e);
    }

    protected virtual void OnTextChanged(CellTextEventArgs e)
    {
      if (this.TextChanged == null)
        return;
      this.TextChanged((object) this, e);
    }

    protected virtual void OnValueChanged(CellValueEventArgs e)
    {
      if (this.ValueChanged == null)
        return;
      this.ValueChanged((object) this, e);
    }

    protected virtual void OnValidatorChanging(CellValidatorChangingEventArgs e)
    {
      if (this.ValidatorChanging == null)
        return;
      this.ValidatorChanging((object) this, e);
    }

    protected virtual void OnValidatorChanged(CellValidatorChangedEventArgs e)
    {
      if (this.ValidatorChanged == null)
        return;
      this.ValidatorChanged((object) this, e);
    }

    protected virtual void OnRendererChanging(CellRendererChangingEventArgs e)
    {
      if (this.RendererChanging == null)
        return;
      this.RendererChanging((object) this, e);
    }

    protected virtual void OnRendererChanged(CellRendererChangedEventArgs e)
    {
      if (this.RendererChanged == null)
        return;
      this.RendererChanged((object) this, e);
    }

    protected virtual void OnValidateFailed(CellValidateFailedEventArgs e)
    {
      if (this.ValidateFailed == null)
        return;
      this.ValidateFailed((object) this, e);
    }

    protected virtual void OnValidateSucceeded(CellTextEventArgs e)
    {
      if (this.ValidateSucceeded == null)
        return;
      this.ValidateSucceeded((object) this, e);
    }

    protected virtual void OnBeforeValidate(CellTextEventArgs e)
    {
      if (this.BeforeValidate == null)
        return;
      this.BeforeValidate((object) this, e);
    }

    protected virtual void OnFormatChanged(CellFormatChangedEventArgs e)
    {
      if (this.FormatChanged == null)
        return;
      this.FormatChanged((object) this, e);
    }

    protected virtual void OnFormatChanging(CellFormatChangingEventArgs e)
    {
      if (this.FormatChanging == null)
        return;
      this.FormatChanging((object) this, e);
    }

    protected virtual void ValidatorContentsChanged(object sender, EventArgs e) => this.Validate();

    private void FormatContentsChanged(object sender, CellFormatChangedEventArgs args)
    {
      args.Cell = this.Wrapper;
      this.OnFormatChanged(args);
    }

    private void FormatContentsChanging(object sender, CellFormatChangingEventArgs args)
    {
      args.Cell = this.Wrapper;
      this.OnFormatChanging(args);
    }

    private void HandleRendererDataChanged(object sender, EventArgs e)
    {
      this.Value = this.RendererData.GetCellValue(this.Wrapper);
      this.OnRendererDataChanged(new CellEventArgs(this.Wrapper));
    }

    public bool SetText(string value)
    {
      string text1 = value;
      if (this.Format.TextFormatter.ApplyToCellText)
        text1 = this.Format.TextFormatter.Format(value);
      if (!(this._Text != text1))
        return true;
      if (!this.ValidateWithOverride(ref text1) || !this.CanTextChange(text1))
        return false;
      string text2 = this._Text;
      this._Text = text1;
      if (this.RendererData != null)
        this.RendererData.OnCellTextChanged(this.Wrapper);
      this.OnTextChanged(new CellTextEventArgs(this.Wrapper, text1, text2));
      return true;
    }

    public void ApplyTemplate(CellTemplate template)
    {
      this.Format.Background = new CellBackground(template.Format.Background);
      this.Format.Font = template.Format.Font;
      this.Format.HorizontalAlignment = template.Format.HorizontalAlignment;
      this.Format.VerticalAlignment = template.Format.VerticalAlignment;
      this.Format.TextColor = template.Format.TextColor;
      this.Format.Trimming = template.Format.Trimming;
      this.Format.Border = template.Format.Border.Copy();
      this.Format.Enabled = template.Format.Enabled;
      this.Format.Clickable = template.Format.Clickable;
      this.Format.ReadOnly = template.Format.ReadOnly;
      this.Format.Appearance = template.Format.Appearance;
      this.Format.WrapText = template.Format.WrapText;
      this.Format.TextMargin = template.Format.TextMargin;
      this.Format.TextFormatter = template.Format.TextFormatter.Copy();
      this.Format.ImageInfo = template.Format.ImageInfo.Copy();
      this.Renderer = template.Renderer;
      this.Validator = template.Validator;
      if (template.PropertyAssigner != null)
        template.PropertyAssigner(this.Core, this);
      if (template.TextAssigner == null)
        return;
      this.Text = template.TextAssigner(this.Wrapper);
    }

    public bool AcceptsFocus(FocusChangeReason reason) => this.Renderer != null && this.Renderer.CellAcceptsFocus(this.Wrapper, reason);

    public bool Validate() => this.Validate(this.Text);

    public virtual bool Validate(string text)
    {
      if (this.Validator == null)
        return true;
      string error = "";
      this.OnBeforeValidate(new CellTextEventArgs(this.Wrapper, text));
      if (!this.Validator.IsValidText(this.Wrapper, text, ref error))
      {
        this.OnValidateFailed(new CellValidateFailedEventArgs(this.Wrapper, text, error, false));
        return false;
      }
      this.OnValidateSucceeded(new CellTextEventArgs(this.Wrapper, text));
      return true;
    }

    public virtual bool ValidateWithOverride(ref string text)
    {
      if (this.Validator == null)
        return true;
      string error = "";
      this.OnBeforeValidate(new CellTextEventArgs(this.Wrapper, text));
      if (!this.Validator.IsValidText(this.Wrapper, text, ref error))
      {
        CellValidateFailedEventArgs e = new CellValidateFailedEventArgs(this.Wrapper, text, error, true);
        this.OnValidateFailed(e);
        if (!e.HasOverride)
          return false;
        text = e.OverrideText;
        return true;
      }
      this.OnValidateSucceeded(new CellTextEventArgs(this.Wrapper, text));
      return true;
    }

    protected static bool ValuesEqual(object a, object b)
    {
      if (a == null)
        return b == null;
      return b == null ? a == null : a.Equals(b);
    }

    internal void ChangeCoordinates(int r, int c)
    {
      this._Coordinates = new CellCoordinates(r, c);
      if (this.RendererData == null)
        return;
      this.RendererData.OnCellMoved(this.Wrapper);
    }

    protected internal void SetSpan(int rowSpan, int columnSpan)
    {
      int rowSpan1 = this._RowSpan;
      int columnSpan1 = this._ColumnSpan;
      this._RowSpan = rowSpan;
      this._ColumnSpan = columnSpan;
      if (rowSpan1 == this._RowSpan && columnSpan1 == this._ColumnSpan)
        return;
      this.OnSpanChanged(new CellSpanChangedEventArgs(this.Wrapper, rowSpan1, columnSpan1));
    }

    protected internal void Subsume(CellInternals parent)
    {
      int rowSpan = this._RowSpan;
      int columnSpan = this._ColumnSpan;
      this._RowSpan = 1;
      this._ColumnSpan = 1;
      this._ParentCell = parent;
      if (rowSpan == this._RowSpan && columnSpan == this._ColumnSpan)
        return;
      this.OnSpanChanged(new CellSpanChangedEventArgs(this.Wrapper, rowSpan, columnSpan));
    }

    protected internal void ResetSpan()
    {
      int rowSpan = this._RowSpan;
      int columnSpan = this._ColumnSpan;
      this._RowSpan = 1;
      this._ColumnSpan = 1;
      this._ParentCell = (CellInternals) null;
      if (rowSpan == this._RowSpan && columnSpan == this._ColumnSpan)
        return;
      this.OnSpanChanged(new CellSpanChangedEventArgs(this.Wrapper, rowSpan, columnSpan));
    }

    protected void HookFormatterEvents(CellFormat format)
    {
      if (format == null)
        return;
      format.Changed += new CellFormatChangedEventHandler(this.FormatContentsChanged);
      format.Changing += new CellFormatChangingEventHandler(this.FormatContentsChanging);
    }

    protected void UnhookFormatterEvents(CellFormat format)
    {
      if (format == null)
        return;
      format.Changed -= new CellFormatChangedEventHandler(this.FormatContentsChanged);
      format.Changing -= new CellFormatChangingEventHandler(this.FormatContentsChanging);
    }

    protected bool CanFormatChange(CellFormat format)
    {
      CancelCellEventArgs cancelCellEventArgs = new CancelCellEventArgs(this.Wrapper);
      this.OnFormatChanging(new CellFormatChangingEventArgs(this.Format, "Format", (object) format));
      return !cancelCellEventArgs.Cancel;
    }

    protected bool CanTextChange(string newText)
    {
      CellTextChangingEventArgs e = new CellTextChangingEventArgs(this.Wrapper, newText);
      this.OnTextChanging(e);
      return !e.Cancel;
    }

    protected bool CanValidatorChange(CellValidator newValidator)
    {
      CellValidatorChangingEventArgs e = new CellValidatorChangingEventArgs(this.Wrapper, newValidator);
      this.OnValidatorChanging(e);
      return !e.Cancel;
    }

    protected bool CanRendererChange(CellRenderer newRenderer)
    {
      CellRendererChangingEventArgs e = new CellRendererChangingEventArgs(this.Wrapper, newRenderer);
      this.OnRendererChanging(e);
      return !e.Cancel;
    }
  }
}
