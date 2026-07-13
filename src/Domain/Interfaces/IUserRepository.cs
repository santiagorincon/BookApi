using BookApi.Domain.Entities;

namespace BookApi.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);

    Task<User?> GetByIdAsync(Guid id);

    Task<bool> UsernameExistsAsync(string username);

    Task AddAsync(User user);

    Task SaveChangesAsync();
}