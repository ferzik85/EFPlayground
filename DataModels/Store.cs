using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EFPlayground.DataModels
{
    public class Store
    {
        public int StoreId { get; set; }

        [MaxLength(100)]
        public string Alias { get; set; }

        [MaxLength(100)]
        public string City { get; set; }

        public List<Book> Books { get; } = new();
    }
}
