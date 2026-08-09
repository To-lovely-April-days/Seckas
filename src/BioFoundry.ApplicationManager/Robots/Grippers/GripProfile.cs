using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class GripProfile //: BindableBase
    {
        public string Name { get; set; }

        public int OpenPosition { get; set; }

        public int ClosedPosition { get; set; }

        public GripProfile(string name, int openPosition, int closedPosition)
        {
            Name = name;
            OpenPosition = openPosition;
            ClosedPosition = closedPosition;
        }

        public GripProfile()
        {
        }
    }
}
