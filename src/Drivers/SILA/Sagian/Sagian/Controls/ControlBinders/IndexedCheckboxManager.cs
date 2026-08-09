
// Type: Sagian.Controls.ControlBinders.IndexedCheckboxManager




using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
{
  [Owner("Jason Parkhurst")]
  public class IndexedCheckboxManager : ControlManager
  {
    private bool CheckedIsTrue;
    private GetIndexedBoolHandler GetIndexedBool;
    private SetIndexedBoolHandler SetIndexedBool;
    private CheckBox CheckBox;
    private int Index;

    public IndexedCheckboxManager(
      GetIndexedBoolHandler getIndexedBool,
      SetIndexedBoolHandler setIndexedBool,
      CheckBox checkBox,
      int index,
      bool checkedIsTrue,
      ControlBinder ControlBinder)
      : base((object) null, ControlBinder)
    {
      this.CheckBox = checkBox;
      this.CheckedIsTrue = checkedIsTrue;
      this.GetIndexedBool = getIndexedBool;
      this.SetIndexedBool = setIndexedBool;
      this.Index = index;
      checkBox.Click += new EventHandler(this.CheckboxClicked);
    }

    public override void Unhook() => this.CheckBox.Click -= new EventHandler(this.CheckboxClicked);

    private void CheckboxClicked(object sender, EventArgs e)
    {
      this.SetIndexedBool(this.Index, this.CheckedIsTrue ? this.CheckBox.Checked : !this.CheckBox.Checked);
      this.ControlMan.UpdateControls();
    }

    protected override void UpdateControl()
    {
      bool flag = this.GetIndexedBool(this.Index);
      this.CheckBox.Checked = this.CheckedIsTrue ? flag : !flag;
    }
  }
}
