using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Programes
{
    public interface IProgramsFilter
    {
        IEnumerable<string> FilterPrograms(IEnumerable<string> programs);
    }
}
