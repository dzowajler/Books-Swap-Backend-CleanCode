using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap.Domain;
using Books_Swap_Backend_CleanCode.ViewModels.BookModels;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.CQRS.Handlers.QueryHandlers.BooksQueryHandlers.Interfaces
{
    public interface IBooksSearchCommandHandler
    {
        Task<IEnumerable<Book>> HandleAsync(CancellationToken cancellationToken);
        Task<IEnumerable<Book>> HandleAsync(BookFieldSearch bookParamSingleSearch, CancellationToken cancellationToken);
        Task<Book> HandleAsync(int bookId, CancellationToken cancellationToken);
    }
}
