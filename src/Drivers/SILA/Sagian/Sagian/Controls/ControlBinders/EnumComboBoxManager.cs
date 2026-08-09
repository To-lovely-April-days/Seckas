
// Type: Sagian.Controls.ControlBinders.EnumComboBoxManager




using Sagian.Reflection;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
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
        throw new Exception(string.Format("Unable to manage combo box \"{0}\";  it must be a drop down list.", (object) comboBox.Name));
      this.GetEnumValues = getEnumValues;
      this.GetDropDownValues = (Delegate) new GetIListHandler(this.GetDropDownLabels);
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
