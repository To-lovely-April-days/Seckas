
// Type: Sagian.Controls.PageEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PageEventArgs : EventArgs
  {
    private readonly WizardPage page;

    public PageEventArgs(WizardPage page) => this.page = page;

    public WizardPage Page => this.page;
  }
}
