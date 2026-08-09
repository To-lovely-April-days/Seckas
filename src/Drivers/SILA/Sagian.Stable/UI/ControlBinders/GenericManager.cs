// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.GenericManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.UI.ControlBinders
{
  public class GenericManager : ControlManager
  {
    private Thunk UpdControl;
    private Thunk UpdObject;
    private OneArg<EventHandler> HookChangedEvent;
    private OneArg<EventHandler> UnhookChangedEvent;
    private EventHandler ChangedDelegate;

    public static void Manage(ControlBindingHost host, Thunk updateControl) => GenericManager.Manage(host, updateControl, (Thunk) null, (OneArg<EventHandler>) null, (OneArg<EventHandler>) null);

    public static void Manage(
      ControlBindingHost host,
      Thunk updateControl,
      Thunk updateObject,
      OneArg<EventHandler> hookChangedEvent,
      OneArg<EventHandler> unhookChangedEvent)
    {
      GenericManager genericManager = new GenericManager(host, updateControl, updateObject, hookChangedEvent, unhookChangedEvent);
    }

    private GenericManager(
      ControlBindingHost host,
      Thunk updateControl,
      Thunk updateObject,
      OneArg<EventHandler> hookChangedEvent,
      OneArg<EventHandler> unhookChangedEvent)
      : base((object) null, host)
    {
      this.UpdControl = updateControl;
      this.UpdObject = updateObject;
      this.HookChangedEvent = hookChangedEvent;
      this.UnhookChangedEvent = unhookChangedEvent;
      if (this.HookChangedEvent == null)
        return;
      this.ChangedDelegate = new EventHandler(this.OnControlChanged);
      this.HookChangedEvent(this.ChangedDelegate);
    }

    private void OnControlChanged(object sender, EventArgs args)
    {
      if (this.LoadingControl)
        return;
      if (this.UpdObject != null)
        this.UpdObject();
      this.Host.UpdateControls();
    }

    protected override void UpdateControl()
    {
      if (this.UpdControl == null)
        return;
      this.UpdControl();
    }

    public override void Unhook()
    {
      if (this.UnhookChangedEvent == null || this.ChangedDelegate == null)
        return;
      this.UnhookChangedEvent(this.ChangedDelegate);
    }
  }
}
