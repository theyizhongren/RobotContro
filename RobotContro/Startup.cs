using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using CDMS.API;
using RobotContro.AutoMap;
using System.IO;
using RobotContro.Data;
using Microsoft.OpenApi.Models;
using RobotContro.API.Startup;
using RobotContro.API.Middleware;
using RobotContro.Service.Service;
using Newtonsoft.Json;
namespace RobotContro
{
    public class Startup
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="env"></param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// 全局变量
        /// </summary>
        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            //配置跨域处理，允许所有来源
            services.AddCors(options =>
            {
                options.AddPolicy("cors",
                    builder => builder.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                );
            });

            //连接数据库
            var connection = Configuration.GetConnectionString("SqlServer");
            services.AddDbContext<RobotControDbcontext>(options => options.UseSqlServer(connection, to => to.MaxBatchSize(500000)));

            //依赖注入(把所需要的所有依赖项在此处进行注入)
            services.InjectDependencies();
            services.AddHttpContextAccessor();
            services.AddDirectoryBrowser();

            //注册托管服务：定时清除系统的图片和文件每天一次（老代码）todo
            //services.AddHostedService<FileCleanupHostedService>();

            //注册托管服务：定时清除系统的图片和文件每天一次（老代码）todo
            //var updServerIp = Configuration.GetSection("UdpServer:UdpServerIp").Value;
            //var updServerHost = Configuration.GetSection("UdpServer:UpdServerHost").Value;
            //var updServerHost2 = Configuration.GetSection("UdpServer:UpdServerHost2").Value;
            //var updClientIp = Configuration.GetSection("UdpServer:UpdClientIp").Value;
            //var updClientHost = Configuration.GetSection("UdpServer:UpdClientHost").Value;
            //UdpSocket.udpSocket = new UdpSocket(updServerIp, Convert.ToInt32(updServerHost), Convert.ToInt32(updServerHost2), updClientIp, Convert.ToInt32(updClientHost));

            //Automapper;
            var configAutomap = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MappingsProfile());
            });

            //接口安全性校验   Add By James 2024-10-12
            services.AddAuthorization(options =>
            {
                //基于前台访问的接口
                options.AddPolicy("Front", policy => policy.RequireRole("FrontRole"));

                //基于后台的接口
                options.AddPolicy("Back", policy => policy.RequireRole("BackRole"));

                //基于前台和后台的都能访问接口
                options.AddPolicy("All", policy => policy.RequireRole("BackRole", "FrontRole"));
            });

            //身份验证
            services.Authentication(Configuration);

            //mapper相关
            var mapper = configAutomap.CreateMapper();
            services.AddSingleton(mapper);

            //Swagger相关
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("1.0.0", new OpenApiInfo
                {
                    Version = "1.0.0",
                    Title = "RobotContro.API",
                });

                //指定XML路径（RobotContro.API.xml和RobotContro.Model.xml）
                var basePath = Directory.GetCurrentDirectory();
                var path = System.String.Format(@"{0}/Documents/RobotContro.API.xml", basePath);
                c.IncludeXmlComments(path);
                path = System.String.Format(@"{0}/Documents/RobotContro.Model.xml", basePath);
                c.IncludeXmlComments(path);
                var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename), true);

                //Header里的参数Authorization
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Description = "Authorize",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference()
                            {
                                Id = "Bearer",
                                Type = ReferenceType.SecurityScheme
                            }
                        }, Array.Empty<string>()
                    }
                });
            });

            //框架自带：Controller
            services.AddControllers();
            services.AddControllers()
        .AddNewtonsoftJson(options =>
        {
            // 忽略循环引用问题（解决你现在的错误）
            options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            // 格式化输出可选
            // options.SerializerSettings.Formatting = Formatting.Indented;

            // 允许较深层级
            options.SerializerSettings.MaxDepth = 64;
        });

            //SignalR（WebSocket）
            services.AddSignalR(hubOptions =>
            {
                // 增加客户端超时时间，避免意外断开
                hubOptions.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
                hubOptions.KeepAliveInterval = TimeSpan.FromSeconds(30);
                // 提高最大并发调用数
                hubOptions.MaximumReceiveMessageSize = 1024 * 1024; // 1MB
            }); // 使用更高效的MessagePack协议

            //GRPC
            services.AddGrpc();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            //异常处理中间件
            app.UseMiddleware(typeof(ErrorHandlingMiddleware));

            ////UDP相关（老代码）todo
            //app.UseMiddleware(typeof(SocketHandlingMiddleware));

            //http重定向到https
            app.UseHttpsRedirection();

            app.UseRouting();

            //Swagger相关
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/1.0.0/swagger.json", "RobotContro.API");
            });

            //跨域相关
            app.UseCors("cors");
            app.UseAuthentication();
            app.UseAuthorization();

            //日志相关  
            //loggerFactory.AddNLog();
            //env.ConfigureNLog("NLog.config");

            //WebSocket相关（老代码）todo
            //var webSocketOptions = new WebSocketOptions
            //{
            //    KeepAliveInterval = TimeSpan.FromSeconds(30)
            //};
            //app.UseWebSockets(webSocketOptions);

            //框架自带：MapControllers
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
