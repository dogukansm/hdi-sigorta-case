using System;
using System.Linq.Expressions;
using HDI.Frameworks.Core.Entity.Abstract;

namespace HDI.Frameworks.Core.Repository.Abstract
{
	public interface IEntityRepository<T> where T : class, IEntity, new()
	{
		Task<T> GetAsync(Expression<Func<T, bool>> filter, bool isDeleted = false);
		Task<T> GetByIdAsync(Guid id);
		Task<List<T>> GetListAsync(Expression<Func<T, bool>> filter = null, bool isDeleted = false);
		IQueryable<T> GetQueryable();
		Task<List<T>> GetPagedListAsync(Expression<Func<T, bool>> filter = null, int pageIndex = 0, int pageSize = 20);
		Task<int> CountAsync(Expression<Func<T, bool>> filter = null);
		Task<bool> AnyAsync(Expression<Func<T, bool>> filter);

		Task<T> AddAsync(T entity);
		Task<IList<T>> AddRangeAsync(IList<T> entities);
        Task<T> UpdateAsync(T entity);
		Task<IList<T>> UpdateRangeAsync(IList<T> entities);
        Task<bool> DeleteAsync(T entity);
        Task<bool> DeleteRangeAsync(IList<T> entities);
		Task<bool> HardDeleteAsync(T entity);
        Task<bool> HardDeleteRangeAsync(IList<T> entities);
    }
}

