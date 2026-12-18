using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Shop")
    ?? @"Server=.\SQLEXPRESS;Database=WearPR3;Trusted_Connection=True;TrustServerCertificate=True"));
builder.Services.AddAuthentication().AddBearerToken();
builder.Services.AddAuthorizationBuilder().AddPolicy("Management", p => p.RequireRole("Manager"));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Initialize(builder.Configuration["ManagerPassword"]);

app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/products"));
app.MapAuth();
app.MapClothes();
app.MapOrders();
app.Run();

