using Microsoft.EntityFrameworkCore;
using ProductosComputo.Server.Data;
using ProductosComputo.Server.Models;

namespace ProductosComputo.Server.Services;

public class InventoryService
{
    private readonly AppDbContext _db;
    public InventoryService(AppDbContext db) => _db = db;

    public async Task<(bool Success, string Message, Sale? Sale)> CreateSaleAsync(int productId, int quantity)
    {
        if (quantity <= 0) return (false, "La cantidad debe ser mayor a 0.", null);

        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null) return (false, "Producto no encontrado.", null);

        if (product.Stock < quantity) return (false, $"Stock insuficiente. Disponible: {product.Stock}", null);

        product.Stock -= quantity;

        var sale = new Sale
        {
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = product.Price,
            Total = product.Price * quantity,
            CreatedAt = DateTime.UtcNow
        };

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();

        return (true, "Venta registrada.", sale);
    }
}
