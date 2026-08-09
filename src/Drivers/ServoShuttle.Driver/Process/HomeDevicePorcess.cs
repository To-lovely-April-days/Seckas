using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServoShuttle.Driver.Process
{
    public class HomeDevicePorcess : InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public HomeDevicePorcess()
        {
            base.Category = 0;
            base.Name = "HomeProcess";
            //base.ImageSource = "pack://application:,,,/ServoShuttle.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "HomeProcess",
                    Description = "Executes the HomeProcess.",
                    Parameters = new Parameters
                    {
                        //Variables = new ObservableCollection<VariableBase>
                        //{
                        //    new StringVariable("Protocol")
                        //    {
                        //        HelpText = "The Protocol"
                        //    }
                        //}
                    }
                }
            };
        }

        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".HomeProcess";
            return new List<string>
            {
                item
            };
        }
    }
}
