# Práctica No. 3 - Web API con Arquitectura en Capas

## Descripción del sistema

Este proyecto consiste en una pequeña Web API para administrar productos de una tienda. La aplicación fue desarrollada utilizando Arquitectura en Capas, con el propósito de mantener separadas las responsabilidades de cada parte del sistema y hacer que el código sea más ordenado y fácil de mantener.

La API permite consultar todos los productos registrados y consultar un producto específico por medio de su ID.

Cada producto contiene:

- Id
- Nombre
- Precio
- Stock

## Tecnologías utilizadas

- C#
- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- SQLite
- Swagger / OpenAPI
- Dependency Injection

## Estructura de capas

La aplicación sigue la siguiente comunicación:

```text
Controller
    ↓
Service
    ↓
IProductRepository
    ↓
ProductRepository
    ↓
AppDbContext
    ↓
Base de datos SQLite
```

### Controller

Recibe las peticiones HTTP y devuelve las respuestas al cliente. En este proyecto se encuentra en `Controllers/ProductsController.cs`.

### Service

Funciona como intermediario entre el Controller y el acceso a datos. El Service depende de la interfaz del Repository y no de una implementación concreta.

### IRepository

`IProductRepository` define las operaciones que pueden realizarse con los productos, como consultar todos los registros y buscar uno por ID.

### Repository

`ProductRepository` implementa la interfaz `IProductRepository` y se encarga de consultar los datos utilizando Entity Framework Core.

### Model

La clase `Product` representa los datos de un producto: Id, Nombre, Precio y Stock.

### Persistencia de datos

La información se almacena en una base de datos SQLite llamada `tienda.db`. Entity Framework Core se utiliza para comunicarse con la base de datos.

## Endpoints disponibles

### Consultar todos los productos

```http
GET /api/Products
```

Ejemplo de respuesta:

```json
[
  {
    "id": 1,
    "nombre": "Teclado mecánico",
    "precio": 350.00,
    "stock": 12
  },
  {
    "id": 2,
    "nombre": "Mouse inalámbrico",
    "precio": 125.50,
    "stock": 25
  }
]
```

### Consultar un producto por ID

```http
GET /api/Products/1
```

Ejemplo de respuesta:

```json
{
  "id": 1,
  "nombre": "Teclado mecánico",
  "precio": 350.00,
  "stock": 12
}
```

Si el producto no existe, la API devuelve un código HTTP 404.

## Instrucciones para crear la base de datos

No es necesario crear la base de datos manualmente. El proyecto utiliza SQLite y al iniciar la aplicación por primera vez se crea automáticamente el archivo `tienda.db`.

Esto se realiza en `Program.cs` mediante:

```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}
```

También se cargan automáticamente cuatro productos de ejemplo para poder probar los endpoints.

## Instrucciones para ejecutar el proyecto

### 1. Requisitos

Tener instalado el SDK de .NET 8.

### 2. Descargar o clonar el repositorio

```bash
git clone URL_DEL_REPOSITORIO
```

### 3. Entrar a la carpeta

```bash
cd TiendaApi
```

### 4. Restaurar paquetes

```bash
dotnet restore
```

### 5. Ejecutar

```bash
dotnet run
```

### 6. Abrir Swagger

En el navegador ingresar a:

```text
http://localhost:5055/swagger
```

Desde Swagger se pueden probar los dos endpoints solicitados.

## Inyección de dependencias

La relación entre la interfaz y su implementación se configura en `Program.cs`:

```csharp
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();
```

De esta manera, cuando el `ProductService` solicita un `IProductRepository`, ASP.NET Core le proporciona automáticamente una instancia de `ProductRepository`.

## Captura de endpoints funcionando

Colocar aquí la captura tomada desde Swagger donde se observen los endpoints:

- `GET /api/Products`
- `GET /api/Products/{id}`

Guardar la imagen dentro de la carpeta `docs` con el nombre:

```text
endpoints-funcionando.png
```

Después se puede mostrar en el README con:

```markdown
![Endpoints funcionando](docs/endpoints-funcionando.png)
```

## Pregunta de reflexión

### ¿Qué ventaja obtiene el sistema al hacer que el Service dependa de una interfaz (`IRepository`) en lugar de depender directamente de una clase concreta de Repository?

La ventaja principal es que el Service no queda amarrado directamente a una sola clase de Repository. Al depender de una interfaz, se puede cambiar la forma en que se obtienen o almacenan los datos sin tener que modificar la lógica del Service. Por ejemplo, en el futuro se podría utilizar otra base de datos o incluso un Repository de prueba y el Service podría seguir funcionando de la misma manera.

Esto hace que el proyecto sea más flexible, ordenado y fácil de mantener. También facilita las pruebas, porque cada capa tiene una responsabilidad bien definida y se pueden sustituir implementaciones sin afectar todo el sistema.
