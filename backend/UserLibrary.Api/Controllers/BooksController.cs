using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserLibrary.Api.Extensions;
using UserLibrary.Application.DTOs.Book;
using UserLibrary.Application.Interfaces;

namespace UserLibrary.Api.Controllers
{
    [ApiController]
    [Route("api/books")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<BookResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<BookResponse>>> GetAllAsync(CancellationToken cancellationToken)
        {
            return Ok(await _bookService.GetAllAsync(User.GetUserId(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return Ok(await _bookService.GetByIdAsync(id, User.GetUserId(), cancellationToken));
        }

        [HttpPost]
        [ProducesResponseType(typeof(BookResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BookResponse>> CreateAsync(
            [FromBody] CreateBookRequest request,
            CancellationToken cancellationToken)
        {
            var book = await _bookService.CreateAsync(request, User.GetUserId(), cancellationToken);

            return CreatedAtAction(nameof(GetByIdAsync), new { id = book.Id }, book);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] UpdateBookRequest request,
            CancellationToken cancellationToken)
        {
            if (id != request.Id)
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid request",
                    Detail = "The id in the route does not match the id in the body."
                });

            await _bookService.UpdateAsync(request, User.GetUserId(), cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            await _bookService.DeleteAsync(id, User.GetUserId(), cancellationToken);

            return NoContent();
        }
    }
}
