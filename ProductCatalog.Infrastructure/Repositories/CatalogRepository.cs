namespace ProductCatalog.Infrastructure.Repositories;

public class CatalogRepository(AppDbContext context) : ICatalogRepository
{
    public async Task<List<Catalog>> GetAllAsync()
    {
        return await context.Catalogs.Include(c => c.Products).ToListAsync();
    }

    public async Task<Catalog?> GetByIdAsync(int id)
    {
        return await context.Catalogs.Include(c => c.Products)
                                      .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Catalog catalog)
    {
        await context.Catalogs.AddAsync(catalog);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Catalog catalog)
    {
        context.Catalogs.Update(catalog);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var catalog = await context.Catalogs.FindAsync(id);
        if (catalog != null)
        {
            context.Catalogs.Remove(catalog);
            await context.SaveChangesAsync();
        }
    }
}
