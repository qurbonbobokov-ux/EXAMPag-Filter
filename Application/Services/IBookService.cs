using Application.DTOs;
using Application.Pagination;
using Application.Results;

namespace Application.Services;

public interface IBookService
{
    Task<Result<BookDto>> CreateAsync(CreateUpdateBookRequest request);
    Task<Result<PagedResult<BookDto>>> GetAllAsync(int page, int pageSize);
    Task<Result<BookDto>> GetByIdAsync(int id);
    Task<Result> UpdateAsync(int id, CreateUpdateBookRequest request);
    Task<Result> DeleteAsync(int id);
    Task<Result<PagedResult<BookDto>>> FilterAsync(BookFilterRequest request);
    Task<Result<BookStatisticsDto>> GetStatisticsAsync();
    Task<Result<IEnumerable<TopBorrowedBookDto>>> GetTopBorrowedAsync();
    Task<Result<BookDetailsDto>> GetDetailsAsync(int id);
}
