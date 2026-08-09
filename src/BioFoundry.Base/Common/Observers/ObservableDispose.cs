using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{ 
    public class ObservableDispose : IDisposable
    {
        private Action DisposeAction;

        public ObservableDispose(Action disposeAction)
        {
            DisposeAction = disposeAction;
        }

        public void Dispose()
        {
            DisposeAction();
        }
    }
}
