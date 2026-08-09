
// Type: Sagian.Controls.NestedUIContext




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NestedUIContext : UIContext
  {
    private UIContext _Parent;

    public UIContext Parent => this._Parent;

    public NestedUIContext(UIContext parent) => this._Parent = parent;

    public override void Recreate(ValidationErrorManager manager) => this._Parent.Recreate(manager);

    public UIContext BaseContext
    {
      get
      {
        UIContext parent = this._Parent;
        while (parent is NestedUIContext)
          parent = ((NestedUIContext) parent).Parent;
        return parent;
      }
    }
  }
}
