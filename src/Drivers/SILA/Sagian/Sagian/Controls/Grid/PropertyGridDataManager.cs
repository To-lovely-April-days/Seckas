
// Type: Sagian.Controls.Grid.PropertyGridDataManager




using System;
using System.ComponentModel;
using System.Drawing;

namespace Sagian.Controls.Grid
{
  public class PropertyGridDataManager : GridDataManagerBase
  {
    private object _BackingObject;
    private PropertyGridItemCollection _VisibleProperties;

    public PropertyGridDataManager()
      : this((IContainer) null)
    {
    }

    public PropertyGridDataManager(IContainer container)
      : base(container)
    {
      this._VisibleProperties = new PropertyGridItemCollection(this);
    }

    public object BackingObject
    {
      get => this._BackingObject;
      set
      {
        if (this._BackingObject == value)
          return;
        this._BackingObject = value;
        this.DoUpdates();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PropertyGridItemCollection VisibleProperties => this._VisibleProperties;

    protected internal virtual void PropertyCollectionChanged() => this.DoUpdates();

    protected override void OnCellTextChanged(Cell cell, string oldValue)
    {
      base.OnCellTextChanged(cell, oldValue);
      this.Owner.Core.AutoSizeAllColumns();
      if (this.Updating || cell.Column != 1)
        return;
      PropertyGridItem visibleProperty = this.VisibleProperties[cell.Row];
      object backingObject = visibleProperty.GetBackingObject(this);
      GridDataManagerBase.SetPropertyOrField(backingObject, visibleProperty.PropertyName, Convert.ChangeType((object) cell.Text, GridDataManagerBase.GetTypeOf(backingObject, visibleProperty.PropertyName)));
      this.DoUpdates();
    }

    protected override void UpdateGridState()
    {
      this.Owner.EndInPlaceEdit(true);
      this.Owner.Core.ColumnTemplates[0] = new CellTemplate();
      this.Owner.Core.ColumnTemplates[0].Renderer = (CellRenderer) StaticCellRenderer.Default;
      this.Owner.Core.ColumnTemplates[0].Format.ReadOnly = true;
      this.Owner.Core.ColumnTemplates[0].Format.Background = new CellBackground(SystemColors.Control);
      this.Owner.Core.ColumnTemplates[0].Format.Font = this.Owner.Font;
      this.Owner.Core.ColumnTemplates[0].Format.Border = new CellBorder(CellBorderInfo.None, CellBorderInfo.Default, CellBorderInfo.None, CellBorderInfo.Default);
      this.Owner.Core.ColumnTemplates[1] = new CellTemplate();
      this.Owner.Core.ColumnTemplates[1].Renderer = (CellRenderer) CellTextBoxRenderer.Default;
      this.Owner.Core.ColumnTemplates[1].Format.ReadOnly = false;
      this.Owner.Core.ColumnTemplates[1].Format.WrapText = false;
      this.Owner.Core.ColumnTemplates[1].Format.Background = new CellBackground(SystemColors.Window);
      this.Owner.Core.ColumnTemplates[1].Format.HorizontalAlignment = CellHorizontalAlignment.Left;
      this.Owner.Core.ColumnTemplates[1].Format.Appearance = CellAppearance.Sunken;
      this.Owner.Core.ColumnTemplates[1].Format.Border = new CellBorder(CellBorderInfo.None, CellBorderInfo.None, CellBorderInfo.None, CellBorderInfo.None);
      this.Owner.Core.ColumnTemplates[1].Format.Font = this.Owner.Font;
      this.Owner.Core.HasColumnHeader = false;
      this.Owner.Core.HasRowHeader = false;
      this.Owner.Core.ColumnCount = 2;
      this.Owner.Core.RowCount = this.VisibleProperties.Count;
      for (int index = 0; index < this.VisibleProperties.Count; ++index)
        this.SerializePropertyToGrid(this.VisibleProperties[index], index);
      this.Owner.Core.AutoSizeAllColumns();
    }

    protected void SerializePropertyToGrid(PropertyGridItem item, int rowIndex)
    {
      this.Owner.Cells[rowIndex, 0].Text = item.DisplayName;
      if (this.DesignMode)
        return;
      object backingObject = item.GetBackingObject(this);
      if (backingObject == null)
        return;
      Decimal minimumValue = item.MinimumValue;
      Decimal maximumValue = item.MaximumValue;
      PropertyGridDataManager.PropertyType type;
      bool canEdit;
      string str = this.ConvertToString(GridDataManagerBase.GetPropertyOrField(backingObject, item.PropertyName), out type, out canEdit, ref minimumValue, ref maximumValue);
      this.Owner.Cells[rowIndex, 1].TextFormatter = item.Formatter;
      this.Owner.Cells[rowIndex, 1].Text = str;
      if (!GridDataManagerBase.CanSetPropertyOrField(backingObject, item.PropertyName))
        canEdit = false;
      this.Owner.Cells[rowIndex, 1].ReadOnly = item.ReadOnly || !canEdit;
      this.Owner.Cells[rowIndex, 1].Validator = this.GetValidatorForProperty(item, type);
      if (this.Owner.Cells[rowIndex, 1].ReadOnly)
        this.Owner.Cells[rowIndex, 1].Background = new CellBackground(SystemColors.Control);
      else
        this.Owner.Cells[rowIndex, 1].Background = new CellBackground(SystemColors.Window);
      if (this.Owner.Cells[rowIndex, 1].Validator is IBoundedNumericValue)
      {
        ((IBoundedNumericValue) this.Owner.Cells[rowIndex, 1].Validator).MinimumValue = minimumValue;
        ((IBoundedNumericValue) this.Owner.Cells[rowIndex, 1].Validator).MaximumValue = maximumValue;
      }
      if (type == PropertyGridDataManager.PropertyType.Boolean && item.ChoiceList.Count == 0)
      {
        item.ChoiceList.Add("True");
        item.ChoiceList.Add("False");
      }
      if (item.ChoiceList.Count > 0 && canEdit)
      {
        this.Owner.Cells[rowIndex, 1].Renderer = (CellRenderer) new CellComboBoxRenderer(item.ChoiceList, true, true, CellButtonStyle.System);
      }
      else
      {
        switch (type)
        {
          case PropertyGridDataManager.PropertyType.Integer:
            this.Owner.Cells[rowIndex, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.System, 0, item.Increment, minimumValue, maximumValue);
            break;
          case PropertyGridDataManager.PropertyType.Double:
            this.Owner.Cells[rowIndex, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.System, item.NumberOfDecimals, item.Increment, minimumValue, maximumValue);
            break;
          case PropertyGridDataManager.PropertyType.Decimal:
            this.Owner.Cells[rowIndex, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.System, item.NumberOfDecimals, item.Increment, minimumValue, maximumValue);
            break;
        }
      }
    }

    protected virtual CellValidator GetValidatorForProperty(
      PropertyGridItem item,
      PropertyGridDataManager.PropertyType type)
    {
      switch (type)
      {
        case PropertyGridDataManager.PropertyType.Integer:
          return (CellValidator) new PropertyGridDataManager.IntegerPropertyValidator(item.DisplayName);
        case PropertyGridDataManager.PropertyType.Double:
          return (CellValidator) new PropertyGridDataManager.DoublePropertyValidator(item.DisplayName);
        case PropertyGridDataManager.PropertyType.Decimal:
          return (CellValidator) new PropertyGridDataManager.DecimalPropertyValidator(item.DisplayName);
        case PropertyGridDataManager.PropertyType.DateTime:
          return (CellValidator) new PropertyGridDataManager.DateTimePropertyValidator(item.DisplayName);
        case PropertyGridDataManager.PropertyType.String:
          return (CellValidator) DefaultCellValidator.Value;
        case PropertyGridDataManager.PropertyType.Boolean:
          return (CellValidator) new PropertyGridDataManager.BooleanPropertyValidator(item.DisplayName);
        default:
          return (CellValidator) DefaultCellValidator.Value;
      }
    }

    protected string ConvertToString(
      object value,
      out PropertyGridDataManager.PropertyType type,
      out bool canEdit,
      ref Decimal minValue,
      ref Decimal maxValue)
    {
      type = PropertyGridDataManager.PropertyType.String;
      canEdit = false;
      switch (value)
      {
        case float _:
        case double _:
          type = PropertyGridDataManager.PropertyType.Double;
          canEdit = true;
          return value.ToString();
        case string _:
          type = PropertyGridDataManager.PropertyType.String;
          canEdit = true;
          return value.ToString();
        case int _:
          type = PropertyGridDataManager.PropertyType.Integer;
          canEdit = true;
          maxValue = Math.Min(2147483647M, maxValue);
          minValue = Math.Max(-2147483648M, minValue);
          return value.ToString();
        case short _:
          type = PropertyGridDataManager.PropertyType.Integer;
          canEdit = true;
          maxValue = Math.Min(32767M, maxValue);
          minValue = Math.Max(-32768M, minValue);
          return value.ToString();
        case byte _:
          type = PropertyGridDataManager.PropertyType.Integer;
          canEdit = true;
          maxValue = Math.Min(255M, maxValue);
          minValue = Math.Max(0M, minValue);
          return value.ToString();
        case DateTime _:
          type = PropertyGridDataManager.PropertyType.DateTime;
          canEdit = true;
          return value.ToString();
        case bool _:
          type = PropertyGridDataManager.PropertyType.Boolean;
          canEdit = true;
          return value.ToString();
        case null:
          return "";
        default:
          return value.ToString();
      }
    }

    protected enum PropertyType
    {
      Integer,
      Double,
      Decimal,
      DateTime,
      String,
      Boolean,
    }

    private class IntegerPropertyValidator : IntegerCellValidator
    {
      private string _DisplayString;

      public IntegerPropertyValidator(string displayString) => this._DisplayString = displayString;

      public override string NotANumberString(string text) => string.Format("{0} must be an integer", (object) this._DisplayString);

      public override string OutOfRangeString(string text)
      {
        if (!this.HasMaximumValue)
          return string.Format("{0} must be at least {1}", (object) this._DisplayString, (object) this.MinimumValue);
        return !this.HasMinimumValue ? string.Format("{0} must be {1} or smaller", (object) this._DisplayString, (object) this.MaximumValue) : string.Format("{0} must be between {1} and {2}", (object) this._DisplayString, (object) this.MinimumValue, (object) this.MaximumValue);
      }
    }

    private class DoublePropertyValidator : DoubleCellValidator
    {
      private string _DisplayString;

      public DoublePropertyValidator(string displayString) => this._DisplayString = displayString;

      public override string NotANumberString(string text) => string.Format("{0} must be a number", (object) this._DisplayString);

      public override string OutOfRangeString(string text)
      {
        if (!this.HasMaximumValue)
          return string.Format("{0} must be at least {1}", (object) this._DisplayString, (object) this.MinimumValue);
        return !this.HasMinimumValue ? string.Format("{0} must be {1} or smaller", (object) this._DisplayString, (object) this.MaximumValue) : string.Format("{0} must be between {1} and {2}", (object) this._DisplayString, (object) this.MinimumValue, (object) this.MaximumValue);
      }
    }

    private class DecimalPropertyValidator : DecimalCellValidator
    {
      private string _DisplayString;

      public DecimalPropertyValidator(string displayString) => this._DisplayString = displayString;

      public override string NotANumberString(string text) => string.Format("{0} must be a number", (object) this._DisplayString);

      public override string OutOfRangeString(string text)
      {
        if (!this.HasMaximumValue)
          return string.Format("{0} must be at least {1}", (object) this._DisplayString, (object) this.MinimumValue);
        return !this.HasMinimumValue ? string.Format("{0} must be {1} or smaller", (object) this._DisplayString, (object) this.MaximumValue) : string.Format("{0} must be between {1} and {2}", (object) this._DisplayString, (object) this.MinimumValue, (object) this.MaximumValue);
      }
    }

    private class DateTimePropertyValidator : DateTimeCellValidator
    {
      private string _DisplayString;

      public DateTimePropertyValidator(string displayString) => this._DisplayString = displayString;

      public override string NotADateTimeString(string text) => string.Format("{0} must be a date/time", (object) this._DisplayString);

      public override string OutOfRangeString(string text)
      {
        if (!this.HasMaximumValue)
          return string.Format("{0} must be {1} or later", (object) this._DisplayString, (object) this.MinimumValue);
        return !this.HasMinimumValue ? string.Format("{0} must be {1} or earlier", (object) this._DisplayString, (object) this.MaximumValue) : string.Format("{0} must be between {1} and {2}", (object) this._DisplayString, (object) this.MinimumValue, (object) this.MaximumValue);
      }
    }

    private class BooleanPropertyValidator : CellValidator
    {
      private string _DisplayString;

      public BooleanPropertyValidator(string displayString) => this._DisplayString = displayString;

      public override bool IsValidText(Cell cell, string text, ref string error)
      {
        if (string.Compare(text, "True", true) == 0 || string.Compare(text, "False", true) == 0)
          return true;
        error = string.Format("{0} must have a True or False value", (object) this._DisplayString);
        return false;
      }
    }
  }
}
