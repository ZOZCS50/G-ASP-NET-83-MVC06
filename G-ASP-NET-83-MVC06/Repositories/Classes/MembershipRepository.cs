using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.Contexts;
using G_ASP_NET_83_MVC06.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _gymDbContext;
        public MembershipRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null?
            await _gymDbContext.Memberships.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct):
            await _gymDbContext.Memberships.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).Where(predicate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _gymDbContext.Memberships.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M=>(DateTime?)M.EndDate,ct);
        }
    }
}
