
// Type: Sagian.Controls.PageChangeEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PageChangeEventArgs : EventArgs
  {
    private readonly WizardPage currentPage;
    private readonly WizardPage previousPage;
    private readonly bool goingBack;

    public PageChangeEventArgs(WizardPage previousPage, WizardPage currentPage, bool goingBack)
    {
      this.currentPage = currentPage;
      this.previousPage = previousPage;
      this.goingBack = goingBack;
    }

    public WizardPage CurrentPage => this.currentPage;

    public WizardPage PreviousPage => this.previousPage;

    public bool GoingBack => this.goingBack;
  }
}
