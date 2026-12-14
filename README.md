# Trabajo Final Integrador - Backend (Optativa II)

Proyecto final de la Tecnicatura Universitaria en Desarrollo de Software.

Sistema distribuido: **ECommerce** + **PaymentService**, comunicados por HTTP.

## Opción elegida

**Opción 1 — PaymentService** (recomendada por el profesor).

## Tecnologías utilizadas

- .NET 8
- Clean Architecture
- Entity Framework Core 8.0.11 + SQLite (solo ECommerce)
- MediatR + CQRS
- FluentValidation
- JWT + BCrypt
- ProblemDetails (RFC 7807)

## Regla de negocio del PaymentService

- Si el monto de la orden es **menor a $100.000** → el pago se **Aprueba** (`Approved`).
- Si el monto es **igual o mayor a $100.000** → el pago se **Rechaza** (`Rejected`).

Según la respuesta:
- `Approved` → la orden pasa a estado `Confirmed`
- `Rejected` → la orden pasa a estado `Cancelled` y se devuelve el stock
- Si el PaymentService no responde → la orden queda en estado `Pending`

## Decisiones de arquitectura

- **Comunicación sin JWT:** ECommerce llama a PaymentService por HTTP interno (`Services:Payment`). No viaja el token del usuario. En producción esa llamada iría por una red privada, con mTLS o una API key.
- **PaymentService sin base de datos:** el pago no se guarda. `Payment.Process` decide `Approved` o `Rejected` y devuelve el resultado. La carpeta `PaymentService.Infrastructure` queda en la solución para respetar las capas, sin EF Core.
- **Usuario de la orden:** el `UserId` sale del JWT. El cliente no lo manda en el body.

## Estructura del repositorio

La raíz del repositorio es el servicio ECommerce. PaymentService está en su propia carpeta, con su solución aparte.

- `ECommerce.sln` y las carpetas `ECommerce.Api`, `ECommerce.Application`, `ECommerce.Domain`, `ECommerce.Infrastructure`
- `PaymentService/` → segundo servicio (`PaymentService.sln`)

## Usuario administrador de prueba

Al iniciar ECommerce, el seeder crea el admin si todavía no existe. Lee `SeedAdmin` de `ECommerce.Api/appsettings.Development.json`:

- **Email:** `admin@ecommerce.com`
- **Password:** `123456`
- **Rol:** `Admin`

Un usuario registrado con `POST /api/auth/register` queda con rol `Customer`.

## Endpoints principales

### Auth (anónimo)
- `POST /api/auth/register` → registrar cliente
- `POST /api/auth/login` → login, devuelve el JWT

### Products
- `GET /api/products` → listar (anónimo)
- `POST /api/products` → crear (rol `Admin`)
- `PUT /api/products/{id}` → actualizar (rol `Admin`, responde 204)
- `DELETE /api/products/{id}` → eliminar (rol `Admin`, responde 204)

### Orders (JWT obligatorio)
- `POST /api/orders` → crear orden. El usuario es el del token.
- `GET /api/orders/{id}` → la orden propia, o cualquiera si el rol es `Admin`
- `GET /api/orders/user/{userId}` → órdenes de ese usuario (propias, o cualquiera si es `Admin`)

### PaymentService (interno, sin JWT)
- `POST /api/payments/process` → aprobar o rechazar un pago

## Cómo levantar los servicios

Hace falta el SDK de .NET 8. Los dos tienen que estar corriendo a la vez. Abrí dos terminales en la raíz del repositorio.

### 1. PaymentService

```bash
cd PaymentService
dotnet run --project PaymentService.Api
```

Queda en http://localhost:5053. Swagger: http://localhost:5053/swagger

### 2. ECommerce

```bash
dotnet run --project ECommerce.Api
```

Al arrancar aplica las migraciones y crea el admin. Queda en http://localhost:5157. Swagger: http://localhost:5157/swagger

ECommerce llama a PaymentService usando `Services:Payment` (`http://localhost:5053`). Levantá PaymentService primero.

## Prueba de punta a punta en Swagger

1. En ECommerce, `POST /api/auth/login` con `admin@ecommerce.com` / `123456`. Copiá el `token`.
2. En Authorize, pegá solo el token (sin la palabra Bearer).
3. `POST /api/products` con un producto barato, por ejemplo precio `1000` y stock `10`. Anotá el `id`.
4. `POST /api/products` con otro de precio `100000` y stock `5`. Anotá el `id`.
5. `POST /api/auth/register` con un cliente nuevo. Usá el token que devuelve (rol `Customer`).
6. `POST /api/orders` con el producto de `1000` y `quantity: 1`. La orden queda `Confirmed` y el stock baja.
7. `POST /api/orders` con el producto de `100000` y `quantity: 1`. La orden queda `Cancelled` y el stock de ese producto no cambia.
8. Apagá PaymentService y creá otra orden con el producto barato. La orden queda `Pending`.
9. Sin token, `POST /api/products` o `POST /api/orders` responde `401`. Con el token del cliente, `POST /api/products` responde `403`.

Body de una orden:

```json
{
  "items": [
    { "productId": "guid-del-producto", "quantity": 1 }
  ]
}
```
