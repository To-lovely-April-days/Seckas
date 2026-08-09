using BioFoundry.Base.Entities;
//using BioFoundry.Base.Globals;
using BioFoundry.DataAccess.Common;
using BioFoundry.DataAccess.IServices;
using BioFoundry.DataAccess.Model;
using BioFoundry.Model.IController;
using BioFoundry.Model.Models;
using BioFoundry.Model.ViewModels.InputModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http; 
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using Unity;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace BioFoundry.DataAccess.Services
{
    public class LoginService: ILoginService
    {
        IWebDataAccess _webDataAccess;

        //public LoginService(IHttpClientFactory httpClientFactory)
        //{
        //    _httpClientFactory = httpClientFactory;
        //}

        //[Dependency]
        //public GlobalValue _globalValue { get; set; }

        private readonly ILoginController _loginController;
        private readonly IUserController _userController;
        private readonly IHttpClientFactory _httpClientFactory;
        //public LoginService(IWebDataAccess webDataAccess, ILoginController loginController,
        //    IUserController userController, IHttpClientFactory httpClientFactory)
        //{
        //    _webDataAccess = webDataAccess;
        //    _loginController=loginController;
        //    _userController = userController;
        //    _httpClientFactory= httpClientFactory;
        //}

        public LoginService()
        { 
        }
        public string Msg { get; set; }

        public async Task<bool> Login(string username, string password)
        {

            return true;
            
            //1.测试登录
            var model1 = new TestModel.Login.Model.RequestModel()
            {
                username = "test1",
                password = "123456"
            };
            var resultObj = await _loginController.GetJwtStr(model1);
            MessageBox.Show(JsonConvert.SerializeObject(resultObj));



            //2.测试增加用户
            var model = new SysUserInfoDto
            {
                uLoginName = "123",
                uLoginPWD = "123",
                uRealName = "123",
                uStatus = 0,
                DepartmentId = 0,
                uCreateTime = DateTime.Now,
                uUpdateTime = DateTime.Now,
                uLastErrTime = DateTime.Now,
                name = "123",
                sex = 0,
                birth = DateTime.Now,
                addr = "niubi",
                Dids = new List<int> { 1, 2, 3, 4 },
                uRemark = "123",
                RoleNames = new List<string> { "1", "2" },
                DepartmentName = "123", 
                RIDs = new List<int> { 12 }
              
            };
            var result1 = await _userController.AddUser(model);
            MessageBox.Show(JsonConvert.SerializeObject(result1));
            return result1.success;


            //HttpHelper httpHelper = new HttpHelper(_httpClientFactory);
            //Dictionary<string, string> dic = new Dictionary<string, string>();
            //dic.Add("username", "test1");
            //dic.Add("password", "123456");
            //var request =await httpHelper.HttpGet(dic, "http://192.168.17.164:44333/Token");

            //var response = JsonConvert.DeserializeObject<TokenResponse>(request);

            //var request1 =await httpHelper.HttpGet(null, "http://192.168.17.164:44333/api/WeatherForecast/Get", response.response);
            //var response1 = request1;

            //UserInput userInput= new UserInput() { UserName= "test1" };
            //var request2 = await httpHelper.HttpPost(JsonConvert.SerializeObject(userInput), "http://192.168.17.164:44333/api/WeatherForecast/GetUserInfo", response.response);
            //var response2= request2;
            //return true;
        }

        public async Task<bool> Login1(string username, string password)
        {
            // 请求数据接口API   Post
            // HttpContent  键值对

            //Dictionary<string, HttpContent> GetFormData = new Dictionary<string, HttpContent>
            //{
            //    { "username", new StringContent(username) },
            //    { "password", new StringContent(password) }
            //};

            //  string result = await _webDataAccess.PostDatas("api/login", _webDataAccess.GetFormData(GetFormData));

            //  var result= await _webDataAccess.GetDatas("api/WeatherForecast", false );

            // Msg = result;
            //ResultEntity<UserEntity> re = JsonSerializer.Deserialize<ResultEntity<UserEntity>>(result)!;
            //if (re != null)
            //{
            //    if (re.state == 200)
            //    {
            //        return re.data;
            //    }
            //    else
            //    {
            //        // 记录日志   异常码   500     501   其他错
            //        throw new Exception(re.exceptionMessage);
            //    }
            //}

            var token = await GetToken("test1", "123456");
            if (token != null)
            {
                //if (_globalValue.UserInfo == null)
                //{
                //    _globalValue.UserInfo = new UserEntity();
                //    _globalValue.UserInfo.UserName = username;
                //    _globalValue.UserInfo.Password = password;
                //    //_globalValue.UserInfo.token = token;
                //}
                //else
                //{
                //    _globalValue.UserInfo.UserName = username;
                //    _globalValue.UserInfo.Password = password;
                //    //_globalValue.UserInfo.token = token;
                //}

                SysUserInfo info = new SysUserInfo
                {
                    Address = "11",
                    LoginName = "test22",
                    Age = 11,
                    Birth = DateTime.Now,
                    CreateTime = DateTime.Now,
                    DepartmentId = 0,
                    DepartmentName = "aaaaaaaa",
                    Dids = new List<int> { 1, 2, 3 },
                    IsDeleted = false,
                    LastErrorTime = DateTime.Now,
                    LoginPWD = "12345",
                    Remark = "111111111111",
                    RealName = "aaaa",
                    RoleNames = new List<string>() { "aa" },
                    RIDs = new List<int> { 12 },
                    Sex = 1,
                    UpdateTime = DateTime.Now,
                    Name = "test2",
                    Status = 1,
                    ErrorCount = 8
                };

                GetUserDto user = new GetUserDto { UserName = "test1" };
                var str = JsonConvert.SerializeObject(info);
                HttpContent content = new StringContent(str);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var data = await _webDataAccess.PostDatas("api/WeatherForecast/GetUserInfo", content);
                return true;
            }
            return false;
        }




        public async Task<string> GetToken(string un, string pwd)
        {  
            var result= await _webDataAccess.GetDatas($"Token?username={un}&password={pwd}" );
      
           var token= JsonSerializer.Deserialize<TokenResponse>(result)!;
            return token.response;
        }
    }

    public class GetUserDto
    {
        public string UserName { get; set; }
    }
}



