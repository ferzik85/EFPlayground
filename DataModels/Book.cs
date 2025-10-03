using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EFPlayground.DataModels
{
    public class Book
    {
        public int BookId { get; set; }

        [MaxLength(100)]
        public string Title { get; set; }

        [MaxLength(255)]
        public string Content { get; set; }

        public List<Author> Authors { get; } = new();

        public List<Store> Stores { get; } = new();
    }
}
