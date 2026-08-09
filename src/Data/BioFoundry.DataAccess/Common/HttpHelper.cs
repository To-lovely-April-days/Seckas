using NetTaste;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.DataAccess.Common
{
    public class HttpHelper
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public HttpHelper(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory=httpClientFactory;
        }

        /// <summary>
        /// 异步Get请求
        /// </summary>
        /// <param name="param"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<string> HttpGet(Dictionary<string, string> param, string url)
        {
            try
            {
                //从工厂获取请求对象
                var client = _httpClientFactory.CreateClient();

                //拼接请求地址
                if (param != null)
                {
                    var strParam = string.Join("&", param.Select(x => x.Key + "=" + x.Value));
                    url = string.Concat(url, "?", strParam);
                }

                return await client.GetStringAsync(url);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// 异步Get请求
        /// </summary>
        /// <param name="param"></param>
        /// <param name="url"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<string> HttpGet(Dictionary<string,string> param,string url,string token)
        {
            try
            {
                //从工厂获取请求对象
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                }

                //拼接请求地址
                if (param != null)
                {
                    var strParam = string.Join("&", param.Select(x => x.Key + "=" + x.Value));
                    url = string.Concat(url, "?", strParam);
                }

                return await client.GetStringAsync(url);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 异步Post请求
        /// </summary>
        /// <param name="param"></param>
        /// <param name="url"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<string> HttpPost(string postdata, string url, string token)
        {
            try
            {
                //从工厂获取请求对象
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                }

                var content = new StringContent(postdata, Encoding.UTF8, "application/json");

                var request = client.PostAsync(url, content).Result;

                return await request.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
