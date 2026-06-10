using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RobotContro.Data;

namespace RobotContro.Repository
{
    /// <summary>
    /// Add By James 2024-10-11
    /// 后台用户的数据仓库
    /// </summary>
    public class AdminUserRepository : BaseRepository<AdminUser>, IAdminUserRepository
    {
        private readonly RobotControDbcontext _coreDbcontext;

        public AdminUserRepository(DbContext DbContext, RobotControDbcontext coreDbcontext) : base(DbContext)
        {
            _coreDbcontext = coreDbcontext;
        }


    }
}
