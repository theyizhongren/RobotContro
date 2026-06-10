using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RobotContro.Enum;
using RobotContro.Model;
using RobotContro.Utility;
using System;
using System.Text;
using System.Threading.Tasks;

namespace RobotContro.API.Startup
{
    /// <summary>
    /// 身份验证
    /// </summary>
    public static class StartupAuthentication
    {
        /// <summary>
        /// 身份验证 Add By James 20190916
        /// </summary>
        /// <param name="services"></param>
        /// <param name="Configuration"></param>
        /// <returns></returns>
        public static IServiceCollection Authentication(this IServiceCollection services, IConfiguration Configuration)
        {
            //JWT参数
            var signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(Configuration.GetSection("TokenAuthentication:SecretKey").Value));
            var tokenValidationParameters = new TokenValidationParameters
            {
                // The signing key must match!
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                // Validate the JWT Issuer (iss) claim
                ValidateIssuer = true,
                ValidIssuer = Configuration.GetSection("TokenAuthentication:Issuer").Value,
                // Validate the JWT Audience (aud) claim
                ValidateAudience = true,
                ValidAudience = Configuration.GetSection("TokenAuthentication:Audience").Value,
                // Validate the token expiry
                ValidateLifetime = true,
                // 禁止任何时钟偏差，Token 过期或生效时间必须完全匹配
                ClockSkew = TimeSpan.Zero


            };

            //添加JWT认证
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(o =>
            {
                //JWT参数
                o.TokenValidationParameters = tokenValidationParameters;

                //此处可以自定义JWT事件
                o.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        throw new BaseException(
                            (int)APIResultEnum.TokenError,
                            "Token 校验失败：" + context.Exception.Message
                        );
                    },
                    OnForbidden = context =>
                    {
                        throw new BaseException((int)APIResultEnum.AuthorizationError, EnumHelper.GetDescription(APIResultEnum.AuthorizationError));
                    }
                };
            });

            return services;
        }
    }
}
