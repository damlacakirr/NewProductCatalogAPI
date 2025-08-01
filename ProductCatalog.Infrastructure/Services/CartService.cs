using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Abstracts.Services;
using ProductCatalog.Application.Dtos.Cart;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Entities.Cart;
using ProductCatalog.Application.Abstracts.Repositories;

namespace ProductCatalog.Infrastructure.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;

        public CartService(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<CartDto> GetUserCartAsync(int userId)
        {
            var cart = await _repository.GetCartByUserIdAsync(userId);

            if (cart == null)
                throw new Exception("Sepet bulunamadı.");

            return new CartDto
            {
                Id = cart.Id,
                Items = cart.Items?.Select(i => new CartItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name,
                    ProductPrice = i.Product?.Price ?? 0,
                    Quantity = i.Quantity,
                    ImagePath = i.Product?.ImagePath,
                    Stock = i.Product?.Stock ?? 0
                }).ToList()
            };
        }

        public async Task AddItemAsync(int userId, AddCartItemDto dto)
        {
            var cart = await _repository.GetCartByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, Items = new List<CartItem>() };
                await _repository.AddCartAsync(cart);
            }

            var product = await _repository.GetProductByIdAsync(dto.ProductId);
            if (product == null)
                throw new Exception("Ürün bulunamadı.");

            var existingItem = cart.Items!.FirstOrDefault(i => i.ProductId == dto.ProductId);

            var totalQuantity = (existingItem?.Quantity ?? 0) + dto.Quantity;

            if (totalQuantity > product.Stock)
                throw new Exception("Stok yetersiz. Sepete eklenemez.");

            if (existingItem != null)
            {
                existingItem.Quantity = totalQuantity;
            }
            else
            {
                cart.Items!.Add(new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }

            await _repository.SaveChangesAsync();
        }


        public async Task RemoveItemAsync(int userId, int cartItemId)
        {
            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Sepet bulunamadı.");

            var item = cart.Items!.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null)
                throw new Exception("Ürün sepette bulunamadı.");

            cart.Items.Remove(item);
            await _repository.SaveChangesAsync();
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Sepet bulunamadı.");

            cart.Items!.Clear();
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateItemQuantityAsync(int userId, int cartItemId, int quantity)
        {
            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Sepet bulunamadı.");

            var item = cart.Items!.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null)
                throw new Exception("Ürün sepette bulunamadı.");

            // Ürünü al, stok kontrolü için
            var product = await _repository.GetProductByIdAsync(item.ProductId);
            if (product == null)
                throw new Exception("Ürün bulunamadı.");

            // Yeni miktar stoktan fazla mı kontrol et
            if (quantity > product.Stock)
                throw new Exception("Stok yetersiz. Miktar artırılamaz.");

            if (quantity <= 0)
            {
                cart.Items.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }

            await _repository.SaveChangesAsync();
        }

    }
}
