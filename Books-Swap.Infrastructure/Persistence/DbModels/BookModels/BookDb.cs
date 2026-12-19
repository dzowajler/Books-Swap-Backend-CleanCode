using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Persistence.DbModels.BooksModels
{
    [Table("Books")]
    public class BookDb
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(350)]
        public string Description { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string BookPhotoPath { get; set; }

        public int BookGenreId { get; set; }

        [ForeignKey("BookGenreId")]
        public BookGenreDb BookGenre { get; set; }
    }
}
