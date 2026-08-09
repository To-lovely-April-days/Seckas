
// Type: Sagian.Controls.ComboBoxItemCollection




using System;
using System.Collections;

namespace Sagian.Controls
{
  public class ComboBoxItemCollection : IEnumerable
  {
    private PowerComboBox _Owner;
    private Hashtable _InnerHashtable;

    public ComboBoxItemCollection(PowerComboBox owner)
    {
      this._Owner = owner != null ? owner : throw new ArgumentNullException(nameof (owner), "Owner cannot be null.");
      this._InnerHashtable = new Hashtable();
    }

    public PowerComboBox Owner => this._Owner;

    public void Clear()
    {
      this._InnerHashtable = new Hashtable();
      this._Owner.SelectedItem = (ComboBoxItem) null;
      this._Owner.OnItemsChanged();
    }

    public ComboBoxItem this[string text] => (ComboBoxItem) this._InnerHashtable[(object) text.ToLower()];

    public bool Contains(string text) => text != null && this._InnerHashtable.ContainsKey((object) text.ToLower());

    public ComboBoxItem Add(string text) => this.Add(text, (object) null);

    public ComboBoxItem Add(string text, object tag)
    {
      string lower = text.ToLower();
      if (this._InnerHashtable.ContainsKey((object) lower))
        throw new Exception(string.Format("The PowerComboBox already contains an item with the text \"{0}\".", (object) text));
      ComboBoxItem comboBoxItem = new ComboBoxItem(this._Owner, text, tag);
      this._InnerHashtable[(object) lower] = (object) comboBoxItem;
      this._Owner.OnItemsChanged();
      return comboBoxItem;
    }

    public void Remove(string text)
    {
      if (text == null)
        return;
      this.Remove(this[text]);
    }

    public void Remove(ComboBoxItem item)
    {
      if (item == null)
        return;
      if (item == this._Owner.SelectedItem)
        this._Owner.SelectedItem = (ComboBoxItem) null;
      this._InnerHashtable.Remove((object) item.Text.ToLower());
      this._Owner.OnItemsChanged();
    }

    IEnumerator IEnumerable.GetEnumerator() => this._InnerHashtable.Values.GetEnumerator();
  }
}
