using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Engine
{
    public class SimulatedErrorException : Exception
    {
        public SimulatedErrorException(string message)
            : base(message)
        {
        }

        public SimulatedErrorException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
