using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.Contexts;
using G_ASP_NET_83_MVC06.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _gymDbContext;
        public PlanRepository(GymDbContext gymDbContext) 
        {
            _gymDbContext = gymDbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? predicate=null,CancellationToken ct = default)
        {
            return predicate is null?
                await _gymDbContext.Plans.AsNoTracking().ToListAsync(ct)
                : await _gymDbContext.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _gymDbContext.Plans.FindAsync(id, ct);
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
