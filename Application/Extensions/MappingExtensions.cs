using Application.DTOs;
using Domain.Entities;

namespace Application.Extensions;

public static class MappingExtensions
{
    public static BookDto ToDto(this Book book)
        => new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = book.Category?.Name
        };

    public static CategoryDto ToDto(this Category category)
        => new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

    public static MemberDto ToDto(this Member member)
        => new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            RegisteredAt = member.RegisteredAt
        };

    public static BorrowDto ToDto(this Borrow borrow)
        => new BorrowDto
        {
            Id = borrow.Id,
            BookId = borrow.BookId,
            BookTitle = borrow.Book?.Title,
            MemberId = borrow.MemberId,
            MemberName = borrow.Member?.FullName,
            BorrowDate = borrow.BorrowDate,
            ReturnDate = borrow.ReturnDate
        };

    public static BookDetailsDto ToDetailsDto(this Book book)
        => new BookDetailsDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            Category = book.Category?.Name ?? string.Empty,
            Borrows = book.Borrows.Select(b => b.ToDto())
        };
}
