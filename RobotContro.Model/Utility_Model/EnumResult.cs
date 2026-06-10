using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RobotContro.Model
{
    /// <summary>
    /// 枚举
    /// </summary>
    public  class EnumResult :BaseResult
    {
        
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { set; get; }

        /// <summary>
        /// 数据
        /// </summary>
        public List<EnumModel> DataList { set; get; }

        public static explicit operator Task<object>(EnumResult v)
        {
            throw new NotImplementedException();
        }
    }

    public class EnumSSResult : BaseResult
    {
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { set; get; }

        /// <summary>
        /// 数据
        /// </summary>
        public List<EnumSSModel> DataList { set; get; }
    }
}
