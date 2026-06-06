using DAL.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class ReservationRepository : Repository<Reservation>, IReservationRepository
{
    public ReservationRepository(RestaurantDbContext context) : base(context)
    {
    }

    public async Task<Reservation?> GetReservationWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(r => r.Customer)
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Reservation>> GetTableReservationsAsync(int tableId, DateTime date)
    {
        // Tam tarih ve saat kontrol: aynı saatte iki rezervasyon olamaz
        return await _dbSet
            .Where(r => r.TableId == tableId && r.ReservationDate == date)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetTableReservationsByDateAsync(int tableId, DateTime date)
    {
        // Sadece tarih kontrol: tüm gün rezervasyonları listele
        return await _dbSet
            .Where(r => r.TableId == tableId && r.ReservationDate.Date == date.Date)
            .ToListAsync();
    }
}
