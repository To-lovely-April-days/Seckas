using BioFoundry.Model.Share;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using TestModel.Login.Model;

namespace BioFoundry.Model.IController
{
    //3种写法
    //1.不写-走默认
    //2.写标签，不设置host--走默认  [ApiBaseUri()]
    //3.定制host    [ApiBaseUri( myUriHost:"https://baidu.com")] 
    [RefitSetAttribute(isNotAuthHead =true)]
    public interface ILoginController
    { 
        //[Get("/GetTestResponse")]
        //Task<IEnumerable<ResponseModel>> GetTestResponse(string username, string password);

        //[Post("/PostTestResponse")]
        //Task<IEnumerable<ResponseModel>> PostTestResponse(RequestModel requestModel);

        //jwt 
        [Get(Suffix.Token)]
        Task<MessageModel<string>> GetJwtStr(RequestModel requestModel);

    }
}
