using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membershipRepository )
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

   

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(id, ct);
            if(member == null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DOB <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!isOldEnough)
                return false;
            if(await _memberRepository.AnyAsync(m => m.Email == model.Email, ct)) 
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone.ToString() == model.Phone, ct))
                return false;

            var memberEntity = _mapper.Map<Member>(model);

            return await _memberRepository.AddAsync(memberEntity, ct) > 0;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: false, ct);
            return member is null? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
           var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct);
            if (member is null)
                return false;
            if(await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone.ToString() == model.Phone && m.Id != id, ct))
                return false;

            
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;
            return await _memberRepository.UpdateMemberAsync(ct) > 0;
          
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct);
            if (member is null)
                return false;
            if(await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.UtcNow, ct))
             return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
