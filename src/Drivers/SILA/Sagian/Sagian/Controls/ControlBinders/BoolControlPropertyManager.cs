
// Type: Sagian.Controls.ControlBinders.BoolControlPropertyManager




using Sagian.TestingFramework;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class BoolControlPropertyManager : PropertyManager
  {
    private object TrueMeans;

    public BoolControlPropertyManager(
      object dataObject,
      string propertyName,
      object control,
      string boolControlProperty,
      string controlEvent,
      object trueMeans,
      string controlName,
      ControlBinder controlBinder)
      : base(dataObject, propertyName, control, boolControlProperty, controlEvent, controlName, true, controlBinder)
    {
      this.TrueMeans = trueMeans;
    }

    protected override object MassageValueFromControl(object fromControl) => this.TrueMeans;

    protected override bool ShouldUpdateDataObject(object valueFromControl) => (bool) valueFromControl;

    protected override object MassageValueFromDataObject(object fromDataObject) => (object) object.Equals(this.TrueMeans, fromDataObject);
  }
}
