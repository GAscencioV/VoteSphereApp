using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;
using VoteSphereApp.Core.Domain.Interfaces;
using VoteSphereApp.Infrastructure.Persistence.Context;

namespace VoteSphereApp.Infrastructure.Persistence.Repositories
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : notnull, AuditableBaseEntity
    {
        private readonly ApplicationDbContext _context;
        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ChangeStatus(TEntity entity, string id)
        {
            var entityToChange = await _context.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == Guid.Parse(id));
            if (entityToChange == null) return false;
            entityToChange.IsActive = !entityToChange.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public virtual async Task<TEntity> CreateAsync(TEntity entity)
        {
            entity.IsActive = true;
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<ICollection<TEntity>> GetAllActiveAsync()
        {
            return await _context.Set<TEntity>().Where(e => e.IsActive).ToListAsync();
        }

        public virtual async Task<ICollection<TEntity>> GetAllAsync()
        {
            return await _context.Set<TEntity>().ToListAsync();
        }

        public virtual async Task<TEntity> GetByIdAsync(string id)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == Guid.Parse(id));

        }

        public async Task<bool> SoftDeleteAsync(TEntity entity, string id)
        {
            var entityToDelete = await _context.Set<TEntity>().FindAsync(id);
            if (entityToDelete != null && !entityToDelete.IsActive) return false;
            entityToDelete.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public virtual async Task<bool> UpdateAsync(TEntity entity, string id)
        {
            var entry = await _context.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == Guid.Parse(id));
            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
