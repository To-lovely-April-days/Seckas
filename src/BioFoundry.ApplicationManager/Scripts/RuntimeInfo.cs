using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public class RuntimeInfo
    {
        public string CurrentUser { get; set; }

        public string Role { get; set; }

        public Dictionary<string, object> ObjectBag { get; set; }

        public string BarcodeOfPlateBeingEvaluated { get; set; }

        public Action<string> LogAction { get; set; }

        public dynamic ProgramManager { get; set; }

        public dynamic Program { get; set; }

        public dynamic Database { get; set; }

        public dynamic ProcessBeingEvaluated { get; set; }

        public RuntimeInfo()
            : this(string.Empty, null)
        {
        }

        public RuntimeInfo(string currentUser, Action<string> logAction)
        {
            CurrentUser = currentUser;
            ObjectBag = new Dictionary<string, object>();
        }

        public void Trace(string text)
        {
            if (LogAction != null)
            {
                LogAction(text);
            }
        }
    }
}
