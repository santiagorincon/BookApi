namespace BookApi.Domain.Entities;
public class Author
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<Book> Books { get; set; } = new();

    public Guid LastModifiedBy { get; set; }

    public User LastModifiedByUser { get; set; } = null!;

    public DateTime LastModifiedOn { get; set; }

    public bool IsDeleted { get; set; }
}
