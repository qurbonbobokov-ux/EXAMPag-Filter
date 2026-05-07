using Domain.Entities;

namespace Application.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id);
    Task<IEnumerable<Book>> GetAllAsync();
    Task<(IEnumerable<Book> Items, int TotalCount)> FilterAsync(string? searchTerm, int? categoryId, decimal? minPrice, decimal? maxPrice, int page, int pageSize);
    Task<Book> AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Book book);
}
