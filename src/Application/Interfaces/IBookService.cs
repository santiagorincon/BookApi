using BookApi.Application.DTOs;

namespace BookApi.Application.Interfaces;
public interface IBookService
{
    Task<BookDto> CreateAsync(BookDto request, Guid userId);
    Task<BookDto> UpdateAsync(BookDto request, Guid userId);
    Task<BookDto> GetByIdAsync(Guid id);

    Task<IEnumerable<BookDto>> GetAllAsync();

    Task DeleteAsync(Guid id, Guid userId);
}
