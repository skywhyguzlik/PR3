using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
public class Variant
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    [MaxLength(5)] public required string Letter { get; set; }
    public int Number { get; set; }
    [Timestamp] public byte[] Version { get; set; } = [];
    public int Stock { get; set; }
}

