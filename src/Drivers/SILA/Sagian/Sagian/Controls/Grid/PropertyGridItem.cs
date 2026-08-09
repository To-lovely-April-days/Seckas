
// Type: Sagian.Controls.Grid.PropertyGridItem




using System;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (PropertyGridItemConverter))]
  [Serializable]
  public class PropertyGridItem
  {
    private string _PropertyName = "";
    private bool _ReadOnly = false;
    private string _DisplayName = "";
    private Decimal _MinimumValue = 0M;
    private Decimal _MaximumValue = 100M;
    private bool _ObeyMinValue = false;
    private bool _ObeyMaxValue = false;
    private Decimal _Increment = 1.0M;
    private int _NumberOfDecimals = 4;
    private CellTextFormatter _Formatter = new CellTextFormatter();
    private CellChoiceList _ChoiceList = new CellChoiceList();
    private object _BackingObject = (object) null;

    public PropertyGridItem()
    {
    }

    public PropertyGridItem(string propertyName) => this.PropertyName = propertyName;

    public PropertyGridItem(string propertyName, string displayName)
    {
      this.PropertyName = propertyName;
      this.DisplayName = displayName;
    }

    public PropertyGridItem(string propertyName, string displayName, bool readOnly)
    {
      this.PropertyName = propertyName;
      this.DisplayName = displayName;
      this.ReadOnly = readOnly;
    }

    public PropertyGridItem(
      string propertyName,
      string displayName,
      bool readOnly,
      object backingObject)
    {
      this.PropertyName = propertyName;
      this.DisplayName = displayName;
      this.ReadOnly = readOnly;
      this.BackingObject = backingObject;
    }

    internal object GetBackingObject(PropertyGridDataManager manager) => this.BackingObject != null ? this.BackingObject : manager.BackingObject;

    public event EventHandler Changed;

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    public override string ToString() => this.PropertyName;

    [RefreshProperties(RefreshProperties.All)]
    public string PropertyName
    {
      get => this._PropertyName;
      set
      {
        if (!(this._PropertyName != value))
          return;
        this._PropertyName = value;
        if (this._DisplayName == string.Empty)
          this._DisplayName = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DefaultValue(false)]
    public bool ReadOnly
    {
      get => this._ReadOnly;
      set
      {
        if (this._ReadOnly == value)
          return;
        this._ReadOnly = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public string DisplayName
    {
      get => this._DisplayName;
      set
      {
        if (!(this._DisplayName != value))
          return;
        this._DisplayName = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    public Decimal MinimumValue
    {
      get => this._MinimumValue;
      set
      {
        if (!(this._MinimumValue != value))
          return;
        this._MinimumValue = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    protected bool ShouldSerializeMinimumValue() => this.MinimumValue != 0M;

    public Decimal MaximumValue
    {
      get => this._MaximumValue;
      set
      {
        if (!(this._MaximumValue != value))
          return;
        this._MaximumValue = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    protected bool ShouldSerializeMaximumValue() => this.MaximumValue != 100M;

    [DefaultValue(false)]
    [Description("Determines whether or not the MinimumValue property is obeyed.  If false, there will be no minimum value.")]
    public bool ObeyMinValue
    {
      get => this._ObeyMinValue;
      set => this._ObeyMinValue = value;
    }

    [Description("Determines whether or not the MaximumValue property is obeyed.  If false, there will be no maximum value.")]
    [DefaultValue(false)]
    public bool ObeyMaxValue
    {
      get => this._ObeyMaxValue;
      set => this._ObeyMaxValue = value;
    }

    public Decimal Increment
    {
      get => this._Increment;
      set
      {
        if (!(this._Increment != value))
          return;
        this._Increment = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    protected bool ShouldSerializeIncrement() => this.Increment != 1.0M;

    [DefaultValue(4)]
    [Description("If the type is a fixed point or floating point number, then this specifies how many\r\n      decimal places the number will be rounded and displayed to.")]
    public int NumberOfDecimals
    {
      get => this._NumberOfDecimals;
      set
      {
        if (this._NumberOfDecimals == value)
          return;
        this._NumberOfDecimals = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellTextFormatter Formatter
    {
      get => this._Formatter;
      set
      {
        this._Formatter = value;
        this.OnChanged(EventArgs.Empty);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellChoiceList ChoiceList
    {
      get => this._ChoiceList;
      set => this._ChoiceList = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object BackingObject
    {
      get => this._BackingObject;
      set
      {
        this._BackingObject = value;
        this.OnChanged(EventArgs.Empty);
      }
    }
  }
}
