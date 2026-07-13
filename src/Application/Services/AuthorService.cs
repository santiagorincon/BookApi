using BookApi.Application.DTOs;
using BookApi.Application.Exceptions;
using BookApi.Application.Interfaces;
using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;

namespace BookApi.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public async Task<AuthorDto> CreateAsync(AuthorDto request, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new BadRequestException("Name is required.");
        }

        var author = new Author
        {
            Id = Guid.NewGuid(),
            Name = request.Name
        };

        await _authorRepository.AddAsync(author, userId);

        return new AuthorDto
        {
            Id = author.Id,
            Name = author.Name
        };
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var author = await _authorRepository.GetByIdAsync(id);

        if (author is null)
        {
            throw new NotFoundException("Author not found.");
        }

        await _authorRepository.DeleteAsync(author, userId);
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAsync()
    {
        var authors = await _authorRepository.GetAllAsync();

        return authors.Select(author => new AuthorDto
        {
            Id = author.Id,
            Name = author.Name
        });
    }

    public async Task<AuthorDto> GetByIdAsync(Guid id)
    {
        var author = await _authorRepository.GetByIdAsync(id);

        if (author is null)
        {
            throw new NotFoundException("Author not found.");
        }

        return new AuthorDto
        {
            Id = author.Id,
            Name = author.Name
        };
    }

    public async Task<AuthorDto> UpdateAsync(AuthorDto request, Guid userId)
    {
        var author = await _authorRepository.GetByIdAsync(request.Id);

        if (author is null)
        {
            throw new NotFoundException("Author not found.");
        }

        author.Name = request.Name;

        await _authorRepository.UpdateAsync(author, userId);

        return new AuthorDto
        {
            Id = author.Id,
            Name = author.Name
        };
    }
}
