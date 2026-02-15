namespace ProductosComputo.Server.Models;

public record ProductCreateDto(string Name, string Brand, string? Storage, int Stock, decimal Price);
public record ProductUpdateDto(string Name, string Brand, string? Storage, int Stock, decimal Price);
public record SaleCreateDto(int ProductId, int Quantity);
