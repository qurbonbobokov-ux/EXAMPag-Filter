using Application.DTOs;
using Application.Extensions;
using Application.Interfaces;
using Application.Results;
using Domain.Entities;

namespace Application.Services.Implementations;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IBorrowRepository _borrowRepository;

    public MemberService(IMemberRepository memberRepository, IBorrowRepository borrowRepository)
    {
        _memberRepository = memberRepository;
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<MemberDto>> CreateAsync(CreateUpdateMemberRequest request)
    {
        var member = new Member
        {
            FullName = request.FullName,
            Email = request.Email,
            RegisteredAt = DateTime.UtcNow
        };

        var created = await _memberRepository.AddAsync(member);
        return Result<MemberDto>.Success(created.ToDto());
    }

    public async Task<Result<IEnumerable<MemberDto>>> GetAllAsync()
    {
        var members = await _memberRepository.GetAllAsync();
        return Result<IEnumerable<MemberDto>>.Success(members.Select(m => m.ToDto()));
    }

    public async Task<Result<MemberDto>> GetByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        return member is null
            ? Result<MemberDto>.Failure("Member not found.")
            : Result<MemberDto>.Success(member.ToDto());
    }

    public async Task<Result> UpdateAsync(int id, CreateUpdateMemberRequest request)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
        {
            return Result.Failure("Member not found.");
        }

        member.FullName = request.FullName;
        member.Email = request.Email;
        await _memberRepository.UpdateAsync(member);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
        {
            return Result.Failure("Member not found.");
        }

        await _memberRepository.DeleteAsync(member);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<TopReaderDto>>> GetTopReadersAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();
        var readers = borrows.GroupBy(b => b.Member)
            .Where(g => g.Key != null)
            .Select(g => new TopReaderDto
            {
                MemberId = g.Key!.Id,
                MemberName = g.Key.FullName,
                TotalBorrows = g.Count()
            })
            .OrderByDescending(x => x.TotalBorrows)
            .Take(3)
            .ToList();

        return Result<IEnumerable<TopReaderDto>>.Success(readers);
    }
}
