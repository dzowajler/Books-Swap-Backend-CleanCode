using Books_Swap.Application.Interfaces;
using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap.Domain;
using Books_Swap.Infrastructure.Mappers;
using Books_Swap.Infrastructure.Persistence.DbContexts;
using Books_Swap.Infrastructure.Persistence.DbModels.BooksModels;
using Books_Swap_Backend_CleanCode.ViewModels.BookModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Repositories
{
    public class BooksRepository : IBooksRepository
    {
        private BooksSwapDbContext _dbContext;

        public BooksRepository(BooksSwapDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync(CancellationToken cancellationToken)
        {
            var dbResult = await _dbContext.Books.ToListAsync(cancellationToken);

            if (dbResult.IsNullOrEmpty())
                return null;

            var domainResultBooks = dbResult
                .Select(book => book.ToDomainModel())
                .ToList();

            return domainResultBooks;
        }

        public async Task SetBooksGenresAsync(IEnumerable<Book> books, CancellationToken cancellationToken)
        {
            var booksGenresDict = await _dbContext.BookGenres.Select(x => new { x.BookGenreId, x.Genre })
                .ToDictionaryAsync(x => x.BookGenreId, x => x.Genre, cancellationToken);

            string bookGenreFromDict;

            foreach (var book in books)
            {
                booksGenresDict.TryGetValue(book.BookGenreId, out bookGenreFromDict);
                book.BookGenre = bookGenreFromDict;
            }
        }

        public async Task<IEnumerable<Book>> GetBooksByTitleAsync(string partialTitleText, CancellationToken cancellationToken)
        {
            var dbResult = await _dbContext.Books.Where( x => x.Title.ToLower().Contains(partialTitleText.ToLower()))
                .ToListAsync(cancellationToken);

            var domainResultBooks = dbResult
                .Select(book => book.ToDomainModel())
                .ToList();

            return domainResultBooks;
        }

        public async Task<IEnumerable<Book>> GetBooksByGenreAsync(string genre, CancellationToken cancellationToken)
        {
            var allBooks = await GetAllBooksAsync(cancellationToken);

            await SetBooksGenresAsync(allBooks, cancellationToken);

            var groupedBooks = allBooks.GroupBy(x => x.BookGenre).Where(x => x.Key == genre);

            return null;
        }

        public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(string partialAuthorNameAndSurname, CancellationToken cancellationToken)
        {
            var dbResult = await _dbContext.Books.Where( x=> x.Author.ToLower().Contains(partialAuthorNameAndSurname.ToLower()))
                .ToListAsync(cancellationToken);

            var domainResultBooks = dbResult
               .Select(book => book.ToDomainModel())
               .ToList();

            return domainResultBooks;
        }

        public async Task<Book> GetBookByIdAsync(int id, CancellationToken cancellationToken)
        {
            var dbResult = await _dbContext.Books.Where( x=> x.BookId == id).SingleAsync(cancellationToken);

            return dbResult.ToDomainModel();
        }
    }
}
