
// Type: Sagian.Controls.ControlBinders.ManagerTests




using Sagian.Reflection;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
{
  [TestOwner("JMP")]
  internal class ManagerTests : TestSet
  {
    private bool _Checked;
    private CheckState _Managed = CheckState.Checked;
    private bool _Radio;
    private ManagerTests.RadioE _RadioEnum = ManagerTests.RadioE.On;
    private int _NudValue = 12;
    private string _Text = "yy";
    private int CurrentIndex = 12;
    private bool CurrentSet = false;
    private bool CurrentGet = false;
    private StringCollection Contents = new StringCollection();
    private bool CancelChange = false;
    private ArrayList EnumContents = new ArrayList();

    private bool Checked
    {
      get => this._Checked;
      set => this._Checked = value;
    }

    public void CheckboxManagerTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (ManagerTests.MyCheckBox myCheckBox = new ManagerTests.MyCheckBox())
      {
        myCheckBox.CreateControl();
        controlBinder.ManageCheckbox((object) this, "Checked", (CheckBox) myCheckBox, true);
        controlBinder.UpdateControls();
        TestSet.Assert(myCheckBox.Checked == this.Checked);
        myCheckBox.MyClick();
        TestSet.Assert(myCheckBox.Checked);
        TestSet.Assert(this.Checked);
        myCheckBox.MyClick();
        TestSet.Assert(!myCheckBox.Checked);
        TestSet.Assert(!this.Checked);
        controlBinder.RemoveAllManagement();
        controlBinder.ManageCheckbox((object) this, "Checked", (CheckBox) myCheckBox, false);
        this.Checked = false;
        controlBinder.UpdateControls();
        TestSet.Assert(myCheckBox.Checked != this.Checked);
        myCheckBox.MyClick();
        TestSet.Assert(!myCheckBox.Checked);
        TestSet.Assert(this.Checked);
        myCheckBox.MyClick();
        TestSet.Assert(myCheckBox.Checked);
        TestSet.Assert(!this.Checked);
      }
    }

    private CheckState Managed
    {
      get => this._Managed;
      set => this._Managed = value;
    }

    public void TriStateCheckboxTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (ManagerTests.MyCheckBox myCheckBox = new ManagerTests.MyCheckBox())
      {
        myCheckBox.ThreeState = true;
        myCheckBox.CreateControl();
        controlBinder.ManageTriStateCheckbox((object) this, "Managed", (CheckBox) myCheckBox);
        controlBinder.UpdateControls();
        TestSet.Assert(myCheckBox.CheckState == this.Managed);
        myCheckBox.MyClick();
        TestSet.Assert(myCheckBox.CheckState == CheckState.Indeterminate);
        TestSet.Assert(this.Managed == CheckState.Indeterminate);
        myCheckBox.MyClick();
        TestSet.Assert(myCheckBox.CheckState == CheckState.Unchecked);
        TestSet.Assert(this.Managed == CheckState.Unchecked);
        this.Managed = CheckState.Indeterminate;
        controlBinder.UpdateControls();
        TestSet.Assert(myCheckBox.CheckState == CheckState.Indeterminate);
        TestSet.Assert(this.Managed == CheckState.Indeterminate);
      }
    }

    private bool Radio
    {
      get => this._Radio;
      set => this._Radio = value;
    }

    public void TwoRadioButtonsTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (RadioButton trueRadioButton = new RadioButton())
      {
        using (RadioButton falseRadioButton = new RadioButton())
        {
          using (Panel panel = new Panel())
          {
            panel.Controls.Add((Control) trueRadioButton);
            panel.Controls.Add((Control) falseRadioButton);
            controlBinder.ManageRadioButtons((object) this, "Radio", trueRadioButton, falseRadioButton);
            controlBinder.UpdateControls();
            TestSet.Assert(!trueRadioButton.Checked);
            TestSet.Assert(falseRadioButton.Checked);
            this.Radio = true;
            controlBinder.UpdateControls();
            TestSet.Assert(trueRadioButton.Checked);
            TestSet.Assert(!falseRadioButton.Checked);
            falseRadioButton.PerformClick();
            TestSet.Assert(!trueRadioButton.Checked);
            TestSet.Assert(falseRadioButton.Checked);
            TestSet.Assert(!this.Radio);
            trueRadioButton.PerformClick();
            TestSet.Assert(trueRadioButton.Checked);
            TestSet.Assert(!falseRadioButton.Checked);
            TestSet.Assert(this.Radio);
            trueRadioButton.PerformClick();
            TestSet.Assert(trueRadioButton.Checked);
            TestSet.Assert(!falseRadioButton.Checked);
            TestSet.Assert(this.Radio);
          }
        }
      }
    }

    private ManagerTests.RadioE RadioEnum
    {
      get => this._RadioEnum;
      set => this._RadioEnum = value;
    }

    public void OneRadioButtonTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (RadioButton radioButton = new RadioButton())
      {
        radioButton.CreateControl();
        controlBinder.ManageRadioButton((object) this, "RadioEnum", radioButton, (Enum) ManagerTests.RadioE.On);
        controlBinder.UpdateControls();
        TestSet.Assert(radioButton.Checked);
        radioButton.Checked = false;
        TestSet.Assert(this.RadioEnum == ManagerTests.RadioE.On);
        controlBinder.UpdateControls();
        TestSet.Assert(radioButton.Checked);
        this.RadioEnum = ManagerTests.RadioE.Off;
        controlBinder.UpdateControls();
        TestSet.Assert(!radioButton.Checked);
      }
    }

    private int NudValue
    {
      get => this._NudValue;
      set => this._NudValue = value;
    }

    public void NudTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (NumericUpDown nud = new NumericUpDown())
      {
        nud.CreateControl();
        controlBinder.ManageNumericUpDown((object) this, "NudValue", nud);
        controlBinder.UpdateControls();
        TestSet.Assert(nud.Value == 12M);
        nud.Maximum = 7M;
        TestSet.Assert(nud.Value == 7M);
        TestSet.Assert(this.NudValue == 7);
        controlBinder.UpdateControls();
        TestSet.Assert(nud.Value == 7M);
        nud.Value = 4M;
        TestSet.Assert(this.NudValue == 4);
      }
    }

    private string Text
    {
      get => this._Text;
      set => this._Text = value;
    }

    public void TextBoxTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (TextBox txt = new TextBox())
      {
        txt.CreateControl();
        controlBinder.ManageTextBox((object) this, "Text", txt);
        controlBinder.UpdateControls();
        TestSet.Assert(txt.Text == "yy");
        txt.Text = "12";
        txt.SelectAll();
        txt.Copy();
        txt.Text = "too";
        TestSet.Assert(this.Text == "too");
        txt.SelectAll();
        txt.Paste();
        TestSet.Assert(this.Text == "12");
      }
    }

    private void SetBool(int index, bool value)
    {
      TestSet.Assert(index == this.CurrentIndex);
      TestSet.Assert(this.CurrentSet == value);
    }

    private bool GetBool(int index)
    {
      TestSet.Assert(this.CurrentIndex == index);
      return this.CurrentGet;
    }

    public void IndexedCheckboxManagerTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (ManagerTests.MyCheckBox myCheckBox = new ManagerTests.MyCheckBox())
      {
        myCheckBox.CreateControl();
        controlBinder.ManageIndexedCheckbox(new GetIndexedBoolHandler(this.GetBool), new SetIndexedBoolHandler(this.SetBool), (CheckBox) myCheckBox, this.CurrentIndex, true);
        controlBinder.UpdateControls();
        TestSet.Assert(!myCheckBox.Checked);
        this.CurrentGet = true;
        controlBinder.UpdateControls();
        TestSet.Assert(myCheckBox.Checked);
        this.CurrentSet = false;
        this.CurrentGet = false;
        myCheckBox.MyClick();
        TestSet.Assert(!myCheckBox.Checked);
        this.CurrentSet = true;
        this.CurrentGet = true;
        myCheckBox.MyClick();
        TestSet.Assert(myCheckBox.Checked);
        controlBinder.RemoveAllManagement();
        myCheckBox.MyClick();
        myCheckBox.MyClick();
        this.CurrentIndex = 42;
        controlBinder.ManageIndexedCheckbox(new GetIndexedBoolHandler(this.GetBool), new SetIndexedBoolHandler(this.SetBool), (CheckBox) myCheckBox, this.CurrentIndex, false);
        this.CurrentGet = true;
        controlBinder.UpdateControls();
        TestSet.Assert(!myCheckBox.Checked);
        this.CurrentSet = false;
        this.CurrentGet = false;
        myCheckBox.MyClick();
        this.CurrentSet = true;
        this.CurrentGet = true;
        myCheckBox.MyClick();
      }
    }

    public void BoolPropertyManagerTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      ManagerTests.TestDataObj testDataObj = new ManagerTests.TestDataObj();
      BoolControlPropertyManager controlPropertyManager = new BoolControlPropertyManager((object) testDataObj, "EnumProp", (object) testDataObj, "BoolProp", "Evt", (object) ManagerTests.TestEnum.Beta, "", controlBinder);
      controlBinder.UpdateControls();
      TestSet.Assert(!testDataObj.BoolProp);
      testDataObj.BoolProp = true;
      testDataObj.DoEvt();
      TestSet.Assert(testDataObj.EnumProp == ManagerTests.TestEnum.Beta);
      testDataObj.BoolProp = false;
      testDataObj.EnumProp = ManagerTests.TestEnum.Zeta;
      testDataObj.DoEvt();
      TestSet.Assert(testDataObj.EnumProp == ManagerTests.TestEnum.Zeta);
      testDataObj.EnumProp = ManagerTests.TestEnum.Beta;
      controlBinder.UpdateControls();
      TestSet.Assert(testDataObj.BoolProp);
    }

    private StringCollection GetContents() => this.Contents;

    private void OnChanged(object sender, CancelEventArgs e) => e.Cancel = this.CancelChange;

    public void ComboBoxManagerDropDownListTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (ComboBox comboBox = new ComboBox())
      {
        comboBox.CreateControl();
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.Contents.Add("Foo");
        this.Contents.Add("bar");
        this.Contents.Add("Bing");
        ManagerTests.DDLObject dataObject = new ManagerTests.DDLObject();
        controlBinder.ManageComboBox((object) dataObject, "Current", (Delegate) new GetStringCollectionHandler(this.GetContents), comboBox, new CancelEventHandler(this.OnChanged));
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert((string) comboBox.Items[2] == "Bing");
        TestSet.Assert(comboBox.Items.Count == 3);
        comboBox.SelectedItem = (object) "Bing";
        TestSet.Assert(dataObject.Current == "Bing");
        this.Contents.Remove("Bing");
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "");
        TestSet.Assert(dataObject.Current == "Bing");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert(comboBox.Items.Count == 2);
        this.Contents.Add("Bing");
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "Bing");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert((string) comboBox.Items[2] == "Bing");
        TestSet.Assert(comboBox.Items.Count == 3);
        dataObject.Current = "goo";
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "");
        TestSet.Assert(dataObject.Current == "goo");
        this.CancelChange = true;
        comboBox.SelectedItem = (object) "bar";
        TestSet.Assert(comboBox.Text == "");
        TestSet.Assert(dataObject.Current == "goo");
        this.CancelChange = false;
        comboBox.SelectedItem = (object) "bar";
        TestSet.Assert((string) comboBox.SelectedItem == "bar");
        TestSet.Assert(dataObject.Current == "bar");
        this.CancelChange = true;
        comboBox.SelectedItem = (object) "Bing";
        TestSet.Assert((string) comboBox.SelectedItem == "bar");
        TestSet.Assert(dataObject.Current == "bar");
      }
    }

    public void ComboBoxManagerDropDownTest()
    {
      ControlBinder ControlBinder = new ControlBinder();
      using (ComboBox comboBox = new ComboBox())
      {
        comboBox.CreateControl();
        comboBox.DropDownStyle = ComboBoxStyle.DropDown;
        this.Contents.Add("Foo");
        this.Contents.Add("bar");
        this.Contents.Add("Bing");
        ManagerTests.DDLObject dataObject = new ManagerTests.DDLObject();
        ComboBoxManager comboBoxManager = new ComboBoxManager((object) dataObject, "Current", typeof (string), (Delegate) new GetStringCollectionHandler(this.GetContents), comboBox, ControlBinder, new CancelEventHandler(this.OnChanged));
        ControlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert((string) comboBox.Items[2] == "Bing");
        TestSet.Assert(comboBox.Items.Count == 3);
        comboBox.Text = "Bing";
        TestSet.Assert(dataObject.Current == "Bing");
        this.Contents.Remove("Bing");
        ControlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "Bing");
        TestSet.Assert(dataObject.Current == "Bing");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert(comboBox.Items.Count == 2);
        this.Contents.Add("Bing");
        ControlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "Bing");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert((string) comboBox.Items[2] == "Bing");
        TestSet.Assert(comboBox.Items.Count == 3);
        dataObject.Current = "goo";
        ControlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "goo");
        TestSet.Assert(dataObject.Current == "goo");
        this.CancelChange = true;
        comboBox.Text = "bar";
        TestSet.Assert(comboBox.Text == "goo");
        TestSet.Assert(dataObject.Current == "goo");
        this.CancelChange = false;
        comboBox.Text = "bar";
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert(dataObject.Current == "bar");
        this.CancelChange = true;
        comboBox.Text = "Bing";
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert(dataObject.Current == "bar");
      }
    }

    private ArrayList GetEnumContents() => this.EnumContents;

    public void EnumComboBoxManagerTest()
    {
      ControlBinder controlBinder = new ControlBinder();
      using (ComboBox comboBox = new ComboBox())
      {
        comboBox.CreateControl();
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.EnumContents.Add((object) ManagerTests.Dings.ValFoo);
        this.EnumContents.Add((object) ManagerTests.Dings.bar);
        this.EnumContents.Add((object) ManagerTests.Dings.ValBing);
        ManagerTests.EnumDDLObject dataObject = new ManagerTests.EnumDDLObject();
        controlBinder.ManageEnumComboBox((object) dataObject, "Current", (Delegate) new GetListHandler(this.GetEnumContents), comboBox, new CancelEventHandler(this.OnChanged));
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert((string) comboBox.Items[2] == "Bing");
        TestSet.Assert(comboBox.Items.Count == 3);
        comboBox.SelectedItem = (object) "Bing";
        TestSet.Assert(dataObject.Current == ManagerTests.Dings.ValBing);
        this.EnumContents.Remove((object) ManagerTests.Dings.ValBing);
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "");
        TestSet.Assert(dataObject.Current == ManagerTests.Dings.ValBing);
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert(comboBox.Items.Count == 2);
        this.EnumContents.Add((object) ManagerTests.Dings.ValBing);
        controlBinder.UpdateControls();
        TestSet.Assert(comboBox.Text == "Bing");
        TestSet.Assert((string) comboBox.Items[0] == "Foo");
        TestSet.Assert((string) comboBox.Items[1] == "bar");
        TestSet.Assert((string) comboBox.Items[2] == "Bing");
        TestSet.Assert(comboBox.Items.Count == 3);
        this.CancelChange = false;
        comboBox.SelectedItem = (object) "bar";
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert(dataObject.Current == ManagerTests.Dings.bar);
        this.CancelChange = true;
        comboBox.Text = "Bing";
        TestSet.Assert(comboBox.Text == "bar");
        TestSet.Assert(dataObject.Current == ManagerTests.Dings.bar);
      }
    }

    private class MyCheckBox : CheckBox
    {
      public void MyClick() => this.OnClick(EventArgs.Empty);
    }

    private enum RadioE
    {
      On,
      Off,
    }

    private enum TestEnum
    {
      Alpha,
      Beta,
      Zeta,
    }

    private class TestDataObj
    {
      private ManagerTests.TestEnum _EnumProp = ManagerTests.TestEnum.Alpha;
      private bool _BoolProp;

      public TestDataObj() => this.Evt += new EventHandler(this.Dummy);

      public event EventHandler Evt;

      private void Dummy(object sender, EventArgs e)
      {
      }

      public void DoEvt() => this.Evt((object) null, (EventArgs) null);

      public ManagerTests.TestEnum EnumProp
      {
        get => this._EnumProp;
        set => this._EnumProp = value;
      }

      public bool BoolProp
      {
        get => this._BoolProp;
        set => this._BoolProp = value;
      }
    }

    private class DDLObject
    {
      private string _Current = "bar";

      public string Current
      {
        get => this._Current;
        set => this._Current = value;
      }
    }

    private enum Dings
    {
      [EnumLabel("Foo")] ValFoo,
      bar,
      [EnumLabel("Bing")] ValBing,
    }

    private class EnumDDLObject
    {
      private ManagerTests.Dings _Current = ManagerTests.Dings.bar;

      public ManagerTests.Dings Current
      {
        get => this._Current;
        set => this._Current = value;
      }
    }
  }
}
