using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o => {
    o.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddDbContext<Shop>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Shop")
    ?? @"Server=.\SQLEXPRESS;Database=WearPR3;Trusted_Connection=True;TrustServerCertificate=True"));
builder.Services.AddAuthentication().AddBearerToken();
builder.Services.AddAuthorizationBuilder().AddPolicy("Management", p => p.RequireRole("Manager"));
builder.Services.AddScoped<IPasswordHasher<Customer>,PasswordHasher<Customer>>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<Shop>().Initialize(builder.Configuration["ManagerPassword"]);

app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/products"));
app.MapPost("/register", async (Registration r, Shop db, IPasswordHasher<Customer> hash) => {
    if (string.IsNullOrWhiteSpace(r.Login) || r.Login.Length>60 || r.Password is not {Length: >=8 and <=128}
        || string.IsNullOrWhiteSpace(r.Address) || r.Address.Length>300 || string.IsNullOrEmpty(r.Phone)
        || !System.Text.RegularExpressions.Regex.IsMatch(r.Phone, @"^\+?[0-9]{10,15}$"))
        return Results.BadRequest("Проверьте логин, телефон, адрес и пароль (8–128 символов)");
    var c = new Customer { Login=r.Login.Trim(), Address=r.Address.Trim(), Phone=r.Phone };
    if (c.Login.Equals("manager",StringComparison.OrdinalIgnoreCase) || await db.Customers.AnyAsync(x=>x.Login==c.Login))
        return Results.Conflict("Логин занят");
    c.PasswordHash=hash.HashPassword(c,r.Password);
    db.Customers.Add(c);
    try { await db.SaveChangesAsync(); }
    catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.SqlClient.SqlException { Number:2601 or 2627 })
    { return Results.Conflict("Логин занят"); }
    return Results.Created($"/customers/{c.Id}/orders",new {c.Id,c.Login,c.Role});
});
app.MapPost("/login", async (Credentials r, Shop db, IPasswordHasher<Customer> hash) => {
    var c=await db.Customers.SingleOrDefaultAsync(x=>x.Login==r.Login);
    if (c==null || r.Password==null || hash.VerifyHashedPassword(c,c.PasswordHash,r.Password)==PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    var identity=new ClaimsIdentity(new[] {
        new Claim(ClaimTypes.NameIdentifier,c.Id.ToString()), new Claim(ClaimTypes.Role,c.Role)
    },BearerTokenDefaults.AuthenticationScheme);
    return Results.SignIn(new ClaimsPrincipal(identity),authenticationScheme:BearerTokenDefaults.AuthenticationScheme);
});
app.MapGet("/products", async (Shop db,string? search) =>
    await db.Products.Where(p=>search==null || p.Name.Contains(search)).OrderBy(p=>p.Id)
        .Select(p=>new {p.Id,p.Name,p.Description,p.Type,p.Price,p.Purchases,p.OnSale,
            Sizes=p.Sizes.OrderBy(s=>s.Number).Select(s=>new {s.Id,s.Letter,s.Number,s.Stock})}).ToListAsync());
app.MapOrders();
app.Run();

record Registration(string Login,string Password,string Phone,string Address);
record Credentials(string Login,string Password);

