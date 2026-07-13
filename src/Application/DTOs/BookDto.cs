using BookApi.Domain.Entities;

namespace BookApi.Application.DTOs;
public class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid? AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
}
