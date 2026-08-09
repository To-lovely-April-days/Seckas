using System;
using System.Collections.Generic;
using System.Text;

namespace BioHandlerControl
{
    public class TResult<T1,T2>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 执行状态
        /// </summary>
        public T1 Status { get; set; }
        /// <summary>
        /// 结果
        /// </summary>
        public T2 Result { get; set; }
    }
}
