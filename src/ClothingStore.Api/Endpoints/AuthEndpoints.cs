using Microsoft.EntityFrameworkCore;
static class AuthEndpoints
{
    public static void MapAuth(this WebApplication app)
    {
        app.MapPost("/register", async (Registration r, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(r.Login) || r.Login.Length > 60 || r.Password is not { Length: >= 8 and <= 128 }
                || string.IsNullOrWhiteSpace(r.Address) || r.Address.Length > 300 || string.IsNullOrEmpty(r.Phone)
                || !System.Text.RegularExpressions.Regex.IsMatch(r.Phone, @"^\+?[0-9]{10,15}$"))
                return Results.BadRequest("Проверьте логин, телефон, адрес и пароль (8–128 символов)");
            var c = new Customer { Login = r.Login.Trim(), Address = r.Address.Trim(), Phone = r.Phone };
            if (c.Login.Equals("manager", StringComparison.OrdinalIgnoreCase) || await db.Customers.AnyAsync(x => x.Login == c.Login))
                return Results.Conflict("Логин занят");
            c.PasswordHash = PasswordService.Hash(c, r.Password);
            db.Customers.Add(c);
            try { await db.SaveChangesAsync(); }
            catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
            { return Results.Conflict("Логин занят"); }
            return Results.Created($"/customers/{c.Id}/orders", new { c.Id, c.Login, c.Role });
        });
        app.MapPost("/login", async (Credentials r, AppDbContext db) =>
        {
            var c = await db.Customers.SingleOrDefaultAsync(x => x.Login == r.Login);
            if (c == null || r.Password == null || !PasswordService.Verify(c, r.Password))
                return Results.Unauthorized();
            return TokenService.Issue(c);
        });
    }
}

record Registration(string Login, string Password, string Phone, string Address);
record Credentials(string Login, string Password);

