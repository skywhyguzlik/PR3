using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Type { get; set; }
    [Precision(12, 2)] public decimal Price { get; set; }
    [Timestamp] public byte[] Version { get; set; } = [];
    public long Purchases { get; set; }
    public bool OnSale { get; set; } = true;
    public List<Variant> Sizes { get; set; } = [];
}

