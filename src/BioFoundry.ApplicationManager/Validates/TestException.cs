using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Validates
{
    public class TestException : Exception
    {
        public TestException(string msg, Exception innerException)
            : base(msg, innerException)
        {
        }
    }
}
