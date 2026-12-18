using Microsoft.EntityFrameworkCore;
static class ClothesEndpoints
{
    public static void MapClothes(this WebApplication app)
    {
        app.MapGet("/products", async (AppDbContext db, string? search) =>
       await db.Products.Where(p => search == null || p.Name.Contains(search)).OrderBy(p => p.Id)
           .Select(p => new
           {
               p.Id,
               p.Name,
               p.Description,
               p.Type,
               p.Price,
               p.Purchases,
               p.OnSale,
               Sizes = p.Sizes.OrderBy(s => s.Number).Select(s => new { s.Id, s.Letter, s.Number, s.Stock })
           }).ToListAsync());
    }
}


