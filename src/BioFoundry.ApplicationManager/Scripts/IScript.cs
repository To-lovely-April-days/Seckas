using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public interface IScript
    {
        string Text { get; }

        string Name { get; set; }

        ScriptLanguage Language { get; }
    }
}
