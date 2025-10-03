using System.Collections.Generic;

namespace EFPlayground.DataModels
{
    public class Book
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public List<Author> Authors { get; } = new();
        public List<Store> Stores { get; } = new();
    }
}
