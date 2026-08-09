// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.ComboBoxManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Stable.UI.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class ComboBoxManager : ControlManager
  {
    private PropertyInfo _Property;
    private Delegate _GetDropDownValues;
    private ComboBox _ComboBox;
    private CancelEventHandler _TextChanging;

    protected PropertyInfo Property
    {
      get => this._Property;
      set => this._Property = value;
    }

    protected Delegate GetDropDownValues
    {
      get => this._GetDropDownValues;
      set => this._GetDropDownValues = value;
    }

    protected ComboBox ComboBox
    {
      get => this._ComboBox;
      set => this._ComboBox = value;
    }

    protected CancelEventHandler TextChanging
    {
      get => this._TextChanging;
      set => this._TextChanging = value;
    }

    public ComboBoxManager(
      object dataObject,
      string propertyName,
      System.Type propertyType,
      Delegate getDropDownValues,
      ComboBox comboBox,
      ControlBinder controlBinder,
      CancelEventHandler textChanging)
      : base(dataObject, (ControlBindingHost) controlBinder)
    {
      this.ComboBox = comboBox.DropDownStyle != ComboBoxStyle.Simple ? comboBox : throw new ArgumentException(string.Format("Unable to manage combo box \"{0}\";  the combo box style cannot be simple.", (object) comboBox.Name));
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
      if (this.ComboBox == null)
        return;
      if (this.ComboBox.DropDownStyle == ComboBoxStyle.DropDown)
        this.ComboBox.TextChanged -= new EventHandler(this.ComboBoxTextChanged);
      else if (this.ComboBox.DropDownStyle == ComboBoxStyle.DropDownList)
        this.ComboBox.SelectedIndexChanged -= new EventHandler(this.ComboBoxTextChanged);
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
      if (cb.Text != currentValue)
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
      this.Host.UpdateControls();
    }
  }
}
