using G_ASP_NET_83_MVC06.ViewModels.Members;

namespace G_ASP_NET_83_MVC06.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
