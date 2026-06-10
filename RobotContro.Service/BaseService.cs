using AutoMapper;
using EnumsNET;
using Microsoft.Extensions.Configuration;
using RobotContro.Enum;
using RobotContro.Model;
using RobotContro.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RobotContro.Service
{
    /// <summary>
    /// Service层基类
    /// </summary>
    public class BaseService : IBaseService
    {
        // Add By James 20210804 成功返回的Code
        protected static int Success = (int)APIResultEnum.Success;
        // Add By James 20210804 成功返回的Message
        protected static string SuccessDec = EnumHelper.GetDescription(APIResultEnum.Success);
        protected static IConfiguration _configuration;
        protected static RedisHelper redisHelper = null;

        protected IMapper _mapper;
        // Add By James 20210804 成功返回的Code
        protected static int Fail = (int)APIResultEnum.Failure;
        // Add By James 20210804 成功返回的Message
        protected static string FailDec = EnumHelper.GetDescription(APIResultEnum.Failure);
        protected static string connectionStr = "";
        public BaseService(IConfiguration configuration = null, IMapper mapper = null)
        {
            _mapper = mapper;
            _configuration = configuration;
            connectionStr = _configuration.GetSection("ConnectionStrings:SqlServer").Value;


            string dbStrCon = _configuration.GetSection("RedisHelper:configuration").Value;
            redisHelper = RedisHelper.GetInstance(dbStrCon, Convert.ToInt32(_configuration.GetSection("RedisHelper:DBNumber").Value));
        }

        /// <summary>
        /// 获取日期和小时分钟
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public string GetDateTimeHM(string dt)
        {
            string strDate = "";
            if (!string.IsNullOrEmpty(dt))
            {
                strDate = stringLongDate(dt).Substring(0, 16);
            }

            return strDate;
        }
        /// <summary>
        /// Add By James 2025-3-5
        /// 实体验证是否为空
        /// </summary>
        /// <param name="model"></param>
        public void CheckModel(object model)
        {
            if (model == null)
            {
                ThrowException(APIResultEnum.ParasError);
            }
        }

        /// <summary>
        /// 时间默认的0001-01-01T00:00:00 ，返回“”
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        protected static string DateNullToNull(DateTime dt)
        {
            string str = "";

            {
                if (dt == Convert.ToDateTime("0001-01-01T00:00:00"))
                {

                }
                else
                {
                    str = (Convert.ToDateTime(dt)).ToString("yyyy-MM-dd");
                }

            }

            return str;
        }



        /// <summary>
        /// Add By James 2024-10-12
        /// 把token和用户的对应关系保存到Redis中
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        protected void AddTokenAndUser(string token, UserAndToken user)
        {
            redisHelper.Set("AllUserRelationToken--" + token, user, 60 * 24);     //超时时间：60*24分钟
            redisHelper.Set("AllUserRelationID--" + user.Id, token, 60 * 24);     //超时时间：60*24分钟
        }
        /// <summary>
        /// Add By James 20210804
        /// 日期格式化年月日
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        protected static string DateYearMonthDay(string dt)
        {
            string str = "";
            if (!string.IsNullOrEmpty(dt))
            {
                str = (Convert.ToDateTime(dt)).ToString("yyyy年M月d日");
            }

            return str;
        }

        /// <summary>
        /// Add By James 20210804
        /// 日期格式化年月日
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        protected static string DateFormatShort(string dt)
        {
            string str = "";
            if (!string.IsNullOrEmpty(dt))
            {
                str = (Convert.ToDateTime(dt)).ToString("yyyy-MM-dd");
            }

            return str;
        }

        /// <summary>
        /// Add By James 2022/3/15
        /// 日期格式化为长日期字符串 时分秒毫秒
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string stringLongLongDate(string dt)
        {
            string str = "";
            if (!string.IsNullOrEmpty(dt))
            {
                str = (Convert.ToDateTime(dt)).ToString("yyyy-MM-dd HH:mm:ss.fff");
            }
            return str;
        }

        /// <summary>
        /// Add By James 2022/3/15
        /// 日期格式化为长日期字符串 时分秒
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string stringLongDate(string dt)
        {
            string str = "";
            if (!string.IsNullOrEmpty(dt))
            {
                str = (Convert.ToDateTime(dt)).ToString("yyyy-MM-dd HH:mm:ss");
            }
            return str;
        }

        /// <summary>
        /// Add By James 2024-11-27
        /// 日期格式化为长日期字符串 时分
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string stringDateHHMM(string dt)
        {
            string str = "";
            if (!string.IsNullOrEmpty(dt))
            {
                str = (Convert.ToDateTime(dt)).ToString("yyyy-MM-dd HH:mm");
            }
            return str;
        }

        /// <summary>
        /// 验证Id的合法性
        /// </summary>
        /// <param name="id"></param>
        public void CheckId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                ThrowException(APIResultEnum.ParasError);

            }
            else
            {
                try
                {
                    Guid.Parse(id);
                }
                catch (Exception)
                {

                    ThrowException(APIResultEnum.ParasError);
                }

            }
        }

        /// <summary>
        /// Add By James 2021/12/23
        /// 抛出异常
        /// </summary>
        /// <param name="ens">枚举值</param>
        /// <returns></returns>
        protected BaseException ThrowException(System.Enum ens)
        {

            throw new BaseException(Convert.ToInt32(ens), EnumHelper.GetDescription(ens));
        }

        /// <summary>
        /// 校验token（校验登录信息）
        /// </summary>
        /// <returns></returns>
        protected BackUserResult AllUserCheck(string token)
        {
            UserAndToken userAndToken = new UserAndToken();

            //去除字符串中的Bearer
            if (token.Contains("Bearer "))
            {
                token = token.Replace("Bearer ", "");
            }

            //redis里校验token
            try
            {
                userAndToken = redisHelper.Get<UserAndToken>("AllUserRelationToken--" + token);

                if (userAndToken == null)
                {
                    ThrowException(APIResultEnum.TokenError);
                }
            }
            catch (Exception)
            {
                ThrowException(APIResultEnum.TokenException);
            }

            BackUserResult result = new BackUserResult();
            result.Code = (int)APIResultEnum.Success;
            result.Message = EnumHelper.GetDescription(APIResultEnum.Success);
            result.userId = userAndToken.Id.ToUpper();
            result.FactoryId = userAndToken.FactoryId;
            result.RobotId = userAndToken.RobotId;
            result.UserName = userAndToken.Account;
            result.RobotCode = userAndToken.RobotCode;
            result.VideoUrl = userAndToken.VideoUrl;
            result.HotVideoUrl = userAndToken.HotVideoUrl;
            result.RTSPVideoUrl = userAndToken.RTSPVideoUrl;
            result.RTSPHotVideoUrl = userAndToken.RTSPHotVideoUrl;
            result.RoleName = userAndToken.RoleName;

            result.IsLowPri = userAndToken.IsLowPri;

            return result;
        }
    }
}
