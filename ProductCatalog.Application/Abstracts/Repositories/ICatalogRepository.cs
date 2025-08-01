using ProductCatalog.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Abstracts.Repositories
{
    public interface ICatalogRepository
    {
        Task<List<Catalog>> GetAllAsync();
        Task<Catalog?> GetByIdAsync(int id);
        Task AddAsync(Catalog catalog);
        Task UpdateAsync(Catalog catalog);
        Task DeleteAsync(int id);
    }
}
