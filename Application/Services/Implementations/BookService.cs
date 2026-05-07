using Application.DTOs;
using Application.Extensions;
using Application.Interfaces;
using Application.Results;
using Application.Pagination;
using Domain.Entities;

namespace Application.Services.Implementations;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBorrowRepository _borrowRepository;

    public BookService(
        IBookRepository bookRepository,
        ICategoryRepository categoryRepository,
        IBorrowRepository borrowRepository)
    {
        _bookRepository = bookRepository;
        _categoryRepository = categoryRepository;
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<BookDto>> CreateAsync(CreateUpdateBookRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        if (category == null)
        {
            return Result<BookDto>.Failure("Category not found.");
        }

        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            Price = request.Price,
            PublishedYear = request.PublishedYear,
            CategoryId = request.CategoryId
        };

        var created = await _bookRepository.AddAsync(book);
        return Result<BookDto>.Success(created.ToDto());
    }

    public async Task<Result<PagedResult<BookDto>>> GetAllAsync(int page, int pageSize)
    {
        var (items, totalCount) = await _bookRepository.FilterAsync(null, null, null, null, page, pageSize);
        var dto = new PagedResult<BookDto>
        {
            Items = items.Select(b => b.ToDto()),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
        return Result<PagedResult<BookDto>>.Success(dto);
    }

    public async Task<Result<BookDto>> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        return book is null
            ? Result<BookDto>.Failure("Book not found.")
            : Result<BookDto>.Success(book.ToDto());
    }

    public async Task<Result> UpdateAsync(int id, CreateUpdateBookRequest request)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            return Result.Failure("Book not found.");
        }

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        if (category == null)
        {
            return Result.Failure("Category not found.");
        }

        book.Title = request.Title;
        book.Author = request.Author;
        book.Price = request.Price;
        book.PublishedYear = request.PublishedYear;
        book.CategoryId = request.CategoryId;

        await _bookRepository.UpdateAsync(book);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            return Result.Failure("Book not found.");
        }

        await _bookRepository.DeleteAsync(book);
        return Result.Success();
    }

    public async Task<Result<PagedResult<BookDto>>> FilterAsync(BookFilterRequest request)
    {
        var (items, totalCount) = await _bookRepository.FilterAsync(request.SearchTerm, request.CategoryId, request.MinPrice, request.MaxPrice, request.Page, request.PageSize);
        var dto = new PagedResult<BookDto>
        {
            Items = items.Select(b => b.ToDto()),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
        return Result<PagedResult<BookDto>>.Success(dto);
    }

    public async Task<Result<BookStatisticsDto>> GetStatisticsAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        var borrows = await _borrowRepository.GetAllAsync();

        var stats = new BookStatisticsDto
        {
            TotalBooks = books.Count(),
            AveragePrice = books.Any() ? books.Average(b => b.Price) : 0,
            TotalBorrows = borrows.Count()
        };

        return Result<BookStatisticsDto>.Success(stats);
    }

    public async Task<Result<IEnumerable<TopBorrowedBookDto>>> GetTopBorrowedAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();
        var top = borrows.GroupBy(b => b.Book?.Title)
            .Where(g => !string.IsNullOrEmpty(g.Key))
            .Select(g => new TopBorrowedBookDto
            {
                BookTitle = g.Key!,
                TotalBorrows = g.Count()
            })
            .OrderByDescending(x => x.TotalBorrows)
            .Take(5)
            .ToList();

        return Result<IEnumerable<TopBorrowedBookDto>>.Success(top);
    }

    public async Task<Result<BookDetailsDto>> GetDetailsAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            return Result<BookDetailsDto>.Failure("Book not found.");
        }

        var borrows = book.Borrows ?? Array.Empty<Borrow>();
        book.Borrows = borrows;
        var details = book.ToDetailsDto();
        return Result<BookDetailsDto>.Success(details);
    }
}
