using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RobotContro.Model
{

    /// <summary>
    /// Add By James 20201030
    /// 枚举
    /// </summary>
    public class EnumStringModel
    {
        

        /// <summary>
        /// code
        /// </summary>
        public string Code { set; get; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { set; get; }


    }

    /// <summary>
    /// Add By James 20201030
    /// 枚举
    /// </summary>
    public class EnumIntModel
    {


        /// <summary>
        /// code
        /// </summary>
        public int Code { set; get; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { set; get; }


    }

  
    /// <summary>
    /// Add By James 20201130
    /// 省
    /// </summary>
    public class EnumStringResult : BaseResult
    {
        /// <summary>
        /// 数据列表
        /// </summary>
        public List<EnumStringModel> DataList { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { set; get; }
    }
 /// <summary>
    /// Add By James 20201130
    /// 省
    /// </summary>
    public class EnumIntResult : BaseResult
    {
        /// <summary>
        /// 数据列表
        /// </summary>
        public List<EnumIntModel> DataList { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { set; get; }
    }


    
}
