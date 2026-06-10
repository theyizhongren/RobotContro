using System;
using System.Collections.Generic;
using System.Text;

namespace RobotContro.Model
{
    /// <summary>
    /// token信息
    /// </summary>
    public class UserAndToken:BaseResult
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 厂区Id
        /// </summary>
        public string FactoryId { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 角色名称（账号类型）
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 所选机器人ID
        /// </summary>
        public string RobotId { get; set; }

        /// <summary>
        /// 所选机器人Code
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
        /// RTSP地址
        /// </summary>
        public string RTSPVideoUrl { get; set; }
        
        /// <summary>
        /// RTSP热成像地址
        /// </summary>
        public string RTSPHotVideoUrl { get; set; }

        /// <summary>
        /// SignalR专用的连接ID
        /// </summary>
        public string PageId { get; set; }

        /// <summary>
        /// 是否是低权限用户（0--全部权限；1--浏览权限）
        /// </summary>
        /// <returns></returns>
        public int IsLowPri { get; set; }
    }

    /// <summary>
    /// 接口名称与数据权限
    /// </summary>
    public class InterfaceDataRightModel
    {
        /// <summary>
        /// 接口
        /// </summary>
        public string InterfaceName { get; set; }

        /// <summary>
        /// 数据权限
        /// </summary>
        public int DataRight { get; set; }
    }

    /// <summary>
    /// 权限
    /// </summary>
    public class FunctionRightModel
    {
        /// <summary>
        /// 模块
        /// </summary>
        public int module { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public string functionRightId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }
    }


}
