namespace Business.DTOs;

public class CreateReservationDto
{
    public int CustomerId { get; set; }
    public int TableId { get; set; }
    public DateTime ReservationDate { get; set; }
}

public class ReservationDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int TableId { get; set; }
    public DateTime ReservationDate { get; set; }
    public CustomerDto? Customer { get; set; }
    public TableDto? Table { get; set; }
}

public class TableDto
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public int Capacity { get; set; }
    public bool IsReserved { get; set; }
}
