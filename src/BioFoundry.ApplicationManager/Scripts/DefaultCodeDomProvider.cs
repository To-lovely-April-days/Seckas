using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public class DefaultCodeDomProvider : ICodeDomProvider
    {
        public CodeDomProvider GetProvider(string language)
        {
            return CodeDomProvider.CreateProvider(language, new Dictionary<string, string> { { "CompilerVersion", "v4.0" } });
        }
    }

}
