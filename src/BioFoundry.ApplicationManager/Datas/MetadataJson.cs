using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class MetadataJson
    {
        public string ColorCode { get; set; } = "#FFA0A0A0";


        public string UserLabel { get; set; } = "";


        public string ValidationHash { get; set; } = "";


        public string JsonBlob { get; set; }

        public string PrimaryPlateProcessName { get; set; } = "";


        public bool IsJsonBlobCompressed { get; set; }
    }
}
