using AutoMapper;
using AutoMapper.Execution;
using GymManagement.ViewModels.Members;
using mvc2.Repositories.Interface;
using mvc2.Services.Interfaces;
using mvc2.ViewModels.Member;

namespace mvc2.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IMemberShipRepository membershipRepo1;
        private readonly IMemberRepository membershipRepo;

        public MemberService(IMemberRepository memberRepo,
            IMapper mapper,
            IMemberShipRepository membershipRepo) {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            membershipRepo1 = membershipRepo;
        }

      

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
      var memberVM=mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
            };
            return memberVM;
        }
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
             if(await memberRepo.CheckEmailPhoneAsync(M => M.Email == createMember.Email))
            return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == createMember.Phone)) 
            return false;

          var member=  mapper.Map<mvc2.Entities.Member>(createMember);
            var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;

        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdatedAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return null;
            var MemVM=mapper.Map<UpdateMemberViewModel>(member);
            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct:ct);
            if(member is null) return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Email == updateMember.Email && M.Id != id)) 
                return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == updateMember.Phone && M.Id != id))
                return false;
            mapper.Map(updateMember, member);
            return await memberRepo.UpdateAsync(ct) > 0;

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return false;
            var flag = await membershipRepo1.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now,ct);
        if(flag) return false;
        return await memberRepo.DeleteAsync(member,ct) > 0;
        }
    }
}
