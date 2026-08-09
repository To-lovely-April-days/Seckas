using BioFoundry.ApplicationManager.Processes;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class DeadlockBase : BindableBase
    { 
        public string Name { get; set; }

        public string PreviousName { get; set; }

        public string Description { get; set; }

        private bool _PreventThisDeadlock = true;
        public bool PreventThisDeadlock
        {
            get
            {
                return _PreventThisDeadlock;
            }
            set
            {
               SetProperty(ref _PreventThisDeadlock, value);
            }
        }
         

        public virtual bool DeadlockWillOccur(InstrumentProcess currentProcess, InstrumentProcess nextProcess, WorkcellProcess assay)
        {
            throw new NotImplementedException();
        }

        public virtual bool DeadlockHasOccurred(InstrumentProcess currentProcess, InstrumentProcess nextProcess, WorkcellProcess assay, out DeadlockResolution resolution)
        {
            throw new NotImplementedException();
        }

         
    }
}
