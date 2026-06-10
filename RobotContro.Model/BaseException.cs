using System;
using System.Collections.Generic;
using System.Text;

namespace RobotContro.Model
{
    /// <summary>
    /// 异常类基类
    /// Add By James 20190916
    /// </summary>
    public class BaseException : System.Exception
    {
        public int Code { get; set; }

        public BaseException(int Code, string Message) : base(Message)
        {
            this.Code = Code;
        }
    }
}
