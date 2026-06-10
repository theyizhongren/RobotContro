using System;
using System.Collections.Generic;
using System.Text;

namespace RobotContro.Model
{
    /// <summary>
    /// Token关联数据
    /// </summary>
    public class BackUserResult : BaseResult
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        public string userId { get; set; }

        /// <summary>
        /// 厂区Id
        /// </summary>
        public string FactoryId { get; set; }

        /// <summary>
        /// 机器人Id
        /// </summary>
        public string RobotId { get; set; }
        
        /// <summary>
        /// 机器人RTSP流地址
        /// </summary>
        public string RTSPVideoUrl { get; set; }
        /// <summary>
        /// 机器人RTSP流地址
        /// </summary>
        public string RTSPHotVideoUrl { get; set; }

        /// <summary>
        /// 机器人Code
        /// </summary>
        public string RobotCode { get; set; }

        /// <summary>
        /// 视频流地址
        /// </summary>
        public string VideoUrl { get; set; }

        /// <summary>
        /// 热成像地址
        /// </summary>
        public string HotVideoUrl { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 角色名称（账号类型）
        /// </summary>
        public string RoleName { get; set; }


        /// <summary>
        /// 是否是低权限用户（0--全部权限；1--浏览权限）
        /// </summary>
        /// <returns></returns>
        public int IsLowPri { get; set; }
    }
}