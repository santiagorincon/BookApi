using BookApi.Domain.Entities;

namespace BookApi.Domain.Interfaces;
public interface IAuthorRepository
{
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(Guid id);
    Task AddAsync(Author author, Guid userId);
    Task UpdateAsync(Author author, Guid userId);
    Task DeleteAsync(Author author, Guid userId);
}
