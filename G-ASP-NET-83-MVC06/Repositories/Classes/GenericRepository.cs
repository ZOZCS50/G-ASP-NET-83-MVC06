using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.Contexts;
using G_ASP_NET_83_MVC06.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _gymDbContext;
        public GenericRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _gymDbContext.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _gymDbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity member, CancellationToken ct = default)
        {
            _gymDbContext.Set<TEntity>().Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefault(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return tracking ?
                await _gymDbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, ct)
                : await _gymDbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
             return await _gymDbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _gymDbContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _gymDbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }
    }
}
