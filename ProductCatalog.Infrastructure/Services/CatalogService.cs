namespace ProductCatalog.Infrastructure.Services;


using ProductCatalog.Application.Abstracts.Services;
using ProductCatalog.Application.Dtos.Catalogs;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Application.Abstracts.Repositories;

public class CatalogService(ICatalogRepository repository) : ICatalogService
{
    // DTO DÖNEN METOTLAR

    public async Task<List<CatalogDto>> GetAllAsync()
    {
        var catalogEntities = await repository.GetAllAsync();

        var catalogDtos = catalogEntities.Select(catalog => new CatalogDto
        {
            Id = catalog.Id,
            Name = catalog.Name
        }).ToList();

        return catalogDtos;
    }

    public async Task<CatalogDto?> GetByIdAsync(int id)
    {
        var catalogEntity = await repository.GetByIdAsync(id);

        if (catalogEntity is null)
        {
            return null;
        }

        var catalogDto = new CatalogDto
        {
            Id = catalogEntity.Id,
            Name = catalogEntity.Name
        };

        return catalogDto;
    }

    // --- DTO ALAN METOTLAR ---

    public async Task<CatalogDto> AddAsync(CreateCatalogDto catalogDto)
    {
        var newCatalog = new Catalog
        {
            Name = catalogDto.Name
        };

        await repository.AddAsync(newCatalog);

        return new CatalogDto
        {
            Id = newCatalog.Id,
            Name = newCatalog.Name
        };
    }

    public async Task UpdateAsync(int id, CreateCatalogDto catalogDto)
    {
        // 1. Güncellenecek kaydı ID ile bul.
        var existingCatalog = await repository.GetByIdAsync(id);
        if (existingCatalog is null)
        {
            throw new Exception($"Catalog with ID {id} not found.");
        }

        // 2. DTO'dan gelen verilerle mevcut Entity'yi güncelle.
        existingCatalog.Name = catalogDto.Name;

        // 3. Repository aracılığıyla veritabanını güncelle.
        // HATA BURADAYDI! Repository'e "id" yerine, güncellenmiş "existingCatalog" nesnesini göndermeliyiz.
        // Hatalı Kod: await repository.UpdateAsync(id);
        // DOĞRU KOD:
        await repository.UpdateAsync(existingCatalog);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null)
        {
            throw new Exception($"Catalog with ID {id} not found.");
        }

        await repository.DeleteAsync(id);
    }
}