using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RobotContro.Controllers;
using RobotContro.Model;
using RobotContro.Service.IService;
using RobotContro.Service.Service;

namespace CDMS.Controllers
{
    /// <summary>
    /// Add By James 2024-10-11
    /// 后台用户
    /// </summary>
    public class AdminUserController : BaseController
    {
        private readonly IAdminUserService _adminUserService;

        /// <summary>
        /// 构造函数
        /// </summary>
        public AdminUserController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;

        }
        /// <summary>
        /// Add By James 2024-10-11
        /// 后台查询
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpPost, Route("SearchName"), ProducesResponseType(typeof(AUserSelectResult), 200)]
        public Task<IActionResult> SearchName([FromBody] AUserInputModel model)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.SearchName(token, model));
            });
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpPost, Route("Add"), ProducesResponseType(typeof(AUserSelectResult), 200)]
        public Task<IActionResult> Add([FromBody] AUserAddModel model)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.Add(token, model));
            });
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 重置密码
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpPost, Route("SetSecret"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> SetSecret([FromBody] SetPwdModel model)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.SetSecret(token, model));
            });
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 修改
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpPost, Route("modify"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> Modify([FromBody] AUserAddModel model)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.Modify(token, model));
            });
        }


        /// <summary>
        /// Add By James 2024-10-11
        /// 图片设置
        /// </summary>
        /// <param name="saveValue">永久存储传0</param>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpGet, Route("ImgSave"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> ImgSave(int saveValue)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.IMgSet(saveValue));
            });
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 存储空间到达上限时
        /// </summary>
        /// <param name="saveValue">1自动覆盖最早的图片或视频 2停止录制或拍摄</param>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpGet, Route("DiskSave"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> DiskSave(int saveValue)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.IMgSet(saveValue, 1));
            });
        }
        /// <summary>
        /// Add By James 2024-10-11
        /// 用户名验证重复
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpGet, Route("ExistName"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> ExistName(string name)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.ExistName(token, name));
            });
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 删除
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpPost, Route("Delete"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> Delete([FromBody] List<string> strid)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.Delete(token, strid));
            });
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 详细信息
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpGet, Route("GetInfo"), ProducesResponseType(typeof(AUserSelectResult), 200)]
        public Task<IActionResult> GetInfo(string id)
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.GetInfo(token, id));
            });
        }

        /// <summary>
        /// Add By James 2024-10-12
        /// 后台用户登录
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetToken"), ProducesResponseType(typeof(TokenResult), 200)]
        public Task<IActionResult> getToken([FromBody] LoginUserModel model)
        {

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.getToken(model));
            });
        }

        /// <summary>
        /// Add By James 2024-10-12
        /// 登录退出
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "Back")]
        [HttpGet, Route("LogOut"), ProducesResponseType(typeof(BaseResult), 200)]
        public Task<IActionResult> LogOut()
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.LogOut(token));
            });
        }

        /// <summary>
        /// Add By TaoJiang 2025-3-26
        /// 通过token获取用户数据
        /// </summary>
        /// <returns></returns>
        [Authorize(Policy = "All")]
        [HttpGet, Route("GetUserByToken"), ProducesResponseType(typeof(BackUserResult), 200)]
        public Task<IActionResult> GetUserByToken()
        {
            string token = HttpContext.Request.Headers["Authorization"];

            return ExecuteGetAsync(() =>
            {
                return Ok(_adminUserService.GetUserByToken(token));
            });
        }
    }
}