using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace RobotContro.Repository
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="filter">筛选条件</param>
        /// <returns></returns>
        IEnumerable<TEntity> GetFilteredElements(Expression<Func<TEntity, bool>> filter);

        /// <summary>
        /// 将对象的修改保存到仓储中
        /// </summary>
        /// <param name="entity">被修改的对象</param>
        void Modify(TEntity entity);

        /// <summary>
        /// 将批量对象的修改保存到仓储中
        /// </summary>
        /// <param name="entity">被修改的对象</param>
        void ModifyRange(IEnumerable<TEntity> entity);



        /// <summary>
        /// 保存修改
        /// </summary>
        /// <returns></returns>
        bool SaveChange();

        /// <summary>
        /// 向仓储中添加一条对象
        /// </summary>
        /// <param name="entity">要添加的对象</param>
        void Add(TEntity entity);

        /// <summary>
        /// 向仓储中添加多条对象
        /// </summary>
        /// <param name="entity">要添加的对象</param>
        void AddRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// 按列表删除
        /// </summary>
        /// <param name="entities"></param>
        void DeleteRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// 根据条件批量删除
        /// </summary>
        /// <param name="filter">条件filter</param>
        void DeleteRange(Expression<Func<TEntity, bool>> filter);
    }
}
