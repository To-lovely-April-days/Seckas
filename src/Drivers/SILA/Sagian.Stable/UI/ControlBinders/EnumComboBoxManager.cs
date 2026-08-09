// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.EnumComboBoxManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Stable.UI.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class EnumComboBoxManager : ComboBoxManager
  {
    private Delegate GetEnumValues;

    public EnumComboBoxManager(
      object dataObject,
      string propertyName,
      Delegate getEnumValues,
      ComboBox comboBox,
      ControlBinder controlBinder,
      CancelEventHandler textChanging)
      : base(dataObject, propertyName, typeof (Enum), (Delegate) null, comboBox, controlBinder, textChanging)
    {
      if (comboBox.DropDownStyle != ComboBoxStyle.DropDownList)
        throw new ArgumentException(string.Format("Unable to manage combo box \"{0}\";  it must be a drop down list.", (object) comboBox.Name));
      this.GetEnumValues = getEnumValues;
      this.GetDropDownValues = (Delegate) new GetListHandler<IList>(this.GetDropDownLabels);
    }

    private static StringCollection EnumListToLabels(IList listOfEnums)
    {
      StringCollection labels = new StringCollection();
      foreach (Enum listOfEnum in (IEnumerable) listOfEnums)
        labels.Add(EnumLabel.Get(listOfEnum));
      return labels;
    }

    private IList GetDropDownLabels() => (IList) EnumComboBoxManager.EnumListToLabels((IList) this.GetEnumValues.DynamicInvoke());

    protected override object MassageValueFromControl(string fromControl) => EnumLabel.LabelToEnum(this.Property.PropertyType, fromControl) ?? throw new Exception(string.Format("The current value of combo box {0} ({1}) is not one that maps to the associated enumeration!", (object) this.ComboBox.Name, (object) fromControl));

    protected override string MassageValueFromDataObject(object fromDataObject) => EnumLabel.Get((Enum) fromDataObject);
  }
}
