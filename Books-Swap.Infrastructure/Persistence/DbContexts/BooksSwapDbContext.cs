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
        public DbSet<BookGenreDb> BookGenres { get; set; }
        public DbSet<BookStatusDb> BookStatuses { get; set; }

        public DbSet<BookDb> Books { get; set; }
        public DbSet<UserDb> Users { get; set; }
        public DbSet<BookOwnerDb> BookOwners { get; set; }

        public BooksSwapDbContext(DbContextOptions<BooksSwapDbContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BooksSwapDbCleanCode;Trusted_Connection=True;");
        }
    }
}
