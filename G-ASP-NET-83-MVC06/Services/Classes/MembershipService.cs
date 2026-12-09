using AutoMapper;
using G_ASP_NET_83_MVC06.Entities;
using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.Services.Interfaces;
using G_ASP_NET_83_MVC06.ViewModel.Membership;
using G_ASP_NET_83_MVC06.ViewModels.Memberships;

namespace G_ASP_NET_83_MVC06.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;

        
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository,IMapper mapper,IMemberRepository memberRepository,IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            this._memberRepository = memberRepository;
            this._planRepository = planRepository;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.FirstOrDefault(Mp => Mp.Id == id && Mp.EndDate > DateTime.Now,true,ct);

            if (membership is null) return false;

            if(membership.StartDate>DateTime.Now)
            {
                return await _membershipRepository.DeleteAsync(membership, ct)>0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdateAt = DateTime.Now;
                return await _membershipRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(M => M.Id == createMembership.MemberId, ct)) return false;
            var plan = await _planRepository.GetByIdAsync(createMembership.PlanId,ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date) return false;

            var latestEndDate=await _membershipRepository.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now,ct);

            if(latestEndDate.HasValue && startDate<latestEndDate.Value)
            {
                startDate = latestEndDate.Value;
            }

            var membership = new Membership()
            {
                MemberId = createMembership.MemberId,
                PlanId=createMembership.PlanId,
                StartDate=startDate,
                EndDate=startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;

        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct:ct);

            var membershipsViewModel=_mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return membershipsViewModel;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members=await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(P=>P.IsActive==true, ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
