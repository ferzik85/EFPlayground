using System.Collections.Generic;

namespace EFPlayground.DataModels
{
    public class Store
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string City { get; set; }
        public List<Book> Books { get; } = new();
    }
}
