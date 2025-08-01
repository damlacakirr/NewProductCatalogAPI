namespace ProductCatalog.Infrastructure.Services;

using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Abstracts.Repositories;
using ProductCatalog.Application.Abstracts.Services;
using ProductCatalog.Application.Dtos.Products;
using ProductCatalog.Domain.Entities;

public class ProductService(IProductRepository repository, ICatalogRepository catalogRepository) : IProductService
{
    // --- DTO DÖNEN METOTLAR ---

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var productEntities = await repository.GetAllAsync();

        return productEntities.Select(product => new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Color = product.Color,
            Memory = product.Memory,
            Description = product.Description,
            CatalogId = product.CatalogId,
            CatalogName = product.Catalog?.Name ?? "",
            BrandName = product.BrandName,
            ImagePath = product.ImagePath,
            Stock = product.Stock,
            SoldCount = product.SoldCount
        }).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await repository.GetByIdAsync(id);
        if (product is null) return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Color = product.Color,
            Memory = product.Memory,
            Description = product.Description,
            CatalogId = product.CatalogId,
            CatalogName = product.Catalog?.Name ?? "",
            BrandName = product.BrandName,
            ImagePath = product.ImagePath,
            Stock = product.Stock,
            SoldCount = product.SoldCount
        };
    }

    // --- DTO ALAN METOTLAR ---

    public async Task<ProductDto> AddAsync(CreateProductDto dto)
    {
        var catalogs = await catalogRepository.GetAllAsync();
        var targetCatalog = catalogs.FirstOrDefault(c => c.Name == dto.CatalogName)
                          ?? throw new Exception($"Catalog '{dto.CatalogName}' not found.");

        var newProduct = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Color = dto.Color,
            Memory = dto.Memory,
            Description = dto.Description,
            CatalogId = targetCatalog.Id,
            BrandName = dto.BrandName,
            ImagePath = dto.ImagePath,
        };

        await repository.AddAsync(newProduct);

        return new ProductDto
        {
            Id = newProduct.Id,
            Name = newProduct.Name,
            Price = newProduct.Price,
            Color = newProduct.Color,
            Memory = newProduct.Memory,
            Description = newProduct.Description,
            CatalogId = newProduct.CatalogId,
            CatalogName = targetCatalog.Name,
            BrandName = newProduct.BrandName,
            ImagePath = newProduct.ImagePath,
            
        };
    }

    public async Task UpdateAsync(int id, CreateProductDto dto)
    {
        var product = await repository.GetByIdAsync(id)
                     ?? throw new Exception($"Product with ID {id} not found.");

        var catalogs = await catalogRepository.GetAllAsync();
        var targetCatalog = catalogs.FirstOrDefault(c => c.Name == dto.CatalogName)
                          ?? throw new Exception($"Catalog '{dto.CatalogName}' not found.");

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Color = dto.Color;
        product.Memory = dto.Memory;
        product.Description = dto.Description;
        product.CatalogId = targetCatalog.Id;
        product.BrandName = dto.BrandName;
        product.ImagePath = dto.ImagePath;
        

        await repository.UpdateAsync(product);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id)
                    ?? throw new Exception($"Product with ID {id} not found.");
        await repository.DeleteAsync(id);
    }

    public async Task<List<ProductDto>> FilterAsync(ProductFilterRequestDto dto)
    {
        var query = repository.Query();

        if (dto.CatalogId.HasValue)
            query = query.Where(p => p.CatalogId == dto.CatalogId);

        if (!string.IsNullOrEmpty(dto.BrandName))
            query = query.Where(p => p.BrandName.ToLower() == dto.BrandName.ToLower());

        if (!string.IsNullOrEmpty(dto.Color))
            query = query.Where(p => p.Color.ToLower() == dto.Color.ToLower());

        if (!string.IsNullOrEmpty(dto.Memory))
            query = query.Where(p => p.Memory != null && p.Memory.ToLower() == dto.Memory.ToLower());

        if (dto.MinPrice.HasValue)
            query = query.Where(p => p.Price >= dto.MinPrice.Value);

        if (dto.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= dto.MaxPrice.Value);

        if (!string.IsNullOrEmpty(dto.SortBy))
        {
            switch (dto.SortBy.ToLower())
            {
                case "price_asc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case "best_seller":
                    query = query.OrderByDescending(p => p.SoldCount);
                    break;
            }
        }

        var products = await query.ToListAsync();

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Color = p.Color,
            Memory = p.Memory,
            Description = p.Description,
            CatalogId = p.CatalogId,
            BrandName = p.BrandName,
            ImagePath = p.ImagePath,
            
        }).ToList();
    }

    public async Task<List<ProductDto>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLower();

        var result = await repository.Query()
            .Where(p =>
                p.Name.ToLower().Contains(lowerQuery) ||
                (p.Color != null && p.Color.ToLower().Contains(lowerQuery)) ||
                (p.Memory != null && p.Memory.ToLower().Contains(lowerQuery)) ||
                (p.BrandName != null && p.BrandName.ToLower().Contains(lowerQuery))
            ).ToListAsync();

        return result.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Color = p.Color,
            Memory = p.Memory,
            Description = p.Description,
            CatalogId = p.CatalogId,
            CatalogName = p.Catalog?.Name ?? "",
            BrandName = p.BrandName,
            ImagePath = p.ImagePath,
            //Stock = p.Stock,
            //SoldCount = p.SoldCount
        }).ToList();
    }
    //stock güncelleme
    public async Task<bool> UpdateStockAsync(int productId, int newStock)
    {
        return await repository.UpdateStockAsync(productId, newStock);
    }
    public async Task<List<ProductDto>> GetByCatalogNameAsync(string catalogName)
    {
        var products = await repository.Query()
            .Include(p => p.Catalog)
            .Where(p => p.Catalog != null && p.Catalog.Name.ToLower() == catalogName.ToLower())
            .ToListAsync();

        return products.Select(product => new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Color = product.Color,
            Memory = product.Memory,
            Description = product.Description,
            CatalogId = product.CatalogId,
            CatalogName = product.Catalog?.Name ?? "",
            BrandName = product.BrandName,
            ImagePath = product.ImagePath,
            
        }).ToList();
    }
    



}
