using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    public class LogFactory
    {
        public void BuildLogs()
        {
            foreach (ILogger instance in BootStrapper.GetInstances<ILogger>())
            {
                Log.RegisterLogger(instance);
            }
        }
    }
}
