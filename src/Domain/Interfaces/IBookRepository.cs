using BookApi.Domain.Entities;

namespace BookApi.Domain.Interfaces;
public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(Guid id);
    Task AddAsync(Book book, Guid userId);
    Task UpdateAsync(Book book, Guid userId);
    Task DeleteAsync(Book book, Guid userId);
    Task<bool> ExistsByTitleAsync(string title, Guid authorId);
}
