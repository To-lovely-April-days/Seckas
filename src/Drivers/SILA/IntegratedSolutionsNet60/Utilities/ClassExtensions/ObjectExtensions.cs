using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Utilities.ClassExtensions
{
    public static class ObjectExtensions
    {
        public static int ConvertToInt32(this object value)
        {
            return GeneralUtilities.ConvertToInt32(value);
        }
    }
}
