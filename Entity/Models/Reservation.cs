using Core.Base;

namespace Entity.Models;

public class Reservation : BaseEntity
{
    public int CustomerId { get; set; }
    public int TableId { get; set; }
    public DateTime ReservationDate { get; set; }

    // Navigation properties
    public virtual Customer Customer { get; set; } = null!;
    public virtual Table Table { get; set; } 
}
