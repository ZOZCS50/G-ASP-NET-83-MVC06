using G_ASP_NET_83_MVC06.ViewModel.Membership;
using G_ASP_NET_83_MVC06.ViewModels.Memberships;

namespace G_ASP_NET_83_MVC06.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default);

        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);

    }
}
