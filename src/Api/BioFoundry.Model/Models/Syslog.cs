using BioFoundry.Model.Models.RootTkey;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Model.Models
{
    public class Syslog : RootEntityTkey<int>
    {
        public string IsDeleted { get; set; }
        public string Area { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Description { get; set; }
        public DateTime CreateTime { get; set; }
        public string Creater { get; set; }
        public DateTime UpdateTime { get; set; }
        public string Updater { get; set; }
        public int Type { get; set; }
    }
}
