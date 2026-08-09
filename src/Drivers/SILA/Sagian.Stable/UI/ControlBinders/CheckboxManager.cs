// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.CheckboxManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System.Windows.Forms;

namespace Sagian.Stable.UI.ControlBinders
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

    protected override object MassageValueFromControl(object fromControl) => this.CheckedIsTrue ? fromControl : (object) !(bool) fromControl;

    protected override object MassageValueFromDataObject(object fromDataObject) => this.CheckedIsTrue ? fromDataObject : (object) !(bool) fromDataObject;
  }
}
