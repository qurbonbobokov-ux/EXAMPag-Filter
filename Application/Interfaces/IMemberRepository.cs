using Domain.Entities;

namespace Application.Interfaces;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(int id);
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member> AddAsync(Member member);
    Task UpdateAsync(Member member);
    Task DeleteAsync(Member member);
}
