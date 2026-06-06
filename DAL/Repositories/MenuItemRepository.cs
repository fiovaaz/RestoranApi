using DAL.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class MenuItemRepository : Repository<MenuItem>, IMenuItemRepository
{
    public MenuItemRepository(RestaurantDbContext context) : base(context)
    {
    }

    public async Task<List<MenuItem>> GetMenuItemsByCategoryAsync(string category)
    {
        return await _dbSet
            .Where(m => m.Category == category)
            .ToListAsync();
    }
}
