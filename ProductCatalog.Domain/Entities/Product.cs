using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductCatalog.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; } //primary key
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public string? Memory { get; set; }//tüm ürünlerde olmayacak bu yüzden string?
        public string Description { get; set; }
        public int CatalogId { get; set; } //foreign key:bu ürün hangi katalogta
                                           //product kesin bir kataloga bağlı olmak zorunda.Db de gözükür
                                           //katalog bir producta ait olmak zorunda değil product yoksa katalog var olabilir
        public Catalog? Catalog { get; set; } //ürünün bağlı olduğu katalog.one to one bir product bir kataloga aittir .Bağlantıyı kurar
        public string BrandName { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        public int SoldCount { get; set; } = 0; // Varsayılan: 0 satış
        public int Stock { get; set; } = 0; // Yeni ürün eklendiğinde belirlenir
 





    }
}