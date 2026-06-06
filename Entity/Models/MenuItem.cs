using Core.Base;

namespace Entity.Models;

public class MenuItem : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Navigation properties
    public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
}
