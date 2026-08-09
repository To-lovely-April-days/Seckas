
// Type: Sagian.Controls.BooleanComboBoxItemCollection




using System.Collections;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Sagian.TestingFramework.Owner("Chris Frolik")]
  public class BooleanComboBoxItemCollection : CollectionBase
  {
    private BooleanComboBox _Owner = (BooleanComboBox) null;

    public BooleanComboBox Owner => this._Owner;

    internal void SetOwner(BooleanComboBox owner) => this._Owner = owner;

    public BooleanComboBoxItem this[int index]
    {
      get => (BooleanComboBoxItem) this.List[index];
      set => this.List[index] = (object) value;
    }

    public BooleanComboBoxItem Add(string text)
    {
      BooleanComboBoxItem booleanComboBoxItem = new BooleanComboBoxItem(text);
      this.Add(booleanComboBoxItem);
      return booleanComboBoxItem;
    }

    public BooleanComboBoxItem Add(string text, CheckState cstate)
    {
      BooleanComboBoxItem booleanComboBoxItem = new BooleanComboBoxItem(text, cstate);
      this.Add(booleanComboBoxItem);
      return booleanComboBoxItem;
    }

    public BooleanComboBoxItem Add(string text, bool check) => this.Add(text, check ? CheckState.Checked : CheckState.Unchecked);

    public void AddRange(params BooleanComboBoxItem[] range)
    {
      foreach (BooleanComboBoxItem booleanComboBoxItem in range)
        this.Add(booleanComboBoxItem);
    }

    public void AddRange(BooleanComboBoxItemCollection range)
    {
      foreach (BooleanComboBoxItem booleanComboBoxItem in (CollectionBase) range)
        this.Add(booleanComboBoxItem);
    }

    public int Add(BooleanComboBoxItem item) => this.List.Add((object) item);

    public void Remove(BooleanComboBoxItem item) => this.List.Remove((object) item);

    public int IndexOf(BooleanComboBoxItem item) => this.List.IndexOf((object) item);

    protected internal virtual void OnItemChanged(BooleanComboBoxItem item)
    {
      if (this.Owner == null)
        return;
      this.Owner.Items_ItemChanged(item);
    }

    protected override void OnInsertComplete(int index, object value)
    {
      ((BooleanComboBoxItem) value).SetOwner(this);
      base.OnInsertComplete(index, value);
      if (this.Owner == null)
        return;
      this.Owner.Items_ItemAdded((BooleanComboBoxItem) value, index);
    }

    protected override void OnSetComplete(int index, object oldValue, object newValue)
    {
      ((BooleanComboBoxItem) oldValue)?.SetOwner((BooleanComboBoxItemCollection) null);
      ((BooleanComboBoxItem) newValue)?.SetOwner(this);
      base.OnSetComplete(index, oldValue, newValue);
      if (this.Owner == null)
        return;
      if (oldValue != null)
        this.Owner.Items_ItemRemoved((BooleanComboBoxItem) oldValue);
      if (newValue == null)
        return;
      this.Owner.Items_ItemAdded((BooleanComboBoxItem) newValue, index);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      ((BooleanComboBoxItem) value).SetOwner((BooleanComboBoxItemCollection) null);
      base.OnRemoveComplete(index, value);
      if (this.Owner == null)
        return;
      this.Owner.Items_ItemRemoved((BooleanComboBoxItem) value);
    }

    protected override void OnClear()
    {
      base.OnClear();
      foreach (BooleanComboBoxItem booleanComboBoxItem in (IEnumerable) this.List)
        booleanComboBoxItem.SetOwner((BooleanComboBoxItemCollection) null);
    }

    protected override void OnClearComplete()
    {
      base.OnClearComplete();
      if (this.Owner == null)
        return;
      this.Owner.Items_Cleared();
    }
  }
}
