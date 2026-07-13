using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;
using BookApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Infrastructure.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _context;

        public AuthorRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Author author, Guid userId)
        {
            author.LastModifiedBy = userId;
            author.LastModifiedOn = DateTime.UtcNow;
            author.IsDeleted = false;
            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Author author, Guid userId)
        {
            author.LastModifiedBy = userId;
            author.LastModifiedOn = DateTime.UtcNow;
            author.IsDeleted = true;
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors
                .Where(b => !b.IsDeleted)
                .ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(Guid id)
        {
            return await _context.Authors
            .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task UpdateAsync(Author author, Guid userId)
        {
            author.LastModifiedBy = userId;
            author.LastModifiedOn = DateTime.UtcNow;
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }
    }
}
