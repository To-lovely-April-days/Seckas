
// Type: Sagian.Controls.UIContext




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public abstract class UIContext : IUserInterfaceContext
  {
    public static readonly EmptyUIContext Empty = new EmptyUIContext();

    public abstract void Recreate(ValidationErrorManager manager);
  }
}
