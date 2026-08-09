using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public interface ICodeDomProvider
    {
        CodeDomProvider GetProvider(string language);
    }
}
