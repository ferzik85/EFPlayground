using System.Collections.Generic;

namespace EFPlayground.DataModels
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
        public List<Book> Books { get; } = new();
    }
}
