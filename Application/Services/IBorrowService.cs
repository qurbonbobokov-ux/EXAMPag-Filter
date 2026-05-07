using Application.DTOs;
using Application.Results;

namespace Application.Services;

public interface IBorrowService
{
    Task<Result<BorrowDto>> CreateAsync(CreateUpdateBorrowRequest request);
    Task<Result<IEnumerable<BorrowDto>>> GetAllAsync();
    Task<Result<BorrowDto>> GetByIdAsync(int id);
    Task<Result> UpdateAsync(int id, CreateUpdateBorrowRequest request);
    Task<Result> DeleteAsync(int id);
    Task<Result<IEnumerable<BorrowDto>>> GetActiveBorrowsAsync();
    Task<Result<IEnumerable<BorrowDto>>> GetHistoryByMemberAsync(int memberId);
    Task<Result<IEnumerable<MonthlyBorrowReportDto>>> GetMonthlyBorrowsAsync();
    Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync();
}
