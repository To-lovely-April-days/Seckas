
// Type: Sagian.Controls.IUnknownObtainedEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class IUnknownObtainedEventArgs : EventArgs
  {
    private object siteUnknown;

    internal IUnknownObtainedEventArgs(object siteUnknown) => this.siteUnknown = siteUnknown;

    public object SiteUnknown => this.siteUnknown;
  }
}
