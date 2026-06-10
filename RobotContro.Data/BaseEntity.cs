using RobotContro.Enum;
using System;
using System.ComponentModel.DataAnnotations;

namespace RobotContro.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class BaseEntity
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public BaseEntity()
        {
            Id = Guid.NewGuid();
            LastUpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            IsDelete = (int)BoolEnum.No;
        }

        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns> 
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        public Guid CreateBy { get; set; }


        
        /// <summary>
        /// 最近更新时间
        /// </summary>
        /// <returns></returns>
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 最近更新人
        /// </summary>
        /// <returns></returns>
        public Guid LastUpdateBy { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        /// <returns></returns>
        public int IsDelete { get; set; }
    }
}
