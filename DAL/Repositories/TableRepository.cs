using DAL.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class TableRepository : Repository<Table>, ITableRepository
{
    public TableRepository(RestaurantDbContext context) : base(context)
    {
    }

    public async Task<Table?> GetTableWithReservationsAsync(int tableId)
    {
        return await _dbSet
            .Include(t => t.Reservations)
            .FirstOrDefaultAsync(t => t.Id == tableId);
    }
}
