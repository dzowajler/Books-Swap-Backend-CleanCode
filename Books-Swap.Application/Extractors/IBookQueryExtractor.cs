using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.Specification
{
    public interface IBookQueryExtractor
    {
        Task<IEnumerable<BookFieldSearch>> ChangeBookQueryToDbSearchParamsAsync(BookQuery bookQuery);
    }
}
