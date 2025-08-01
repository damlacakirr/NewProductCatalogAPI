using ProductCatalog.Application.Dtos.Products;
using ProductCatalog.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Abstracts.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
        IQueryable<Product> Query(); //serach ve filter işlemleri için eklendi query
        Task<bool> UpdateStockAsync(int productId, int newStock);
        Task<List<ProductDto>> GetByCatalogNameAsync(string catalogName);
       

    }
}
