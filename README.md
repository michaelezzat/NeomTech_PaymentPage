# Payment Methods — .NET 8 + Angular

A small, extensible payment-request builder demonstrating clean architecture for sending
**different JSON request structures** to multiple payment providers.

## The brief and how this solution answers it

| Requirement | Pattern used | Where |
|---|---|---|
| Visa/Master → `{ cardNo, amount }`, Sadad → `{ nationalId, amount }`, Tabby → `{ mobileNumber, amount }` | **Strategy** — one class per method behind `IPaymentStrategy` | `backend/PaymentApi/Strategies/` |
| Add a new payment method "without a lot of changes" (Open/Closed Principle) | **Factory** over **.NET 8 keyed DI** — no `switch` statement | `Factories/PaymentStrategyFactory.cs`, registrations in `Program.cs` |
| Add `language` as a common parameter to **all** requests "without editing each payment request" | **Decorator** — injected in exactly one place | `Decorators/LanguagePaymentDecorator.cs` |

> **Note on the brief:** it mentions *4* payment methods but lists *3*. A 4th method,
> **ApplePay** (`{ token, amount }`), was added to concretely demonstrate the extensibility claim.

## Why these patterns

- **Strategy** isolates each provider's request shape. Each method only knows how to build its own JSON.
- **Factory + keyed DI** means the *only* place methods are enumerated is their DI registration.
  Adding a 5th method = **1 new strategy class + 1 registration line**. No existing file changes.
- **Decorator** is the answer to the second constraint: the common `language` parameter is added by a
  wrapper that decorates *every* strategy. No payment strategy knows or cares about it. Adding more
  common parameters later (e.g. `channel`, `correlationId`) means editing only the decorator.

### Proof of "add a method without a lot of changes"
Adding ApplePay required only:
1. `Strategies/ApplePayStrategy.cs` (new file)
2. One line in `Program.cs`: `AddKeyedScoped<IPaymentStrategy, ApplePayStrategy>(PaymentMethod.ApplePay)`
3. One value on the `PaymentMethod` enum

Nothing in the controller, factory, decorator, or other strategies changed.

## Project structure

```
backend/PaymentApi/        .NET 8 Web API
  Models/                  PaymentMethod (enum), PaymentInput (unified request)
  Strategies/              IPaymentStrategy + one class per method
  Decorators/              LanguagePaymentDecorator (common params, one place)
  Factories/               IPaymentStrategyFactory + keyed-DI implementation
  Controllers/             PaymentsController (POST /api/payments, GET /api/payments/methods)
  Program.cs               DI wiring + CORS for the Angular dev server

frontend/payment-ui/       Angular (standalone components)
  src/app/payment.service.ts   typed HttpClient calls
  src/app/app.ts/.html/.css     method dropdown + dynamic field + JSON result view
```

## Running it

### Backend
```bash
cd backend/PaymentApi
dotnet run --launch-profile http      # http://localhost:5107  (Swagger at /swagger)
```

### Frontend
```bash
cd frontend/payment-ui
npm install
npm start                              # http://localhost:4200
```
The API enables CORS for `http://localhost:4200`, so the SPA calls it directly.

## Quick API check

```bash
curl -X POST http://localhost:5107/api/payments \
  -H "Content-Type: application/json" \
  -d '{"method":"Sadad","nationalId":"1098765432","amount":500,"language":"ar"}'
```
```json
{ "method": "Sadad", "request": { "nationalId": "1098765432", "amount": 500, "language": "ar" } }
```
Each method returns its own shape; `language` is present on all four.
