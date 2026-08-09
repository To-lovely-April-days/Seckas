
// Type: Sagian.Controls.Testing.TestingError




using Sagian.TestingFramework;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingError
  {
    private string _Text = string.Empty;

    public string Text => this._Text;

    public TestingError(string text) => this._Text = text;

    public override string ToString() => this.Text;
  }
}
