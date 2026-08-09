using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BioFoundry.DataAccess.IServices;
using BioFoundry.Model.IController;

namespace BioFoundry.Shell.Common
{
    class AuthHeaderHandler : DelegatingHandler
    {
        private ILoginController _loginController;
        private TokenManager _tokenManager;

        public AuthHeaderHandler(ILoginController loginController, TokenManager tokenManager)
        {
            _loginController = loginController;
            _tokenManager = tokenManager;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //"https://localhost:5001/TokenCopy" 

            //注意顺序
            if (String.IsNullOrWhiteSpace(_tokenManager.TokenStr) || _tokenManager.isExp)
            { 
                var model = new TestModel.Login.Model.RequestModel()
                {
                    username = "test1",
                    password = "123456"
                };
                var resultObj = await _loginController.GetJwtStr(model);
                string token = resultObj.response;

                _tokenManager.TokenStr = resultObj.response;
                _tokenManager.isExp = false;
                _tokenManager.GetPrevTime = DateTime.Now;
                //过期时间

            }

            //potentially refresh token here if it has expired etc.

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenManager.TokenStr);
            //request.Headers.Add("X-Tenant-Id", tenantProvider.GetTenantId());

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }


        //private readonly IAuthTokenStore authTokenStore;

        //public AuthHeaderHandler(IAuthTokenStore authTokenStore)
        //{ 
        //    this.authTokenStore = authTokenStore ?? throw new ArgumentNullException(nameof(authTokenStore));
        //    InnerHandler = new HttpClientHandler();
        //}

        //protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        //{
        //   //"https://localhost:5001/TokenCopy"
        //    var token = await authTokenStore.GetToken();

        //    //potentially refresh token here if it has expired etc.

        //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //    //request.Headers.Add("X-Tenant-Id", tenantProvider.GetTenantId());

        //    return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        //}
    }
}
