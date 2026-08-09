using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Engine
{
    internal interface IWorkFlowLoop
    {
        SequentialWorkflow Sequence { get; set; }

        WorkFlow Parent { get; }
    }
}
