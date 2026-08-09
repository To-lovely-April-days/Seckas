
// Type: Sagian.Controls.LinkHash




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class LinkHash
  {
    private ArrayList MyLinks;
    private int hashNum;

    public LinkHash()
    {
      this.MyLinks = new ArrayList();
      this.hashNum = 0;
    }

    public int Count => this.MyLinks.Count;

    public int AddLink(int startingPos, Delegate func, object[] args)
    {
      this.MyLinks.Add((object) new LinkRecord(this.hashNum++, startingPos, func, args, (object) null));
      return this.hashNum;
    }

    public int AddLink(int startingPos, object spareInfo)
    {
      this.MyLinks.Add((object) new LinkRecord(this.hashNum++, startingPos, (Delegate) null, (object[]) null, spareInfo));
      return this.hashNum;
    }

    public int GetID(int startingPos)
    {
      foreach (LinkRecord link in this.MyLinks)
      {
        if (link.StartingPosition == startingPos)
          return link.Hash;
      }
      return -1;
    }

    public LinkRecord GetByStartingPos(int startingPos)
    {
      foreach (LinkRecord link in this.MyLinks)
      {
        if (link.StartingPosition == startingPos)
          return link;
      }
      return (LinkRecord) null;
    }

    public LinkRecord GetByHashNumber(int Hash)
    {
      foreach (LinkRecord link in this.MyLinks)
      {
        if (link.Hash == Hash)
          return link;
      }
      return (LinkRecord) null;
    }

    public LinkRecord this[int index]
    {
      get => index < this.MyLinks.Count ? (LinkRecord) this.MyLinks[index] : (LinkRecord) null;
      set
      {
        if (index >= this.MyLinks.Count)
          return;
        this.MyLinks[index] = (object) value;
      }
    }

    public void Remove(LinkRecord link) => this.MyLinks.Remove((object) link);

    public void RemoveAt(int hash)
    {
      foreach (LinkRecord link in this.MyLinks)
      {
        if (link.Hash == hash)
          this.MyLinks.Remove((object) link);
      }
    }

    public void Clear() => this.MyLinks.Clear();
  }
}
