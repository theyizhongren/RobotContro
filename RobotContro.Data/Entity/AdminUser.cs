using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace RobotContro.Data
{
    /// <summary>
    /// Add By James 2024-10-11
    /// 后台用户
    /// </summary>
    public class AdminUser : BaseEntity
    {
        /// <summary>
        /// 账号/用户名
        /// </summary>
        [MaxLength(500)]
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [MaxLength(500)]
        public string Secret { get; set; }

       
        /// <summary>
        /// 姓名
        /// </summary>
        [MaxLength(500)]
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [MaxLength(500)]
        public string PhoneName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 盐（加密密码使用的）
        /// </summary>
        [MaxLength(200)]
        public string Salt { get; set; }
    }
}
