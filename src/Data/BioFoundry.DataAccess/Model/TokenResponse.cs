using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.DataAccess.Model
{
    public class TokenResponse
    {
        //{"status":200,"success":true,"msg":"获取成功","msgDev":null,"response":"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJqdGkiOiIxIiwiaWF0IjoiMTY2NDQzNzMzMCIsIm5iZiI6IjE2NjQ0MzczMzAiLCJleHAiOiIxNjY0NDM4MzMwIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9leHBpcmF0aW9uIjoiMjAyMi85LzI5IDE1OjU4OjUwIiwiaXNzIjoiQmlvRm91bmRyeS5BcGkiLCJhdWQiOiJiYSIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvcm9sZSI6IiJ9.dEx7tAAlRgaj6f93g-U3BzVW5O37rti0eVQWACjDuEY"}
        public int status { get; set; }
        public bool success { get; set; }
        public string msg { get; set; }

        public string msgDev { get; set; }


        public string response { get; set; }
    }
}
