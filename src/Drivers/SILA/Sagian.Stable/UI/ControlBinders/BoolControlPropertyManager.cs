// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.BoolControlPropertyManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;

namespace Sagian.Stable.UI.ControlBinders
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
