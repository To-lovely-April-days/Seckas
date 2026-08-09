using AutoMapper;
using BioFoundry.Common.Helper;
using BioFoundry.Common.HttpContextUser;
using BioFoundry.IServices;
using BioFoundry.Model;
using BioFoundry.Model.Models;
using BioFoundry.Model.ViewModels.InputModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BioFoundry.Api.Controllers
{
    /// <summary>
    /// 用户管理
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ISysUserInfoServices _sysUserInfoServices;
        private readonly IUser _user;
        private readonly IMapper _mapper;
        /// <summary>
        /// 构造函数
        /// </summary>
        public UserController(IUser user, IMapper mapper, ISysUserInfoServices sysUserInfoServices)
        {
            _user=user;
            _mapper=mapper;
            _sysUserInfoServices=sysUserInfoServices;
        }

        /// <summary>
        /// 添加用户
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "AddUser")]
        //[Route("/AddUser")]
        public async Task<MessageModel<string>> AddUser([FromBody] SysUserInfoDto sysUserInfo)
        {
            var data=new MessageModel<string>();
            sysUserInfo.uLoginPWD= MD5Helper.MD5Encrypt32(sysUserInfo.uLoginPWD);
            sysUserInfo.uRemark = _user.Name;

            var id = _sysUserInfoServices.Add(new SysUserInfo
            {
                LoginPWD = sysUserInfo.uLoginPWD,
                LoginName = sysUserInfo.uLoginName,
                RealName = sysUserInfo.uRemark,
                Status = sysUserInfo.uStatus,
                DepartmentId = sysUserInfo.DepartmentId,
                Remark = sysUserInfo.uRemark,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                LastErrorTime = DateTime.Now,
                ErrorCount = sysUserInfo.uErrorCount,
                Name = sysUserInfo.name,
                Sex = sysUserInfo.sex,
                Age = sysUserInfo.age,
                Birth = sysUserInfo.birth,
                Address = sysUserInfo.addr,
                IsDeleted = false
            }).Result;

            //mapper写法
            //var ss = _sysUserInfoServices.Add(_mapper.Map<SysUserInfo>(new SysUserInfo
            //{
            //    LoginPWD = sysUserInfo.uLoginPWD,
            //    LoginName = sysUserInfo.uLoginName,
            //    RealName = sysUserInfo.uRemark,
            //    Status = sysUserInfo.uStatus,
            //    DepartmentId = sysUserInfo.DepartmentId,
            //    Remark = sysUserInfo.uRemark,
            //    CreateTime = DateTime.Now,
            //    UpdateTime = DateTime.Now,
            //    LastErrorTime = DateTime.Now,
            //    ErrorCount = sysUserInfo.uErrorCount,
            //    Name = sysUserInfo.name,
            //    Sex = sysUserInfo.sex,
            //    Age = sysUserInfo.age,
            //    Birth = sysUserInfo.birth,
            //    Address = sysUserInfo.addr,
            //    IsDeleted = false
            //})).Result;


            data.success = id > 0;
            if (data.success)
            {
                data.response = id.ObjToString();
                data.msg = "添加成功";
            }

            return data;
        }
    }
}
