using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

record Item(int VariantId, int Quantity);
record Basket(List<Item> Items);
record ChangeStatus(Stage? Status);
record Inventory(int? Stock);

static class OrdersEndpoints
{
    static int UserId(ClaimsPrincipal user) => int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    static IQueryable<Order> Visible(AppDbContext db, ClaimsPrincipal user) =>
        user.IsInRole("Manager") ? db.Orders : db.Orders.Where(o => o.CustomerId == UserId(user));

    static async Task<IResult> List(IQueryable<Order> orders) => Results.Ok(await orders
        .OrderByDescending(o => o.Created).Select(o => new
        {
            o.Id,
            o.Status,
            o.Created,
            o.CustomerId,
            Total = o.Items.Sum(i => i.UnitPrice * i.Quantity),
            Items = o.Items.Select(i => new
            {
                i.VariantId,
                i.Variant.Product.Name,
                i.Variant.Letter,
                i.Variant.Number,
                i.Quantity,
                i.UnitPrice
            })
        }).ToListAsync());

    static async Task<IResult> Create(Basket basket, ClaimsPrincipal user, AppDbContext db)
    {
        if (basket.Items is not { Count: > 0 and <= 100 } || basket.Items.Any(i => i == null || i.Quantity is <= 0 or > 1000))
            return Results.BadRequest("Проверьте состав заказа");
        var order = new Order { CustomerId = UserId(user) };
        foreach (var group in basket.Items.GroupBy(i => i.VariantId))
        {
            var v = await db.Variants.Include(x => x.Product).SingleOrDefaultAsync(x => x.Id == group.Key);
            if (v == null) return Results.NotFound("Размер не найден");
            int count = group.Sum(i => i.Quantity);
            if (!v.Product.OnSale || v.Stock < count) return Results.Conflict("Товар недоступен или недостаточно остатка");
            v.Stock -= count;
            v.Product.Purchases += count;
            order.Items.Add(new OrderLine { VariantId = v.Id, Quantity = count, UnitPrice = v.Product.Price });
        }
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return Results.Created($"/customers/{order.CustomerId}/orders", new
        {
            order.Id,
            order.Status,
            order.Created,
            order.CustomerId,
            Total = order.Items.Sum(i => i.Quantity * i.UnitPrice)
        });
    }

    static async Task<IResult> Update(int id, ChangeStatus body, AppDbContext db)
    {
        if (body.Status is not Stage next || !Enum.IsDefined(next)) return Results.BadRequest();
        var order = await db.Orders.Include(o => o.Items).ThenInclude(i => i.Variant).ThenInclude(v => v.Product)
            .SingleOrDefaultAsync(o => o.Id == id);
        if (order == null) return Results.NotFound();
        if (order.Status is Stage.Cancelled or Stage.Delivered) return Results.Conflict("Заказ завершён");
        if (next == Stage.Cancelled)
            foreach (var i in order.Items)
            {
                i.Variant.Stock += i.Quantity;
                i.Variant.Product.Purchases -= i.Quantity;
            }
        order.Status = next;
        await db.SaveChangesAsync();
        return Results.Ok(new { order.Id, order.Status });
    }

    public static void MapOrders(this WebApplication app)
    {
        app.Use(async (ctx, next) =>
        {
            try { await next(); }
            catch (DbUpdateConcurrencyException)
            {
                ctx.Response.StatusCode = 409;
                await ctx.Response.WriteAsJsonAsync("Данные изменились. Повторите запрос");
            }
        });
        var auth = app.MapGroup("").RequireAuthorization();
        auth.MapPost("/orders", Create);
        auth.MapGet("/orders", (Stage status, ClaimsPrincipal u, AppDbContext db) =>
            Enum.IsDefined(status) ? List(Visible(db, u).Where(o => o.Status == status)) :
            Task.FromResult<IResult>(Results.BadRequest()));
        auth.MapGet("/customers/{id:int}/orders", (int id, ClaimsPrincipal u, AppDbContext db) =>
            !u.IsInRole("Manager") && id != UserId(u) ? Task.FromResult<IResult>(Results.Forbid()) :
            List(Visible(db, u).Where(o => o.CustomerId == id)));
        var admin = auth.MapGroup("").RequireAuthorization("Management");
        admin.MapPatch("/orders/{id:int}/status", Update);
        admin.MapPut("/variants/{id:int}/stock", async (int id, Inventory body, AppDbContext db) =>
        {
            if (body.Stock is not int count || count is < 0 or > 1000000) return Results.BadRequest();
            var size = await db.Variants.FindAsync(id);
            if (size == null) return Results.NotFound();
            size.Stock = count;
            await db.SaveChangesAsync();
            return Results.Ok(new { size.Id, size.Stock });
        });
        void Sale(string action, bool value) =>
            admin.MapPut("/products/{id:int}/" + action, async (int id, AppDbContext db) =>
            {
                var product = await db.Products.FindAsync(id);
                if (product == null) return Results.NotFound();
                product.OnSale = value;
                await db.SaveChangesAsync();
                return Results.Ok(new { product.Id, product.OnSale });
            });
        Sale("withdraw", false);
        Sale("restore", true);
    }
}

