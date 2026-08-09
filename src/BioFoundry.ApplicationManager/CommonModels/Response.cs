using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.CommonModels
{
    public class Response<T>
    {
        /// <summary>
        /// 状态
        /// </summary>
        public bool IsSuccessed { get; set; }
        /// <summary>
        /// 对应的消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 数据列表
        /// </summary>
        public List<T> Datas { get; set; }


        public Response() : this(true, "OK") { }
        public Response(bool state, string msg) : this(state, msg, new List<T>()) { }
        public Response(bool state, string msg, List<T> datas)
        {
            IsSuccessed = state; Message = msg; Datas = datas;
        }
    }

    public class Response : Response<bool>
    {
        public Response() : base(true, "OK") { }
        public Response(bool state, string msg) : base(state, msg) { }
    }
}
