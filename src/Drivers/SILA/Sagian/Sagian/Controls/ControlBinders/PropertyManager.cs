
// Type: Sagian.Controls.ControlBinders.PropertyManager




using Sagian.TestingFramework;
using System;
using System.Reflection;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class PropertyManager : ControlManager
  {
    private PropertyInfo PropertyOnDataObject;
    private PropertyInfo PropertyOnControl;
    private System.Reflection.EventInfo ChangeEvent;
    private object Control;
    private bool CompareValueBeforeSetting;

    public PropertyManager(
      object dataObject,
      string dataObjectPropertyName,
      object control,
      string controlPropertyName,
      string controlChangeEvent,
      string managedItemName,
      bool compareValueBeforeSetting,
      ControlBinder ControlBinder)
      : base(dataObject, ControlBinder)
    {
      this.Control = control;
      this.PropertyOnDataObject = ControlManager.GetAndVerifyProperty(dataObject, dataObjectPropertyName, (Type) null, managedItemName);
      this.PropertyOnControl = ControlManager.GetAndVerifyProperty(control, controlPropertyName, (Type) null, managedItemName);
      this.CompareValueBeforeSetting = compareValueBeforeSetting;
      if (controlChangeEvent == null || !(controlChangeEvent != ""))
        return;
      this.ChangeEvent = ControlManager.GetAndVerifyEvent(control, controlChangeEvent, typeof (EventHandler), managedItemName);
      this.ChangeEvent.AddEventHandler(control, (Delegate) new EventHandler(this.ControlChanged));
    }

    public PropertyManager(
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

    public override void Unhook()
    {
      if (this.ChangeEvent == null)
        return;
      this.ChangeEvent.RemoveEventHandler(this.Control, (Delegate) new EventHandler(this.ControlChanged));
    }

    private void ControlChanged(object sender, EventArgs e)
    {
      if (this.LoadingControl)
        return;
      object obj = this.PropertyOnControl.GetValue(this.Control, (object[]) null);
      if (!this.ShouldUpdateDataObject(obj))
        return;
      this.PropertyOnDataObject.SetValue(this.DataObject, Convert.ChangeType(this.MassageValueFromControl(obj), this.PropertyOnDataObject.PropertyType), (object[]) null);
      this.ControlMan.UpdateControls();
    }

    protected virtual object MassageValueFromDataObject(object fromDataObject) => fromDataObject;

    protected virtual object MassageValueFromControl(object fromControl) => fromControl;

    protected virtual bool ShouldUpdateControl(object valueFromObject) => true;

    protected virtual bool ShouldUpdateDataObject(object valueFromControl) => true;

    protected override void UpdateControl()
    {
      object obj = this.PropertyOnDataObject.GetValue(this.DataObject, (object[]) null);
      if (!this.ShouldUpdateControl(obj))
        return;
      object objA = this.MassageValueFromDataObject(obj);
      if (this.CompareValueBeforeSetting && object.Equals(objA, this.PropertyOnControl.GetValue(this.Control, (object[]) null)))
        return;
      this.PropertyOnControl.SetValue(this.Control, Convert.ChangeType(objA, this.PropertyOnControl.PropertyType), (object[]) null);
    }
  }
}
