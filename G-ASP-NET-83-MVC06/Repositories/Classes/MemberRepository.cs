using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.ViewModels.Members;
using G_ASP_NET_83_MVC06.Contexts;
using G_ASP_NET_83_MVC06.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _gymDbContext;
        public MemberRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _gymDbContext.Members
                .AsNoTracking()
                .Include(M => M.Plans.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(M => M.Id == memberId, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _gymDbContext.Members
                .Where(M => M.Id == memberId)
                .Select(M => M.Photo)
                .FirstOrDefaultAsync(ct);
        }
    }
}
