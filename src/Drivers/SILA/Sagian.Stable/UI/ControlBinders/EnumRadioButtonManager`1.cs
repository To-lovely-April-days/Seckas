// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.EnumRadioButtonManager`1
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Stable.UI.ControlBinders
{
  public class EnumRadioButtonManager<TEnum> : ControlManager
  {
    private Dictionary<RadioButton, TEnum> RadioToEnumMappings;
    private PropertyInfo Property;

    public EnumRadioButtonManager(
      object dataObject,
      string propertyName,
      Dictionary<RadioButton, TEnum> radioToEnumMappings,
      ControlBinder binder)
      : base(dataObject, (ControlBindingHost) binder)
    {
      this.Property = ControlManager.GetAndVerifyProperty(dataObject, propertyName, typeof (TEnum), "Radio Buttons for " + propertyName);
      this.RadioToEnumMappings = radioToEnumMappings;
      this.Hook();
    }

    protected override void UpdateControl()
    {
      TEnum @enum = (TEnum) this.Property.GetValue(this.DataObject, (object[]) null);
      foreach (RadioButton key in this.RadioToEnumMappings.Keys)
        key.Checked = @enum.Equals((object) this.RadioToEnumMappings[key]);
    }

    private void RadioCheckedChanged(object sender, EventArgs e)
    {
      if (this.LoadingControl)
        return;
      foreach (RadioButton key in this.RadioToEnumMappings.Keys)
      {
        if (key.Checked)
          this.Property.SetValue(this.DataObject, (object) this.RadioToEnumMappings[key], (object[]) null);
      }
      this.Host.UpdateControls();
    }

    protected void Hook()
    {
      foreach (RadioButton key in this.RadioToEnumMappings.Keys)
        this.Hook(key);
    }

    protected void Hook(RadioButton rbtn) => rbtn.CheckedChanged += new EventHandler(this.RadioCheckedChanged);

    public override void Unhook()
    {
      foreach (RadioButton key in this.RadioToEnumMappings.Keys)
        this.Unhook(key);
    }

    protected void Unhook(RadioButton rbtn) => rbtn.CheckedChanged -= new EventHandler(this.RadioCheckedChanged);
  }
}
