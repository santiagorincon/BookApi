using BookApi.Application.DTOs;

namespace BookApi.Application.Interfaces;
public interface IAuthorService
{
    Task<AuthorDto> CreateAsync(AuthorDto request, Guid userId);
    Task<AuthorDto> UpdateAsync(AuthorDto request, Guid userId);
    Task<AuthorDto> GetByIdAsync(Guid id);

    Task<IEnumerable<AuthorDto>> GetAllAsync();

    Task DeleteAsync(Guid id, Guid userId);
}
