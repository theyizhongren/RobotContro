using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace RobotContro.Data
{
    public class RobotControDbcontext : DbContext
    {
        public readonly DbContextOptions<RobotControDbcontext> _options;
        protected static IConfiguration _configuration;

        /// <summary>
        /// 构造函数
        /// </summary>
        public RobotControDbcontext(DbContextOptions<RobotControDbcontext> options, IConfiguration configuration)
            : base(options)
        {
            _options = options;
            _configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            if (!optionsBuilder.IsConfigured)   // 避免重复配置
            {
                var connectionStr = _configuration.GetSection("ConnectionStrings:SqlServer").Value;
                optionsBuilder.UseSqlServer(connectionStr);
            }
        }
        
        /// <summary>
        /// SaveChanges
        /// </summary>
        /// <returns></returns>
        public override int SaveChanges()
        {
            return base.SaveChanges();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
        public virtual DbSet<AdminUser> AdminUser { get; set; }
    }
}
