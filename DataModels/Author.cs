using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EFPlayground.DataModels
{
    public class Author
    {
        public int AuthorId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        public List<Book> Books { get; } = new();
    }
}
