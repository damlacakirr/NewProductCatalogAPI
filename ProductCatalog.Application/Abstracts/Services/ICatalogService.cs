using ProductCatalog.Application.Dtos.Catalogs; // DTO'lar için using ifadesini ekleyin

namespace ProductCatalog.Application.Abstracts.Services
{
    public interface ICatalogService
    {
        // DEĞİŞTİ: Artık Task<List<CatalogDto>> dönüyor
        Task<List<CatalogDto>> GetAllAsync();

        // DEĞİŞTİ: Artık Task<CatalogDto?> dönüyor
        Task<CatalogDto?> GetByIdAsync(int id);

        // DEĞİŞTİ: Artık CreateCatalogDto alıp, geriye Task<CatalogDto> dönüyor
        Task<CatalogDto> AddAsync(CreateCatalogDto catalogDto);

        // DEĞİŞTİ: Artık CreateCatalogDto alıyor
        Task UpdateAsync(int id, CreateCatalogDto catalogDto);

        // Bu metot genellikle aynı kalır
        Task DeleteAsync(int id);
    }
}