using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RobotContro.Controllers
{
    /// <summary>
    /// 基类
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        /// <summary>
        /// 异步执行（兼容旧代码，安全版本）
        /// </summary>
        protected Task<IActionResult> ExecuteGetAsync(Func<IActionResult> action)
        {
            // 直接执行，保留原有写法，但不再用危险的 Task.Factory
            IActionResult result = action();
            return Task.FromResult(result);
        }
    }
}