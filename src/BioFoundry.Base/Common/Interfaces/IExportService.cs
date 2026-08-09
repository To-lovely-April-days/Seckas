using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    /// <summary>
    /// 导出服务接口
    /// </summary>
    public interface IExportService
    {
        string Name { get; set; }

        void Export(string fileName = "");
    }
}
