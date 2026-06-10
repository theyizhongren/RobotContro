using RobotContro.Service.IService;
using RobotContro.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using System;
using System.IO;
using RobotContro.Enum;
using RobotContro.Utility;
using System.Text;
using RobotContro.Data;
using RobotContro.Repository;
using System.Linq;
using System.Diagnostics;
using System.Linq.Expressions;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;


namespace RobotContro.Service.Service
{
    /// <summary>
    /// Add By James 2024-10-11
    /// 后台用户的业务逻辑
    /// </summary>
    public class AdminUserService : BaseService, IAdminUserService
    {
        private IConfiguration _configuration;
        private readonly IAdminUserRepository _adminUserRepository;
        private readonly RobotControDbcontext _robotControDbcontext;
        private readonly IMapper _mapper;
        public AdminUserService( IConfiguration configuration, RobotControDbcontext robotControDbcontext, IAdminUserRepository adminUserRepository,  IMapper mapper) : base(configuration, mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
            _robotControDbcontext = robotControDbcontext;
            _adminUserRepository = adminUserRepository;

        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 添加
        /// </summary>
        /// <param name="token"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public BaseResult Add(string token, AUserAddModel model)
        {
            BaseResult result = new BaseResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (model == null)
            {
                ThrowException(APIResultEnum.ParasError);
            }
            //赋值
            AdminUser adminUser = new AdminUser();
            //验证用户名
            ExistName(token, model.Account);
            //生成盐
            var salt = GenerateSalt();
            adminUser.Salt = salt;
            //MD5加密密码
            adminUser.Secret = HashPassword(model.Secret, salt);
            //账号赋值
            adminUser.Account = model.Account;

            adminUser.Description = model.Description;
            adminUser.LastUpdateBy = Guid.Parse(userAndToken.userId);
            adminUser.CreateBy = Guid.Parse(userAndToken.userId);
            adminUser.PhoneName = model.PhoneName;
            adminUser.UserName = model.UserName;
            //保存数据库
            _adminUserRepository.Add(adminUser);
            _adminUserRepository.SaveChange();

            #region 操作日志

            #endregion

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 验证用户名重复
        /// </summary>
        /// <param name="token"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public BaseResult ExistName(string token, string Name)
        {
            BaseResult result = new BaseResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (string.IsNullOrWhiteSpace(Name))
            {
                ThrowException(APIResultEnum.UserNameNull);
            }

            var count = _robotControDbcontext.AdminUser.Where(m => m.IsDelete == (int)BoolEnum.No && m.Account == Name).Count();
            if (count > 0)
            {
                ThrowException(APIResultEnum.UserNameRepeat);
            }

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        #region//MD5 加密 Add By James 2024-10-12
        /// <summary>
        /// 生成盐值
        /// </summary>
        /// <returns></returns>
        public string GenerateSalt()
        {
            var rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            byte[] saltBytes = new byte[16];
            rng.GetBytes(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        ///  通过 MD5 加盐加密密码
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public string HashPassword(string password, string salt)
        {
            //加盐加密码
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        /// <summary>
        /// 验证密码是否正确
        /// </summary>
        /// <param name="enteredPassword"></param>
        /// <param name="storedHash"></param>
        /// <param name="storedSalt"></param>
        /// <returns></returns>
        public bool VerifyPassword(string enteredPassword, string storedHash, string storedSalt)
        {
            string hashOfInput = HashPassword(enteredPassword, storedSalt);
            return hashOfInput == storedHash;
        }
        #endregion

        /// <summary>
        /// Add By James 2024-10-11
        /// 重置密码
        /// </summary>
        /// <param name="token"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public BaseResult SetSecret(string token, SetPwdModel model)
        {
            BaseResult result = new BaseResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (model == null)
            {
                ThrowException(APIResultEnum.ParasError);
            }
            //获取用户信息
            var data = _robotControDbcontext.AdminUser.Where(m => m.IsDelete == (int)BoolEnum.No && m.Id == Guid.Parse(model.Id)).FirstOrDefault();
            if (data == null)
            {
                ThrowException(APIResultEnum.Failure);
            }
            else
            {
                //生成盐
                var salt = GenerateSalt();
                data.Salt = salt;
                //MD5加密密码
                data.Secret = HashPassword(model.Secret, salt);
                //保存数据库
                _adminUserRepository.Modify(data);
                _adminUserRepository.SaveChange();

                #region 操作日志

                #endregion
            }

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        /// <summary>
        /// Add By James 2024-10-12
        /// 后台用户登录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public TokenResult getToken(LoginUserModel model)
        {
            TokenResult result = new TokenResult();
            if (model == null)
            {
                ThrowException(APIResultEnum.ParasError);
            }

            //用户名和密码验证，验证通过后将用户信息查询出来
            var adminUserInfo = _robotControDbcontext.AdminUser.Where(m => m.IsDelete == (int)BoolEnum.No && m.Account == model.Account).FirstOrDefault();
            if (adminUserInfo == null)
            {
                ThrowException(APIResultEnum.AccountOrPasswordError);
            }
            if (!VerifyPassword(model.Secret, adminUserInfo.Secret, adminUserInfo.Salt))
            {
                ThrowException(APIResultEnum.AccountOrPasswordError);
            }

            //生成token字符串（tokenString），该字符串中包含了角色信息
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {

                }),
                Issuer = _configuration.GetSection("TokenAuthentication:Issuer").Value,
                Audience = _configuration.GetSection("TokenAuthentication:Audience").Value,
                Expires = DateTime.Now.AddSeconds(Convert.ToDouble(_configuration.GetSection("TokenAuthentication:ExpireSeconds").Value)),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration.GetSection("TokenAuthentication:SecretKey").Value)), SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
            string tokenString = tokenHandler.WriteToken(token);

            //把token字符串（tokenString）和用户信息（包含角色信息）进行关联，存入redis
            UserAndToken userAndToken = new UserAndToken();
            userAndToken.Id = adminUserInfo.Id.ToString();
            userAndToken.UserName = adminUserInfo.UserName;
            userAndToken.Account = adminUserInfo.Account;

            AddTokenAndUser(tokenString, userAndToken);

            #region 登录日志

            #endregion

            result.token = tokenString;
            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        /// <summary>
        /// 登录退出
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public BaseResult LogOut(string token)
        {
            BaseResult result = new BaseResult();

            //去除字符串中的Bearer
            if (token.Contains("Bearer "))
            {
                token = token.Replace("Bearer ", "");
            }

            //如果该用户已经存在有效的token，则删除原token
            var userAndToken = redisHelper.Get<UserAndToken>("AllUserRelationToken--" + token);
            if (userAndToken != null)
            {
                redisHelper.Remove("AllUserRelationID--" + userAndToken.Id);
                redisHelper.Remove("AllUserRelationToken--" + token);

                result.Code = Success;
                result.Message = SuccessDec;
            }
            else
            {
                result.Code = (int)APIResultEnum.TokenException;
                result.Message = EnumHelper.GetDescription(APIResultEnum.TokenException);
            }

            return result;
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 详细信息
        /// </summary>
        /// <param name="token"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public AdminUserResult GetInfo(string token, string id)
        {
            AdminUserResult result = new AdminUserResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (string.IsNullOrWhiteSpace(id))
            {
                ThrowException(APIResultEnum.ParasError);
            }
            var data = _adminUserRepository.GetFilteredElements(m => m.IsDelete == (int)BoolEnum.No && m.Id == Guid.Parse(id)).FirstOrDefault();
            List<AdminUserModel> adminUsers = new List<AdminUserModel>();
            if (data != null)
            {
                var datax = _mapper.Map<AdminUserModel>(data);
                datax.CreateTime = stringLongDate(datax.CreateTime);
                datax.LastUpdateTime = stringLongDate(datax.LastUpdateTime);
                datax.Secret = "";
                adminUsers.Add(datax);
            }

            result.dataList = adminUsers;

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        /// <summary>
        /// 图片设置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public BaseResult IMgSet(int SaveValue, int type = 0)
        {
            BaseResult result = new BaseResult();
            if (type == 0)
            {

            }

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 修改
        /// </summary>
        /// <param name="token"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public BaseResult Modify(string token, AUserAddModel model)
        {
            BaseResult result = new BaseResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (model == null)
            {
                ThrowException(APIResultEnum.ParasError);
            }
            var varData = _adminUserRepository.GetFilteredElements(m => m.Id == Guid.Parse(model.Id) && m.IsDelete == (int)BoolEnum.No).FirstOrDefault();
            if (varData == null)
            {
                ThrowException(APIResultEnum.IDErrorData);
            }

            //====== ⭐ 用户名重复校验 START ⭐======
            var existName = _adminUserRepository
                    .GetFilteredElements(m => m.Account == model.Account
                                           && m.Id != Guid.Parse(model.Id)
                                           && m.IsDelete == (int)BoolEnum.No)
                    .FirstOrDefault();

            if (existName != null)
            {
                ThrowException(APIResultEnum.AccountExist);
            }
            //赋值
            AdminUser adminUser = varData;
            adminUser.Account = model.Account;
            adminUser.Description = model.Description;
            adminUser.LastUpdateBy = Guid.Parse(userAndToken.userId);
            adminUser.CreateBy = Guid.Parse(userAndToken.userId);
            adminUser.PhoneName = model.PhoneName;
            adminUser.UserName = model.UserName;
            adminUser.LastUpdateTime = DateTime.Now;
            //保存数据库
            _adminUserRepository.Modify(adminUser);
            _adminUserRepository.SaveChange();

            #region 操作日志

            #endregion

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }

        /// <summary>
        /// Add By James 2024-10-11
        /// 删除
        /// </summary>
        /// <param name="token"></param>
        /// <param name="strId"></param>
        /// <returns></returns>
        public BaseResult Delete(string token, List<string> strId)
        {
            BaseResult result = new BaseResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (strId.Count <= 0)
            {
                ThrowException(APIResultEnum.ParasError);
            }
            strId= strId.Select(s => s.ToUpper()).ToList();

            List<string> NewId = new List<string>();
            if (strId.Contains(userAndToken.userId.ToUpper()))
            {
                if (strId.Count == 1)
                {
                    foreach (var item in strId)
                    {
                        if (item != userAndToken.userId.ToString())
                        {
                            NewId.Add(item);
                        }
                        else
                        {
                            ThrowException(APIResultEnum.MyselfNoDelete);
                            break;
                        }
                    }

                }
                else
                {
                    foreach (var item in strId)
                    {
                        if (item != userAndToken.userId.ToString())
                        {
                            NewId.Add(item);
                        }
                    }
                }
                
            }
            else
            {
                NewId = strId;
            }
            List<AdminUser> deleteUser = new List<AdminUser>();
            var data = _robotControDbcontext.AdminUser.Where(m => m.IsDelete == (int)BoolEnum.No && NewId.Contains(m.Id.ToString())).ToList();
            if (data != null && data.Count > 0)
            {
                foreach (var item in data)
                {
                    if (item.Id.ToString().ToUpper() != userAndToken.userId.ToUpper())
                    {
                        item.IsDelete = (int)BoolEnum.Yes; 
                        item.LastUpdateBy = Guid.Parse(userAndToken.userId);
                        item.LastUpdateTime = DateTime.Now;
                        deleteUser.Add(item);
                    }
                }

                _adminUserRepository.ModifyRange(data);
                _adminUserRepository.SaveChange();
                if (deleteUser.Count > 0)
                {
                    #region 操作日志

                    #endregion
                }
                result.Code = Success;
                result.Message = SuccessDec;
            }
            else
            {
                result.Code = Fail;
                result.Message = FailDec;
            }

            return result;
        }


        /// <summary>
        /// Add By James 2024-10-11
        /// 查询
        /// </summary>
        /// <param name="token"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public AUserSelectResult SearchName(string token, AUserInputModel model)
        {
            AUserSelectResult result = new AUserSelectResult();

            //功能权限验证
            var userAndToken = AllUserCheck(token);

            if (model == null)
            {
                ThrowException(APIResultEnum.ParasError);
            }
            Expression<Func<AdminUser, bool>> filter = x => true && x.IsDelete == 0;
            //判断用户名
            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(x => x.Account.Contains(model.Name));
            }
            //分页查询
            var dataList = (_robotControDbcontext.AdminUser.Where(filter).Select(m => new { m.CreateTime, m.Account, m.Id }).OrderByDescending(m => m.CreateTime)
                            .Skip((model.PageIndex - 1) * model.PageSize).Take(model.PageSize)).ToList();
            //总数量
            int count = _robotControDbcontext.AdminUser.Where(filter).Count();
            List<AUserSelectModel> aUserSelectModels = new List<AUserSelectModel>();
            if (dataList.Count > 0)
            {
                //循环赋值
                foreach (var item in dataList)
                {
                    aUserSelectModels.Add(new AUserSelectModel { Id = item.Id.ToString(), CreateTime = stringLongDate(item.CreateTime.ToString()), Account = item.Account });
                }
            }
            result.dataList = aUserSelectModels;
            result.Count = count;

            result.Code = Success;
            result.Message = SuccessDec;
            return result;
        }

        /// <summary>
        /// 通过token获取用户数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public BackUserResult GetUserByToken(string token)
        {
            //功能权限验证
            BackUserResult result = AllUserCheck(token);

            result.Code = Success;
            result.Message = SuccessDec;

            return result;
        }
    }
}
