
// Type: Sagian.Controls.ControlBinders.PowerComboBoxManager




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Nate Terpstra")]
  public class PowerComboBoxManager : ControlManager
  {
    protected PropertyInfo Property;
    protected Delegate GetDropDownValues;
    protected PowerComboBox ComboBox;
    protected CancelEventHandler TextChanging;

    public PowerComboBoxManager(
      object dataObject,
      string propertyName,
      Type propertyType,
      Delegate getDropDownValues,
      PowerComboBox comboBox,
      ControlBinder ControlBinder,
      CancelEventHandler textChanging)
      : base(dataObject, ControlBinder)
    {
      this.ComboBox = comboBox;
      this.Property = ControlManager.GetAndVerifyProperty(dataObject, propertyName, propertyType, "combo box " + comboBox.Name);
      this.GetDropDownValues = getDropDownValues;
      this.TextChanging = textChanging;
      comboBox.TextChanged += new EventHandler(this.ComboBoxTextChanged);
    }

    public override void Unhook() => this.ComboBox.TextChanged -= new EventHandler(this.ComboBoxTextChanged);

    protected virtual string MassageValueFromDataObject(object fromDataObject) => (string) fromDataObject;

    protected virtual object MassageValueFromControl(string fromControl) => (object) fromControl;

    private string GetCurrentObjectValue() => this.MassageValueFromDataObject(this.Property.GetValue(this.DataObject, (object[]) null));

    protected static void LoadCombo(PowerComboBox cb, StringCollection list, string currentValue)
    {
      cb.BeginUpdate();
      try
      {
        Hashtable hashtable = new Hashtable();
        foreach (ComboBoxItem comboBoxItem in (IEnumerable) cb.Items)
          hashtable[(object) comboBoxItem.Text] = (object) null;
        foreach (string str in list)
        {
          if (!hashtable.ContainsKey((object) str))
            cb.Items.Add(str);
          else
            hashtable.Remove((object) str);
        }
        foreach (string key in (IEnumerable) hashtable.Keys)
          cb.Items.Remove(key);
        cb.Text = currentValue;
      }
      finally
      {
        cb.EndUpdate();
      }
    }

    protected override void UpdateControl()
    {
      string currentObjectValue = this.GetCurrentObjectValue();
      PowerComboBoxManager.LoadCombo(this.ComboBox, PowerComboBoxManager.ListToStringCollection((IList) this.GetDropDownValues.DynamicInvoke()), currentObjectValue);
    }

    private static StringCollection ListToStringCollection(IList list)
    {
      StringCollection stringCollection = new StringCollection();
      foreach (string str in (IEnumerable) list)
        stringCollection.Add(str);
      return stringCollection;
    }

    private void ComboBoxTextChanged(object sender, EventArgs e)
    {
      if (this.LoadingControl)
        return;
      if (this.TextChanging != null)
      {
        CancelEventArgs e1 = new CancelEventArgs(false);
        this.TextChanging(sender, e1);
        if (e1.Cancel)
        {
          this.LoadControl();
          return;
        }
      }
      this.Property.SetValue(this.DataObject, this.MassageValueFromControl(this.ComboBox.Text), (object[]) null);
      this.ControlMan.UpdateControls();
    }
  }
}
