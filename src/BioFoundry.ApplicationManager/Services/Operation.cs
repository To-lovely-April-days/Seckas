using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class Operation
    {
        public Action DoAction { get; set; }

        public Action UndoAction { get; set; }

        public DateTime Time { get; set; }

        public Operation()
        {
            Time = DateTime.Now;
        }

        public Operation(Action doAction, Action undoAction)
            : this()
        {
            DoAction = doAction;
            UndoAction = undoAction;
        }

        public virtual void Do()
        {
            if (DoAction != null)
            {
                DoAction();
            }
        }

        public virtual void Undo()
        {
            if (UndoAction != null)
            {
                UndoAction();
            }
        }
    }
}
