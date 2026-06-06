using Core.Base;

namespace Entity.Models;

public class Table : BaseEntity
{
    public int TableNumber { get; set; }
    public int Capacity { get; set; }
    public bool IsReserved { get; set; }

    // Navigation properties
    public virtual ICollection<Reservation> Reservations { get; set; } = [];
}
