using AutoMapper;
using G_ASP_NET_83_MVC06.Repositories.Classes;
using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.Services.Interfaces;
using G_ASP_NET_83_MVC06.ViewModels.Plans;
using G_ASP_NET_83_MVC06.Entities;
using Microsoft.EntityFrameworkCore;

namespace G_ASP_NET_83_MVC06.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IMembershipRepository membershipRepository,IPlanRepository planRepository,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct: ct);
            //var planViewModels = plans.Select(p => new PlanViewModel
            //{
            //    Id = p.Id,
            //    Description = p.Description,
            //    DurationDays = p.DurationDays,
            //    IsActive = p.IsActive,
            //    Name = p.Name,
            //    Price = p.Price
            //});

            var planViewModels = _mapper.Map<IEnumerable<PlanViewModel>>(plans);

            return planViewModels;
        }

        public async Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {

                return null;
            }


                var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id, ct);

            if (flag) return null;


            //var planViewModel = new UpdatePlanViewModel()
            //{
            //    PlanName = plan.Name,
            //    Price = plan.Price,
            //    DurationDays = plan.DurationDays,
            //    Description = plan.Description
            //};

            var planViewModel = _mapper.Map<UpdatePlanViewModel>(plan);
            return planViewModel;
        }


        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel viewModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return false;


            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id, ct);

            if (flag) return false;

            plan.Price = viewModel.Price;
            plan.Description = viewModel.Description;
            plan.DurationDays = viewModel.DurationDays;
            plan.UpdateAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0) return true;

            else return false;
            
        }


        public async Task<bool> ToggleActivitionAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null) return false;


            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id, ct);
            if (flag) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
