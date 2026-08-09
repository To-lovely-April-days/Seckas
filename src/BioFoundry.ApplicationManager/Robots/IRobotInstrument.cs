using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    public interface IRobotInstrument
    {
        string InstanceName { get; }

        IRobot Robot { get; }

        XRelayCommand LoadTeachPendant { get; }
    }
}
