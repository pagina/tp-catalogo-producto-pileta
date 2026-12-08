# TP Programación III — Catálogo de Productos y Categorías (productos de pileta)

Backend: ASP.NET Core Web API (C#) + EF Core + SQL Server LocalDB, en 3 capas.
Frontend: Angular 21 (standalone), formularios reactivos, guard CanDeactivate.

## 1. Cómo correrlo

Antes, verificá versiones: `dotnet --version` (el proyecto usa `net10.0`) y `node -v`.
Si tenés .NET 8 o 9, cambiá `<TargetFramework>net10.0</TargetFramework>` en los 3 `.csproj`
y el `Version="10.0.*"` del paquete en `dao_library.csproj` por `8.0.*` / `9.0.*`.

**Backend** (necesita LocalDB, viene con Visual Studio):
```
cd backend/api
dotnet run
```
Queda en http://localhost:5026. La primera vez crea la base `CatalogoPiletaDb` y carga 4 categorías y 7 productos.
Probá: http://localhost:5026/api/productos y http://localhost:5026/api/categorias

**Frontend**:
```
cd frontend
npm install
npx ng serve
```
Abrir http://localhost:4200

## 2. Estructura

```
backend/
  entity_library/   Categoria.cs, Producto.cs (entidades + Data Annotations)
  dao_library/      AppDbContext.cs, IProductoDao/ProductoDao, ICategoriaDao/CategoriaDao
  api/              Program.cs, ProductosController.cs, CategoriasController.cs
frontend/src/app/
  models/           interfaces Producto y Categoria
  services/         producto.service.ts, categoria.service.ts (HttpClient + Observables)
  pages/            producto-lista, producto-form, not-found
  guards/           unsaved-changes.guard.ts
  app.routes.ts     rutas (comodín ** al final)
```

Flujo: Componente → Servicio (HttpClient) → Controller → DAO → AppDbContext → SQL Server.

## 3. Endpoints

| Verbo | Ruta | Respuestas |
|---|---|---|
| GET | /api/productos (`?soloActivos=true`) | 200 |
| GET | /api/productos/{id} | 200 / 404 |
| POST | /api/productos | 201 / 400 |
| PUT | /api/productos/{id} | 200 / 400 / 404 |
| DELETE | /api/productos/{id} | 200 / 404 |
| GET | /api/categorias | 200 (alimenta el `<select>`) |
