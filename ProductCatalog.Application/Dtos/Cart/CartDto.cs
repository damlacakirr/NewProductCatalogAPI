namespace ProductCatalog.Application.Dtos.Cart
{
    public class CartDto
    {
        public int Id { get; set; }
        public List<CartItemDto>? Items { get; set; }
    }
}
