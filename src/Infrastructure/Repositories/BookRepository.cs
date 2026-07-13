using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;
using BookApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Book book, Guid userId)
    {
        book.LastModifiedBy = userId;
        book.LastModifiedOn = DateTime.UtcNow;
        book.IsDeleted = false;
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book, Guid userId)
    {
        book.LastModifiedBy = userId;
        book.LastModifiedOn = DateTime.UtcNow;
        book.IsDeleted = true;
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByTitleAsync(string title, Guid authorId)
    {
        return await _context.Books
            .AnyAsync(b => b.Title == title);
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books
            .Include(b => b.Author)
            .Where(b => !b.IsDeleted)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task UpdateAsync(Book book, Guid userId)
    {
        book.LastModifiedBy = userId;
        book.LastModifiedOn = DateTime.UtcNow;
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }
}