// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.ControlManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Reflection;

namespace Sagian.Stable.UI.ControlBinders
{
  public abstract class ControlManager
  {
    private ControlBindingHost _Host;
    private object _DataObject;
    private bool _LoadingControl;

    protected ControlBindingHost Host
    {
      get => this._Host;
      set => this._Host = value;
    }

    protected object DataObject
    {
      get => this._DataObject;
      set => this._DataObject = value;
    }

    public bool LoadingControl => this._LoadingControl;

    protected ControlManager(object dataObject, ControlBindingHost host)
    {
      this.Host = host;
      this.DataObject = dataObject;
      host.AddManager(this);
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

    public static EventInfo GetAndVerifyEvent(
      object dataObject,
      string eventName,
      Type expectedDelegateType,
      string managedItem)
    {
      EventInfo andVerifyEvent = dataObject.GetType().GetEvent(eventName);
      if (andVerifyEvent == null)
        throw new Exception(string.Format("Unable to manage {0};  event \"{1}\" not found on the object of type {2}.", (object) managedItem, (object) eventName, (object) dataObject.GetType().FullName));
      if (expectedDelegateType != null && !expectedDelegateType.IsAssignableFrom(andVerifyEvent.EventHandlerType))
        throw new Exception(string.Format("Unable to manage {0};  event \"{1}\" is not a {2} on the object of type {3}.", (object) managedItem, (object) eventName, (object) expectedDelegateType.Name, (object) dataObject.GetType().FullName));
      return andVerifyEvent;
    }
  }
}
