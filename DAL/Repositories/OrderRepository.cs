using DAL.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(RestaurantDbContext context) : base(context)
    {
    }

    public async Task<Order?> GetOrderWithItemsAsync(int orderId)
    {
        return await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<List<Order>> GetOrdersByDateAsync(DateTime date)
    {
        return await _dbSet
            .Where(o => o.OrderDate.Date == date.Date)
            .Include(o => o.OrderItems)
            .ToListAsync();
    }

    public async Task<decimal> GetDailySalesAsync(DateTime date)
    {
        return await _dbSet
            .Where(o => o.OrderDate.Date == date.Date)
            .SumAsync(o => o.TotalAmount);
    }
}
