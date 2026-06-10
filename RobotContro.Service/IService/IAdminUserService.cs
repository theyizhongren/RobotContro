using Microsoft.Azure.AppService.ApiApps.Service;
using RobotContro.Model;
using System.Collections.Generic;

namespace RobotContro.Service.IService
{
    /// <summary>
    /// Add By James 2024-10-11
    /// 后台用户的业务逻辑
    /// </summary>
    public interface IAdminUserService : IBaseService
    {
        /// <summary>
        /// Add By James 2024-10-11
        /// 添加
        /// </summary>
        /// <param name="token"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        BaseResult Add(string token, AUserAddModel model);

        /// <summary>
        /// Add By James 2024-10-11
        /// 重置密码
        /// </summary>
        /// <param name="token"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        BaseResult SetSecret(string token, SetPwdModel model);

        /// <summary>
        /// Add By James 2024-10-11
        /// 修改
        /// </summary>
        /// <param name="token"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        BaseResult Modify(string token, AUserAddModel model);

        /// <summary>
        /// 图片设置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        BaseResult IMgSet(int SaveValue, int type = 0);

        /// <summary>
        /// Add By James 2024-10-11
        /// 详细信息
        /// </summary>
        /// <param name="token"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        AdminUserResult GetInfo(string token,string id);

        /// <summary>
        /// Add By James 2024-10-12
        /// 后台用户登录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Model.TokenResult getToken(LoginUserModel model);

        /// <summary>
        /// Add By James 2024-10-12
        /// 登录退出
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        BaseResult LogOut(string token);

        /// <summary>
        /// Add By James 2024-10-11
        /// 验证用户名重复
        /// </summary>
        /// <param name="token"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public BaseResult ExistName(string token, string Name);
        /// <summary>
        /// Add By James 2024-10-11
        /// 删除
        /// </summary>
        /// <param name="token"></param>
        /// <param name="strId"></param>
        /// <returns></returns>
        BaseResult Delete(string token, List<string> strId);

        /// <summary>
        /// Add By James 2024-10-11
        /// 查询
        /// </summary>
        /// <param name="token"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        AUserSelectResult SearchName(string token, AUserInputModel model);

        /// <summary>
        /// 通过token获取用户数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        BackUserResult GetUserByToken(string token);
    }
}
