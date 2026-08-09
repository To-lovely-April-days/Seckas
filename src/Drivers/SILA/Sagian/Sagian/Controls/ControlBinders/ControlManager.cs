
// Type: Sagian.Controls.ControlBinders.ControlManager




using System;
using System.Reflection;

namespace Sagian.Controls.ControlBinders
{
  public abstract class ControlManager
  {
    protected ControlBinder ControlMan;
    protected object DataObject;
    private bool _LoadingControl;

    public bool LoadingControl => this._LoadingControl;

    protected ControlManager(object dataObject, ControlBinder controlBinder)
    {
      this.ControlMan = controlBinder;
      this.DataObject = dataObject;
      controlBinder.AddManager(this);
    }

    public void LoadControl()
    {
      this._LoadingControl = true;
      try
      {
        this.UpdateControl();
      }
      finally
      {
        this._LoadingControl = false;
      }
    }

    protected abstract void UpdateControl();

    public abstract void Unhook();

    public static PropertyInfo GetAndVerifyProperty(
      object dataObject,
      string propertyName,
      Type expectedType,
      string managedItem)
    {
      PropertyInfo property = dataObject.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      if (property == null)
        throw new Exception(string.Format("Unable to manage {0};  property \"{1}\" not found on the object of type {2}.", (object) managedItem, (object) propertyName, (object) dataObject.GetType().FullName));
      if (expectedType != null && !expectedType.IsAssignableFrom(property.PropertyType))
        throw new Exception(string.Format("Unable to manage {0};  property \"{1}\" is not a {2} on the object of type {3}.", (object) managedItem, (object) propertyName, (object) expectedType.Name, (object) dataObject.GetType().FullName));
      return property;
    }

    public static System.Reflection.EventInfo GetAndVerifyEvent(
      object dataObject,
      string eventName,
      Type expectedDelegateType,
      string managedItem)
    {
      System.Reflection.EventInfo andVerifyEvent = dataObject.GetType().GetEvent(eventName);
      if (andVerifyEvent == null)
        throw new Exception(string.Format("Unable to manage {0};  event \"{1}\" not found on the object of type {2}.", (object) managedItem, (object) eventName, (object) dataObject.GetType().FullName));
      if (expectedDelegateType != null && !expectedDelegateType.IsAssignableFrom(andVerifyEvent.EventHandlerType))
        throw new Exception(string.Format("Unable to manage {0};  event \"{1}\" is not a {2} on the object of type {3}.", (object) managedItem, (object) eventName, (object) expectedDelegateType.Name, (object) dataObject.GetType().FullName));
      return andVerifyEvent;
    }
  }
}
