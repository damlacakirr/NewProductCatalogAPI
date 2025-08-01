using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Abstracts.Repositories;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Entities.Order;

namespace ProductCatalog.Infrastructure.Repositories
{
    public class OrderRepository(AppDbContext context) : IOrderRepository
    {
        public async Task AddAsync(Order order)
        {
            context.Orders.Add(order);
            await context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetByUserIdAsync(int userId)
        {
            return await context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }
    }
}
