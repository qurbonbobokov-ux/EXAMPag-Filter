using Application.DTOs;
using Application.Extensions;
using Application.Interfaces;
using Application.Results;
using Domain.Entities;

namespace Application.Services.Implementations;

public class BorrowService : IBorrowService
{
    private readonly IBorrowRepository _borrowRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;

    public BorrowService(
        IBorrowRepository borrowRepository,
        IBookRepository bookRepository,
        IMemberRepository memberRepository)
    {
        _borrowRepository = borrowRepository;
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
    }

    public async Task<Result<BorrowDto>> CreateAsync(CreateUpdateBorrowRequest request)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId);
        if (book == null)
        {
            return Result<BorrowDto>.Failure("Book not found.");
        }

        var member = await _memberRepository.GetByIdAsync(request.MemberId);
        if (member == null)
        {
            return Result<BorrowDto>.Failure("Member not found.");
        }

        var borrow = new Borrow
        {
            BookId = request.BookId,
            MemberId = request.MemberId,
            BorrowDate = request.BorrowDate,
            ReturnDate = request.ReturnDate
        };

        var created = await _borrowRepository.AddAsync(borrow);
        var inserted = await _borrowRepository.GetByIdAsync(created.Id);
        return Result<BorrowDto>.Success(inserted?.ToDto() ?? created.ToDto());
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);
        if (borrow == null)
        {
            return Result.Failure("Borrow record not found.");
        }

        await _borrowRepository.DeleteAsync(borrow);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<BorrowDto>>> GetActiveBorrowsAsync()
    {
        var borrows = await _borrowRepository.GetActiveBorrowsAsync();
        return Result<IEnumerable<BorrowDto>>.Success(borrows.Select(b => b.ToDto()));
    }

    public async Task<Result<IEnumerable<BorrowDto>>> GetAllAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();
        return Result<IEnumerable<BorrowDto>>.Success(borrows.Select(b => b.ToDto()));
    }

    public async Task<Result<BorrowDto>> GetByIdAsync(int id)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);
        return borrow is null
            ? Result<BorrowDto>.Failure("Borrow record not found.")
            : Result<BorrowDto>.Success(borrow.ToDto());
    }

    public async Task<Result<IEnumerable<BorrowDto>>> GetHistoryByMemberAsync(int memberId)
    {
        var history = await _borrowRepository.GetHistoryByMemberAsync(memberId);
        return Result<IEnumerable<BorrowDto>>.Success(history.Select(b => b.ToDto()));
    }

    public async Task<Result<IEnumerable<MonthlyBorrowReportDto>>> GetMonthlyBorrowsAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();
        var lastSixMonths = DateTime.UtcNow.AddMonths(-5);
        var report = borrows
            .Where(b => b.BorrowDate >= new DateTime(lastSixMonths.Year, lastSixMonths.Month, 1))
            .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
            .Select(g => new MonthlyBorrowReportDto
            {
                Month = $"{g.Key.Year:D4}-{g.Key.Month:D2}",
                Count = g.Count()
            })
            .OrderBy(r => r.Month)
            .ToList();

        return Result<IEnumerable<MonthlyBorrowReportDto>>.Success(report);
    }

    public async Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        var members = await _memberRepository.GetAllAsync();
        var activeBorrows = await _borrowRepository.GetActiveBorrowsAsync();
        var totalRevenue = (await _borrowRepository.GetAllAsync()).Sum(b => b.Book?.Price ?? 0);

        var summary = new DashboardStatisticsDto
        {
            TotalBooks = books.Count(),
            TotalMembers = members.Count(),
            ActiveBorrows = activeBorrows.Count(),
            TotalRevenue = totalRevenue
        };
        return Result<DashboardStatisticsDto>.Success(summary);
    }

    public async Task<Result> UpdateAsync(int id, CreateUpdateBorrowRequest request)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);
        if (borrow == null)
        {
            return Result.Failure("Borrow record not found.");
        }

        var book = await _bookRepository.GetByIdAsync(request.BookId);
        if (book == null)
        {
            return Result.Failure("Book not found.");
        }

        var member = await _memberRepository.GetByIdAsync(request.MemberId);
        if (member == null)
        {
            return Result.Failure("Member not found.");
        }

        borrow.BookId = request.BookId;
        borrow.MemberId = request.MemberId;
        borrow.BorrowDate = request.BorrowDate;
        borrow.ReturnDate = request.ReturnDate;

        await _borrowRepository.UpdateAsync(borrow);
        return Result.Success();
    }
}
