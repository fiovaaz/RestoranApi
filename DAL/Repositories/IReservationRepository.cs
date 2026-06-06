using Core.Interfaces;
using Entity.Models;

namespace DAL.Repositories;

public interface IReservationRepository : IRepository<Reservation>
{
    Task<Reservation?> GetReservationWithDetailsAsync(int id);
    Task<List<Reservation>> GetTableReservationsAsync(int tableId, DateTime date);
    Task<List<Reservation>> GetTableReservationsByDateAsync(int tableId, DateTime date);
}
