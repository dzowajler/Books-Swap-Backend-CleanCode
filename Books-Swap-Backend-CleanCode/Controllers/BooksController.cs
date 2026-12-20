using Books_Swap.Application.UseCases.BookServices;
using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap_Backend_CleanCode.ViewModels.ApiModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Books_Swap_Backend_CleanCode.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private IBooksSearchService _booksSearchService { get; set; }
        public BooksController(IBooksSearchService booksSearchService)
        {
            _booksSearchService = booksSearchService;
        }

        [HttpGet("/books")]
        public Task<ApiResponse> GetAllBooksAsync(CancellationToken cancellationToken) 
        {
            return _booksSearchService.GetAllBooksAsync(cancellationToken);
        }

        [HttpGet("/books/{bookId:int:min(1)}")]
        public Task<ApiResponse> GetBookByIdAsync(int bookId, CancellationToken cancellationToken)
        {
            return _booksSearchService.GetBookByIdAsync(bookId, cancellationToken);
        }

        [HttpGet("/books/search")]
        public Task<ApiResponse> SearchForBooksByTitleAsync([FromQuery] BookQuery bookQuery, CancellationToken cancellationToken)
        {
            return _booksSearchService.GetBooksByParamsAsync(bookQuery, cancellationToken);
        }
    }
}
