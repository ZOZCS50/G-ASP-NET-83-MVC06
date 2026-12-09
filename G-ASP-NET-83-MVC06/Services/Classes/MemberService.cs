using AutoMapper;
using G_ASP_NET_83_MVC06.ViewModels.Members;
using G_ASP_NET_83_MVC06.Repositories.Interfaces;
using G_ASP_NET_83_MVC06.Services.Interfaces;
using G_ASP_NET_83_MVC06.Entities;



namespace G_ASP_NET_83_MVC06.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IAttatchmentService _attatchmentService;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository,IMapper mapper,IAttatchmentService attatchmentService)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _attatchmentService = attatchmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await _attatchmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPictures");



            var member = _mapper.Map<Member>(createMember);
            member.Photo = photo; 

            var result= await _memberRepository.AddAsync(member,ct)>0;

            if(result==false)
            {
                _attatchmentService.DeleteAsync(member.Photo, "MembersPictures");
            }
            return result;
                
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(M => M.Id == id, true, ct);
            if (member is null) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            var result= await _memberRepository.DeleteAsync(member, ct)>0;
            if(result && member.Photo is not null)
            {
                _attatchmentService.DeleteAsync(member.Photo, "MembersPictures");
            }
            return result;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);

            //var membersViewModel = members.Select(M => new MemberViewModel()
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Email = M.Email,
            //    Phone = M.Phone,
            //    Gender = M.Gender.ToString()
            //});

            var membersViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return membersViewModel;


        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(id,DateTime.Now, ct);
            
            if (member is null) return null;

            
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);

            return memberViewModel;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member =await _memberRepository.FirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return null;

            //var memberViewModel = new UpdateMemberViewModel()
            //{
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    BuildingNumber=member.Address.BuildingNumber,
            //    Street=member.Address.Street,
            //    City=member.Address.City


            //};
            var memberViewModel = _mapper.Map<UpdateMemberViewModel>(member);
            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(M => M.Id == id,true, ct: ct);

            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == updateMember.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct)) return false;

            member.Email = updateMember.Email; 
            member.Phone = updateMember.Phone;
            member.Address.BuildingNumber = updateMember.BuildingNumber;
            member.Address.Street = updateMember.Street;
            member.Address.City = updateMember.City;


            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
