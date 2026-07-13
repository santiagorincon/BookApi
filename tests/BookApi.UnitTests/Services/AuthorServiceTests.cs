using System;
using System.Linq;
using System.Threading.Tasks;
using BookApi.Application.DTOs;
using BookApi.Application.Exceptions;
using BookApi.Application.Services;
using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;
using Moq;
using Xunit;

namespace BookApi.UnitTests.Services;

public class AuthorServiceTests
{
    [Fact]
    public async Task CreateAsync_Should_Create_Author()
    {
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.AddAsync(It.IsAny<Author>(), It.IsAny<Guid>())).Returns(Task.CompletedTask);

        var svc = new AuthorService(repo.Object);

        var dto = new AuthorDto { Name = "Name" };

        var result = await svc.CreateAsync(dto, Guid.NewGuid());

        Assert.Equal(dto.Name, result.Name);
        repo.Verify(x => x.AddAsync(It.IsAny<Author>(), It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Name_Empty()
    {
        var repo = new Mock<IAuthorRepository>();
        var svc = new AuthorService(repo.Object);

        var dto = new AuthorDto { Name = " " };

        await Assert.ThrowsAsync<BadRequestException>(() => svc.CreateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return()
    {
        var id = Guid.NewGuid();
        var author = new Author { Id = id, Name = "A" };
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(author);

        var svc = new AuthorService(repo.Object);

        var result = await svc.GetByIdAsync(id);

        Assert.Equal(author.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Throw_When_NotFound()
    {
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Author?)null);

        var svc = new AuthorService(repo.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => svc.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task DeleteAsync_Should_Delete()
    {
        var id = Guid.NewGuid();
        var author = new Author { Id = id, Name = "A" };
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(author);
        repo.Setup(x => x.DeleteAsync(author, It.IsAny<Guid>())).Returns(Task.CompletedTask);

        var svc = new AuthorService(repo.Object);

        await svc.DeleteAsync(id, Guid.NewGuid());

        repo.Verify(x => x.DeleteAsync(author, It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Throw_When_NotFound()
    {
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Author?)null);

        var svc = new AuthorService(repo.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => svc.DeleteAsync(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task UpdateAsync_Should_Update()
    {
        var id = Guid.NewGuid();
        var author = new Author { Id = id, Name = "A" };
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(author);
        repo.Setup(x => x.UpdateAsync(author, It.IsAny<Guid>())).Returns(Task.CompletedTask);

        var svc = new AuthorService(repo.Object);

        var dto = new AuthorDto { Id = id, Name = "B" };

        var result = await svc.UpdateAsync(dto, Guid.NewGuid());

        Assert.Equal(dto.Name, result.Name);
        repo.Verify(x => x.UpdateAsync(author, It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Should_Throw_When_NotFound()
    {
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Author?)null);

        var svc = new AuthorService(repo.Object);

        var dto = new AuthorDto { Id = Guid.NewGuid(), Name = "B" };

        await Assert.ThrowsAsync<NotFoundException>(() => svc.UpdateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_All()
    {
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetAllAsync()).ReturnsAsync(new[] { new Author { Id = Guid.NewGuid(), Name = "A" } });

        var svc = new AuthorService(repo.Object);

        var result = await svc.GetAllAsync();

        Assert.Single(result);
    }
}
