namespace ProductCatalog.Application.Dtos.Products;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Color { get; set; } = string.Empty;
    public string? Memory { get; set; }//tüm ürünlerde olmayacak bu yüzden string?
    public string Description { get; set; } = string.Empty;
    public string CatalogName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty; 
    public string? ImagePath { get; set; }
   
}
//admin panelinde ürün oluşturmak 