using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Dtos.Order
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        
    }
}
//kullanıcı frontend’den sepeti onaylayıp sipariş verdiğinde, backend’e gönderilen veri