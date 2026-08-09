using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Shell.Common
{
    public class TokenManager
    {
        public bool isExp = true;

        public DateTime GetPrevTime = new DateTime();
        public string TokenStr { get; set; }

    }
}
