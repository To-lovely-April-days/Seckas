using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class ReflectedObject
    {
        public object Parent { get; set; }

        public string Name { get; set; }

        public string Path { get; set; }

        public object Attribute { get; set; }

        public object TheObject => Parent.GetType().GetProperty(Name).GetValue(Parent, null);
    }
}
