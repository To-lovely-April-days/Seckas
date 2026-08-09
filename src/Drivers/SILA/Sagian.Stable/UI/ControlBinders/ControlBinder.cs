// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.ControlBinder
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Stable.UI.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class ControlBinder : ControlBindingHost
  {
    private List<ControlManager> Managers = new List<ControlManager>();
    private bool _UpdatingControls;

    public bool UpdatingControls
    {
      get => this._UpdatingControls;
      set => this._UpdatingControls = value;
    }

    public event EventHandler BeforeUpdateControls;

    public event EventHandler AfterUpdateControls;

    public override void UpdateControls()
    {
      if (this.UpdatingControls)
        return;
      this.UpdatingControls = true;
      try
      {
        if (this.BeforeUpdateControls != null)
          this.BeforeUpdateControls((object) this, EventArgs.Empty);
        foreach (ControlManager manager in this.Managers)
          manager.LoadControl();
        if (this.AfterUpdateControls != null)
          this.AfterUpdateControls((object) this, EventArgs.Empty);
      }
      finally
      {
        this.UpdatingControls = false;
      }
    }

    public override void AddManager(ControlManager manager) => this.Managers.Add(manager);

    public void RemoveManager(ControlManager manager, bool ignoreIfNotPresent)
    {
      if (this.Managers.Contains(manager))
      {
        manager.Unhook();
        this.Managers.Remove(manager);
      }
      else if (!ignoreIfNotPresent)
        throw new ArgumentException("The given manager was not found.", nameof (manager));
    }

    public void ManageCheckbox(
      object dataObject,
      string propertyName,
      CheckBox checkBox,
      bool checkedIsTrue)
    {
      CheckboxManager checkboxManager = new CheckboxManager(dataObject, propertyName, checkBox, checkedIsTrue, this);
    }

    public void ManageTriStateCheckbox(object dataObject, string propertyName, CheckBox checkBox)
    {
      PropertyManager propertyManager = new PropertyManager(dataObject, propertyName, (object) checkBox, "CheckState", "Click", checkBox.Name, true, this);
    }

    public void ManageRadioButtons(
      object dataObject,
      string propertyName,
      RadioButton trueRadioButton,
      RadioButton falseRadioButton)
    {
      BoolControlPropertyManager controlPropertyManager1 = new BoolControlPropertyManager(dataObject, propertyName, (object) trueRadioButton, "Checked", "CheckedChanged", (object) true, trueRadioButton.Name, this);
      BoolControlPropertyManager controlPropertyManager2 = new BoolControlPropertyManager(dataObject, propertyName, (object) falseRadioButton, "Checked", "CheckedChanged", (object) false, falseRadioButton.Name, this);
    }

    public void ManageEnumRadioButtons<TEnum>(
      object dataObject,
      string propertyName,
      Dictionary<RadioButton, TEnum> radioToEnumMappings)
    {
      EnumRadioButtonManager<TEnum> radioButtonManager = new EnumRadioButtonManager<TEnum>(dataObject, propertyName, radioToEnumMappings, this);
    }

    public void ManageRadioButton(
      object dataObject,
      string propertyName,
      RadioButton radioButton,
      Enum checkedValue)
    {
      BoolControlPropertyManager controlPropertyManager = new BoolControlPropertyManager(dataObject, propertyName, (object) radioButton, "Checked", "CheckedChanged", (object) checkedValue, radioButton.Name, this);
    }

    public void ManageEnabled(object dataObject, string propertyName, Control control) => this.ManageControlProperty(dataObject, propertyName, control, "Enabled", "", false);

    public void ManageVisible(object dataObject, string propertyName, Control control) => this.ManageControlProperty(dataObject, propertyName, control, "Visible", "", false);

    public void ManageControlProperty(
      object dataObject,
      string propertyName,
      Control control,
      string controlProperty,
      string controlChangeEvent)
    {
      this.ManageObjectProperty(dataObject, propertyName, (object) control, controlProperty, controlChangeEvent, control.Name);
    }

    public void ManageControlProperty(
      object dataObject,
      string propertyName,
      Control control,
      string controlProperty,
      string controlChangeEvent,
      bool compareValueBeforeSetting)
    {
      this.ManageObjectProperty(dataObject, propertyName, (object) control, controlProperty, controlChangeEvent, control.Name, compareValueBeforeSetting);
    }

    public void ManageObjectProperty(
      object dataObject,
      string propertyName,
      object control,
      string controlProperty,
      string controlChangeEvent,
      string managedItemName)
    {
      PropertyManager propertyManager = new PropertyManager(dataObject, propertyName, control, controlProperty, controlChangeEvent, managedItemName, this);
    }

    public void ManageObjectProperty(
      object dataObject,
      string propertyName,
      object control,
      string controlProperty,
      string controlChangeEvent,
      string managedItemName,
      bool compareValueBeforeSetting)
    {
      PropertyManager propertyManager = new PropertyManager(dataObject, propertyName, control, controlProperty, controlChangeEvent, managedItemName, compareValueBeforeSetting, this);
    }

    public void ManageEnumComboBox(
      object dataObject,
      string propertyName,
      Delegate getEnumValues,
      ComboBox comboBox)
    {
      this.ManageEnumComboBox(dataObject, propertyName, getEnumValues, comboBox, (CancelEventHandler) null);
    }

    public void ManageEnumComboBox(
      object dataObject,
      string propertyName,
      Delegate getEnumValues,
      ComboBox comboBox,
      CancelEventHandler onChanging)
    {
      EnumComboBoxManager enumComboBoxManager = new EnumComboBoxManager(dataObject, propertyName, getEnumValues, comboBox, this, onChanging);
    }

    public void ManageComboBox(
      object dataObject,
      string propertyName,
      Delegate getDropDownValues,
      ComboBox comboBox)
    {
      ComboBoxManager comboBoxManager = new ComboBoxManager(dataObject, propertyName, typeof (string), getDropDownValues, comboBox, this, (CancelEventHandler) null);
    }

    public void ManageComboBox(
      object dataObject,
      string propertyName,
      Delegate getDropDownValues,
      ComboBox comboBox,
      CancelEventHandler textChanging)
    {
      ComboBoxManager comboBoxManager = new ComboBoxManager(dataObject, propertyName, typeof (string), getDropDownValues, comboBox, this, textChanging);
    }

    public void ManageNumericUpDown(object dataObject, string propertyName, NumericUpDown nud)
    {
      PropertyManager propertyManager = new PropertyManager(dataObject, propertyName, (object) nud, "Value", "ValueChanged", nud.Name, this);
    }

    public void ManageTextBox(object dataObject, string propertyName, TextBox txt)
    {
      PropertyManager propertyManager = new PropertyManager(dataObject, propertyName, (object) txt, "Text", "TextChanged", txt.Name, this);
    }

    public void ManageDateTimePicker(object dataObject, string propertyName, DateTimePicker picker)
    {
      PropertyManager propertyManager = new PropertyManager(dataObject, propertyName, (object) picker, "Value", "ValueChanged", picker.Name, this);
    }

    public void ManageIndexedCheckbox(
      GetIndexedBoolHandler getIndexedBool,
      SetIndexedBoolHandler setIndexedBool,
      CheckBox checkBox,
      int index,
      bool checkedIsTrue)
    {
      IndexedCheckboxManager indexedCheckboxManager = new IndexedCheckboxManager(getIndexedBool, setIndexedBool, checkBox, index, checkedIsTrue, this);
    }

    public void RemoveAllManagement()
    {
      foreach (ControlManager manager in this.Managers)
        manager.Unhook();
      this.Managers.Clear();
    }
  }
}
