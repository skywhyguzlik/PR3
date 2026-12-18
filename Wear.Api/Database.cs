using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class Customer
{
    public int Id { get; set; }
    [MaxLength(60)] public required string Login { get; set; }
    public required string Phone { get; set; }
    public required string Address { get; set; }
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
}

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Type { get; set; }
    [Precision(12,2)] public decimal Price { get; set; }
    [Timestamp] public byte[] Version { get; set; } = [];
    public long Purchases { get; set; }
    public bool OnSale { get; set; } = true;
    public List<Variant> Sizes { get; set; } = [];
}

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

public enum Stage { New, Processing, Shipped, Delivered, Cancelled }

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

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int VariantId { get; set; }
    public Variant Variant { get; set; } = null!;
    public int Quantity { get; set; }
    [Precision(12,2)] public decimal UnitPrice { get; set; }
}

public class Shop(DbContextOptions<Shop> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Variant> Variants => Set<Variant>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Customer>().HasIndex(x => x.Login).IsUnique();
        b.Entity<Variant>().HasIndex(x => new { x.ProductId, x.Letter }).IsUnique();
        b.Entity<Variant>().ToTable(t => t.HasCheckConstraint("CK_Stock", "[Stock]>=0"));
        b.Entity<OrderLine>().ToTable(t => t.HasCheckConstraint("CK_Quantity", "[Quantity]>0"));
        b.Entity<Order>().Property(x => x.Status).HasConversion<string>();
        b.Entity<Order>().HasIndex(x => new { x.CustomerId, x.Status });
        b.Entity<Product>().Property(x => x.Name).UseCollation("Cyrillic_General_100_CI_AS");
    }

    public async Task Initialize(string? password)
    {
        await Database.EnsureCreatedAsync();
        if (!await Products.AnyAsync())
        {
            void AddStyle(string name, string type, string description, decimal price)
            {
                Products.Add(new Product { Name=name, Type=type, Description=description, Price=price,
                    Sizes = new[]{"S","M","L","XL"}.Select((letter,i) =>
                        new Variant { Letter=letter, Number=44+i*2, Stock=12 }).ToList() });
            }
            AddStyle("Футболка Север", "Футболка", "Белая, плотный хлопок, прямой крой", 1490);
            AddStyle("Футболка Волна", "Футболка", "Синяя, свободный крой с принтом", 1790);
            AddStyle("Худи Графит", "Худи", "Серое, с капюшоном и карманом", 3490);
        }
        if (!string.IsNullOrWhiteSpace(password) && !await Customers.AnyAsync(c=>c.Login=="manager"))
        {
            var m = new Customer { Login="manager", Role="Manager", Phone="+70000000000", Address="Москва" };
            m.PasswordHash = new PasswordHasher<Customer>().HashPassword(m,password);
            Customers.Add(m);
        }
        await SaveChangesAsync();
    }
}
