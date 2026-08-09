using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    internal interface ISqlLengthAttribute
    {
        string AsCheckListItem();

        int DefaultLength { get; }
    }
}
