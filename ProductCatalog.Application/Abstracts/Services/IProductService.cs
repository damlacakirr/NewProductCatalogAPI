using ProductCatalog.Application.Dtos.Products;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Abstracts.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> AddAsync(CreateProductDto dto);
        Task UpdateAsync(int id, CreateProductDto dto);
        Task DeleteAsync(int id);
        Task<List<ProductDto>> SearchAsync(string query); //searching
        Task<List<ProductDto>> FilterAsync(ProductFilterRequestDto dto); //filter
        Task<bool> UpdateStockAsync(int productId, int newStock); //stock güncelleme işlemi
        Task<List<ProductDto>> GetByCatalogNameAsync(string catalogName);
       


    }
}
