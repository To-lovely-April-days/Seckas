
// Type: Sagian.Controls.PageCancelEventArgs




using Sagian.TestingFramework;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PageCancelEventArgs : CancelEventArgs
  {
    public readonly WizardPage page;

    public PageCancelEventArgs(WizardPage page) => this.page = page;

    public WizardPage Page => this.page;
  }
}
