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
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
    {
        var authors = await _authorService.GetAllAsync();

        return Ok(authors);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuthorDto>> GetById(Guid id)
    {
        var author = await _authorService.GetByIdAsync(id);

        return Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create(AuthorDto request)
    {
        var userId = GetCurrentUserId();

        var author = await _authorService.CreateAsync(request, userId);
        return CreatedAtAction(
            nameof(GetById),
            new { id = author.Id },
            author);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, AuthorDto request)
    {
        var userId = GetCurrentUserId();
        request.Id = id;
        await _authorService.UpdateAsync(request, userId);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();

        await _authorService.DeleteAsync(id, userId);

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

