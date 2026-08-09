
// Type: Sagian.Controls.ValidateFailedEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ValidateFailedEventArgs
  {
    private string invalidText;
    private bool dismissDialog = false;

    internal ValidateFailedEventArgs(string invalidText) => this.invalidText = invalidText;

    public string InvalidText => this.invalidText;

    public bool DismissDialog
    {
      get => this.dismissDialog;
      set => this.dismissDialog = value;
    }
  }
}
