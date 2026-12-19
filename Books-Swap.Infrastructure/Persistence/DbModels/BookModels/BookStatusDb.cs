using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Persistence.DbModels.BooksModels
{
    [Table("BooksStatuses")]
    public class BookStatusDb
    {
        [Key]
        public int BookStatusId { get; set; }

        public string Status { get; set; }
    }
}
