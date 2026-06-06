using Core.Interfaces;
using Entity.Models;

namespace DAL.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetOrderWithItemsAsync(int orderId);
    Task<List<Order>> GetOrdersByDateAsync(DateTime date);
    Task<decimal> GetDailySalesAsync(DateTime date);
}
