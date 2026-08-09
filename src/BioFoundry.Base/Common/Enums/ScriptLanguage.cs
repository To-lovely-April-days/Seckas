using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum ScriptLanguage
    {
        [Description("C#")]
        CSharp,
        [Description("Visual Basic")]
        VisualBasic,
        [Description("Javascript")]
        Javascript,
        [Description("Python")]
        Python
    }
}
