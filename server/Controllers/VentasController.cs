using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosComputo.Server.Data;
using ProductosComputo.Server.Services;

namespace ProductosComputo.Server.Controllers;

public class VentasController : Controller
{
    private readonly AppDbContext _db;
    private readonly InventoryService _service;

    public VentasController(AppDbContext db, InventoryService service)
    {
        _db = db;
        _service = service;
    }

    [HttpGet("/ventas")]
    public async Task<IActionResult> Index()
    {
        var products = await _db.Products.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
        ViewBag.Products = products;
        return View();
    }

    [HttpPost("/ventas")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] int productId, [FromForm] int quantity)
    {
        var result = await _service.CreateSaleAsync(productId, quantity);
        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Venta registrada ✅";
        return RedirectToAction(nameof(Historial));
    }

    [HttpGet("/ventas/historial")]
    public async Task<IActionResult> Historial()
    {
        var sales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Product)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return View(sales);
    }
}
