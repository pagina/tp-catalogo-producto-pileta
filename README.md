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

## 4. Defensa oral — respuestas

**¿Por qué el 400 es automático?** Porque el controller tiene `[ApiController]`: antes de ejecutar la acción valida el modelo contra las Data Annotations (`[Required]`, `[StringLength]`, `[Range]`) y, si no cumple, responde 400 solo, sin que escribamos un `if`.

**¿`setValue` vs `patchValue`?** `setValue` exige un objeto con *todos* los controles del formulario; `patchValue` acepta solo las propiedades que queremos cambiar. En editar uso `patchValue`.

**¿Para qué el guard `CanDeactivate`?** Para avisar antes de salir de la ruta si el formulario tiene cambios sin guardar (`hasUnsavedChanges()` → `form.dirty`). Si el usuario cancela el `confirm`, la navegación se frena. Al guardar hago `markAsPristine()` para que no avise.

**¿Por qué el Controller no usa `DbContext` directo?** Separación de responsabilidades: el Controller maneja HTTP (rutas, códigos de estado) y el DAO el acceso a datos. Así se puede cambiar o testear la persistencia sin tocar el Controller. Además el DAO se inyecta con `AddScoped<IProductoDao, ProductoDao>()`.

**¿Por qué "nombre duplicado" no es una Data Annotation?** Las anotaciones validan una propiedad aislada del objeto que llega; saber si el nombre ya existe requiere consultar la base. Por eso se hace en el controller con el DAO (`ObtenerPorNombre`) y se devuelve `BadRequest("...")`.

**¿Por qué el comodín `**` va al final?** Angular usa "first match wins": toma la primera ruta que coincide. `**` coincide con todo, así que si estuviera primero, nunca se llegaría a las demás rutas.

**¿`signal.set()` vs `.update()`?** `set(valor)` reemplaza el valor por uno nuevo (ej. `termino.set(input.value)`). `update(fn)` calcula el nuevo valor a partir del anterior (ej. `productos.update(lista => lista.filter(...))` al eliminar).

## 5. Verificación hecha

- Angular: `ng build` compila sin errores y se probó con un navegador automatizado contra una API simulada (lista, búsqueda en vivo, alta, edición con `patchValue`, error 400 del servidor, guard, eliminar, ruta 404): 19/19 comprobaciones OK.