//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Serialization;
//using System;
//using System.Net;
//using System.Threading.Tasks;
//using RobotContro.Model;
//using RobotContro.Enum;
//using RobotContro.Utility;
//using RobotContro.Data;
//using RobotContro.Repository;
//using RobotContro.Service.IService;
//using Microsoft.Extensions.DependencyInjection;

//namespace RobotContro.API.Middleware
//{
//    /// <summary>
//    /// Socket中间件
//    /// </summary>
//    public class SocketHandlingMiddleware
//    {
//        private readonly RequestDelegate next;
//        private readonly ILogger<ErrorHandlingMiddleware> _log;
//        /// <summary>
//        /// construtor
//        /// </summary>
//        /// <param name="next"></param>
//        /// <param name="log"></param>
//        public SocketHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> log)
//        {
//            this.next = next;
//            this._log = log;
//        }

//        /// <summary>
//        /// Invoke
//        /// </summary>
//        /// <param name="context"></param>
//        /// <returns></returns>
//        public async Task Invoke(HttpContext context)
//        {
//            try
//            {
//                if (!UdpSocket.udpSocket.IsReceive())
//                {
//                    var socketService = context.RequestServices.GetService<ISocketService>();

//                    var taskQueueService = context.RequestServices.GetService<ITaskQueueService>();
//                    UdpSocket.udpSocket.SetReceive(socketService.UdpNotice);
//                    Task.Run(() => { taskQueueService.TaskService(); });
//                }
//            }
//            catch (Exception ex)
//            {
//                throw ex;
//            }
//            await next(context);
//        }
//    }
//}
