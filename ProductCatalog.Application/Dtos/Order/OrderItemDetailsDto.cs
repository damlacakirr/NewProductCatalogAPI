using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Dtos.Order
{
    public class OrderItemDetailsDto
    {
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ImagePath { get; set; }
       
    }
}
//sipariş geçmişi veya sipariş detayları görüntülenirken kullanılır.