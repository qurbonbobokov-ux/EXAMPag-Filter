using Application.DTOs;
using Application.Results;

namespace Application.Services;

public interface IMemberService
{
    Task<Result<MemberDto>> CreateAsync(CreateUpdateMemberRequest request);
    Task<Result<IEnumerable<MemberDto>>> GetAllAsync();
    Task<Result<MemberDto>> GetByIdAsync(int id);
    Task<Result> UpdateAsync(int id, CreateUpdateMemberRequest request);
    Task<Result> DeleteAsync(int id);
    Task<Result<IEnumerable<TopReaderDto>>> GetTopReadersAsync();
}
