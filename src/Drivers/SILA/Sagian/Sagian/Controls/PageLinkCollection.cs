
// Type: Sagian.Controls.PageLinkCollection




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PageLinkCollection : CollectionBase
  {
    private int _updateCount = 0;
    private bool _hasChanged = false;

    public event PageLinkEventHandler Traverse;

    public event PageLinkEventHandler Changed;

    public PageLinkCollection()
    {
    }

    public PageLinkCollection(PageLinkEventHandler changed, PageLinkEventHandler traverse)
      : this()
    {
      this.Changed += changed;
      this.Traverse += traverse;
    }

    public void BeginUpdate() => ++this._updateCount;

    public void EndUpdate()
    {
      if (this._updateCount > 0)
        --this._updateCount;
      if (this._updateCount != 0 || !this._hasChanged)
        return;
      this.OnChanged((PageLink) null);
    }

    protected internal virtual void OnChanged(PageLink item)
    {
      if (this.Changed != null && this._updateCount == 0)
      {
        this.Changed((object) this, new PageLinkEventArgs(item));
        this._hasChanged = false;
      }
      else
        this._hasChanged = true;
    }

    protected internal virtual void OnTraverse(PageLink item)
    {
      if (this.Traverse == null)
        return;
      this.Traverse((object) this, new PageLinkEventArgs(item));
    }

    protected virtual void OnPageLinkInserted(PageLink link)
    {
      if (link != null && link.Owner != this)
        link.Owner = this;
      else
        this.OnChanged(link);
    }

    protected virtual void OnPageLinkRemoved(PageLink link) => this.OnChanged((PageLink) null);

    protected override void OnClear()
    {
      base.OnClear();
      this.OnChanged((PageLink) null);
    }

    public void CopyTo(PageLinkCollection links)
    {
      if (links == null)
        return;
      links.BeginUpdate();
      try
      {
        links.Clear();
        foreach (PageLink inner in this.InnerList)
          links.Add(inner.Clone());
      }
      finally
      {
        links.EndUpdate();
      }
    }

    public void AddRange(PageLink[] links)
    {
      this.BeginUpdate();
      try
      {
        foreach (PageLink link in links)
          this.Add(link);
      }
      finally
      {
        this.EndUpdate();
        this.OnChanged((PageLink) null);
      }
    }

    public void AddLinkTo(WizardPage page) => this.Add(new PageLink(page));

    public void AddLinksTo(WizardPage[] pages)
    {
      foreach (WizardPage page in pages)
        this.AddLinkTo(page);
    }

    public bool LinkExists(WizardPage page) => this.IndexOfPage(page) >= 0;

    public int IndexOfPage(WizardPage page)
    {
      for (int Index = 0; Index < this.InnerList.Count; ++Index)
      {
        if (this[Index].TargetPage == page)
          return Index;
      }
      return -1;
    }

    public PageLink this[int Index]
    {
      get => (PageLink) this.InnerList[Index];
      set
      {
        this.InnerList[Index] = (object) value;
        this.OnPageLinkInserted(value);
      }
    }

    public int Add(PageLink value)
    {
      int num = this.InnerList.Add((object) value);
      this.OnPageLinkInserted(value);
      return num;
    }

    public void Remove(PageLink value)
    {
      this.InnerList.Remove((object) value);
      this.OnPageLinkRemoved(value);
    }

    public bool Contains(PageLink value) => this.InnerList.Contains((object) value);

    public int IndexOf(PageLink value) => this.InnerList.IndexOf((object) value);

    public void Insert(int index, PageLink value)
    {
      this.InnerList.Insert(index, (object) value);
      value.Owner = this;
      this.OnPageLinkInserted(value);
    }
  }
}
