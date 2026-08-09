
// Type: Sagian.Controls.AnimationCollection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class AnimationCollection : CollectionBase
  {
    private AnimationManager _Owner;

    public AnimationCollection(AnimationManager owner) => this._Owner = owner != null ? owner : throw new ArgumentNullException(nameof (owner), "A collection of animations must be associated with an AnimationManager.");

    public void AddRange(Animation[] animations)
    {
      foreach (Animation animation in animations)
        this.Add(animation);
    }

    public Animation this[int index]
    {
      get => (Animation) this.InnerList[index];
      set
      {
        this.InnerList[index] = (object) value;
        this._Owner.CollectionChanged();
      }
    }

    public int Add(Animation a)
    {
      int num1 = this.IndexOf(a);
      if (num1 >= 0)
        return num1;
      a.Active = true;
      int num2 = this.InnerList.Add((object) a);
      this._Owner.CollectionChanged();
      return num2;
    }

    public bool Contains(Animation a) => this.InnerList.Contains((object) a);

    public void Insert(int index, Animation a)
    {
      this._Owner.CollectionChanged();
      this.InnerList.Insert(index, (object) a);
    }

    public void Remove(Animation a)
    {
      this.InnerList.Remove((object) a);
      this._Owner.CollectionChanged();
    }

    public int IndexOf(Animation a) => this.InnerList.IndexOf((object) a);
  }
}
