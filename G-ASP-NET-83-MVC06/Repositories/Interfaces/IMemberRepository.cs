using G_ASP_NET_83_MVC06.ViewModels.Members;
using G_ASP_NET_83_MVC06.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);

        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);

    }
}
