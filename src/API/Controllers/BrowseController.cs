using BookApi.Application.DTOs;
using BookApi.Application.Exceptions;
using BookApi.Application.Interfaces;
using BookApi.Application.Services;
using BookApi.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrowseController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly IAuthorService _authorService;

    public BrowseController(IBookService bookService, IAuthorService authorService)
    {
        _bookService = bookService;
        _authorService = authorService;
    }

    [HttpGet("books")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAllBooks()
    {
        var books = await _bookService.GetAllAsync();

        return Ok(books);
    }

    [HttpGet("authors")]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAllAuthors()
    {
        var authors = await _authorService.GetAllAsync();

        return Ok(authors);
    }
}
