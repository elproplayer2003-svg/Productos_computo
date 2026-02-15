using ProductosComputo.Server.Models;

namespace ProductosComputo.Server.Services;

public static class Validation
{
    public static Dictionary<string, string> ValidateProduct(ProductCreateDto dto)
        => ValidateProductCore(dto.Name, dto.Brand, dto.Storage, dto.Stock, dto.Price);

    public static Dictionary<string, string> ValidateProduct(ProductUpdateDto dto)
        => ValidateProductCore(dto.Name, dto.Brand, dto.Storage, dto.Stock, dto.Price);

    private static Dictionary<string, string> ValidateProductCore(string name, string brand, string? storage, int stock, decimal price)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(name)) errors["name"] = "Nombre requerido.";
        if (string.IsNullOrWhiteSpace(brand)) errors["brand"] = "Marca requerida.";
        if (stock < 0) errors["stock"] = "Stock no puede ser negativo.";
        if (price < 0) errors["price"] = "Precio no puede ser negativo.";
        if (name.Length > 120) errors["name"] = "Nombre demasiado largo.";
        if (brand.Length > 120) errors["brand"] = "Marca demasiado larga.";
        if (storage?.Length > 120) errors["storage"] = "Capacidad/descr. demasiado larga.";
        return errors;
    }
}
