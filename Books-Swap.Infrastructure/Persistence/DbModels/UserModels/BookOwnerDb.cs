using Books_Swap.Infrastructure.Persistence.DbModels.BooksModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Persistence.DbModels.UsersModels
{
    [Table("BookOwners")]
    public class BookOwnerDb
    {
        [Key]
        public int UsersBooksId { get; set; }

        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public BookDb Book { get; set; }
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public UserDb User { get; set; }
    }
}
