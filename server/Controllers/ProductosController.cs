using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosComputo.Server.Data;
using ProductosComputo.Server.Models;

namespace ProductosComputo.Server.Controllers;

public class ProductosController : Controller
{
    private readonly AppDbContext _db;
    public ProductosController(AppDbContext db) => _db = db;

    [HttpGet("/productos")]
    public async Task<IActionResult> Index()
    {
        var items = await _db.Products.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
        return View(items);
    }

    [HttpPost("/productos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] ProductCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            var items = await _db.Products.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
            ViewBag.FormError = "Revisa los datos del formulario.";
            return View("Index", items);
        }

        var p = new Product
        {
            Name = vm.Name.Trim(),
            Brand = vm.Brand.Trim(),
            Storage = string.IsNullOrWhiteSpace(vm.Storage) ? null : vm.Storage.Trim(),
            Stock = vm.Stock,
            Price = vm.Price
        };

        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/productos/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (p is not null)
        {
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

public class ProductCreateViewModel
{
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string? Storage { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }
}
