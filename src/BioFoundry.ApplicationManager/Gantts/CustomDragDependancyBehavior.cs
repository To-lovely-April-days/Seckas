using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls.Scheduling;
using Telerik.Windows.Core;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class CustomDragDependancyBehavior : SchedulingLinkBehavior
    {
        protected override bool CanStartLink(SchedulingLinkState state)
        {
            return false;
        }

        protected override void Link(SchedulingLinkState state)
        {
        }

        protected override void LinkCanceled(SchedulingLinkState state)
        {
        }

        protected override PlatformIndependentFreezable CreateInstanceOverride()
        {
            return null;
        }
    }
}
