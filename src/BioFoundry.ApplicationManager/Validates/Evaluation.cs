using BioFoundry.ApplicationManager.Variables;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Validates
{
    [XmlInclude(typeof(VariableEvaluation))]
    [XmlInclude(typeof(LoopEvaluation))]
    public class Evaluation : BindableBase
    { 

        public virtual bool Evaluate(Parameters parameters)
        {
            return false;
        }
 
    }
}
