# CapyGames – E-Commerce REST API

API REST para una tienda en línea de videojuegos, desarrollada como proyecto final de la materia Desarrollo de Servicios Web.

El sistema permite gestionar usuarios, categorías, productos, direcciones, carritos de compra y pedidos, mediante una arquitectura por capas y persistencia en PostgreSQL.

## 1. Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** ASP.NET Core Web API (.NET 10)
- **Base de datos:** PostgreSQL
- **ORM:** Entity Framework Core
- **Proveedor de base de datos:** Npgsql
- **Autenticación:** JWT Bearer
- **Documentación:** Swagger / OpenAPI
- **Pruebas:** Postman
- **Contenedores:** Docker
- **Despliegue:** Render
- **Control de versiones:** Git y GitHub

## 2. Arquitectura del proyecto

El proyecto utiliza una arquitectura por capas para separar responsabilidades y facilitar el mantenimiento del código.

- **Controllers:** reciben las solicitudes HTTP y devuelven las respuestas.
- **Services:** contienen las validaciones y reglas de negocio.
- **Repositories:** administran el acceso y la persistencia de los datos.
- **Models:** contienen las entidades del sistema.
- **DTOs:** permiten controlar la información que se recibe y devuelve mediante la API.
- **Data:** contiene el contexto de Entity Framework Core y la configuración de las relaciones.
- **MigrationsPostgreSql:** contiene las migraciones de la base de datos.

## 3. Modelo de datos

El sistema está compuesto por ocho entidades principales:

| Entidad | Descripción |
|---|---|
| Usuario | Almacena la información de los usuarios y sus roles. |
| Categoria | Clasifica los productos de la tienda. |
| Producto | Contiene el catálogo, precios e inventario. |
| Direccion | Almacena las direcciones de los usuarios. |
| Carrito | Representa el carrito de compra de cada usuario. |
| DetalleCarrito | Contiene los productos agregados al carrito. |
| Pedido | Almacena las compras realizadas. |
| DetallePedido | Contiene los productos y cantidades de cada pedido. |

Entity Framework Core administra adicionalmente la tabla `__EFMigrationsHistory` para registrar las migraciones aplicadas.

## 4. Funcionalidades principales

### Autenticación y usuarios
- Registro de usuarios.
- Inicio de sesión.
- Generación y validación de tokens JWT.
- Consulta y actualización del perfil.
- Autorización mediante roles Cliente y Administrador.
- Contraseñas almacenadas mediante hash.

### Categorías y productos
- Consulta de categorías y productos.
- Registro, actualización y desactivación de categorías.
- Registro, actualización y desactivación de productos.
- Búsqueda de productos por nombre.
- Filtrado de productos por categoría.
- Administración del inventario.

### Direcciones
- Registro de direcciones propias.
- Consulta de direcciones.
- Actualización y eliminación.
- Administración de una sola dirección predeterminada por usuario.

### Carrito de compras
- Carrito persistente por usuario.
- Agregar, actualizar y eliminar productos.
- Validación de existencias.
- Evitar productos duplicados.
- Cálculo de subtotal, envío y total desde el backend.

### Pedidos
- Creación de pedidos mediante checkout.
- Almacenamiento de detalles de compra.
- Descuento de inventario.
- Cancelación de pedidos.
- Devolución de inventario al cancelar.
- Administración de estados de los pedidos.

## 5. Reglas de negocio

- Cada usuario debe tener un correo electrónico único.
- Cada usuario puede tener un solo carrito.
- No se permiten productos inactivos ni cantidades superiores al stock disponible.
- Si un producto ya existe en el carrito, se actualiza su cantidad en lugar de generar otro registro.
- Los importes se calculan exclusivamente en el backend.

**Costo de envío:**

| Subtotal | Costo de envío |
|---|---:|
| Menor a $999 MXN | $99 MXN |
| Igual o mayor a $999 MXN | Gratis |

Un carrito vacío debe presentar subtotal, envío y total en cero.

**Estados de los pedidos:**

- Pendiente
- Pagado
- Enviado
- Entregado
- Cancelado

Las transiciones de estado y las reglas de cancelación se validan desde el backend. El proceso de checkout utiliza transacciones para mantener la consistencia de los datos.

## 6. Roles y permisos

| Módulo | Cliente | Administrador | Público |
|---|---|---|---|
| Registro y login | Sí | Sí | Sí |
| Perfil | Propio | Propio | No |
| Consulta de categorías | Sí | Sí | Sí |
| Administración de categorías | No | Sí | No |
| Consulta de productos | Sí | Sí | Sí |
| Administración de productos | No | Sí | No |
| Direcciones | Propias | No | No |
| Carrito | Propio | No | No |
| Pedidos | Propios | No | No |
| Administración de pedidos | No | Sí | No |
| Resumen administrativo | No | Sí | No |

## 7. Endpoints principales

Base URL de producción:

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
| GET | `/api/Categorias` | Público |
| POST | `/api/Categorias` | Administrador |
| PUT | `/api/Categorias/{id}` | Administrador |
| DELETE | `/api/Categorias/{id}` | Administrador |

### Productos – `/api/Productos`

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/api/Productos` | Público |
| GET | `/api/Productos/{id}` | Público |
| POST | `/api/Productos` | Administrador |
| PUT | `/api/Productos/{id}` | Administrador |
| DELETE | `/api/Productos/{id}` | Administrador |

La consulta de productos admite los parámetros opcionales `categoriaId` y `buscar`.

### Direcciones – `/api/Direcciones`

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/api/Direcciones` | Cliente |
| POST | `/api/Direcciones` | Cliente |
| PUT | `/api/Direcciones/{id}` | Cliente |
| DELETE | `/api/Direcciones/{id}` | Cliente |

### Carrito – `/api/Carrito`

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/api/Carrito` | Cliente |
| POST | `/api/Carrito/items` | Cliente |
| PUT | `/api/Carrito/items/{id}` | Cliente |
| DELETE | `/api/Carrito/items/{id}` | Cliente |

### Pedidos – `/api/Pedidos`

| Método | Ruta | Acceso |
|---|---|---|
| POST | `/api/Pedidos` | Cliente |
| GET | `/api/Pedidos` | Cliente |
| GET | `/api/Pedidos/{id}` | Cliente |
| PUT | `/api/Pedidos/{id}/cancelar` | Cliente |

### Administración – `/api/admin`

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/api/admin/pedidos` | Administrador |
| PUT | `/api/admin/pedidos/{id}/estado` | Administrador |
| GET | `/api/admin/resumen` | Administrador |

## 8. Requisitos para ejecutar el proyecto

Antes de ejecutar la API localmente se necesita:

- .NET SDK 10.
- PostgreSQL.
- Entity Framework Core Tools.
- Git.

Para instalar las herramientas de Entity Framework Core:

`dotnet tool install --global dotnet-ef --version 10.0.15`

## 9. Configuración de variables de entorno y secretos

El proyecto utiliza .NET User Secrets para almacenar las credenciales durante el desarrollo local.

Las siguientes claves deben configurarse:

| Clave | Descripción |
|---|---|
| `ConnectionStrings:PostgreSql` | Cadena de conexión a PostgreSQL. |
| `Jwt:Key` | Clave JWT codificada en Base64. |
| `Jwt:Issuer` | Emisor del token. |
| `Jwt:Audience` | Audiencia del token. |
| `Jwt:ExpirationMinutes` | Tiempo de expiración del token en minutos. |

Ejemplo de configuración local mediante PowerShell:

```powershell
dotnet user-secrets set "ConnectionStrings:PostgreSql" 'Host=HOST;Port=5432;Database=capygames;Username=USUARIO;Password=CONTRASEÑA;SSL Mode=Require'

dotnet user-secrets set "Jwt:Key" "CLAVE_BASE64"

dotnet user-secrets set "Jwt:Issuer" "ISSUER"

dotnet user-secrets set "Jwt:Audience" "AUDIENCE"

dotnet user-secrets set "Jwt:ExpirationMinutes" "MINUTOS"
```

Los valores mostrados son ejemplos. Deben sustituirse por los datos correspondientes al entorno utilizado.

**Importante:** no se deben subir a GitHub las contraseñas, claves JWT, cadenas de conexión ni otros secretos.

## 10. Ejecutar el proyecto localmente

Desde la carpeta donde se encuentra `Backend.csproj`, ejecutar:

```powershell
dotnet restore
```

Compilar el proyecto:

```powershell
dotnet build
```

Ejecutar la API:

```powershell
dotnet run
```

Durante el desarrollo, Swagger está disponible en:

`http://localhost:5235/swagger`

Desde Swagger se pueden consultar los endpoints y realizar pruebas utilizando autenticación JWT mediante el botón Authorize.

## 11. Migraciones de Entity Framework Core

Para aplicar las migraciones pendientes:

```powershell
dotnet ef database update --context PostgreSqlDbContext
```

Para generar una nueva migración cuando se modifique el modelo de datos:

```powershell
dotnet ef migrations add NombreMigracion --context PostgreSqlDbContext --output-dir MigrationsPostgreSql
```

Las migraciones deben incluirse en el repositorio para mantener sincronizada la estructura de la base de datos.

## 12. Configuración CORS

La API cuenta con una política CORS para permitir las solicitudes desde el frontend durante el desarrollo local.

Orígenes configurados:

- `http://localhost:3000`
- `http://localhost:5173`

Cuando el frontend se publique, deberá agregarse su dominio de producción a la política CORS.

## 13. Despliegue

El backend se encuentra desplegado en Render utilizando Docker y conectado a una base de datos PostgreSQL.

**URL de producción:**

`https://capygames-api.onrender.com`

La configuración de producción utiliza variables de entorno para la conexión a PostgreSQL y la autenticación JWT.

Variables utilizadas en Render:

- `ConnectionStrings__PostgreSql`
- `Jwt__Key`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__ExpirationMinutes`
- `ASPNETCORE_ENVIRONMENT=Production`

La API utiliza la conexión interna de PostgreSQL cuando ambos servicios se ejecutan en Render.

## 14. Pruebas

Se realizaron pruebas manuales utilizando Swagger y Postman para verificar:

- Registro e inicio de sesión.
- Autenticación JWT y permisos por roles.
- Validación de correo duplicado.
- Restricción de acceso sin token.
- Protección de recursos pertenecientes a otros usuarios.
- Operaciones CRUD de categorías y productos.
- Gestión de direcciones.
- Persistencia del carrito.
- Validación de stock insuficiente.
- Cálculo de costos de envío.
- Checkout y atomicidad de las transacciones.
- Cancelación de pedidos y devolución de inventario.
- Transiciones válidas e inválidas de estados.

La colección de Postman se entrega por separado en formato JSON.

## 15. Persistencia de datos

La implementación principal utiliza PostgreSQL mediante Entity Framework Core y Npgsql.

El proyecto conserva implementaciones de repositorios JSON como alternativa, pero los repositorios PostgreSQL son los que se encuentran activos en la configuración actual de inyección de dependencias.

## 16. Estado del proyecto

El backend cuenta con autenticación JWT, autorización por roles, arquitectura por capas, persistencia PostgreSQL, migraciones y despliegue en Render.

La API está preparada para ser consumida por el frontend desarrollado en React.

---

**Proyecto Final – Desarrollo de Servicios Web**

**CapyGames – E-Commerce REST API**