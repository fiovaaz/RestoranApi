using Core.Interfaces;
using Entity.Models;

namespace DAL.Repositories;

public interface IMenuItemRepository : IRepository<MenuItem>
{
    Task<List<MenuItem>> GetMenuItemsByCategoryAsync(string category);
}
