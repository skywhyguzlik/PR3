using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int VariantId { get; set; }
    public Variant Variant { get; set; } = null!;
    public int Quantity { get; set; }
    [Precision(12, 2)] public decimal UnitPrice { get; set; }
}

