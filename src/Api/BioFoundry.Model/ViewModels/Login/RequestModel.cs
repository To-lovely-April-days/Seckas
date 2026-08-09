using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestModel.Login.Model
{
    public class RequestModel
    {
        public string username { get; set; }
        public string password { get; set; }

        public DateTime Times { get; set; }
        public string? SomeThings { get; set; }

    }

}
