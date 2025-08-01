namespace ProductCatalog.Application.Dtos.Cart
{
    public class AddCartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
//productıd ve quantitiy bilgileri ile sepete eklenir