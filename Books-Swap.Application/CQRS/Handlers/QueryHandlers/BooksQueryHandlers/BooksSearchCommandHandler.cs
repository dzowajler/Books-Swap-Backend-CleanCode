using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap.Application.CQRS.Handlers.QueryHandlers.BooksQueryHandlers.Interfaces;
using Books_Swap.Application.Interfaces;
using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap.Domain;
using Books_Swap_Backend_CleanCode.ViewModels.BookModels;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.CQRS.Handlers.QueryHandlers.BooksQueryHandlers
{
    public class BooksSearchCommandHandler : IBooksSearchCommandHandler
    {
        private IBooksRepository _booksRepository { get; set; }

        private Dictionary<BookSearchField, Func<string, CancellationToken, Task<IEnumerable<Book>>>> _searchBySingleParamBooksFuncsDict;

        public BooksSearchCommandHandler(IBooksRepository booksRepository)
        {
            _booksRepository = booksRepository;

            _searchBySingleParamBooksFuncsDict = new Dictionary<BookSearchField, Func<string, CancellationToken, Task<IEnumerable<Book>>>> {
                { BookSearchField.Title, _booksRepository.GetBooksByTitleAsync },
                { BookSearchField.Author, _booksRepository.GetBooksByAuthorAsync },
                { BookSearchField.Genre, _booksRepository.GetBooksByGenreAsync }
            };
        }

        public async Task<IEnumerable<Book>> HandleAsync(CancellationToken cancellationToken)
        {
            var result = await _booksRepository.GetAllBooksAsync(cancellationToken);

            if(result.IsNullOrEmpty())
                return Enumerable.Empty<Book>();

            await _booksRepository.SetBooksGenresAsync(result, cancellationToken);

            return result;
        }

        public async Task<IEnumerable<Book>> HandleAsync(BookFieldSearch bookParamSingleSearch, CancellationToken cancellationToken)
        {
            var singleSearchFuncAndParam = _searchBySingleParamBooksFuncsDict.Where(x => x.Key == bookParamSingleSearch.BookSearchField)
             .Single();
            
            var result = await singleSearchFuncAndParam.Value.Invoke(bookParamSingleSearch.BookSearchData, cancellationToken);
            
            if (result.IsNullOrEmpty())
                return Enumerable.Empty<Book>();
           
            await _booksRepository.SetBooksGenresAsync(result, cancellationToken);

            return result;
        }

        public async Task<Book> HandleAsync(int bookId, CancellationToken cancellationToken)
        {
            var result = await _booksRepository.GetBookByIdAsync(bookId, cancellationToken);

            if (result == null)
                return null;

            await _booksRepository.SetBooksGenresAsync(new List<Book>() { result }, cancellationToken);

            return result;
        }
    }
}
