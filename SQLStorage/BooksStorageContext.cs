using EFPlayground.DataModels;
using Microsoft.EntityFrameworkCore;

namespace EFPlayground.SQLStorage
{
    public class BooksStorageContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Store> Stores { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer("Server=127.0.0.1,14333;Database=BooksStorage;User Id=sa;Password=dfRFed@0123!;TrustServerCertificate=True;");
    }
}
