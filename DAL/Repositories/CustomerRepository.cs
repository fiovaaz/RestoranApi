using DAL.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(RestaurantDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetCustomerWithReservationsAsync(int customerId)
    {
        return await _dbSet
            .Include(c => c.Reservations)
            .FirstOrDefaultAsync(c => c.Id == customerId);
    }

    public async Task<Customer?> GetCustomerWithOrdersAsync(int customerId)
    {
        return await _dbSet
            .Include(c => c.Orders)
            .ThenInclude(o => o.OrderItems)
            .FirstOrDefaultAsync(c => c.Id == customerId);
    }
}
