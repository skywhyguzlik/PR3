using Microsoft.EntityFrameworkCore;
static class DbSeeder
{
    public static async Task Initialize(this AppDbContext db, string? password)
    {
        await db.Database.MigrateAsync();
        if (!await db.Products.AnyAsync())
        {
            void AddStyle(string name, string type, string description, decimal price)
            {
                db.Products.Add(new Product
                {
                    Name = name,
                    Type = type,
                    Description = description,
                    Price = price,
                    Sizes = new[] { "S", "M", "L", "XL" }.Select((letter, i) =>
                        new Variant { Letter = letter, Number = 44 + i * 2, Stock = 12 }).ToList()
                });
            }
            AddStyle("Футболка Север", "Футболка", "Белая, плотный хлопок, прямой крой", 1490);
            AddStyle("Футболка Волна", "Футболка", "Синяя, свободный крой с принтом", 1790);
            AddStyle("Худи Графит", "Худи", "Серое, с капюшоном и карманом", 3490);
        }
        if (!string.IsNullOrWhiteSpace(password) && !await db.Customers.AnyAsync(c => c.Login == "manager"))
        {
            var m = new Customer { Login = "manager", Role = "Manager", Phone = "+70000000000", Address = "Москва" };
            m.PasswordHash = PasswordService.Hash(m, password);
            db.Customers.Add(m);
        }
        await db.SaveChangesAsync();
    }
}

