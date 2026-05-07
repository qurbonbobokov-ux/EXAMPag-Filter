using Domain.Entities;

namespace Application.Interfaces;

public interface IBorrowRepository
{
    Task<Borrow?> GetByIdAsync(int id);
    Task<IEnumerable<Borrow>> GetAllAsync();
    Task<IEnumerable<Borrow>> GetActiveBorrowsAsync();
    Task<IEnumerable<Borrow>> GetHistoryByMemberAsync(int memberId);
    Task<Borrow> AddAsync(Borrow borrow);
    Task UpdateAsync(Borrow borrow);
    Task DeleteAsync(Borrow borrow);
}
