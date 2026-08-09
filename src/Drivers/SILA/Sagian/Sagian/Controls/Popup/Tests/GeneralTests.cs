
// Type: Sagian.Controls.Popup.Tests.GeneralTests




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Popup.Tests
{
  [TestOwner("Nate Terpstra")]
  internal class GeneralTests : TestSet
  {
    private Form _Host;
    private PowerComboBox _Combo;
    private Point _MousePosition;
    private static string[] Default_Contents = new string[11]
    {
      "First item",
      "Not the first item",
      "Some other item",
      "An item that is really first",
      "A fifth item",
      "More items than can be displayed at once",
      "Sometimes items are really long and need an ellipsis in order to display properly",
      "If you add more items than DropDownCount, you'll get a scrollbar",
      "No horizontal scrollbar for now, but that could be remedied",
      "Short",
      "What, me worry?"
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
      foreach (string defaultContent in GeneralTests.Default_Contents)
        this._Combo.Items.Add(defaultContent);
      this._Host.Visible = true;
      this._MousePosition = Cursor.Position;
      Cursor.Hide();
    }

    protected internal override void Teardown()
    {
      Input.SimulateMouse(Input.MouseMoveAbsolute(this._MousePosition));
      Cursor.Show();
      this._Combo.IsDroppedDown = false;
      this._Host.Hide();
      this._Host.Dispose();
      this._Host = (Form) null;
      this._Combo = (PowerComboBox) null;
      base.Teardown();
    }

    public void TestSorting()
    {
      ReverseSorter reverseSorter = new ReverseSorter();
      this._Combo.ItemComparer = (IComparer) reverseSorter;
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      ArrayList arrayList = new ArrayList((ICollection) GeneralTests.Default_Contents);
      arrayList.Sort((IComparer) reverseSorter);
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      for (int index = 0; index < dropDownList.Count; ++index)
        PowerUtils.AssertEqual(dropDownList[index].Text, (string) arrayList[index], "Item sorting failed.");
      this._Combo.DismissDropDown(true);
    }

    public void TestSortingWhenDropped()
    {
      ReverseSorter reverseSorter = new ReverseSorter();
      this._Combo.ItemComparer = (IComparer) reverseSorter;
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      ArrayList arrayList = new ArrayList((ICollection) GeneralTests.Default_Contents);
      arrayList.Sort((IComparer) reverseSorter);
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      for (int index = 0; index < dropDownList.Count; ++index)
        PowerUtils.AssertEqual(dropDownList[index].Text, (string) arrayList[index], "Item sorting failed.");
      arrayList.Add((object) "Every list needs another item");
      this._Combo.Items.Add("Every list needs another item");
      arrayList.Sort((IComparer) reverseSorter);
      for (int index = 0; index < dropDownList.Count; ++index)
        PowerUtils.AssertEqual(dropDownList[index].Text, (string) arrayList[index], "Item sorting failed.");
      this._Combo.DismissDropDown(true);
    }

    public void TestHitTestHighlighting()
    {
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      this.AssertItemDisplayLocations();
      this._Combo.DismissDropDown(true);
    }

    private void AssertItemDisplayLocations()
    {
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      int y = dropDownList.AutoScrollPosition.Y;
      for (int index = 0; index < dropDownList.Count; ++index)
      {
        PowerUtils.AssertEqual(dropDownList.ItemRectangle(dropDownList[index]), new Rectangle(0, index * this._Combo.ItemHeight + y, dropDownList.ClientSize.Width, this._Combo.ItemHeight), "ComboBoxItem display bounds incorrect.");
        PowerUtils.AssertEqual(dropDownList.ItemFromPoint(0, index * this._Combo.ItemHeight + y), dropDownList[index], "ItemFromPoint() returned the wrong item.");
        PowerUtils.AssertEqual(dropDownList.ItemFromPoint(dropDownList.ClientSize.Width - 1, (index + 1) * this._Combo.ItemHeight - 1 + y), dropDownList[index], "ItemFromPoint() returned the wrong item.");
      }
    }

    public void TestScrolling()
    {
      this._Combo.ItemHeight = 23;
      TestSet.Assert(this._Combo.DropDown(), "DropDown() call failed.");
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      dropDownList.ScrollBy(1);
      PowerUtils.AssertEqual(dropDownList.AutoScrollPosition.Y, 0, "Scroll position incorrect.");
      dropDownList.ScrollBy(this._Combo.ItemHeight / 2 + 1);
      PowerUtils.AssertEqual(-dropDownList.AutoScrollPosition.Y, this._Combo.ItemHeight, "Scroll position incorrect.");
      this.AssertItemDisplayLocations();
      dropDownList.ScrollBy(-1000);
      PowerUtils.AssertEqual(dropDownList.AutoScrollPosition.Y, 0, "Scroll position incorrect.");
      this.AssertItemDisplayLocations();
      this._Combo.ItemHeight = 25;
      this.AssertItemDisplayLocations();
      this._Combo.DismissDropDown(true);
    }

    private int FilteredCount()
    {
      int num = 0;
      string lower = this._Combo.Text.ToLower();
      foreach (string defaultContent in GeneralTests.Default_Contents)
      {
        if (defaultContent.ToLower().IndexOf(lower) >= 0)
          ++num;
      }
      return num;
    }

    public void TestTyping()
    {
      this._Combo.Focus();
      Input.SimulateKeystroke(Keys.A);
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.N);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.Space);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.I);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.Back);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.Back);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.Back);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystroke(Keys.Back);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystrokeSequence(Keys.F | Keys.Shift, Keys.I, Keys.R, Keys.S, Keys.T);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystrokeSequence(Keys.Home | Keys.Shift, Keys.Delete);
      PowerUtils.AssertEqual(dropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystrokeSequence(Keys.Q, Keys.Q);
      TestSet.Assert(!this._Combo.IsDroppedDown, "Combo is still dropped down despite having no matches.");
    }

    public void TestNoTabs()
    {
      this._Combo.HandleTab = false;
      this._Combo.Focus();
      Input.SimulateKeystrokeSequence(Keys.F | Keys.Shift, Keys.I, Keys.R, Keys.S, Keys.T);
      PowerUtils.AssertEqual(this.DropDownList.Count, this.FilteredCount(), "Incorrect number of filtered items.");
      Input.SimulateKeystrokeSequence(Keys.Down, Keys.Tab);
      TestSet.Assert(!this._Combo.IsDroppedDown, "Combo is still dropped down after tabbing.");
      PowerUtils.AssertEqual(this._Combo.Text, "First item", "Combo did not select a value after tabbing.");
    }

    public void TestArrowKeys()
    {
      this._Combo.DropDownCount = 3;
      this._Combo.Focus();
      Input.SimulateKeystroke(Keys.Down | Keys.Alt);
      TestSet.Assert(this._Combo.IsDroppedDown, "Combo did not drop down appropriately.");
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      for (int index = 0; index <= 3; ++index)
      {
        Input.SimulateKeystroke(Keys.Down);
        PowerUtils.AssertEqual(this._Combo.SelectedItem, dropDownList[index], "Incorrect item is highlighted.");
        PowerUtils.AssertEqual(this._Combo.Text, dropDownList[index].Text, "Text does not match highlighted item.");
      }
      for (int index = 2; index >= 0; --index)
      {
        Input.SimulateKeystroke(Keys.Up);
        PowerUtils.AssertEqual(this._Combo.SelectedItem, dropDownList[index], "Incorrect item is highlighted.");
        PowerUtils.AssertEqual(this._Combo.Text, dropDownList[index].Text, "Text does not match highlighted item.");
      }
      Input.SimulateKeystroke(Keys.Up);
      PowerUtils.AssertEqual(this._Combo.SelectedItem, (ComboBoxItem) null, "Incorrect item is highlighted.");
      PowerUtils.AssertEqual(this._Combo.Text, "", "Text does not match.");
    }

    public void TestDialogKeys()
    {
      this._Combo.Focus();
      Input.SimulateKeystrokeSequence(Keys.F, Keys.I, Keys.R, Keys.S);
      PowerComboBox.DropDownList dropDownList1 = this.DropDownList;
      PowerUtils.AssertEqual(this._Combo.SelectedItem, (ComboBoxItem) null, "Incorrect item is highlighted (1).");
      int num = this.FilteredCount();
      for (int index = 0; index < num; ++index)
      {
        Input.SimulateKeystroke(Keys.Tab);
        PowerUtils.AssertEqual(dropDownList1.Highlighted, dropDownList1[index], "Incorrect item is highlighted (2).");
        PowerUtils.AssertEqual(this._Combo.Text, dropDownList1[index].Text, "Text does not match highlighted item (2).");
      }
      Input.SimulateKeystroke(Keys.Tab);
      PowerUtils.AssertEqual(dropDownList1.Highlighted, (ComboBoxItem) null, "Incorrect item is highlighted (3).");
      PowerUtils.AssertEqual(this._Combo.Text, "firs", "Text does not match (3).");
      Input.SimulateKeystrokeSequence(Keys.Tab, Keys.Tab, Keys.Tab | Keys.Shift);
      PowerUtils.AssertEqual(dropDownList1.Highlighted, dropDownList1[0], "Incorrect item is highlighted (4).");
      PowerUtils.AssertEqual(this._Combo.Text, dropDownList1[0].Text, "Text does not match highlighted item (4).");
      Input.SimulateKeystroke(Keys.Escape);
      PowerUtils.AssertEqual(this._Combo.SelectedItem, (ComboBoxItem) null, "Incorrect item is highlighted (5).");
      PowerUtils.AssertEqual(this._Combo.Text, "firs", "Text does not match (5).");
      Input.SimulateKeystroke(Keys.T);
      PowerComboBox.DropDownList dropDownList2 = this.DropDownList;
      int index1 = this.FilteredCount() - 1;
      Input.SimulateKeystrokeSequence(Keys.Tab | Keys.Shift);
      PowerUtils.AssertEqual(dropDownList2.Highlighted, dropDownList2[index1], "Incorrect item is highlighted (6).");
      PowerUtils.AssertEqual(this._Combo.Text, dropDownList2[index1].Text, "Text does not match highlighted item (6).");
      ComboBoxItem highlighted = dropDownList2.Highlighted;
      Input.SimulateKeystroke(Keys.Return);
      PowerUtils.AssertEqual(this._Combo.SelectedItem, highlighted, "Incorrect item is selected (7).");
      PowerUtils.AssertEqual(this._Combo.Text, highlighted.Text, "Text does not match (7).");
    }

    public void TestFocus()
    {
      TextBox textBox = new TextBox();
      this._Host.Controls.Add((Control) textBox);
      textBox.Focus();
      this._Combo.Focus();
      TestSet.Assert(this._Combo.ContainsFocus, "Combo does not have focus");
      TestSet.Assert(this._Combo.Focused, "Combo does not have focus");
      textBox.Focus();
      TestSet.Assert(!this._Combo.ContainsFocus, "Combo has focus when it should not");
      TestSet.Assert(!this._Combo.Focused, "Combo has focus when it should not");
    }

    public void TestMouseDropDown()
    {
      ((Control) this._Host).Location = Point.Empty;
      Input.SimulateMouse(Input.MouseMoveAbsolute(this._Combo.PointToScreen(new Point(this._Combo.Width - SystemInformation.VerticalScrollBarWidth / 2, this._Combo.Height / 2))), Input.MouseDown(MouseButtons.Left), Input.MouseUp(MouseButtons.Left));
      TestSet.Assert(this._Combo.IsDroppedDown, "Combo is not dropped down!");
      Input.SimulateMouse(Input.MouseDown(MouseButtons.Left), Input.MouseUp(MouseButtons.Left));
      TestSet.Assert(!this._Combo.IsDroppedDown, "Combo is not dropped down!");
    }

    public void TestMouseHighlights()
    {
      this._Combo.DropDownCount = 3;
      ((Control) this._Host).Location = Point.Empty;
      Point screen = this._Combo.PointToScreen(new Point(this._Combo.Width / 2, this._Combo.Height + 1 + this._Combo.ItemHeight / 2));
      this._Combo.DropDown();
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      Input.SimulateMouse(Input.MouseMoveAbsolute(screen));
      for (int index = 0; index < Math.Min(dropDownList.Count, this._Combo.DropDownCount); ++index)
      {
        PowerUtils.AssertEqual(dropDownList.Highlighted, dropDownList[index], "Wrong item is highlighted.");
        Input.SimulateMouse(Input.MouseMove(0, this._Combo.ItemHeight));
      }
      Input.SimulateMouse(Input.MouseWheelMove(-120), Input.MouseMoveAbsolute(screen));
      PowerUtils.AssertEqual(dropDownList.Highlighted, dropDownList[SystemInformation.MouseWheelScrollLines], "Wrong item is highlighted.");
    }

    public void TestMouseScrolling()
    {
      this._Combo.DropDownCount = 3;
      ((Control) this._Host).Location = Point.Empty;
      Point screen1 = this._Combo.PointToScreen(new Point(this._Combo.Width - SystemInformation.VerticalScrollBarWidth / 2, this._Combo.Height + 1 + SystemInformation.VerticalScrollBarArrowHeight / 2));
      Point screen2 = this._Combo.PointToScreen(new Point(this._Combo.Width - SystemInformation.VerticalScrollBarWidth / 2, this._Combo.Height + 1 + this._Combo.DropDownCount * this._Combo.ItemHeight - SystemInformation.VerticalScrollBarArrowHeight / 2));
      this._Combo.DropDown();
      PowerComboBox.DropDownList dropDownList1 = this.DropDownList;
      Input.SimulateMouse(Input.MouseMoveAbsolute(screen2), Input.MouseDown(MouseButtons.Left), Input.MouseUp(MouseButtons.Left), Input.MouseDown(MouseButtons.Left), Input.MouseUp(MouseButtons.Left), Input.MouseMoveAbsolute(screen1), Input.MouseDown(MouseButtons.Left), Input.MouseUp(MouseButtons.Left));
      PowerUtils.AssertEqual(-dropDownList1.AutoScrollPosition.Y, this._Combo.ItemHeight, "Scrolling is messed up");
      Point pt = screen1;
      pt.Offset(0, SystemInformation.VerticalScrollBarArrowHeight);
      this._Combo.DismissDropDown(true);
      this._Combo.DropDownCount = GeneralTests.Default_Contents.Length - 2;
      this._Combo.DropDown();
      PowerComboBox.DropDownList dropDownList2 = this.DropDownList;
      Input.SimulateMouse(Input.MouseMoveAbsolute(pt), Input.MouseDown(MouseButtons.Left), Input.MouseMove(0, 2 * this._Combo.ItemHeight), Input.MouseUp(MouseButtons.Left));
      PowerUtils.AssertEqual(-dropDownList2.AutoScrollPosition.Y, this._Combo.ItemHeight * 2, "Scrolling is messed up");
    }

    public void TestMouseSelection()
    {
      this._Combo.DropDownCount = 3;
      ((Control) this._Host).Location = Point.Empty;
      Point screen = this._Combo.PointToScreen(new Point(this._Combo.Width / 2, this._Combo.Height + 1 + this._Combo.ItemHeight / 2));
      this._Combo.DropDown();
      PowerComboBox.DropDownList dropDownList = this.DropDownList;
      dropDownList.ScrollBy(this._Combo.ItemHeight);
      ComboBoxItem comboBoxItem = dropDownList[2];
      Input.SimulateMouse(Input.MouseMoveAbsolute(screen), Input.MouseDown(MouseButtons.Left), Input.MouseMove(0, this._Combo.ItemHeight), Input.MouseUp(MouseButtons.Left));
      TestSet.Assert(!this._Combo.IsDroppedDown, "Combo selection did not take");
      PowerUtils.AssertEqual(this._Combo.SelectedItem, comboBoxItem, "Incorrect item selected.");
      PowerUtils.AssertEqual(this._Combo.Text, comboBoxItem.Text, "Incorrect item selected.");
    }

    private PowerComboBox.DropDownList DropDownList
    {
      get
      {
        PowerComboBox.DropDownForm dropDown = this._Combo.GetDropDown();
        TestSet.Assert(dropDown != null, "Combo is not dropped down as expected.");
        return dropDown.List;
      }
    }
  }
}
