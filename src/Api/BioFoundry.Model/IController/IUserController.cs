using BioFoundry.Model.Share;
using BioFoundry.Model.ViewModels.InputModels;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Model.IController
{ 
    public interface IUserController
    {

        [Post(Suffix.AddUser)]
        //[Headers("Authorization: Bearer")]
        Task<MessageModel<string>> AddUser(SysUserInfoDto sysUserInfo);

        
        }
}
