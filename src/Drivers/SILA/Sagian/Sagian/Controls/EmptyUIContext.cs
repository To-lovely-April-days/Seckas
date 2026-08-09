
// Type: Sagian.Controls.EmptyUIContext




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public sealed class EmptyUIContext : UIContext
  {
    internal EmptyUIContext()
    {
    }

    public override void Recreate(ValidationErrorManager manager)
    {
    }
  }
}
