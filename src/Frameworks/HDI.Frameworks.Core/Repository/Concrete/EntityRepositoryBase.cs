using System;
using System.Linq.Expressions;
using HDI.Frameworks.Core.Entity.Abstract;
using HDI.Frameworks.Core.Repository.Abstract;
using Microsoft.EntityFrameworkCore;

namespace HDI.Frameworks.Core.Repository.Concrete
{
	public class EntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity>
		where TEntity : class, IEntity, new()
		where TContext : DbContext
	{
		private readonly TContext _context;
		private readonly DbSet<TEntity> _dbSet;

		public EntityRepositoryBase(TContext context)
		{
			_context = context;
			_dbSet = _context.Set<TEntity>();
		}

		public async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> filter, bool isDeleted = false)
		{
			return await _dbSet.AsNoTracking().Where(x => x.IsDeleted == isDeleted).FirstOrDefaultAsync(filter);
		}

		public async Task<TEntity> GetByIdAsync(Guid id)
		{
			return await _dbSet.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
		}

		public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filter = null, bool isDeleted = false)
		{
			var query = _dbSet.AsNoTracking().Where(x => x.IsDeleted == isDeleted);

			return filter == null ? await query.ToListAsync() : await query.Where(filter).ToListAsync();
		}

		public IQueryable<TEntity> GetQueryable()
		{
			return _dbSet.Where(x => !x.IsDeleted).AsQueryable();
		}

		public async Task<List<TEntity>> GetPagedListAsync(Expression<Func<TEntity, bool>> filter = null, int pageIndex = 0, int pageSize = 20)
		{
			var query = _dbSet.AsNoTracking().Where(x => !x.IsDeleted);

			if (filter != null)
				query = query.Where(filter);

			return await query.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
		}

		public async Task<int> CountAsync(Expression<Func<TEntity, bool>> filter = null)
		{
			var query = _dbSet.Where(x => !x.IsDeleted);
			return filter == null ? await query.CountAsync() : await query.CountAsync(filter);
		}

		public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> filter)
		{
			return await _dbSet.Where(x => !x.IsDeleted).AnyAsync(filter);
		}

		public async Task<TEntity> AddAsync(TEntity entity)
		{
			try
			{
				var entry = await _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();
				return entry.Entity;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("AddAsync", ex), ex);
			}
		}

		public async Task<TEntity> UpdateAsync(TEntity entity)
		{
			try
			{
				entity.UpdatedAt = DateTime.UtcNow;

				var existingEntry = _context.ChangeTracker.Entries<TEntity>().FirstOrDefault(x => x.Entity.Id == entity.Id);

				if (existingEntry != null)
					existingEntry.CurrentValues.SetValues(entity);
				else
					_context.Entry(entity).State = EntityState.Modified;

                await _context.SaveChangesAsync();
				return entity;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("UpdateAsync", ex), ex);
			}
		}

		public async Task<bool> DeleteAsync(TEntity entity)
		{
			try
			{
				entity.IsDeleted = true;
				entity.UpdatedAt = DateTime.UtcNow;

				_context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();
				return true;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("DeleteAsync", ex), ex);
			}
		}

		public async Task<bool> HardDeleteAsync(TEntity entity)
		{
			try
			{
				_dbSet.Remove(entity);
                await _context.SaveChangesAsync();
				return true;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("HardDeleteAsync", ex), ex);
			}
		}

		public async Task<IList<TEntity>> AddRangeAsync(IList<TEntity> entities)
		{
			try
			{
				await _dbSet.AddRangeAsync(entities);
                await _context.SaveChangesAsync();
				return entities;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("AddRangeAsync", ex), ex);
			}
		}

		public async Task<IList<TEntity>> UpdateRangeAsync(IList<TEntity> entities)
		{
			try
			{
				foreach (var entity in entities)
				{
					entity.UpdatedAt = DateTime.UtcNow;

					var existingEntry = _context.ChangeTracker.Entries<TEntity>().FirstOrDefault(x => x.Entity.Id == entity.Id);

					if (existingEntry != null)
						existingEntry.CurrentValues.SetValues(entity);
					else
						_context.Entry(entity).State = EntityState.Modified;
				}

                await _context.SaveChangesAsync();
				return entities;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("UpdateRangeAsync", ex), ex);
			}
		}

		public async Task<bool> DeleteRangeAsync(IList<TEntity> entities)
		{
			try
			{
				foreach (var entity in entities)
				{
					entity.IsDeleted = true;
					entity.UpdatedAt = DateTime.UtcNow;
					_context.Entry(entity).State = EntityState.Modified;
				}

                await _context.SaveChangesAsync();
				return true;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("DeleteRangeAsync", ex), ex);
			}
		}

		public async Task<bool> HardDeleteRangeAsync(IList<TEntity> entities)
		{
			try
			{
				_dbSet.RemoveRange(entities);
                await _context.SaveChangesAsync();
				return true;
			}
			catch (Exception ex)
			{
				throw new Exception(BuildErrorMessage("HardDeleteRangeAsync", ex), ex);
			}
		}

		private string BuildErrorMessage(string methodName, Exception ex)
		{
			var message = $"[{methodName}] Error: {ex.Message}";
			var inner = ex.InnerException;
			while (inner != null)
			{
				message += $" | Inner: {inner.Message}";
				inner = inner.InnerException;
			}

			return message;
		}
	}
}

