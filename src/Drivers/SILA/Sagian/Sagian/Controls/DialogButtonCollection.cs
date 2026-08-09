
// Type: Sagian.Controls.DialogButtonCollection




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class DialogButtonCollection : CollectionBase
  {
    private DialogButtonManager owner;

    public DialogButtonCollection(DialogButtonManager owner) => this.owner = owner;

    public DialogButton this[int index]
    {
      get => (DialogButton) this.InnerList[index];
      set => this.InnerList[index] = (object) value;
    }

    public void AddRange(DialogButton[] buttons)
    {
      foreach (DialogButton button in buttons)
        this.Add(button);
    }

    public int Add(DialogButton button)
    {
      if (button == null)
        throw new ArgumentNullException(nameof (button));
      this.owner.AddButton(button.Button);
      return this.InnerList.Add((object) button);
    }

    public int Add(Button button) => this.Add(new DialogButton(button));

    public void Remove(Button button)
    {
      int index = this.IndexOf(button);
      if (index < 0)
        return;
      this.owner.RemoveButton(button);
      this.RemoveAt(index);
    }

    public void Remove(DialogButton button)
    {
      this.owner.RemoveButton(button.Button);
      this.InnerList.Remove((object) button);
    }

    public int IndexOf(Button button)
    {
      int num = 0;
      foreach (DialogButton inner in this.InnerList)
      {
        if (inner.Button == button)
          return num;
        ++num;
      }
      return -1;
    }

    public int IndexOf(DialogButton button) => this.InnerList.IndexOf((object) button);

    protected override void OnInsert(int index, object value)
    {
      if (value is DialogButton dialogButton)
      {
        dialogButton.owner = this;
        this.owner.AddButton(dialogButton.Button);
      }
      base.OnInsert(index, value);
    }

    protected override void OnRemove(int index, object value)
    {
      if (value is DialogButton dialogButton)
      {
        dialogButton.owner = (DialogButtonCollection) null;
        this.owner.RemoveButton(dialogButton.Button);
      }
      base.OnRemove(index, value);
    }

    internal void ButtonChanged(Button oldButton, Button newButton)
    {
      this.owner.RemoveButton(oldButton);
      this.owner.AddButton(newButton);
    }
  }
}
