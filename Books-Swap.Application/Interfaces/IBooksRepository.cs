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

namespace Books_Swap.Application.Interfaces
{
    public interface IBooksRepository
    {
        Task<IEnumerable<Book>> GetAllBooksAsync(CancellationToken cancellationToken);
        Task SetBooksGenresAsync(IEnumerable<Book> books, CancellationToken cancellationToken);
        Task<IEnumerable<Book>> GetBooksByTitleAsync(string partialTitleText, CancellationToken cancellationToken);
        Task<IEnumerable<Book>> GetBooksByGenreAsync(string genre, CancellationToken cancellationToken);
        Task<IEnumerable<Book>> GetBooksByAuthorAsync(string partialAuthorNameAndSurname, CancellationToken cancellationToken);
        Task<Book> GetBookByIdAsync(int id, CancellationToken cancellationToken);

    }
}
