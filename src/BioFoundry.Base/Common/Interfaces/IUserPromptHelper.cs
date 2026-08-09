using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public interface IUserPromptHelper
    {
        Func<bool> ConfirmOkToClose { get; }

        bool OkToClose { get; set; }
    }
}
