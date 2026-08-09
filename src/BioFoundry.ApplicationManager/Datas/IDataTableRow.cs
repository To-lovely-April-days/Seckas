using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public interface IDataTableRow
    {
        string rowid { get; set; }

        string TableName { get; }
    }
}
