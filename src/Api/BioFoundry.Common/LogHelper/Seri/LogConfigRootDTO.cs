using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Common.LogHelper.Seri
{
    public class LogConfigRootDTO
    {
        /// <summary>
        /// tcp日志的host地址
        /// </summary>
        public string tcpAddressHost { set; get; }

        /// <summary>
        /// tcp日志的port地址
        /// </summary>
        public int tcpAddressPort { set; get; }

        public List<Configsinfo> ConfigsInfo { get; set; }
    }

    public class Configsinfo
    {
        public string FiedName { get; set; }
        public string FiedValue { get; set; }
    }
}
