
// Type: Sagian.Controls.ControlBinders.ComboBoxManager




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class ComboBoxManager : ControlManager
  {
    protected PropertyInfo Property;
    protected Delegate GetDropDownValues;
    protected ComboBox ComboBox;
    protected CancelEventHandler TextChanging;

    public ComboBoxManager(
      object dataObject,
      string propertyName,
      Type propertyType,
      Delegate getDropDownValues,
      ComboBox comboBox,
      ControlBinder ControlBinder,
      CancelEventHandler textChanging)
      : base(dataObject, ControlBinder)
    {
      this.ComboBox = comboBox.DropDownStyle != ComboBoxStyle.Simple ? comboBox : throw new Exception(string.Format("Unable to manage combo box \"{0}\";  the combo box style canot be simple.", (object) comboBox.Name));
      this.Property = ControlManager.GetAndVerifyProperty(dataObject, propertyName, propertyType, "combo box " + comboBox.Name);
      this.GetDropDownValues = getDropDownValues;
      this.TextChanging = textChanging;
      if (comboBox.DropDownStyle == ComboBoxStyle.DropDown)
      {
        comboBox.TextChanged += new EventHandler(this.ComboBoxTextChanged);
      }
      else
      {
        if (comboBox.DropDownStyle != ComboBoxStyle.DropDownList)
          return;
        comboBox.SelectedIndexChanged += new EventHandler(this.ComboBoxTextChanged);
      }
    }

    public override void Unhook()
    {
      if (this.ComboBox.DropDownStyle == ComboBoxStyle.DropDown)
      {
        this.ComboBox.TextChanged -= new EventHandler(this.ComboBoxTextChanged);
      }
      else
      {
        if (this.ComboBox.DropDownStyle != ComboBoxStyle.DropDownList)
          return;
        this.ComboBox.SelectedIndexChanged -= new EventHandler(this.ComboBoxTextChanged);
      }
    }

    protected virtual string MassageValueFromDataObject(object fromDataObject) => (string) fromDataObject;

    protected virtual object MassageValueFromControl(string fromControl) => (object) fromControl;

    private string GetCurrentObjectValue() => this.MassageValueFromDataObject(this.Property.GetValue(this.DataObject, (object[]) null));

    protected static void LoadCombo(ComboBox cb, StringCollection list, string currentValue)
    {
      for (int index = 0; index < list.Count; ++index)
      {
        if (cb.Items.Count <= index)
          cb.Items.Add((object) list[index]);
        else if ((string) cb.Items[index] != list[index])
          cb.Items[index] = (object) list[index];
      }
      while (cb.Items.Count > list.Count)
        cb.Items.RemoveAt(cb.Items.Count - 1);
      cb.Text = currentValue;
      if (!(cb.Text != currentValue))
        return;
      cb.SelectedItem = (object) null;
    }

    protected override void UpdateControl()
    {
      string currentObjectValue = this.GetCurrentObjectValue();
      ComboBoxManager.LoadCombo(this.ComboBox, ComboBoxManager.ListToStringCollection((IList) this.GetDropDownValues.DynamicInvoke()), currentObjectValue);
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
