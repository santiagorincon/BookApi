using System;
using System.Linq;
using System.Threading.Tasks;
using BookApi.Domain.Entities;
using BookApi.Infrastructure.Data;
using BookApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BookApi.UnitTests.Repositories;

public class AuthorRepositoryTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddAsync_Should_Add_Author()
    {
        using var ctx = CreateContext();
        var repo = new AuthorRepository(ctx);

        var author = new Author { Id = Guid.NewGuid(), Name = "A" };

        await repo.AddAsync(author, Guid.NewGuid());

        var fromDb = await ctx.Authors.FirstOrDefaultAsync(a => a.Id == author.Id);

        Assert.NotNull(fromDb);
        Assert.Equal("A", fromDb!.Name);
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_NotDeleted()
    {
        using var ctx = CreateContext();
        var repo = new AuthorRepository(ctx);

        var a1 = new Author { Id = Guid.NewGuid(), Name = "A" };
        var a2 = new Author { Id = Guid.NewGuid(), Name = "B", IsDeleted = true };

        await ctx.Authors.AddRangeAsync(a1, a2);
        await ctx.SaveChangesAsync();

        var list = await repo.GetAllAsync();

        Assert.Single(list);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return()
    {
        using var ctx = CreateContext();
        var repo = new AuthorRepository(ctx);

        var a = new Author { Id = Guid.NewGuid(), Name = "A" };
        await ctx.Authors.AddAsync(a);
        await ctx.SaveChangesAsync();

        var result = await repo.GetByIdAsync(a.Id);

        Assert.NotNull(result);
        Assert.Equal(a.Name, result!.Name);
    }

    [Fact]
    public async Task DeleteAsync_Should_Mark_Deleted()
    {
        using var ctx = CreateContext();
        var repo = new AuthorRepository(ctx);

        var a = new Author { Id = Guid.NewGuid(), Name = "A" };
        await ctx.Authors.AddAsync(a);
        await ctx.SaveChangesAsync();

        await repo.DeleteAsync(a, Guid.NewGuid());

        var fromDb = await ctx.Authors.FirstAsync(x => x.Id == a.Id);
        Assert.True(fromDb.IsDeleted);
    }
}
