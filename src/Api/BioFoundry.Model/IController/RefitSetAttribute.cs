using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Model.IController
{
    /// <summary>
    /// 反射自动注入，不建议手动添加此标签
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.Interface,AllowMultiple =true)]
    public class RefitSetAttribute : Attribute
    {
        /// <summary>
        /// 只有配置了非空的host，才使用配置项，其他一律默认host
        /// </summary>
        public string MyUriHost { get; set; }

        /// <summary>
        /// 只有配置为true，才不加jwt，其他一律默认加jwt
        /// </summary>
        public bool isNotAuthHead { get; set; }=false;
        
        public RefitSetAttribute()
        {
        }
    }
}
