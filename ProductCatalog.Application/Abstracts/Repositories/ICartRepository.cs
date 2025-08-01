using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Entities.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Abstracts.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task AddCartAsync(Cart cart);
        Task UpdateCartAsync(Cart cart); //buna emin değilim 
        Task SaveChangesAsync();
        Task<Product?> GetProductByIdAsync(int productId);

    }
}
