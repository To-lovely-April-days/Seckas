using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ErrorResponseMessage : Message
    {
        public ErrorResponse Response { get; set; }

        public ErrorResponseMessage(object sender, ErrorResponse response)
            : base(sender)
        {
            Response = response;
        }
    }

}
