
// Type: Sagian.Controls.ControlBinders.ControlBinderAndControlManagerTests




using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
{
  [TestOwner("JMP")]
  internal class ControlBinderAndControlManagerTests : TestSet
  {
    private int BeforeUpdateCalls = 0;
    private int AfterUpdateCalls = 0;
    private ControlBinder Binder;
    private ControlBinderAndControlManagerTests.TestManager TManager1;
    private ControlBinderAndControlManagerTests.TestManager TManager2;

    public void TestBinding()
    {
      this.Binder = new ControlBinder();
      this.TManager1 = new ControlBinderAndControlManagerTests.TestManager((object) null, this.Binder);
      this.TManager2 = new ControlBinderAndControlManagerTests.TestManager((object) null, this.Binder);
      this.Binder.BeforeUpdateControls += new EventHandler(this.binder_BeforeUpdateControls);
      this.Binder.AfterUpdateControls += new EventHandler(this.binder_AfterUpdateControls);
      this.Binder.UpdateControls();
      TestSet.Assert(this.BeforeUpdateCalls == 1);
      TestSet.Assert(this.AfterUpdateCalls == 1);
      TestSet.Assert(this.TManager1.UpdateCalls == 1);
      TestSet.Assert(this.TManager2.UpdateCalls == 1);
      this.Binder.AfterUpdateControls += new EventHandler(this.binder_AfterUpdateControlsReentrant);
      this.Binder.UpdateControls();
      TestSet.Assert(this.BeforeUpdateCalls == 2);
      TestSet.Assert(this.AfterUpdateCalls == 2);
      TestSet.Assert(this.TManager1.UpdateCalls == 2);
      TestSet.Assert(this.TManager2.UpdateCalls == 2);
      this.Binder.RemoveAllManagement();
      TestSet.Assert(this.BeforeUpdateCalls == 2);
      TestSet.Assert(this.AfterUpdateCalls == 2);
      TestSet.Assert(this.TManager1.UpdateCalls == 2);
      TestSet.Assert(this.TManager2.UnhookCalls == 1);
      this.Binder.RemoveAllManagement();
      TestSet.Assert(this.TManager1.UnhookCalls == 1);
      TestSet.Assert(this.TManager2.UnhookCalls == 1);
    }

    private void binder_BeforeUpdateControls(object sender, EventArgs e)
    {
      ++this.BeforeUpdateCalls;
      TestSet.Assert(this.TManager1.UpdateCalls < this.BeforeUpdateCalls);
    }

    private void binder_AfterUpdateControls(object sender, EventArgs e)
    {
      ++this.AfterUpdateCalls;
      TestSet.Assert(this.TManager1.UpdateCalls == this.AfterUpdateCalls);
    }

    private void binder_AfterUpdateControlsReentrant(object sender, EventArgs e)
    {
      TestSet.Assert(this.Binder.UpdatingControls);
      this.Binder.UpdateControls();
    }

    public void TestPropertyGet()
    {
      ControlBinderAndControlManagerTests.TestDataObject dataObject = new ControlBinderAndControlManagerTests.TestDataObject();
      TestSet.Assert(ControlManager.GetAndVerifyProperty((object) dataObject, "PrivateProp", typeof (string), "").Name == "PrivateProp");
      TestSet.Assert(ControlManager.GetAndVerifyProperty((object) dataObject, "PublicProp", typeof (string), "").Name == "PublicProp");
      TestSet.Assert(ControlManager.GetAndVerifyProperty((object) dataObject, "PrivateProp", (Type) null, "").Name == "PrivateProp");
      TestSet.Assert(ControlManager.GetAndVerifyProperty((object) dataObject, "PublicProp", (Type) null, "").Name == "PublicProp");
    }

    [TestException("Unable to manage you;  property \"Fun\" not found on the object of type Sagian.Controls.ControlBinders.ControlBinderAndControlManagerTests+TestDataObject.")]
    public void TestPropertyGetFailNotFound() => ControlManager.GetAndVerifyProperty((object) new ControlBinderAndControlManagerTests.TestDataObject(), "Fun", typeof (string), "you");

    [TestException("Unable to manage you;  property \"NotString\" is not a String on the object of type Sagian.Controls.ControlBinders.ControlBinderAndControlManagerTests+TestDataObject.")]
    public void TestPropertyGetFailBadType() => ControlManager.GetAndVerifyProperty((object) new ControlBinderAndControlManagerTests.TestDataObject(), "NotString", typeof (string), "you");

    public void TestEventGet()
    {
      ControlBinderAndControlManagerTests.TestDataObject dataObject = new ControlBinderAndControlManagerTests.TestDataObject();
      TestSet.Assert(ControlManager.GetAndVerifyEvent((object) dataObject, "PublicEvent", typeof (MethodInvoker), "").Name == "PublicEvent");
      TestSet.Assert(ControlManager.GetAndVerifyEvent((object) dataObject, "PublicEvent", (Type) null, "").Name == "PublicEvent");
    }

    [TestException("Unable to manage you;  event \"Fun\" not found on the object of type Sagian.Controls.ControlBinders.ControlBinderAndControlManagerTests+TestDataObject.")]
    public void TestEventGetFailNotFound() => ControlManager.GetAndVerifyEvent((object) new ControlBinderAndControlManagerTests.TestDataObject(), "Fun", typeof (EventHandler), "you");

    [TestException("Unable to manage you;  event \"PublicEvent\" is not a EventHandler on the object of type Sagian.Controls.ControlBinders.ControlBinderAndControlManagerTests+TestDataObject.")]
    public void TestEventGetFailBadType() => ControlManager.GetAndVerifyEvent((object) new ControlBinderAndControlManagerTests.TestDataObject(), "PublicEvent", typeof (EventHandler), "you");

    private class TestManager : ControlManager
    {
      public int UnhookCalls = 0;
      public int UpdateCalls = 0;

      public TestManager(object data, ControlBinder binder)
        : base(data, binder)
      {
      }

      public override void Unhook() => ++this.UnhookCalls;

      protected override void UpdateControl()
      {
        TestSet.Assert(this.LoadingControl);
        ++this.UpdateCalls;
      }
    }

    private class TestDataObject
    {
      public TestDataObject() => this.PublicEvent += new MethodInvoker(this.TestDataObject_PublicEvent);

      private string PrivateProp
      {
        get => "";
        set
        {
        }
      }

      public string PublicProp
      {
        get => "";
        set
        {
        }
      }

      private int NotString => 0;

      public event MethodInvoker PublicEvent;

      private void TestDataObject_PublicEvent()
      {
      }
    }
  }
}
