
// Type: Sagian.Controls.BitmapHashtable




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class BitmapHashtable : DictionaryBase, IDisposable
  {
    protected virtual void Dispose(bool disposing)
    {
      if (!disposing)
        return;
      this.Clear();
    }

    ~BitmapHashtable() => this.Dispose(false);

    public void Dispose()
    {
      this.Dispose(true);
      GC.SuppressFinalize((object) this);
    }

    public Bitmap this[string key]
    {
      get => (Bitmap) this.InnerHashtable[(object) key];
      set => this.Replace(key, value);
    }

    public ICollection Keys => this.InnerHashtable.Keys;

    public ICollection Bitmaps => this.InnerHashtable.Values;

    public void Add(string key, Bitmap bitmap) => this.InnerHashtable.Add((object) key, (object) bitmap);

    public Bitmap Add(string filename)
    {
      if (this.InnerHashtable.Contains((object) filename))
        return this[filename];
      Bitmap bitmap = new Bitmap(filename);
      this.InnerHashtable[(object) filename] = (object) bitmap;
      return bitmap;
    }

    public Bitmap Add(Type type, string resource)
    {
      string key = type.ToString() + (object) '|' + resource;
      if (this.InnerHashtable.Contains((object) key))
        return this[key];
      Bitmap bitmap = new Bitmap(type, resource);
      this.InnerHashtable[(object) key] = (object) bitmap;
      return bitmap;
    }

    public void Remove(string key)
    {
      if (!this.InnerHashtable.Contains((object) key))
        return;
      this[key].Dispose();
      this.InnerHashtable.Remove((object) key);
    }

    public bool Replace(string key, Bitmap bmp)
    {
      if (this.InnerHashtable.Contains((object) key))
      {
        this[key].Dispose();
        this.InnerHashtable[(object) key] = (object) bmp;
        return true;
      }
      this.InnerHashtable[(object) key] = (object) bmp;
      return false;
    }

    public bool Contains(string key) => this.InnerHashtable.Contains((object) key);

    protected override void OnClear()
    {
      foreach (Image image in (IEnumerable) this.InnerHashtable.Values)
        image.Dispose();
      base.OnClear();
    }

    protected override void OnValidate(object key, object value)
    {
      if (!(key is string))
        throw new ArgumentException("Keys must be strings.", nameof (key));
      if (!(value is Bitmap))
        throw new ArgumentException("Only bitmaps are permitted in this collection.", nameof (value));
    }
  }
}
