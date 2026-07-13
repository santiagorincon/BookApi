using BookApi.Application.DTOs;
using BookApi.Application.Exceptions;
using BookApi.Application.Interfaces;
using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;

namespace BookApi.Application.Services;
public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;

    public BookService(IBookRepository bookRepository, IAuthorRepository authorRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
    }

    public async Task<BookDto> CreateAsync(BookDto request, Guid userId)
    {
        await ValidateBookDto(request);

        var author = await _authorRepository.GetByIdAsync(request.AuthorId.Value);

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            AuthorId = request.AuthorId.Value,
            Author = author,
            ReleaseDate = request.ReleaseDate
        };

        await _bookRepository.AddAsync(book, userId);

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name,
            ReleaseDate = book.ReleaseDate,
        };
    }
    public async Task<IEnumerable<BookDto>> GetAllAsync()
    {
        var books = await _bookRepository.GetAllAsync();

        return books.Select(book => new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name,
            ReleaseDate = book.ReleaseDate
        });
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book is null)
        {
            throw new NotFoundException("Book not found.");
        }

        await _bookRepository.DeleteAsync(book, userId);
    }

    public async Task<BookDto> UpdateAsync(BookDto request, Guid userId)
    {
        await ValidateBookDto(request);

        var author = await _authorRepository.GetByIdAsync(request.AuthorId.Value);
        var book = await _bookRepository.GetByIdAsync(request.Id);

        if (book is null)
        {
            throw new NotFoundException("Book not found.");
        }

        book.Title = request.Title;
        book.AuthorId = request.AuthorId.Value;
        book.Author = author;
        book.ReleaseDate = request.ReleaseDate;

        await _bookRepository.UpdateAsync(book, userId);

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name,
            ReleaseDate = book.ReleaseDate,
        };
    }

    public async Task<BookDto> GetByIdAsync(Guid id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book is null)
        {
            throw new NotFoundException("Book not found.");
        }

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name,
            ReleaseDate = book.ReleaseDate,
        };
    }

    private async Task ValidateBookDto(BookDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new BadRequestException("Title is required.");
        }

        if (request.AuthorId == null)
        {
            throw new BadRequestException("Author is required.");
        }

        var authorExists = await _authorRepository.GetByIdAsync(request.AuthorId.Value);
        if (authorExists is null)
        {
            throw new NotFoundException("Author not found.");
        }

        var exists = await _bookRepository.ExistsByTitleAsync(request.Title, request.AuthorId.Value);

        if (exists)
        {
            throw new BadRequestException("A book with this title already exists.");
        }
    }   
}
