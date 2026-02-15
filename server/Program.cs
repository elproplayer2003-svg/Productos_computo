using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosComputo.Server.Data;
using ProductosComputo.Server.Models;
using ProductosComputo.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC + Views
builder.Services.AddControllersWithViews();

// EF Core (SQLite)
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("Default") ?? "Data Source=app.db";
    opt.UseSqlite(cs);
});

builder.Services.AddScoped<InventoryService>();

// Swagger (API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for Android Studio + local web
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowLocalAndEmulator", p =>
        p.AllowAnyHeader()
         .AllowAnyMethod()
         .SetIsOriginAllowed(_ => true) // dev-friendly; tighten for prod
         .AllowCredentials()
    );
});

var app = builder.Build();

// Create DB on startup (no migrations required)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Pipeline
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowLocalAndEmulator");

app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler("/Home/Error");

// MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// REST API routes under /api
app.MapGroup("/api")
    .MapProductsApi()
    .MapSalesApi();

app.Run();

public static class ApiMaps
{
    public static RouteGroupBuilder MapProductsApi(this RouteGroupBuilder group)
    {
        group.MapGet("/productos", async (AppDbContext db) =>
        {
            var items = await db.Products.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
            return Results.Ok(items);
        });

        group.MapGet("/productos/{id:int}", async (int id, AppDbContext db) =>
        {
            var item = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return item is null ? Results.NotFound(new { message = "Producto no encontrado" }) : Results.Ok(item);
        });

        group.MapPost("/productos", async ([FromBody] ProductCreateDto dto, AppDbContext db) =>
        {
            var errors = Validation.ValidateProduct(dto);
            if (errors.Count > 0) return Results.BadRequest(new { message = "Validación fallida", errors });

            var product = new Product
            {
                Name = dto.Name.Trim(),
                Brand = dto.Brand.Trim(),
                Storage = dto.Storage?.Trim(),
                Stock = dto.Stock,
                Price = dto.Price
            };

            db.Products.Add(product);
            await db.SaveChangesAsync();
            return Results.Created($"/api/productos/{product.Id}", product);
        });

        group.MapPut("/productos/{id:int}", async (int id, [FromBody] ProductUpdateDto dto, AppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product is null) return Results.NotFound(new { message = "Producto no encontrado" });

            var errors = Validation.ValidateProduct(dto);
            if (errors.Count > 0) return Results.BadRequest(new { message = "Validación fallida", errors });

            product.Name = dto.Name.Trim();
            product.Brand = dto.Brand.Trim();
            product.Storage = dto.Storage?.Trim();
            product.Stock = dto.Stock;
            product.Price = dto.Price;

            await db.SaveChangesAsync();
            return Results.Ok(product);
        });

        group.MapDelete("/productos/{id:int}", async (int id, AppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product is null) return Results.NotFound(new { message = "Producto no encontrado" });
            db.Products.Remove(product);
            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Eliminado" });
        });

        return group;
    }

    public static RouteGroupBuilder MapSalesApi(this RouteGroupBuilder group)
    {
        group.MapGet("/ventas", async (AppDbContext db) =>
        {
            var items = await db.Sales
                .AsNoTracking()
                .Include(s => s.Product)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new
                {
                    s.Id,
                    s.CreatedAt,
                    s.Quantity,
                    s.UnitPrice,
                    s.Total,
                    Product = new { s.ProductId, s.Product!.Name, s.Product!.Brand }
                })
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapPost("/ventas", async ([FromBody] SaleCreateDto dto, InventoryService service) =>
        {
            var result = await service.CreateSaleAsync(dto.ProductId, dto.Quantity);
            return result.Success
                ? Results.Created($"/api/ventas/{result.Sale!.Id}", new
                {
                    result.Sale!.Id,
                    result.Sale.CreatedAt,
                    result.Sale.ProductId,
                    result.Sale.Quantity,
                    result.Sale.UnitPrice,
                    result.Sale.Total
                })
                : Results.BadRequest(new { message = result.Message });
        });

        return group;
    }
}
