using ProductCatalog.Application.Dtos.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Abstracts.Services
{
    public interface IOrderService
    {
        Task PlaceOrderAsync(int userId);
        Task<List<OrderDto>> GetUserOrdersAsync(int userId);
        Task<List<OrderDto>> GetAllOrdersAsync(); // admin için
    }

}
