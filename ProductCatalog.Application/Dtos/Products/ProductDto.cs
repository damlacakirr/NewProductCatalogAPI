namespace ProductCatalog.Application.Dtos.Products;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? Memory { get; set; }
    public string Description { get; set; } = string.Empty;
    public int CatalogId { get; set; }
    public string CatalogName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string? ImagePath { get; set; } = string.Empty;
    //Kullanıcıya dönerken ürünle birlikte görselin yolunu verir
    public int SoldCount { get; set; }
    public int Stock { get; set; }
    
}
//Name, Price, Color, Memory, Description, CatalogName
//ürün detaylarını görmek
