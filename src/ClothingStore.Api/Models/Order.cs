using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
public class Order
{
    public int Id { get; set; }
    public DateTimeOffset Created { get; set; } = DateTimeOffset.UtcNow;
    [Timestamp] public byte[] Version { get; set; } = [];
    public Stage Status { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public List<OrderLine> Items { get; set; } = [];
}

