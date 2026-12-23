using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Classes;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMembershipRepository _membershipRepository;
    private readonly IMapper _mapper;
    private readonly IAttachmentService _attachmentService;
    public const string PhotosFolder = "MembersPictures";

    public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository, IMapper mapper, IAttachmentService attachmentService)
    {
        _memberRepository = memberRepository;
        _membershipRepository = membershipRepository;
        _mapper = mapper;
        _attachmentService = attachmentService;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<MemberViewModel>>(members);
    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
    {
        if (memberId <= 0) return null;

        var now = DateTime.Now;
        var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
        if (member is null) return null;

        var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
        var membership = member.Memberships.FirstOrDefault();
        if (membership is not null)
            viewModel.MembershipStatus = membership.StartDate > now ? "Upcoming" : "Active";
        return viewModel;
    }

    public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
    {
        var isOldEnough = model.DateOfBirth != default
            && model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
        if (!isOldEnough) return false;

        if (await ContactAlreadyUsedAsync(model.Email, model.Phone, null, ct))
            return false;

        if (model.PhotoFile is null) return false;
        await using var stream = model.PhotoFile.OpenReadStream();
        var photo = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, PhotosFolder, ct);
        if (photo is null) return false;

        try
        {
            var member = _mapper.Map<Member>(model);
            member.Photo = photo;
            if (await _memberRepository.AddAsync(member, ct) > 0) return true;
            _attachmentService.Delete(photo, PhotosFolder);
            return false;
        }
        catch
        {
            _attachmentService.Delete(photo, PhotosFolder);
            throw;
        }
    }

    public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
        if (member is null) return false;

        if (await ContactAlreadyUsedAsync(model.Email, model.Phone, id, ct))
            return false;

        // AutoMapper changes only the contact and address fields; protected fields are ignored.
        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;
        return await _memberRepository.UpdateAsync(ct) > 0;
    }

    public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
        if (member is null) return false;

        var now = DateTime.Now;
        if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
            return false;

        // Expired membership history is removed by the existing cascade FK.
        var removed = await _memberRepository.DeleteAsync(member, ct) > 0;
        if (removed && member.Photo is not null)
            _attachmentService.Delete(member.Photo, PhotosFolder);
        return removed;
    }

    public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default) =>
        _memberRepository.GetPhotoAsync(memberId, ct);

    private async Task<bool> ContactAlreadyUsedAsync(string email, string phone, int? exceptId, CancellationToken ct)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _memberRepository.AnyAsync(m => m.Email.ToLower() == normalizedEmail
                   && (!exceptId.HasValue || m.Id != exceptId.Value), ct)
            || await _memberRepository.AnyAsync(m => m.Phone == phone
                   && (!exceptId.HasValue || m.Id != exceptId.Value), ct);
    }
}
