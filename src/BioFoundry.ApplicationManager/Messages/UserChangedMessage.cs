using BioFoundry.ApplicationManager.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class UserChangedMessage : Message
    {
        public User OldUser { get; private set; }

        public User NewUser { get; private set; }

        public DateTime Time { get; private set; }

        public UserChangedMessage(object sender, User oldUser, User newUser)
            : base(sender)
        {
            Time = DateTime.Now;
            OldUser = oldUser;
            NewUser = newUser;
        }
    }
}
