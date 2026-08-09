
// Type: Sagian.Controls.ControlBinders.NumericTextPropertyManager




using Sagian.Serialization;
using Sagian.TestingFramework;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Kathleen Repine")]
  public class NumericTextPropertyManager : PropertyManager
  {
    private string UserString = (string) null;

    public NumericTextPropertyManager(
      object dataObject,
      string dataObjectPropertyName,
      object control,
      string controlPropertyName,
      string controlChangeEvent,
      string managedItemName,
      bool compareValueBeforeSetting,
      ControlBinder ControlBinder)
      : base(dataObject, dataObjectPropertyName, control, controlPropertyName, controlChangeEvent, managedItemName, compareValueBeforeSetting, ControlBinder)
    {
    }

    public NumericTextPropertyManager(
      object dataObject,
      string dataObjectPropertyName,
      object control,
      string controlPropertyName,
      string controlChangeEvent,
      string managedItemName,
      ControlBinder ControlBinder)
      : this(dataObject, dataObjectPropertyName, control, controlPropertyName, controlChangeEvent, managedItemName, true, ControlBinder)
    {
    }

    protected override object MassageValueFromControl(object fromControl)
    {
      if (!(fromControl is string))
        return base.MassageValueFromControl(fromControl);
      this.UserString = (string) fromControl;
      return (object) NumberUtils.CurrentToInvariant(this.UserString);
    }

    protected override object MassageValueFromDataObject(object fromDataObject) => fromDataObject is string ? (object) NumberUtils.InvariantToCurrent((string) fromDataObject, this.UserString) : base.MassageValueFromDataObject(fromDataObject);
  }
}
