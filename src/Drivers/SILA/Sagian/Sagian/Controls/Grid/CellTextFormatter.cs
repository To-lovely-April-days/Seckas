
// Type: Sagian.Controls.Grid.CellTextFormatter




using System;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  [Serializable]
  public class CellTextFormatter : ICloneable
  {
    private string _FormatString = "{0}";
    private CellFormatType _FormatType = CellFormatType.General;
    private bool _ApplyToCellText = false;

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    [DefaultValue("{0}")]
    public string FormatString
    {
      get => this._FormatString;
      set
      {
        if (!(this._FormatString != value))
          return;
        this._FormatString = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(CellFormatType.General)]
    public CellFormatType FormatType
    {
      get => this._FormatType;
      set
      {
        if (this._FormatType == value)
          return;
        this._FormatType = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(false)]
    public bool ApplyToCellText
    {
      get => this._ApplyToCellText;
      set
      {
        if (this._ApplyToCellText == value)
          return;
        this._ApplyToCellText = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public CellTextFormatter(CellFormatType type, string formatString)
    {
      this._FormatType = type;
      this._FormatString = formatString;
    }

    public CellTextFormatter(string formatString)
      : this(CellFormatType.General, formatString)
    {
    }

    public CellTextFormatter()
      : this("{0}")
    {
    }

    public virtual CellTextFormatter Copy() => new CellTextFormatter()
    {
      FormatString = this.FormatString,
      FormatType = this.FormatType,
      ApplyToCellText = this.ApplyToCellText
    };

    public virtual string Format(string s)
    {
      switch (this.FormatType)
      {
        case CellFormatType.General:
          return this.FormatAsGeneral(s);
        case CellFormatType.Number:
          return this.FormatAsNumber(s);
        case CellFormatType.DateTime:
          return this.FormatAsDateTime(s);
        default:
          return s;
      }
    }

    protected virtual string FormatAsGeneral(string s)
    {
      try
      {
        return this.FormatString == "{0}" ? s : string.Format(this.FormatString, (object) s);
      }
      catch
      {
        return s;
      }
    }

    protected virtual string FormatAsNumber(string s)
    {
      try
      {
        return Decimal.Parse(s).ToString(this.FormatString);
      }
      catch
      {
        return s;
      }
    }

    protected virtual string FormatAsDateTime(string s)
    {
      try
      {
        return DateTime.Parse(s).ToString(this.FormatString);
      }
      catch
      {
        return s;
      }
    }

    public static CellTextFormatter Default => new CellTextFormatter();

    object ICloneable.Clone() => (object) this.Copy();
  }
}
