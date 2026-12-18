using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
public class Customer
{
    public int Id { get; set; }
    [MaxLength(60)] public required string Login { get; set; }
    public required string Phone { get; set; }
    public required string Address { get; set; }
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
}

