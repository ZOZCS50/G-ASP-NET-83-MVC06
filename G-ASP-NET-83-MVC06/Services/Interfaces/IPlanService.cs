using G_ASP_NET_83_MVC06.ViewModels.Plans;

namespace G_ASP_NET_83_MVC06.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct=default);
        Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int id,CancellationToken ct=default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel viewModel, CancellationToken ct = default);

        Task<bool> ToggleActivitionAsync(int id, CancellationToken ct = default);
    }
}
