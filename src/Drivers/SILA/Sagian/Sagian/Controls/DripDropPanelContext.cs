
// Type: Sagian.Controls.DripDropPanelContext




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class DripDropPanelContext : UIContext
  {
    public DripDropPanel Panel;
    public bool Expanded;

    public bool Collapsed => !this.Expanded;

    public DripDropPanelContext(DripDropPanel panel)
      : this(panel, true)
    {
    }

    private DripDropPanelContext(DripDropPanel panel, bool expanded)
    {
      this.Panel = panel;
      this.Expanded = expanded;
    }

    private bool ChangeAnimationFlag(bool animate)
    {
      if (this.Panel.Parent is DripDropContainer)
      {
        bool animatePanels = ((DripDropContainer) this.Panel.Parent).AnimatePanels;
        ((DripDropContainer) this.Panel.Parent).AnimatePanels = animate;
        return animatePanels;
      }
      bool animate1 = this.Panel.Animate;
      this.Panel.Animate = animate;
      return animate1;
    }

    public override void Recreate(ValidationErrorManager manager)
    {
      bool animate = this.ChangeAnimationFlag(false);
      try
      {
        this.Panel.IsCollapsed = this.Collapsed;
      }
      finally
      {
        this.ChangeAnimationFlag(animate);
      }
    }

    public override bool Equals(object obj) => obj is DripDropPanelContext ? ((DripDropPanelContext) obj).Panel == this.Panel : base.Equals(obj);

    public override int GetHashCode() => this.Panel.GetHashCode();
  }
}
