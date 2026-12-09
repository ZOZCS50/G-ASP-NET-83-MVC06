using G_ASP_NET_83_MVC06.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership,bool>>? predicate=null,CancellationToken ct=default);

        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
