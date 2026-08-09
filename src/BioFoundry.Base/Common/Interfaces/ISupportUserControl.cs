using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.Base.Common
{
    public interface ISupportUserControl
    {
        string Caption { get; }

        ICommand Command { get; set; }

        object Context { get; set; }

        int Index { get; set; }

        bool IsASupportTool { get; }
    }
    public interface ISupportUserControl<T> : ISupportUserControl
    {
    }
}
