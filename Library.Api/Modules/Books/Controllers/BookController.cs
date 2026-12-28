using Library.Api.Common.Controllers;
using Library.Api.Modules.Books.Domain;
using Library.Api.Modules.Books.Dtos;
using Library.Api.Modules.Books.Services;
using Library.Api.Modules.Users.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Modules.Books.Controllers;

[ApiController]
[Route("books")]
[Authorize]
public sealed class BookController(BookService bookService) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<BookResponse>> CreateAsync(
        CreateBookRequest request,
        CancellationToken cancellationToken)
    {
        var result = await bookService.CreateAsync(request, cancellationToken);

        if (result.IsFailure)
            return ToProblem(result.Error);

        var response = ToResponse(result.Value);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await bookService.GetByIdAsync(id, cancellationToken);

        if (result.IsFailure)
            return ToProblem(result.Error);

        return Ok(ToResponse(result.Value));
    }

    [HttpGet("isbn/{isbn}")]
    public async Task<ActionResult<BookResponse>> GetByIsbnAsync(
        string isbn,
        CancellationToken cancellationToken)
    {
        var result = await bookService.GetByIsbnAsync(isbn, cancellationToken);

        if (result.IsFailure)
            return ToProblem(result.Error);

        return Ok(ToResponse(result.Value));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookResponse>>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await bookService.GetAllAsync(page, pageSize, cancellationToken);

        if (result.IsFailure)
            return ToProblem(result.Error);

        var response = result.Value
            .Select(ToResponse)
            .ToList();

        return Ok(response);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<BookResponse>> UpdateAsync(
        Guid id,
        UpdateBookRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await bookService.UpdateAsync(id, request, cancellationToken);

        if (result.IsFailure)
            return ToProblem(result.Error);

        return Ok(ToResponse(result.Value));
    }

    private static BookResponse ToResponse(Book book)
    {
        return new BookResponse(
            book.Id,
            book.Title,
            book.Author,
            book.Publisher,
            book.Description,
            book.Isbn,
            book.Category,
            book.TotalCopies,
            book.IsActive);
    }
}
