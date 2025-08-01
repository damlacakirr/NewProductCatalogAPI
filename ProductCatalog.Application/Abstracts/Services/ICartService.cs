using ProductCatalog.Application.Dtos.Cart;

namespace ProductCatalog.Application.Abstracts.Services
{
    public interface ICartService
    {
        Task<CartDto> GetUserCartAsync(int userId);
        Task AddItemAsync(int userId, AddCartItemDto dto);
        Task RemoveItemAsync(int userId, int cartItemId);
        Task ClearCartAsync(int userId);
        Task UpdateItemQuantityAsync(int userId, int cartItemId, int quantity);

    }
}
