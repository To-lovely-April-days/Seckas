
// Type: Sagian.Controls.SineAnimation




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class SineAnimation : Animation
  {
    public SineAnimation(AnimationManager owner)
      : base(owner)
    {
    }

    public override double Value => (1.0 - Math.Cos(base.Value * Math.PI)) * 0.5;
  }
}
