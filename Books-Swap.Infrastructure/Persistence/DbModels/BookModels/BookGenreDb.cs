using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Persistence.DbModels.BooksModels
{
    [Table("BookGenres")]
    public class BookGenreDb
    {
        [Key]
        public int BookGenreId { get; set; }

        public string Genre { get; set; }
    }
}
