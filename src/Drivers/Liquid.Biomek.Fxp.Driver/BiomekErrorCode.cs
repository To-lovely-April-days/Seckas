using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liquid.Biomek.Fxp.Driver
{
    public enum BiomekErrorCode
    {
        None,
        FxBusy,
        FxFail,
        FxMutexUsed,
        FxMutexFailed,
        FxInvalidProject,
        FxInvalidName,
        FxNoWorkspace,
        FxNoMethod,
        FxCantOpen,
        FxNoFile,
        FxInvalidWkspContents,
        FxMRU,
        FxNoVarOverride,
        FxUnknown,
    }
}
