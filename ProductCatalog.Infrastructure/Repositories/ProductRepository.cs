using ProductCatalog.Application.Dtos.Products;

namespace ProductCatalog.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.Include(p => p.Catalog)
                         .OrderBy(p => p.Id) // ID’ye göre sırala
                         .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.Include(p => p.Catalog) // BU SATIRI EKLEYİN
                         .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
    public IQueryable<Product> Query()
    {
        return _context.Products
            .Include(p => p.Catalog)
            .AsQueryable();
    }
    //stock bilgisi güncellenir
    public async Task<bool> UpdateStockAsync(int productId, int newStock)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return false;

        product.Stock = newStock;
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<List<Product>> GetByCatalogNameAsync(string catalogName)
    {
        return await _context.Products
            .Include(p => p.Catalog)
            .Where(p => p.Catalog != null && p.Catalog.Name.ToLower() == catalogName.ToLower())
            .ToListAsync();
    }

    Task<List<ProductDto>> IProductRepository.GetByCatalogNameAsync(string catalogName)
    {
        throw new NotImplementedException();
    }
   


    /*
     * public IQueryable<Product> Query()
{
    return _context.Products.AsQueryable();
}

     */


}
