using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Abstracts.Repositories;
using ProductCatalog.Application.Abstracts.Services;
using ProductCatalog.Application.Dtos.Order;
using ProductCatalog.Application.Dtos.Order;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Entities.Order;
using ProductCatalog.Infrastructure.Repositories;

namespace ProductCatalog.Infrastructure.Services;

public class OrderService(IOrderRepository orderRepository,IProductRepository productRepository,ICartRepository cartRepository) : IOrderService
{
    public async Task PlaceOrderAsync(int userId)
    {
        var cart = await cartRepository.GetCartByUserIdAsync(userId)
                   ?? throw new Exception("Cart not found.");

        if (cart.Items == null || !cart.Items.Any())
            throw new Exception("Cart is empty.");

        decimal total = 0m;
        var orderItems = new List<OrderItem>();

        foreach (var item in cart.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId)
                         ?? throw new Exception($"Product with ID {item.ProductId} not found.");
            //BURAYA BİR BAK STOCK TAKİBİ YAPILIYOR MU
            if (product.Stock < item.Quantity)
                throw new Exception($"'{product.Name}' does not have enough stock.");

            product.Stock -= item.Quantity;
            product.SoldCount += item.Quantity;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });

            total += item.Quantity * product.Price;

            await productRepository.UpdateAsync(product);
        }

        var newOrder = new Order
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = total,
            Items = orderItems,

        };

        await orderRepository.AddAsync(newOrder);

        // Sepeti temizle
        cart.Items!.Clear();
        await cartRepository.SaveChangesAsync();
    }


    public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await orderRepository.GetByUserIdAsync(userId);

        return orders.Select(order => new OrderDto
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            Items = order.Items.Select(i => new OrderItemDetailsDto
            {
                ProductName = i.Product?.Name ?? "",
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                ImagePath = i.Product?.ImagePath ?? ""
            }).ToList()
        }).ToList();
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await orderRepository.GetAllAsync();

        return orders.Select(order => new OrderDto
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            Items = order.Items.Select(i => new OrderItemDetailsDto
            {
                ProductName = i.Product?.Name ?? "",
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                //ImagePath = i.Product?.ImagePath ?? ""
            }).ToList()
        }).ToList();
    }
}
