using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly AppDbContext _context;

    public BorrowRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Borrow> AddAsync(Borrow borrow)
    {
        _context.Borrows.Add(borrow);
        await _context.SaveChangesAsync();
        return borrow;
    }

    public async Task DeleteAsync(Borrow borrow)
    {
        _context.Borrows.Remove(borrow);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Borrow>> GetActiveBorrowsAsync()
    {
        return await _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.ReturnDate == null)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrow>> GetAllAsync()
    {
        return await _context.Borrows.Include(b => b.Book).Include(b => b.Member).ToListAsync();
    }

    public async Task<Borrow?> GetByIdAsync(int id)
    {
        return await _context.Borrows.Include(b => b.Book).Include(b => b.Member).FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Borrow>> GetHistoryByMemberAsync(int memberId)
    {
        return await _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.MemberId == memberId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
    }

    public async Task UpdateAsync(Borrow borrow)
    {
        _context.Borrows.Update(borrow);
        await _context.SaveChangesAsync();
    }
}
