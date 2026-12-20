using Books_Swap.Application.CQRS.Handlers.QueryHandlers.BooksQueryHandlers.Interfaces;
using Books_Swap.Application.Interfaces;
using Books_Swap.Application.Specification;
using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap_Backend_CleanCode.ViewModels.ApiModels;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.UseCases.BookServices
{
    public class BooksSearchService : IBooksSearchService
    {
        public IBooksSearchCommandHandler _booksSearchCommandHandler { get; set; }
        public IBookQueryExtractor _bookQueryExtractor { get; set; }
        public BooksSearchService(IBooksSearchCommandHandler booksSearchCommandHandler, IBookQueryExtractor bookQueryExtractor)
        {
            _booksSearchCommandHandler = booksSearchCommandHandler;
            _bookQueryExtractor = bookQueryExtractor;
        }

        public async Task<ApiResponse> GetAllBooksAsync(CancellationToken cancellationToken)
        {
            var result = await _booksSearchCommandHandler.HandleAsync(cancellationToken);

            //zastanowic sie jeszcze jak obsluzyc DbException

            if (result.IsNullOrEmpty())
                return new ApiError()
                {
                    Code = "200", Message = "No data found"
                };

            return new ApiSuccess() { Code = "200", ResponseData = result, Message = "Data was found"};
        }

        public async Task<ApiResponse> GetBookByIdAsync(int bookId, CancellationToken cancellationToken)
        {
            var result = await _booksSearchCommandHandler.HandleAsync(bookId, cancellationToken);

            if (result == null)
                return new ApiError()
                {
                    Code = "404",
                    Message = $"No data found for Id {bookId}"
                };

            return new ApiSuccess() { Code = "200", ResponseData = result, Message = "Data was found" };
        }

        // moze byc single query - id, title, author, etc
        // moze byc multiple query - title && author, title && genre

        //popatrzyc na specification pattern
        public async Task<ApiResponse> GetBooksByParamsAsync(BookQuery bookQuery, CancellationToken cancellationToken)
        {
            if (bookQuery == null)
                return new ApiError() 
                { 
                    Code = "500", Message = "bookQuery doesn't contain any parameters" 
                };

            var extractedBookQuery = await _bookQueryExtractor.ChangeBookQueryToDbSearchParamsAsync(bookQuery);

            if (extractedBookQuery == null)
                return new ApiError() 
                { 
                    Code = "500",
                    Message = "bookQuery doesn't contain any search parameters"
                };

            if (extractedBookQuery.Count() == 1)
            {
                var result = await _booksSearchCommandHandler.HandleAsync(extractedBookQuery.Single(), cancellationToken);

                return new ApiSuccess()
                {
                    Code = "200",
                    Message = "Data returned succesfully",
                    ResponseData = result
                };
            }

            return null;
        }
    }
}
