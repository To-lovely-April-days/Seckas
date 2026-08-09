
// Type: Sagian.Controls.ControlBinders.PropertyManagerTests




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.ControlBinders
{
  [TestOwner("JMP")]
  internal class PropertyManagerTests : TestSet
  {
    public void Test1()
    {
      PropertyManagerTests.MyControl control = new PropertyManagerTests.MyControl();
      ControlBinder controlBinder = new ControlBinder();
      PropertyManagerTests.TestDataObject dataObject = new PropertyManagerTests.TestDataObject();
      PropertyManagerTests.DerivedManager derivedManager1 = new PropertyManagerTests.DerivedManager((object) dataObject, "BoundString", (object) control, "StringProp", "MyEvent", "thing", controlBinder, true);
      TestSet.Assert(control.StringProp == "x");
      TestSet.Assert(dataObject.BoundString == "y");
      controlBinder.UpdateControls();
      TestSet.Assert(control.StringProp == "y");
      TestSet.Assert(dataObject.BoundString == "y");
      TestSet.Assert(derivedManager1.UpdateCount == 1);
      control.DoMyEvent();
      TestSet.Assert(control.StringProp == "y");
      TestSet.Assert(dataObject.BoundString == "y");
      TestSet.Assert(derivedManager1.UpdateCount == 2);
      int setCalls1 = control.SetCalls;
      controlBinder.UpdateControls();
      TestSet.Assert(setCalls1 == control.SetCalls);
      control.StringProp = "who";
      control.DoMyEvent();
      TestSet.Assert(dataObject.BoundString == "who");
      control.StringProp = "foo";
      derivedManager1.ModifyDataObject = false;
      control.DoMyEvent();
      TestSet.Assert(dataObject.BoundString == "who");
      derivedManager1.ModifyControl = false;
      controlBinder.UpdateControls();
      TestSet.Assert(control.StringProp == "foo");
      derivedManager1.ModifyDataObject = true;
      derivedManager1.ModifyControl = true;
      derivedManager1.RedirectFromControlTo = (object) 1;
      control.DoMyEvent();
      TestSet.Assert(dataObject.BoundString == "1");
      derivedManager1.RedirectFromObjectTo = (object) true;
      controlBinder.UpdateControls();
      TestSet.Assert(control.StringProp == "True");
      controlBinder.RemoveAllManagement();
      control.StringProp = "not";
      dataObject.BoundString = "who";
      control.DoMyEvent();
      TestSet.Assert(dataObject.BoundString == "who");
      PropertyManagerTests.DerivedManager derivedManager2 = new PropertyManagerTests.DerivedManager((object) dataObject, "BoundString", (object) control, "StringProp", "MyEvent", "thing", controlBinder, false);
      controlBinder.UpdateControls();
      TestSet.Assert(dataObject.BoundString == control.StringProp);
      int setCalls2 = control.SetCalls;
      controlBinder.UpdateControls();
      TestSet.Assert(setCalls2 + 1 == control.SetCalls);
    }

    private class DerivedManager : PropertyManager
    {
      public bool ModifyControl = true;
      public bool ModifyDataObject = true;
      public object RedirectFromControlTo = (object) null;
      public object RedirectFromObjectTo = (object) null;
      public int UpdateCount = 0;

      public DerivedManager(
        object dataObject,
        string propertyName,
        object control,
        string controlProperty,
        string controlEvent,
        string controlName,
        ControlBinder controlBinder,
        bool compare)
        : base(dataObject, propertyName, control, controlProperty, controlEvent, controlName, compare, controlBinder)
      {
      }

      protected override object MassageValueFromDataObject(object fromDataObject) => this.RedirectFromObjectTo == null ? fromDataObject : this.RedirectFromObjectTo;

      protected override object MassageValueFromControl(object fromControl) => this.RedirectFromControlTo == null ? fromControl : this.RedirectFromControlTo;

      protected override bool ShouldUpdateControl(object valueFromObject) => this.ModifyControl;

      protected override bool ShouldUpdateDataObject(object valueFromControl) => this.ModifyDataObject;

      protected override void UpdateControl()
      {
        base.UpdateControl();
        ++this.UpdateCount;
      }
    }

    private class MyControl
    {
      private string _StringProp = "x";
      public int SetCalls = 0;

      public void DoMyEvent()
      {
        this.MyEvent((object) this, EventArgs.Empty);
        this.MyEvent += new EventHandler(this.Dummy);
      }

      public event EventHandler MyEvent;

      public string StringProp
      {
        get => this._StringProp;
        set
        {
          this._StringProp = value;
          ++this.SetCalls;
        }
      }

      private void Dummy(object sender, EventArgs e)
      {
      }
    }

    private class TestDataObject
    {
      private string _BoundString = "y";

      public string BoundString
      {
        get => this._BoundString;
        set => this._BoundString = value;
      }
    }
  }
}
