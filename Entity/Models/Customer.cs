using Core.Base;

namespace Entity.Models;

public class Customer : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<Reservation> Reservations { get; set; } = [];
    public virtual ICollection<Order> Orders { get; set; } = [];
}
