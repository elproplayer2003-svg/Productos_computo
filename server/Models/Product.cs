using System.ComponentModel.DataAnnotations;

namespace ProductosComputo.Server.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = "";

    [Required, MaxLength(120)]
    public string Brand { get; set; } = "";

    // Capacidad de almacenamiento (o descripción corta)
    [MaxLength(120)]
    public string? Storage { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Range(0.0, double.MaxValue)]
    public decimal Price { get; set; }

    public List<Sale> Sales { get; set; } = new();
}
