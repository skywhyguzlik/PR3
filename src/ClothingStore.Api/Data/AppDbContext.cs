using Microsoft.EntityFrameworkCore;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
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

}

