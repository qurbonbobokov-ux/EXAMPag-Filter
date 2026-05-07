using Application.DTOs;
using Application.Extensions;
using Application.Interfaces;
using Application.Results;
using Domain.Entities;

namespace Application.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBookRepository _bookRepository;

    public CategoryService(ICategoryRepository categoryRepository, IBookRepository bookRepository)
    {
        _categoryRepository = categoryRepository;
        _bookRepository = bookRepository;
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateUpdateCategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description
        };

        var created = await _categoryRepository.AddAsync(category);
        return Result<CategoryDto>.Success(created.ToDto());
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return Result<IEnumerable<CategoryDto>>.Success(categories.Select(c => c.ToDto()));
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category is null
            ? Result<CategoryDto>.Failure("Category not found.")
            : Result<CategoryDto>.Success(category.ToDto());
    }

    public async Task<Result> UpdateAsync(int id, CreateUpdateCategoryRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return Result.Failure("Category not found.");
        }

        category.Name = request.Name;
        category.Description = request.Description;
        await _categoryRepository.UpdateAsync(category);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return Result.Failure("Category not found.");
        }

        await _categoryRepository.DeleteAsync(category);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<CategoryWithBooksDto>>> GetCategoriesWithBooksAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        var books = await _bookRepository.GetAllAsync();

        var result = categories.Select(category => new CategoryWithBooksDto
        {
            CategoryId = category.Id,
            CategoryName = category.Name,
            Books = books.Where(book => book.CategoryId == category.Id).Select(book => book.ToDto())
        }).ToList();

        return Result<IEnumerable<CategoryWithBooksDto>>.Success(result);
    }
}
