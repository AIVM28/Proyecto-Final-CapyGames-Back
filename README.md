# CapyGames – Backend API

API REST para CapyGames, una tienda en línea de videojuegos. El backend está desarrollado con ASP.NET Core 10, C#, Entity Framework Core y PostgreSQL.

La API administra usuarios, categorías, productos, direcciones, carritos y pedidos. Utiliza JWT para autenticación y roles para controlar el acceso a las operaciones.

## Tecnologías

- C# y ASP.NET Core Web API (.NET 10).
- Entity Framework Core 10.
- PostgreSQL con Npgsql.
- JWT Bearer y autorización por roles.
- Swagger / OpenAPI.
- Docker para el despliegue.
- Git y GitHub.

## Estructura del proyecto

```text
Backend/
├── Controllers/          # Endpoints HTTP
├── Data/                 # PostgreSqlDbContext y configuración de entidades
├── DTOs/                 # Objetos para solicitudes y respuestas
├── MigrationsPostgreSql/ # Migraciones de Entity Framework Core
├── Models/               # Entidades del sistema
├── Repositories/         # Acceso a datos (PostgreSQL y alternativa JSON)
├── Services/             # Reglas de negocio y validaciones
├── Backend.csproj
├── DockerFile
├── Program.cs
└── README.md
```

## Modelo de datos

El sistema utiliza ocho entidades principales:

- `Usuario`: datos de cuenta, contraseña cifrada mediante hash y rol.
- `Categoria`: nombre, descripción y estado de activación.
- `Producto`: descripción, precio, inventario, imagen y categoría.
- `Direccion`: domicilio asociado a un usuario.
- `Carrito`: carrito asociado a un usuario.
- `DetalleCarrito`: productos y cantidades del carrito.
- `Pedido`: información general de una compra.
- `DetallePedido`: productos, cantidades y precios de la compra.

La tabla `__EFMigrationsHistory` es administrada por Entity Framework Core.

## Funcionalidades

- Registro, inicio de sesión y consulta/actualización del perfil.
- Autenticación JWT y autorización para los roles `Cliente` y `Administrador`.
- Consulta y administración de categorías y productos.
- Desactivación lógica de categorías y productos.
- Administración de direcciones propias y dirección predeterminada.
- Carrito persistente por usuario, con validación de inventario.
- Checkout, creación de pedidos, actualización de estados y cancelación.
- Resumen administrativo de pedidos y ventas.

## Reglas de negocio principales

- El correo electrónico de cada usuario debe ser único.
- Cada usuario tiene un carrito propio.
- No se permiten productos inactivos ni cantidades superiores al inventario disponible.
- Si un producto ya está en el carrito, se actualiza su cantidad.
- Los importes se calculan en el backend.
- El envío cuesta $99 MXN cuando el subtotal es menor a $999 MXN; desde $999 MXN el envío es gratuito.
- Un carrito vacío tiene subtotal, envío y total en cero.
- El checkout utiliza una transacción para mantener consistentes el pedido, sus detalles, el inventario y el carrito.
- El cliente puede cancelar pedidos pendientes. El administrador puede cancelar pedidos pendientes o pagados antes de que sean enviados. Un pedido cancelado no se reactiva.

## Endpoints

La URL base de producción es:

`https://capygames-api.onrender.com`

### Autenticación – `/api/Auth`

| Método | Ruta | Acceso |
|---|---|---|
| POST | `/api/Auth/registro` | Público |
| POST | `/api/Auth/login` | Público |
| GET | `/api/Auth/perfil` | Autenticado |
| PUT | `/api/Auth/perfil` | Autenticado |

### Categorías – `/api/Categorias`

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/api/Categorias` | Público; devuelve categorías activas |
| POST | `/api/Categorias` | Administrador |
| PUT | `/api/Categorias/{id}` | Administrador |
| DELETE | `/api/Categorias/{id}` | Administrador; baja lógica |

### Productos – `/api/Productos`

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/api/Productos` | Público |
| GET | `/api/Productos/{id}` | Público |
| POST | `/api/Productos` | Administrador |
| PUT | `/api/Productos/{id}` | Administrador |
| DELETE | `/api/Productos/{id}` | Administrador; baja lógica |

`GET /api/Productos` admite los parámetros opcionales `categoriaId` y `buscar`.

### Direcciones – `/api/Direcciones` (Cliente)

| Método | Ruta |
|---|---|
| GET | `/api/Direcciones` |
| POST | `/api/Direcciones` |
| PUT | `/api/Direcciones/{id}` |
| DELETE | `/api/Direcciones/{id}` |

### Carrito – `/api/Carrito` (Cliente)

| Método | Ruta |
|---|---|
| GET | `/api/Carrito` |
| POST | `/api/Carrito/items` |
| PUT | `/api/Carrito/items/{id}` |
| DELETE | `/api/Carrito/items/{id}` |

### Pedidos – `/api/Pedidos` (Cliente)

| Método | Ruta |
|---|---|
| POST | `/api/Pedidos` |
| GET | `/api/Pedidos` |
| GET | `/api/Pedidos/{id}` |
| PUT | `/api/Pedidos/{id}/cancelar` |

### Administración – `/api/admin` (Administrador)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/admin/categorias` | Consulta categorías activas e inactivas |
| GET | `/api/admin/pedidos` | Consulta pedidos; admite filtro `estado` |
| PUT | `/api/admin/pedidos/{id}/estado` | Actualiza el estado de un pedido |
| GET | `/api/admin/resumen` | Consulta el resumen administrativo |

## Requisitos

- .NET SDK 10.
- Una instancia de PostgreSQL.
- Herramientas de Entity Framework Core (`dotnet-ef` 10.0.15).

Instalación de la herramienta EF Core, si todavía no está instalada:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

## Configuración local

El proyecto utiliza .NET User Secrets para la configuración local. Desde la carpeta donde está `Backend.csproj`, configura estos valores:

```powershell
dotnet user-secrets set "ConnectionStrings:PostgreSql" "Host=HOST;Port=5432;Database=capygames;Username=USUARIO;Password=CONTRASEÑA;SSL Mode=Require"
dotnet user-secrets set "Jwt:Key" "CLAVE_BASE64"
dotnet user-secrets set "Jwt:Issuer" "ISSUER"
dotnet user-secrets set "Jwt:Audience" "AUDIENCE"
dotnet user-secrets set "Jwt:ExpirationMinutes" "60"
```

Sustituye los valores de ejemplo por los de tu entorno. `Jwt:Key` debe ser una clave en Base64 de al menos 32 bytes. No publiques contraseñas, claves JWT ni cadenas de conexión en el repositorio.

## Ejecutar la API

Desde la carpeta `Backend`:

```powershell
dotnet restore
dotnet build
dotnet run
```

Con el perfil HTTP de desarrollo, la API utiliza `http://localhost:5235` y Swagger está disponible en:

`http://localhost:5235/swagger`

También se puede usar el perfil HTTPS configurado en `Properties/launchSettings.json`.

En Swagger, utiliza el botón **Authorize** para introducir el token JWT y probar los endpoints protegidos.

## Migraciones

Aplicar las migraciones pendientes a la base configurada:

```powershell
dotnet ef database update --context PostgreSqlDbContext
```

Crear una nueva migración después de modificar el modelo:

```powershell
dotnet ef migrations add NombreMigracion --context PostgreSqlDbContext --output-dir MigrationsPostgreSql
```

Las migraciones deben mantenerse en el repositorio.

## CORS

La política `FrontendPolicy` permite solicitudes desde estos orígenes configurados en `Program.cs`:

- `http://localhost:3000`
- `http://localhost:5173`
- `https://proyecto-final-capy-games-frontend.vercel.app`

Si cambia el dominio del frontend, actualiza la lista de orígenes permitidos.

## Despliegue

La API está desplegada en Render y utiliza PostgreSQL. URL de producción:

`https://capygames-api.onrender.com`

En Render se configuran las variables de entorno equivalentes a User Secrets:

- `ConnectionStrings__PostgreSql`
- `Jwt__Key`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__ExpirationMinutes`
- `ASPNETCORE_ENVIRONMENT=Production`

El archivo `DockerFile` contiene las instrucciones para construir y ejecutar la API en un contenedor.

## Pruebas

La API se prueba mediante Swagger y Postman. Las pruebas funcionales incluyen autenticación, autorización por roles, correo duplicado, acceso a recursos propios, validación de stock, cálculo de envío, checkout, transacciones, cancelaciones y transiciones de estado.

La colección de Postman se entrega por separado en formato JSON. Antes de compartirla, elimina tokens, contraseñas y credenciales reales.

---

**Proyecto Final – Desarrollo de Servicios Web**  
**CapyGames – E-Commerce REST API**
