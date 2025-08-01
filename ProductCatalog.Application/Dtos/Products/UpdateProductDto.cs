namespace ProductCatalog.Application.Dtos.Products;

public class UpdateProductDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? Memory { get; set; }
    public string Description { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty; //Marka değiştirilebilir
    public string? ImagePath { get; set; }
 
}
//admin panelinde ürün bilgileri güncellemek