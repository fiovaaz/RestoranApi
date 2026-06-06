namespace Core.Interfaces;

public interface IReservationService
{
    Task<dynamic> GetReservationByIdAsync(int id);
    Task<IEnumerable<dynamic>> GetAllReservationsAsync();
    Task<dynamic> CreateReservationAsync(dynamic createDto);
    Task CancelReservationAsync(int id);
}
