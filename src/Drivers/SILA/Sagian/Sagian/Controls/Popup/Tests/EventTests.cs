
// Type: Sagian.Controls.Popup.Tests.EventTests




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Popup.Tests
{
  [TestOwner("Nate Terpstra")]
  public class EventTests : TestSet
  {
    private const string Event_DroppingDown = "DroppingDown";
    private const string Event_DroppedDown = "DroppedDown";
    private const string Event_DismissingDropDown = "DismissingDropDown";
    private const string Event_DismissedDropDown = "DismissedDropDown";
    private const string Event_ValidateItem = "ValidateItem";
    private const string Event_ItemHighlighted = "ItemHighlighted";
    private Form _Host;
    private PowerComboBox _Combo;
    private Queue _Events;
    private ComboBoxItem _LastHighlight;
    private static string[] Default_Contents = new string[5]
    {
      "First item",
      "Not the first item",
      "Some other item",
      "An item that is really first",
      "A fifth item"
    };

    protected internal override void Setup()
    {
      base.Setup();
      this._Host = new Form();
      this._Host.StartPosition = FormStartPosition.Manual;
      ((Control) this._Host).Location = new Point(-99999, -99999);
      this._Combo = new PowerComboBox();
      this._Combo.SetBounds(8, 8, 100, 23);
      this._Combo.Parent = (Control) this._Host;
      this._Events = new Queue();
      foreach (string defaultContent in EventTests.Default_Contents)
        this._Combo.Items.Add(defaultContent);
      this._Combo.DroppingDown += new CancelEventHandler(this.OnDroppingDown);
      this._Combo.DroppedDown += new EventHandler(this.OnDroppedDown);
      this._Combo.DismissingDropDown += new CancelEventHandler(this.OnDismissingDropDown);
      this._Combo.DismissedDropDown += new EventHandler(this.OnDismissedDropDown);
      this._Combo.ValidateItem += new ComboBoxItemEventHandler(this.OnValidateItem);
      this._Combo.ItemHighlighted += new ComboBoxItemEventHandler(this.OnItemHighlighted);
      this._Host.Visible = true;
      this._LastHighlight = (ComboBoxItem) null;
    }

    protected internal override void Teardown()
    {
      this._Combo.DroppingDown -= new CancelEventHandler(this.OnDroppingDown);
      this._Combo.DroppedDown -= new EventHandler(this.OnDroppedDown);
      this._Combo.DismissingDropDown -= new CancelEventHandler(this.OnDismissingDropDown);
      this._Combo.DismissedDropDown -= new EventHandler(this.OnDismissedDropDown);
      this._Combo.ValidateItem -= new ComboBoxItemEventHandler(this.OnValidateItem);
      this._Combo.ItemHighlighted -= new ComboBoxItemEventHandler(this.OnItemHighlighted);
      this._Host.Hide();
      this._Host.Dispose();
      this._Host = (Form) null;
      this._Combo = (PowerComboBox) null;
      this._LastHighlight = (ComboBoxItem) null;
      base.Teardown();
    }

    public void TestNormalDropDownSequence()
    {
      this.TestValidation();
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertDropDown();
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
      this._Combo.IsDroppedDown = true;
      this.AssertDropDown();
      this._Combo.IsDroppedDown = false;
      this.AssertDismiss();
    }

    public void TestNoMatchDropDownSequence()
    {
      this._Combo.Text = "foogledyboogledy";
      this.AssertNoEvents();
      this.TestValidation();
      TestSet.Assert(!this._Combo.DropDown(), "DropDown() call succeeded, even though no items match.");
      this.AssertNoEvents();
      this._Combo.IsDroppedDown = true;
      TestSet.Assert(!this._Combo.IsDroppedDown, "IsDroppedDown = true succeeded, even though no items match!");
      this.AssertNoEvents();
    }

    public void TestNoItemsDropdownSequence()
    {
      this._Combo.Items.Clear();
      this._Combo.DropDown();
      this.AssertDropDownFailed();
      this._Combo.IsDroppedDown = true;
      this.AssertDropDownFailed();
    }

    public void TestOtherTopMostForm()
    {
      this.TestValidation();
      Form form = new Form();
      try
      {
        form.StartPosition = FormStartPosition.Manual;
        ((Control) form).Location = new Point(-99999, -99999);
        form.TopMost = true;
        form.Show();
        TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
        this.AssertDropDown();
        this._Combo.DismissDropDown(true);
        this.AssertDismiss();
      }
      finally
      {
        form.Dispose();
      }
    }

    public void TestTopMostForm()
    {
      this._Host.TopMost = true;
      this.TestValidation();
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertDropDown();
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
    }

    private void TestValidation()
    {
      this._Combo.ValidateItems();
      this.AssertValidation();
      this._Combo.ValidateItems();
      this.AssertNoEvents();
    }

    public void TestValidationAndDropDown()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertDropDown();
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
    }

    public void TestValidationAfterDropDown()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.Text = "foogledyboogledy";
      this.AssertEvents("ValidateItem", "ValidateItem", "ValidateItem", "ValidateItem", "ValidateItem", "DismissingDropDown", "DismissedDropDown");
    }

    public void TestNoValidation()
    {
      this._Combo.Text = "something not in the list";
      this.AssertNoEvents();
      this._Combo.Text = "";
      this.AssertNoEvents();
    }

    public void TestDropdownAndResize()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.Width += 10;
      this.AssertDismiss();
    }

    public void TestDropdownAndDisable()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.Enabled = false;
      this.AssertDismiss();
    }

    public void TestDropdownAndNotVisible()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.Visible = false;
      this.AssertDismiss();
    }

    public void TestDropdownAndParentNotVisible()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Host.Visible = false;
      this.AssertDismiss();
    }

    public void TestDropdownAndNotParented()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.Parent = (Control) null;
      this.AssertDismiss();
    }

    public void TestDropdownAndOtherForms()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
      Form form = new Form();
      try
      {
        form.StartPosition = FormStartPosition.Manual;
        ((Control) form).Location = new Point(-99999, -99999);
        form.Show();
        form.Activate();
        TestSet.Assert(NativeMethods.GetActiveWindow() == form.Handle, "Cannot activate other forms.");
      }
      finally
      {
        form.Dispose();
      }
    }

    public void TestDropdownAndOtherFormsActivated()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertValidationAndDropDown();
      Form form = new Form();
      try
      {
        form.StartPosition = FormStartPosition.Manual;
        ((Control) form).Location = new Point(-99999, -99999);
        form.Show();
        form.Activate();
        TestSet.Assert(NativeMethods.GetActiveWindow() == form.Handle, "Cannot activate other forms to dismiss the combo.");
      }
      finally
      {
        form.Dispose();
      }
      this.AssertDismiss();
    }

    public void TestDropdownWhenDisabled()
    {
      this._Combo.Enabled = false;
      TestSet.Assert(!this._Combo.DropDown(), "DropDown() call succeeded when it should have failed.");
      this.AssertNoEvents();
    }

    public void TestDropdownWhenNotVisible()
    {
      this._Combo.Visible = false;
      TestSet.Assert(!this._Combo.DropDown(), "DropDown() call succeeded when it should have failed.");
      this.AssertNoEvents();
    }

    public void TestDropdownWhenParentNotVisible()
    {
      this._Host.Visible = false;
      TestSet.Assert(!this._Combo.DropDown(), "DropDown() call succeeded when it should have failed.");
      this.AssertNoEvents();
    }

    public void TestDropdownWhenNotParented()
    {
      this._Combo.Parent = (Control) null;
      TestSet.Assert(!this._Combo.DropDown(), "DropDown() call succeeded when it should have failed.");
      this.AssertNoEvents();
    }

    public void TestDropdownWhenOtherFormsModal() => CallMeBackDialog.ShowDialog(new MethodInvoker(this.OnTestDropdownWhenOtherFormsModal));

    private void OnTestDropdownWhenOtherFormsModal()
    {
      TestSet.Assert(!this._Combo.DropDown(), "DropDown() call succeeded when it should have failed.");
      this.AssertNoEvents();
    }

    public void TestDropdownWhenOtherFormsActivated()
    {
      Form form = new Form();
      try
      {
        form.StartPosition = FormStartPosition.Manual;
        ((Control) form).Location = new Point(-99999, -99999);
        form.Show();
        form.Activate();
        TestSet.Assert(NativeMethods.GetActiveWindow() == form.Handle, "Cannot activate other forms before showing the combo.");
        TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
        this.AssertValidationAndDropDown();
        this._Combo.DismissDropDown(true);
        this.AssertDismiss();
      }
      finally
      {
        form.Dispose();
      }
    }

    public void TestHighlightIncrement()
    {
      this.TestValidation();
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertDropDown();
      ArrayList arrayList = new ArrayList((ICollection) EventTests.Default_Contents);
      arrayList.Sort();
      for (int index = 0; index < arrayList.Count; ++index)
      {
        this._Combo.GetDropDown().List.IncrementHighlight(1, true);
        this.AssertEvents("ItemHighlighted");
        TestSet.Assert(this._LastHighlight != null, "No item was highlighted.");
        TestSet.Assert(this._LastHighlight.Text == (string) arrayList[index], "Items were out of order.");
      }
      this._Combo.GetDropDown().List.IncrementHighlight(1, true);
      this.AssertEvents("ItemHighlighted");
      TestSet.Assert(this._LastHighlight == null, "An item was highlighted when the highlight should have been removed.");
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
    }

    public void TestHighlightDecrement()
    {
      this.TestValidation();
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertDropDown();
      ArrayList arrayList = new ArrayList((ICollection) EventTests.Default_Contents);
      arrayList.Sort();
      for (int index = arrayList.Count - 1; index >= 0; --index)
      {
        this._Combo.GetDropDown().List.DecrementHighlight(1, true);
        this.AssertEvents("ItemHighlighted");
        TestSet.Assert(this._LastHighlight != null, "No item was highlighted.");
        TestSet.Assert(this._LastHighlight.Text == (string) arrayList[index], "Items were out of order.");
      }
      this._Combo.GetDropDown().List.DecrementHighlight(1, true);
      this.AssertEvents("ItemHighlighted");
      TestSet.Assert(this._LastHighlight == null, "An item was highlighted when the highlight should have been removed.");
      this._Combo.DismissDropDown(true);
      this.AssertDismiss();
    }

    private void AssertNoEvents() => TestSet.Assert(this._Events.Count == 0, string.Format("Expected no events to fire, but got {0}.", (object) this._Events.Count));

    private void AssertEvents(params string[] eventNames)
    {
      TestSet.Assert(eventNames.Length == this._Events.Count, string.Format("Wrong number of events fired. Expected {0}, but got {1}.", (object) eventNames.Length, (object) this._Events.Count));
      for (int index = 0; index < eventNames.Length; ++index)
      {
        string str = this._Events.Dequeue() as string;
        TestSet.Assert(eventNames[index] == str, string.Format("Expected event name \"{0}\", but {1}.", (object) eventNames[index], str == null ? (object) "no event was fired" : (object) string.Format("the \"{0}\" event fired", (object) str)));
      }
    }

    private void AssertValidation() => this.AssertEvents("ValidateItem", "ValidateItem", "ValidateItem", "ValidateItem", "ValidateItem");

    private void AssertDropDown()
    {
      if (!this._Combo.IsDroppedDown)
        throw new Exception("Combo did not drop down when it was supposed to.");
      this.AssertEvents("DroppingDown", "DroppedDown");
    }

    private void AssertDropDownFailed()
    {
      if (this._Combo.IsDroppedDown)
        throw new Exception("Combo was dropped down when it wasn't supposed to.");
      this.AssertNoEvents();
    }

    private void AssertValidationAndDropDown()
    {
      if (!this._Combo.IsDroppedDown)
        throw new Exception("Combo did not drop down when it was supposed to.");
      this.AssertEvents("ValidateItem", "ValidateItem", "ValidateItem", "ValidateItem", "ValidateItem", "DroppingDown", "DroppedDown");
    }

    private void AssertDismiss()
    {
      this._Combo.DismissDropDown(true);
      this.AssertEvents("DismissingDropDown", "DismissedDropDown");
    }

    private void OnDroppingDown(object sender, CancelEventArgs e) => this._Events.Enqueue((object) "DroppingDown");

    private void OnDroppedDown(object sender, EventArgs e) => this._Events.Enqueue((object) "DroppedDown");

    private void OnDismissingDropDown(object sender, CancelEventArgs e) => this._Events.Enqueue((object) "DismissingDropDown");

    private void OnDismissedDropDown(object sender, EventArgs e) => this._Events.Enqueue((object) "DismissedDropDown");

    private void OnValidateItem(ComboBoxItemEventArgs e)
    {
      e.Item.Visible = e.Item.Text.ToLower().IndexOf(this._Combo.Text.ToLower()) >= 0;
      this._Events.Enqueue((object) "ValidateItem");
    }

    private void OnItemHighlighted(ComboBoxItemEventArgs e)
    {
      this._LastHighlight = e.Item;
      this._Events.Enqueue((object) "ItemHighlighted");
    }
  }
}
