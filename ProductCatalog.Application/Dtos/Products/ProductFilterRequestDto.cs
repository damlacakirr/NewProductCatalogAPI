using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Dtos.Products
{
    public class ProductFilterRequestDto
    {
        public int? CatalogId { get; set; }
        public string? BrandName { get; set; }
        public string? Color { get; set; }
        public string? Memory { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public string? SortBy { get; set; } // price_asc, price_desc, best_seller
    }

}
