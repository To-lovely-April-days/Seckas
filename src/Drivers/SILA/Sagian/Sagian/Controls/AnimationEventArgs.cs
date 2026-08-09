
// Type: Sagian.Controls.AnimationEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class AnimationEventArgs : AnimateEventArgs
  {
    private Animation _Animation;

    public Animation Animation => this._Animation;

    public AnimationEventArgs(Animation a)
      : base(a.Active)
    {
      this._Animation = a;
    }
  }
}
