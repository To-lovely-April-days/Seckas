
// Type: Sagian.Controls.ControlBinders.CheckboxManager




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class CheckboxManager : PropertyManager
  {
    private bool CheckedIsTrue;

    public CheckboxManager(
      object dataObject,
      string propertyName,
      CheckBox checkBox,
      bool checkedIsTrue,
      ControlBinder controlBinder)
      : base(dataObject, propertyName, (object) checkBox, "Checked", "Click", checkBox.Name, true, controlBinder)
    {
      this.CheckedIsTrue = checkedIsTrue;
    }

    protected override object MassageValueFromControl(object fromControl) => !this.CheckedIsTrue ? (object) !(bool) fromControl : fromControl;

    protected override object MassageValueFromDataObject(object fromDataObject) => !this.CheckedIsTrue ? (object) !(bool) fromDataObject : fromDataObject;
  }
}
