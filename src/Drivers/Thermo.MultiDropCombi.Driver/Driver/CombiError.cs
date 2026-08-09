using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thermo.MultiDropCombi.Driver.Driver
{
    public class CombiError
    {


        public int ErrorCode { get; private set; }



        public string ErrorMessage { get; set; }



        public string SuggestedAction { get; set; }



        public CombiError(int code)
        {
            ErrorCode = code;
        }



        public override string ToString()
        {
            return string.Concat(new string[]
            {
                ErrorMessage,
                "(",
                ErrorCode.ToString(),
                ") Suggested Action: ",
                SuggestedAction
            });
        }
    }
}
