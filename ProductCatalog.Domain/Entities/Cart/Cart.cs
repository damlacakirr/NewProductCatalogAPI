using System;
using System.Collections.Generic;

namespace ProductCatalog.Domain.Entities.Cart
{
    public class Cart
    {
        public int Id { get; set; }
        public int UserId { get; set; } // foreign key
        //Cart table daki UserId sütunu User table daki Id'ye bağlanır.
        public User? User { get; set; } // navigation property
        // ilişkili table a nesne üzerinden erişir
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem>? Items { get; set; }
    }
}
