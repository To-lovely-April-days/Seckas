using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JAKA.Zu.Driver.Common
{
    public class CommonHelper
    {
        public static string GetReturnType(int key)
        {
            return Enum.GetName(typeof(ReturnType), key);
        }
         
    }
}
