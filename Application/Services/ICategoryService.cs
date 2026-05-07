using Application.DTOs;
using Application.Results;

namespace Application.Services;

public interface ICategoryService
{
    Task<Result<CategoryDto>> CreateAsync(CreateUpdateCategoryRequest request);
    Task<Result<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<Result<CategoryDto>> GetByIdAsync(int id);
    Task<Result> UpdateAsync(int id, CreateUpdateCategoryRequest request);
    Task<Result> DeleteAsync(int id);
    Task<Result<IEnumerable<CategoryWithBooksDto>>> GetCategoriesWithBooksAsync();
}
