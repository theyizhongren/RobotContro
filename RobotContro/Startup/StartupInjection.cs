using RobotContro.Data;
using RobotContro.Service.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RobotContro.Service.IService;
using Microsoft.Extensions.Caching.Memory;
using RobotContro.Repository;

namespace CDMS.API
{
    /// <summary>
    /// 依赖注入
    /// </summary>
    public static class StartupInjection
    {
        /// <summary>
        /// 依赖注入
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection InjectDependencies(this IServiceCollection services)
        {
            services.AddTransient<DbContext, RobotControDbcontext>(f =>
            {
                return f.GetService<RobotControDbcontext>();
            });

            //仓储层注册
            services.AddScoped<IAdminUserRepository, AdminUserRepository>();

            //服务层注册
            services.AddScoped<IAdminUserService, AdminUserService>();

            //内存缓存
            services.AddScoped<IMemoryCache, MemoryCache>();

            return services;
        }
    }
}
