using Books_Swap.Application.UseCases.Queries.BooksQueries;
using Books_Swap.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Books_Swap.Application.Specification
{
    public class BookQueryExtractor : IBookQueryExtractor
    {
        private Dictionary<BookSearchField, string> _bookQueryValuesDict; 

        private void DeserializeBookQueryObjectoDict(BookQuery bookQuery)
        {
            var bookQuerySerialized = JsonSerializer.Serialize(bookQuery);

            var bookQueryDict = JsonSerializer.Deserialize<Dictionary<BookSearchField, object>>(bookQuerySerialized);

            _bookQueryValuesDict = bookQueryDict.ToDictionary(kvp =>  kvp.Key, kvp => kvp.Value?.ToString());
        }

        public async Task<IEnumerable<BookFieldSearch>> ChangeBookQueryToDbSearchParamsAsync(BookQuery bookQuery)
        {
            DeserializeBookQueryObjectoDict(bookQuery);

            var searchValuesFromDict = _bookQueryValuesDict.Where(x => x.Value != null);

            var result = new List<BookFieldSearch>();

            if (searchValuesFromDict.Count() == 0)
                return Enumerable.Empty<BookFieldSearch>();

            else if (searchValuesFromDict.Count() == 1){

                var item = searchValuesFromDict.Single();
                result.Add(new BookFieldSearch() { BookSearchField = item.Key, BookSearchData = item.Value });
            }
            else
            {
                result.AddRange(searchValuesFromDict.Select(x => new BookFieldSearch() { BookSearchField = x.Key, BookSearchData = x.Value }));
            }

            return result;
        }
    }
}
