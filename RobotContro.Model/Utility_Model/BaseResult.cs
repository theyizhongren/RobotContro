using System;
using System.Collections.Generic;
using System.Text;

namespace RobotContro.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class BaseResult
    {
        /// <summary>
        /// 结果码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Message { get; set; }
    }

}
