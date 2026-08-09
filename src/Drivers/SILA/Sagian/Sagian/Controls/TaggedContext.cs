
// Type: Sagian.Controls.TaggedContext




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class TaggedContext : UIContext
  {
    public object Tag;

    public TaggedContext(object tag) => this.Tag = tag;

    public override void Recreate(ValidationErrorManager manager)
    {
    }

    public override bool Equals(object obj) => obj is TaggedContext ? ((TaggedContext) obj).Tag.Equals(this.Tag) : base.Equals(obj);

    public override int GetHashCode() => this.Tag.GetHashCode();
  }
}
