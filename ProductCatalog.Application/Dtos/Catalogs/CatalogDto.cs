using ProductCatalog.Application.Dtos.Products;

namespace ProductCatalog.Application.Dtos.Catalogs;

public class CatalogDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Ürün listesi (sadece gerekli bilgilerle!)
    public List<SimpleProductDto> Products { get; set; } = new();
}
