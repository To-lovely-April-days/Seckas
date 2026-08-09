using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Variables
{
    internal class VariableTextFormatException : ApplicationException
    {
        public VariableTextFormatException(string message)
            : base(message)
        {
        }
    }
}
