using BioFoundry.Common.Helper;
using BioFoundry.Extensions.Authorizations.Helpers;
using BioFoundry.IServices;
using BioFoundry.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace BioFoundry.Api.Controllers
{
    /// <summary>
    /// 登录
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ISysUserInfoServices _sysUserInfoServices;

        /// <summary>
        /// 构造函数注入
        /// </summary>
        /// <param name="sysUserInfoServices"></param>
        public LoginController(ISysUserInfoServices sysUserInfoServices)
        {
            _sysUserInfoServices=sysUserInfoServices;
        }

        /// <summary>
        /// 获取JWT的方法,仅供测试使用
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pass"></param>
        /// <returns></returns>
        [HttpGet(Name ="Token")]
        //[Route("/Token")]
        public async Task<MessageModel<string>> GetJwtStr(string username,string password)
        {
            string jwtStr = string.Empty;
            bool success = false;

            var user = await _sysUserInfoServices.GetUserRoleNameStr(username, MD5Helper.MD5Encrypt32(password));
            if (user!=null)
            {
                TokenModelJwt tokenModel = new TokenModelJwt { Uid = 1, Role = user };

                jwtStr = JwtHelper.IssueJwt(tokenModel);
                success = true;
            }
            else
            {
                jwtStr = "login fail!!!";
            }

            return new MessageModel<string>()
            {
                success = success,
                msg = success ? "获取成功" : "获取失败",
                response = jwtStr
            };
        }
    }
}
