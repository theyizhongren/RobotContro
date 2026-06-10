using System;
using System.Collections.Generic;
using System.Text;

namespace RobotContro.Model
{
    /// <summary>
    /// Add By James 2024-10-12
    /// 后台token
    /// </summary>
    public class TokenResult : BaseResult
    {
        /// <summary>
        /// token
        /// </summary>
        public string token { get; set; }

        /// <summary>
        /// 结果码
        /// </summary>
        public int NoticeCode { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string noticeMessage { get; set; }
    }
}