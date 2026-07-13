using BookApi.Application.DTOs;
using BookApi.Application.Exceptions;
using BookApi.Application.Interfaces;
using BookApi.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
    {
        var books = await _bookService.GetAllAsync();

        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookDto>> GetById(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookDto request)
    {
        var userId = GetCurrentUserId();

        var book = await _bookService.CreateAsync(request, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = book.Id },
            book);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, BookDto request)
    {
        var userId = GetCurrentUserId();
        request.Id = id;
        await _bookService.UpdateAsync(request, userId);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();

        await _bookService.DeleteAsync(id, userId);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            throw new UnauthorizedException("User is not authenticated");

        return Guid.Parse(userId);
    }
}
