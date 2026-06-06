namespace Core.Interfaces;

public interface ICustomerService
{
    Task<dynamic> GetCustomerByIdAsync(int id);
    Task<IEnumerable<dynamic>> GetAllCustomersAsync();
    Task<dynamic> CreateCustomerAsync(dynamic createDto);
    Task UpdateCustomerAsync(int id, dynamic updateDto);
    Task DeleteCustomerAsync(int id);
}
