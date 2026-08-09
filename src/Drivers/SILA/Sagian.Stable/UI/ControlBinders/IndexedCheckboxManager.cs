// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.UI.ControlBinders.IndexedCheckboxManager
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Windows.Forms;

namespace Sagian.Stable.UI.ControlBinders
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
      ControlBinder controlBinder)
      : base((object) null, (ControlBindingHost) controlBinder)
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
      this.Host.UpdateControls();
    }

    protected override void UpdateControl()
    {
      bool flag = this.GetIndexedBool(this.Index);
      this.CheckBox.Checked = this.CheckedIsTrue ? flag : !flag;
    }
  }
}
