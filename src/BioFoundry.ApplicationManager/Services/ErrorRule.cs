using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class ErrorRule : BindableBase
    {
        private ErrorAction ActionPrivate;

        private bool RunProcedurePrivate;

        private bool ProcedureToRunPrivate;

        private bool RunScriptPrivate;

        private string ScriptToRunPrivate;

        public ErrorAction Action
        {
            get
            {
                return ActionPrivate;
            }
            set
            {
               SetProperty(ref ActionPrivate, value);
            }
        }

        public bool RunProcedure
        {
            get
            {
                return RunProcedurePrivate;
            }
            set
            {
                SetProperty(ref RunProcedurePrivate, value);
            }
        }

        public bool ProcedureToRun
        {
            get
            {
                return ProcedureToRunPrivate;
            }
            set
            {
                SetProperty(ref ProcedureToRunPrivate, value);
            }
        }

        public bool RunScript
        {
            get
            {
                return RunScriptPrivate;
            }
            set
            {
                SetProperty(ref RunScriptPrivate, value);
            }
        }

        public string ScriptToRun
        {
            get
            {
                return ScriptToRunPrivate;
            }
            set
            {
                SetProperty(ref ScriptToRunPrivate, value);
            }
        }
    }
}
