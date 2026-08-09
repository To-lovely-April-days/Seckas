
// Type: Sagian.Controls.PageLinkEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PageLinkEventArgs : EventArgs
  {
    public PageLink Link = (PageLink) null;

    public PageLinkEventArgs(PageLink link) => this.Link = link;
  }
}
