using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RobotContro.Model
{

    public class AUserInputModel
    {
        /// <summary>
        /// 行数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string Name { get; set; }
    }
    public class AUserSelectResult : BaseResult
    {
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 数据集合
        /// </summary>
        public List<AUserSelectModel> dataList { get; set; }
    }
    public class AUserSelectModel
    {
        /// <summary>
        /// 账号/用户名
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 厂区
        /// </summary>
        public string FactoryArea { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public string Id { get; set; }
    }
    public class ImgSetModel
    {
        /// <summary>
        /// 1图片存储时间 2图片存储达到上限
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 保存值
        /// </summary>
        public int SaveVale { get; set; }
    }
    /// <summary>
    /// Add By James 2024-10-14
    /// </summary>
    public class AUserAddModel
    {
        public string Id { get; set; }
        /// <summary>
        /// 账号/用户名
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }


        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Description { get; set; }
    }

    public class SetPwdModel
    {
        /// <summary>
        /// id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }
    }
    /// <summary>
    /// Add By James 2024-10-12
    /// 前台修改密码
    /// </summary>
    public class ModifyPwdModel
    {
        /// <summary>
        /// id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }
        /// <summary>
        /// 修改密码
        /// </summary>
        public string NewPwd { get; set; }
        /// <summary>
        /// 确认密码
        /// </summary>
        public string NewPwdRepeat { get; set; }
    }
    public class AdminUserResult : BaseResult
    {
        /// <summary>
        /// 数据集合
        /// </summary>
        public List<AdminUserModel> dataList { get; set; }

    }

    /// <summary>
    /// Add By James 2024-10-12
    /// 后台用户登录
    /// </summary>
    public class LoginUserModel
    {
        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }
    }

    public class FrontUserResult : BaseResult
    {
        /// <summary>
        /// 集合
        /// </summary>
        public List<FrontUserModel> dataList { get; set; }
    }

    public class FrontUserModel
    {
        public string Id { get; set; }
        /// <summary>
        /// 账号/用户名
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }


        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 厂区
        /// </summary>
        public string FactoryArea { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        public string CreateTime { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        public Guid CreateBy { get; set; }



        /// <summary>
        /// 最近更新时间
        /// </summary>
        /// <returns></returns>
        public string LastUpdateTime { get; set; }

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

        /// <summary>
        /// 是否是低权限用户（0--全部权限；1--浏览权限）
        /// </summary>
        /// <returns></returns>
        public int IsLowPri { get; set; }
    }
    public class AdminUserModel
    {


        public string Id { get; set; }
        /// <summary>
        /// 账号/用户名
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }


        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        public string CreateTime { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        public Guid CreateBy { get; set; }



        /// <summary>
        /// 最近更新时间
        /// </summary>
        /// <returns></returns>
        public string LastUpdateTime { get; set; }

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