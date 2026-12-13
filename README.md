# Trabajo Final Integrador - Backend (Optativa II)

Proyecto final de la Tecnicatura Universitaria en Desarrollo de Software.

Sistema distribuido: **ECommerce** + **PaymentService**, comunicados por HTTP.

## Opción elegida

**Opción 1 — PaymentService** (recomendada por el profesor).

## Tecnologías utilizadas

- .NET 8
- Clean Architecture
- Entity Framework Core + SQLite
- MediatR + CQRS
- FluentValidation
- JWT
- Global Exception Handler + ProblemDetails

## Regla de negocio del PaymentService

- Si el monto de la orden es **menor a $100.000** → el pago se **Aprueba** (`Approved`).
- Si el monto es **igual o mayor a $100.000** → el pago se **Rechaza** (`Rejected`).

Según la respuesta:
- `Approved` → la orden pasa a estado `Confirmed`
- `Rejected` → la orden pasa a estado `Cancelled`
- Si el PaymentService no responde → la orden queda en estado `Pending`

## Estructura del repositorio

La raíz del repositorio es el servicio ECommerce. PaymentService está en su propia carpeta, con su solución aparte. Los dos se hablan por HTTP, no por referencias de proyecto.

- `ECommerce.sln` y las carpetas `ECommerce.Api`, `ECommerce.Application`, `ECommerce.Domain`, `ECommerce.Infrastructure`
- `PaymentService/` → segundo servicio (`PaymentService.sln`)

ECommerce está organizado en 4 capas:

- **Domain**: entidades y reglas de negocio.
- **Application**: casos de uso (commands y queries), validaciones y MediatR.
- **Infrastructure**: EF Core, repositorios, JWT y el cliente HTTP de pagos.
- **Api**: controladores y configuración.

## Endpoints principales

### Auth
- `POST /api/auth/register` → registrar usuario
- `POST /api/auth/login` → login

### Products
- `POST /api/products` → crear producto
- `GET /api/products` → listar productos
- `PUT /api/products/{id}` → actualizar producto
- `DELETE /api/products/{id}` → eliminar producto

### Orders
- `POST /api/orders` → crear orden (consulta al PaymentService)
- `GET /api/orders/{id}` → obtener orden por ID
- `GET /api/orders/user/{userId}` → órdenes de un usuario

### PaymentService
- `POST /api/payments/process` → aprobar o rechazar un pago

## Cómo levantar los servicios

Hace falta el SDK de .NET 8. Los dos servicios tienen que estar corriendo a la vez. Abrí dos terminales en la raíz del repositorio.

### 1. PaymentService

```bash
cd PaymentService
dotnet run --project PaymentService.Api
```

Queda en http://localhost:5053

### 2. ECommerce

```bash
dotnet ef database update --project ECommerce.Infrastructure --startup-project ECommerce.Api
dotnet run --project ECommerce.Api
```

Queda en http://localhost:5157. Swagger: http://localhost:5157/swagger

ECommerce llama a PaymentService usando `Services:Payment` en `ECommerce.Api/appsettings.json` (`http://localhost:5053`). Levantá PaymentService primero.
