using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Entities
{
    [Table("UserSafe")]
    public class UserSafeEntity : BaseEntity
    {
        /// <summary>
        /// 某个用户、
        /// </summary>
        [Column]
        public string UserName { get; set; }

        /// <summary>
        /// 空闲
        /// </summary>
        [Column]
        public bool IsIdleChecked { get; set; }

        /// <summary>
        /// 空闲X分钟
        /// </summary>
        [Column]
        public string IdleVal { get; set; }="360";


        /// <summary>
        /// 登录失败次数
        /// </summary>
        [Column]
        public bool IsLoginFailCountChecked { get; set; } 

        /// <summary>
        /// 登录失败次数
        /// </summary>
        [Column]
        public string LoginFailCountVal { get; set; } = "5";


        /// <summary>
        /// 用户密码必须每-天修改一次
        /// </summary>
        [Column]
        public bool IsPasswordOverdueDaysChecked { get; set; }

        /// <summary>
        /// 用户密码必须每XXX天修改一次
        /// </summary>
        [Column]
        public string PasswordOverdueDaysVal { get; set; } = "360";




        /// <summary>
        ///用户不能重复使用前--密码
        /// </summary>
        [Column]
        public bool LimitPrevPasswordChecked { get; set; }


        /// <summary>
        ///用户不能重复使用前--密码
        /// </summary>
        [Column]
        public string LimitPrevPasswordVal { get; set; } = "3";



        /// <summary>
        ///用户密码需要包括符号、字母、数字
        /// </summary>
        [Column]
        public bool PasswordRegexChecked { get; set; }

        /// <summary>
        ///密码不小于6位数
        /// </summary>
        [Column]
        public bool PasswordLength6Checked { get; set; }


        /// <summary>
        ///管理员密码需要每隔多少天修改一次
        /// </summary>
        [Column]
        public bool AdminPasswordOverdueDaysChecked { get; set; }

        [Column]
        public string AdminPasswordOverdueDaysVal { get; set; } = "360";

        

    }
}
