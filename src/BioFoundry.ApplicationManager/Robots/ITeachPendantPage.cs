using BioFoundry.ApplicationManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    public interface ITeachPendantPage
    {
        string Title { get; }

        object Content { get; }

        TeachPendantViewModel MasterTeachPendantViewModel { get; set; }
    }
}
