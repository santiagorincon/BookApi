using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookApi.Application.DTOs;
using BookApi.Application.Exceptions;
using BookApi.Application.Services;
using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;
using Moq;
using Xunit;

namespace BookApi.UnitTests.Services;

public class BookServiceTest
{
    [Fact]
    public async Task CreateAsync_Should_Create_Book()
    {
        var authorId = Guid.NewGuid();
        var author = new Author { Id = authorId, Name = "Author" };

        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        authorRepo.Setup(x => x.GetByIdAsync(authorId)).ReturnsAsync(author);
        bookRepo.Setup(x => x.ExistsByTitleAsync(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(false);
        bookRepo.Setup(x => x.AddAsync(It.IsAny<Book>(), It.IsAny<Guid>())).Returns(Task.CompletedTask)
            .Callback<Book, Guid>((b, u) => { /* no-op */ });

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Title = "New Book", AuthorId = authorId, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        var result = await svc.CreateAsync(dto, Guid.NewGuid());

        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(authorId, result.AuthorId);
        Assert.Equal(author.Name, result.AuthorName);
        bookRepo.Verify(x => x.AddAsync(It.IsAny<Book>(), It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Title_Missing()
    {
        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Title = " ", AuthorId = Guid.NewGuid(), ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        await Assert.ThrowsAsync<BadRequestException>(() => svc.CreateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Author_Missing()
    {
        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Title = "Title", AuthorId = null, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        await Assert.ThrowsAsync<BadRequestException>(() => svc.CreateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Author_NotFound()
    {
        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        authorRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Author?)null);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Title = "Title", AuthorId = Guid.NewGuid(), ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        await Assert.ThrowsAsync<NotFoundException>(() => svc.CreateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Book_Exists()
    {
        var authorId = Guid.NewGuid();
        var author = new Author { Id = authorId, Name = "Author" };

        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        authorRepo.Setup(x => x.GetByIdAsync(authorId)).ReturnsAsync(author);
        bookRepo.Setup(x => x.ExistsByTitleAsync(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(true);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Title = "Title", AuthorId = authorId, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        await Assert.ThrowsAsync<BadRequestException>(() => svc.CreateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Book()
    {
        var bookId = Guid.NewGuid();
        var author = new Author { Id = Guid.NewGuid(), Name = "Author" };
        var book = new Book { Id = bookId, Title = "T", Author = author, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetByIdAsync(bookId)).ReturnsAsync(book);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var result = await svc.GetByIdAsync(bookId);

        Assert.Equal(bookId, result.Id);
        Assert.Equal(book.Title, result.Title);
        Assert.Equal(author.Name, result.AuthorName);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Throw_When_NotFound()
    {
        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => svc.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task DeleteAsync_Should_Delete_Book()
    {
        var bookId = Guid.NewGuid();
        var book = new Book { Id = bookId };

        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetByIdAsync(bookId)).ReturnsAsync(book);
        bookRepo.Setup(x => x.DeleteAsync(book, It.IsAny<Guid>())).Returns(Task.CompletedTask);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        await svc.DeleteAsync(bookId, Guid.NewGuid());

        bookRepo.Verify(x => x.DeleteAsync(book, It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Throw_When_NotFound()
    {
        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => svc.DeleteAsync(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task UpdateAsync_Should_Update_Book()
    {
        var bookId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var author = new Author { Id = authorId, Name = "Author" };
        var book = new Book { Id = bookId, Title = "Old", AuthorId = authorId, Author = author };

        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetByIdAsync(bookId)).ReturnsAsync(book);
        authorRepo.Setup(x => x.GetByIdAsync(authorId)).ReturnsAsync(author);
        bookRepo.Setup(x => x.ExistsByTitleAsync(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(false);
        bookRepo.Setup(x => x.UpdateAsync(It.IsAny<Book>(), It.IsAny<Guid>())).Returns(Task.CompletedTask);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Id = bookId, Title = "New", AuthorId = authorId, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        var result = await svc.UpdateAsync(dto, Guid.NewGuid());

        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(author.Name, result.AuthorName);
        bookRepo.Verify(x => x.UpdateAsync(It.IsAny<Book>(), It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Should_Throw_When_Book_NotFound()
    {
        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var dto = new BookDto { Id = Guid.NewGuid(), Title = "New", AuthorId = Guid.NewGuid(), ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        await Assert.ThrowsAsync<NotFoundException>(() => svc.UpdateAsync(dto, Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_All()
    {
        var author = new Author { Id = Guid.NewGuid(), Name = "Author" };
        var book = new Book { Id = Guid.NewGuid(), Title = "T", Author = author, AuthorId = author.Id, ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow) };

        var bookRepo = new Mock<IBookRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        bookRepo.Setup(x => x.GetAllAsync()).ReturnsAsync(new[] { book });

        var svc = new BookService(bookRepo.Object, authorRepo.Object);

        var result = await svc.GetAllAsync();

        Assert.Single(result);
    }
}
