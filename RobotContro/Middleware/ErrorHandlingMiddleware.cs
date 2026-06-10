using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Net;
using System.Threading.Tasks;
using RobotContro.Model;
using RobotContro.Enum;
using RobotContro.Utility;
using RobotContro.Data;
using RobotContro.Repository;
using RobotContro.Service.Service;
using RobotContro.Service.IService;
using Microsoft.Extensions.DependencyInjection;

namespace RobotContro.API.Middleware
{
    /// <summary>
    /// Error中间件
    /// </summary>
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ErrorHandlingMiddleware> _log;
        /// <summary>
        /// construtor
        /// </summary>
        /// <param name="next"></param>
        /// <param name="log"></param>
        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> log)
        {
            this.next = next;
            this._log = log;
        }

        /// <summary>
        /// Invoke
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                //统一处理异常（所有代码里抛出来的异常都会在此处被抓取到） Add By James 20190916
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// 统一处理异常
        /// </summary>
        /// <param name="context"></param>
        /// <param name="exception"></param>
        /// <returns></returns>
        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            BaseResult baseResult = new BaseResult();
            baseResult.Message = exception.Message;
            //var errorLogRepository = (IErrorLogRepository)context.RequestServices.GetRequiredService(typeof(IErrorLogRepository));

            //var myRepository = context.RequestServices.GetService<IErrorLogRepository>();
            if (exception is RobotContro.Model.BaseException baseException)   //自定义异常的情况  
            {
                baseResult.Code = baseException.Code;
                baseResult.Message = baseException.Message;
                #region//信息的错误日志

                #endregion
            }
            else    //不明异常的情况
            {
                baseResult.Code = (int)APIResultEnum.UnknowError;
                baseResult.Message = exception.Message.ToString();
                #region//信息的错误日志

                #endregion
                _log.LogError(exception.Message.ToString());    //不明异常需记录日志，以便排查问题
            }

            var serializerSettings = new JsonSerializerSettings();
            serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            var result = JsonConvert.SerializeObject(baseResult, serializerSettings);
            _log.LogError(result);

            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(result);
        }
    }
}
