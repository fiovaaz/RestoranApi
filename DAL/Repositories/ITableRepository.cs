using Core.Interfaces;
using Entity.Models;

namespace DAL.Repositories;

public interface ITableRepository : IRepository<Table>
{
    Task<Table?> GetTableWithReservationsAsync(int tableId);
}
