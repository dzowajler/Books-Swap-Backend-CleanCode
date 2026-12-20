using Books_Swap.Domain;
using Books_Swap.Infrastructure.Persistence.DbModels.BooksModels;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Mappers
{
    public static class DbToDomainMappers
    {
        public static Book? ToDomainModel(this BookDb? bookDb)
        {
            if (bookDb == null)
                return null;

            return new Book()
            {
                BookId = bookDb.BookId,
                Title = bookDb.Title,
                Author = bookDb.Author,
                Description = bookDb.Description,
                Price = bookDb.Price,
                BookPhotoPath = bookDb.BookPhotoPath,
                BookGenreId = bookDb.BookGenreId
            };
        }

        public static BookGenre? ToDomainModel(this BookGenreDb bookGenreDb)
        {
            return new BookGenre()
            {
                BookGenreId = bookGenreDb.BookGenreId,
                Genre = bookGenreDb.Genre,
            };
        }
    }
}
