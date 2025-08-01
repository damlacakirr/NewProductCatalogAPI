using Microsoft.EntityFrameworkCore;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Entities.Cart;
using ProductCatalog.Domain.Entities.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductCatalog.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
        //Product adında bir tablo oluştur.
        //EF Core’a, ilgili entity’e erişmesini söyle
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Catalog> Catalogs => Set<Catalog>();
        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Brand> Brands { get; set; } // Brand tablosu eklendi
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }






    }
}
