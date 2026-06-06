namespace Core.Interfaces;

public interface IOrderService
{
    Task<dynamic> GetOrderByIdAsync(int id);
    Task<IEnumerable<dynamic>> GetAllOrdersAsync();
    Task<dynamic> CreateOrderAsync(dynamic createDto);
    Task<dynamic> GetDailySalesAsync(DateTime date);
}
