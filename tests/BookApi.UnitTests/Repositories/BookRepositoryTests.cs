using System;
using System.Linq;
using System.Threading.Tasks;
using BookApi.Domain.Entities;
using BookApi.Infrastructure.Data;
using BookApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BookApi.UnitTests.Repositories;

public class BookRepositoryTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddAsync_Should_Add_Book()
    {
        using var ctx = CreateContext();
        var repo = new BookRepository(ctx);

        var author = new Author { Id = Guid.NewGuid(), Name = "A" };
        await ctx.Authors.AddAsync(author);
        await ctx.SaveChangesAsync();

        var book = new Book { Id = Guid.NewGuid(), Title = "T", AuthorId = author.Id, Author = author, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        await repo.AddAsync(book, Guid.NewGuid());

        var fromDb = await ctx.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == book.Id);

        Assert.NotNull(fromDb);
        Assert.Equal("T", fromDb!.Title);
        Assert.False(fromDb.IsDeleted);
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_NotDeleted()
    {
        using var ctx = CreateContext();
        var repo = new BookRepository(ctx);

        var author = new Author { Id = Guid.NewGuid(), Name = "A" };
        await ctx.Authors.AddAsync(author);
        await ctx.SaveChangesAsync();

        var book1 = new Book { Id = Guid.NewGuid(), Title = "T1", AuthorId = author.Id, Author = author };
        var book2 = new Book { Id = Guid.NewGuid(), Title = "T2", AuthorId = author.Id, Author = author, IsDeleted = true };

        await ctx.Books.AddRangeAsync(book1, book2);
        await ctx.SaveChangesAsync();

        var list = await repo.GetAllAsync();

        Assert.Single(list);
        Assert.Equal("T1", list.First().Title);
    }

    [Fact]
    public async Task ExistsByTitleAsync_Should_Work()
    {
        using var ctx = CreateContext();
        var repo = new BookRepository(ctx);

        var author = new Author { Id = Guid.NewGuid(), Name = "A" };
        await ctx.Authors.AddAsync(author);
        await ctx.SaveChangesAsync();

        var book = new Book { Id = Guid.NewGuid(), Title = "Unique", AuthorId = author.Id, Author = author };
        await ctx.Books.AddAsync(book);
        await ctx.SaveChangesAsync();

        var exists = await repo.ExistsByTitleAsync("Unique", author.Id);

        Assert.True(exists);
    }

    [Fact]
    public async Task DeleteAsync_Should_Mark_Deleted()
    {
        using var ctx = CreateContext();
        var repo = new BookRepository(ctx);

        var author = new Author { Id = Guid.NewGuid(), Name = "A" };
        await ctx.Authors.AddAsync(author);
        await ctx.SaveChangesAsync();

        var book = new Book { Id = Guid.NewGuid(), Title = "T", AuthorId = author.Id, Author = author };
        await ctx.Books.AddAsync(book);
        await ctx.SaveChangesAsync();

        await repo.DeleteAsync(book, Guid.NewGuid());

        var fromDb = await ctx.Books.FirstAsync(b => b.Id == book.Id);

        Assert.True(fromDb.IsDeleted);
    }
}
