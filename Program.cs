using EFPlayground.SQLStorage;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using EFPlayground.DataModels;

namespace EFPlayground
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var db = new BooksStorageContext();

            var author = new Author { AuthorName = "Lev Tolstoy" };
            var store = new Store { StoreName = "Cool readings", City = "Krakow" };
            db.Add(new Author { AuthorName = "Lev Tolstoy"});
            db.Add(new Store { StoreName = "Cool readings", City = "Krakow" });
            db.Add(new Book { BookTitle = "War and peace", Authors = { author }, Stores = { store } });
            await db.SaveChangesAsync();

            var blog = await db.Books.FirstOrDefaultAsync();
        }
    }
}
