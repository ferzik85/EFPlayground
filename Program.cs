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
            await using var db = new BooksStorageContext();

            // var author = new Author {AuthorId = 1, Name = "Lev Tolstoy" };
            // var store = new Store {StoreId = 1, Alias = "Cool Readings", City = "Krakow" };
            // var book = new Book { BookId = 1, Title = "War and peace", Content = "It was in July, 1805 ...", Authors = { author }, Stores = { store } };
            // db.Add(author);
            // db.Add(store);
            // db.Add(book);
            await db.SaveChangesAsync();

            var book1 = await db.Books.FirstOrDefaultAsync();
        }
    }
}
