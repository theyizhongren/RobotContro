using EnumsNET;
using Microsoft.EntityFrameworkCore;
using RobotContro.Enum;
using RobotContro.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace RobotContro.Repository
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        // Add By James 20210804 成功返回的Code
        protected static int Success = (int)APIResultEnum.Success;
        // Add By James 20210804 成功返回的Message
        protected static string SuccessDec = EnumHelper.GetDescription(APIResultEnum.Success);

        // Add By James 20210804 成功返回的Code
        protected static int Fail = (int)APIResultEnum.Failure;
        // Add By James 20210804 成功返回的Message
        protected static string FailDec = EnumHelper.GetDescription(APIResultEnum.Failure);
        /// <summary>
        /// 数据库上下文
        /// </summary>
        private DbContext dataContext;

        /// <summary>
        /// 实体集合
        /// </summary>
        private readonly DbSet<TEntity> dbSet;

        /// <summary>
        /// 利用构造函数设置数据库上下文和实体集合
        /// </summary>
        /// <param name="context">数据库上下文</param>
        public BaseRepository(DbContext context)
        {
            this.dataContext = context;
            this.dbSet = context.Set<TEntity>();
        }

        public bool SaveChange()
        {
            return this.dataContext.SaveChanges() > 0;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        public void Add(TEntity entity)
        {
            if (entity == (TEntity)null)
            {
                throw new ArgumentNullException();
            }
            dbSet.Add(entity);
        }

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entities"></param>
        public void AddRange(IEnumerable<TEntity> entities)
        {
            if (entities == (TEntity)null)
                throw new ArgumentNullException();

            dbSet.AddRange(entities);
        }

        /// <summary>
        /// update
        /// </summary>
        /// <param name="entity"></param>
        public void Modify(TEntity entity)
        {
            if (entity == (TEntity)null)
                throw new ArgumentNullException();
            dbSet.Update(entity);
        }

        /// <summary>
        /// update batch
        /// </summary>
        /// <param name="entity"></param>
        public void ModifyRange(IEnumerable<TEntity> entities)
        {
            if (entities == (TEntity)null)
                throw new ArgumentNullException();
            dbSet.UpdateRange(entities);
        }

        /// <summary>
        /// 按列表删除
        /// </summary>
        /// <param name="entities"></param>
        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            if (entities == (TEntity)null)
                throw new ArgumentNullException();
            dbSet.RemoveRange(entities);
        }

        /// <summary>
        /// 按条件批量删除
        /// </summary>
        /// <param name="filter"></param>
        public void DeleteRange(Expression<Func<TEntity, bool>> filter)
        {
            var entities = dbSet.Where(filter);
            if (entities == (TEntity)null) return;
            dbSet.RemoveRange(entities);
        }

        /// <summary>
        /// 实体集合
        /// </summary>
        protected DbSet<TEntity> DbSet
        {
            get
            {
                return dbSet;
            }
        }

        /// <summary>
        /// 数据库上下文
        /// </summary>
        protected DbContext DataContext
        {
            get { return dataContext; }
        }

        public virtual IEnumerable<TEntity> GetFilteredElements(Expression<Func<TEntity, bool>> filter)
        {
            if (filter == (Expression<Func<TEntity, bool>>)null)
                throw new ArgumentNullException("filter", "过滤器不能为空");

            return dbSet.Where(filter).AsEnumerable();
        }

        ///// <summary>
        ///// 新增
        ///// </summary>
        ///// <param name="entity"></param>
        //public void Add(TEntity entity)
        //{
        //    if (entity == (TEntity)null)
        //    {
        //        throw new ArgumentNullException();
        //    }
        //    dbSet.Add(entity);
        //}

        ///// <summary>
        ///// 修改
        ///// </summary>
        ///// <param name="entity"></param>
        //public void Modify(TEntity entity)
        //{
        //    if (entity == (TEntity)null)
        //        throw new ArgumentNullException();
        //    dbSet.Update(entity);
        //}

        ///// <summary>
        ///// 保存所做修改
        ///// </summary>
        ///// <returns></returns>
        //public bool SaveChange()
        //{
        //    return this.dataContext.SaveChanges() > 0;
        //}
    }
}
