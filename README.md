# Productos Cómputo (Admin + API) — ASP.NET Core (.NET 8)

Panel admin (HTML) + API REST JSON (para Android Studio).

## Correr
```bash
cd server
dotnet restore
dotnet run
```

Panel:
- http://localhost:5000/productos
- http://localhost:5000/ventas
- http://localhost:5000/ventas/historial

Swagger:
- http://localhost:5000/swagger

## API (Android)
Base URL emulador: `http://10.0.2.2:5000`

Endpoints:
- GET  /api/productos
- POST /api/productos
- PUT  /api/productos/{id}
- DELETE /api/productos/{id}
- GET  /api/ventas
- POST /api/ventas  body: `{ "productId": 1, "quantity": 2 }`
