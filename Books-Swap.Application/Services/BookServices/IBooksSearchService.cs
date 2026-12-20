using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap_Backend_CleanCode.ViewModels.ApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.UseCases.BookServices
{
    public interface IBooksSearchService
    {
        Task<ApiResponse> GetAllBooksAsync(CancellationToken cancellationToken);
        Task<ApiResponse> GetBooksByParamsAsync(BookQuery bookQuery, CancellationToken cancellationToken);
        Task<ApiResponse> GetBookByIdAsync(int bookId, CancellationToken cancellationToken);
    }
}
