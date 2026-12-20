using Books_Swap.Infrastructure.Persistence.DbModels.BooksModels;
using Books_Swap.Infrastructure.Persistence.DbModels.UsersModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Persistence.DbContexts
{
    public class BooksSwapDbContext : DbContext
    {
        public DbSet<BookCondition> BookConditions { get; set; }
        public DbSet<BookGenre> BookGenres { get; set; }
        public DbSet<BookStatus> BookStatuses { get; set; }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BookOwners> BookOwners { get; set; }

        public BooksSwapDbContext(DbContextOptions<BooksSwapDbContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BooksSwapDbCleanCode;Trusted_Connection=True;");
        }
    }
}
