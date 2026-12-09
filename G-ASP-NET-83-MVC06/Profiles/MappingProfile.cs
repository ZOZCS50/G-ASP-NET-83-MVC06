using AutoMapper;
using G_ASP_NET_83_MVC06.ViewModels.Members;
using G_ASP_NET_83_MVC06.ViewModels.Memberships;
using G_ASP_NET_83_MVC06.ViewModels.Plans;
using G_ASP_NET_83_MVC06.Entities;
using G_ASP_NET_83_MVC06.ViewModel.Membership;

namespace G_ASP_NET_83_MVC06.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapPlan();
            MapMembership();
        }
        private void MapMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                }));


            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));


            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Plan.Name : null))
                .ForMember(D => D.MembershipStatus, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Status : null))
                .ForMember(D => D.MembershipStartDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().StartDate.ToString("yyyy-MM-dd") : null))
                .ForMember(D => D.MembershipEndDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().EndDate.ToString("yyyy-MM-dd") : null));


            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City));
        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Name));
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
