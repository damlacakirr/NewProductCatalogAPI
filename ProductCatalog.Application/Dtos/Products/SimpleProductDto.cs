namespace ProductCatalog.Application.Dtos.Products;

public class SimpleProductDto
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }
}
//Sadece Name ve Price gibi özet bilgiler
//katalog içindeki ürünleri listelemek
//katalog sekmesinde ürünlerin sadece isimlerini ve fiyatlarını görmek için oluşuturuldu