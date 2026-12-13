using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Books_Swap_Backend_CleanCode.Controllers.BooksControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        [HttpGet("/books")]
        public Task GetAllBooksAsync(CancellationToken cancellationToken) 
        {
            return null;
        }

        [HttpGet("/books/{id:int:min(1)}")]
        public Task GetBookByIdAsync(CancellationToken cancellationToken)
        {
            return null;
        }

        [HttpGet("/books/search")]
        public Task SearchForBooksByTitleAsync(CancellationToken cancellationToken)
        {
            return null;
        }
    }
}
