using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductCatalog.Domain.Entities
{
    public class Catalog
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Product>? Products { get; set; }
        //navigation propert:katalogta hangi ürünler var
        //ef core sayesinde bir katalog nesnesi üzerinden ona ait ürünlere ulaşabilmemizi sağlar
    }
}