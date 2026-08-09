
// Type: Sagian.Controls.ImageMenuItemCollection




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ImageMenuItemCollection : IList, ICollection, IEnumerable
  {
    private Menu.MenuItemCollection _owner;

    public ImageMenuItemCollection(Menu.MenuItemCollection owner) => this._owner = owner;

    public void AddRange(ImageMenuItem[] items)
    {
      foreach (ImageMenuItem imageMenuItem in items)
        this.Add(imageMenuItem);
    }

    public ImageMenuItem Add(string text, EventHandler onClick)
    {
      ImageMenuItem imageMenuItem = new ImageMenuItem();
      imageMenuItem.Text = text;
      imageMenuItem.Click += onClick;
      this.Add(imageMenuItem);
      return imageMenuItem;
    }

    public ImageMenuItem Add(string text, int imageIndex, EventHandler onClick)
    {
      ImageMenuItem imageMenuItem = new ImageMenuItem();
      imageMenuItem.Text = text;
      imageMenuItem.ImageIndex = imageIndex;
      imageMenuItem.Click += onClick;
      this.Add(imageMenuItem);
      return imageMenuItem;
    }

    public ImageMenuItem Add(string text)
    {
      ImageMenuItem imageMenuItem = new ImageMenuItem();
      imageMenuItem.Text = text;
      this.Add(imageMenuItem);
      return imageMenuItem;
    }

    public ImageMenuItem this[int Index] => (ImageMenuItem) this._owner[Index];

    public int Add(ImageMenuItem value) => this._owner.Add((MenuItem) value);

    public void Remove(ImageMenuItem value) => this._owner.Remove((MenuItem) value);

    public bool Contains(ImageMenuItem value) => this._owner.Contains((MenuItem) value);

    public int IndexOf(ImageMenuItem value) => this._owner.IndexOf((MenuItem) value);

    public void Insert(int index, ImageMenuItem value) => this._owner.Add(index, (MenuItem) value);

    public void CopyTo(Array array, int index)
    {
    }

    public bool IsSynchronized => true;

    public int Count => this._owner.Count;

    public object SyncRoot => (object) null;

    public IEnumerator GetEnumerator() => this._owner.GetEnumerator();

    public void RemoveAt(int index) => this._owner.RemoveAt(index);

    void IList.Insert(int index, object value)
    {
      if (!(value is ImageMenuItem))
        throw new ArgumentException(nameof (value));
      this.Insert(index, (ImageMenuItem) value);
    }

    void IList.Remove(object value)
    {
      if (!(value is ImageMenuItem))
        throw new ArgumentException(nameof (value));
      this.Remove((ImageMenuItem) value);
    }

    bool IList.Contains(object value) => this._owner.Contains((MenuItem) value);

    public void Clear() => this._owner.Clear();

    int IList.IndexOf(object value) => value is ImageMenuItem ? this.IndexOf((ImageMenuItem) value) : throw new ArgumentException(nameof (value));

    int IList.Add(object value) => value is ImageMenuItem ? this.Add((ImageMenuItem) value) : throw new ArgumentException(nameof (value));

    public bool IsReadOnly => false;

    object IList.this[int index]
    {
      get => (object) this[index];
      set
      {
      }
    }

    public bool IsFixedSize => false;
  }
}
