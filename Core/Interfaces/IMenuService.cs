namespace Core.Interfaces;

public interface IMenuService
{
    Task<dynamic> GetMenuItemByIdAsync(int id);
    Task<IEnumerable<dynamic>> GetAllMenuItemsAsync();
    Task<dynamic> CreateMenuItemAsync(dynamic createDto);
    Task UpdateMenuItemAsync(int id, dynamic updateDto);
    Task DeleteMenuItemAsync(int id);
}
