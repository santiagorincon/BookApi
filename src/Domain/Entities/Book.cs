namespace BookApi.Domain.Entities;
public class Book
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateOnly ReleaseDate { get; set; }

    public Guid AuthorId { get; set; }

    public Author Author { get; set; } = null!;

    public Guid LastModifiedBy { get; set; }

    public User LastModifiedByUser { get; set; } = null!;

    public DateTime LastModifiedOn { get; set;}

    public bool IsDeleted { get; set; }
}
