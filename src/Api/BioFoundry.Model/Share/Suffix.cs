using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Model.Share
{
    /// <summary>
    /// api路径，和swagger保持一致，斜杠“/”开头
    /// </summary>
    public static class Suffix
    {
        #region Login 对应BioFoundry.Api下的控制器名

        public  const string Token = "/api/Login/Token";

        #endregion

        #region User
        public const string AddUser = "/api/User/AddUser";
        #endregion
    }
}
