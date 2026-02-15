using System.ComponentModel.DataAnnotations;

namespace ProductosComputo.Server.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }
}
