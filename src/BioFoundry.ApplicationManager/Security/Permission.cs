using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Security
{
    public class Permission
    {
        public string Name { get; set; }

        public List<AccessLevel> DefaultForTheFollowingAccessLevels { get; set; }
    }
}
