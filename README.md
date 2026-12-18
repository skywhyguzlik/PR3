# Clothing Store API — ПР №3

## Структура

```
src/ClothingStore.Api/
├── Models/      Customer, Product, Variant, Order, OrderLine, Stage
├── Data/        AppDbContext, DbSeeder (начальные данные), Migrations
├── Services/    PasswordService (ASP.NET Core Identity), TokenService (Bearer)
├── Endpoints/   AuthEndpoints, ClothesEndpoints, OrdersEndpoints
└── Program.cs
```

## Запросы

| Метод | URL | Доступ |
|---|---|---|
| POST | /register | все |
| POST | /login | все |
| GET | /products | все |
| GET | /products?search=футб | все |
| POST | /orders | авторизованный |
| GET | /orders?status=New | покупатель видит свои, менеджер — все |
| GET | /customers/{id}/orders | владелец или менеджер |
| PATCH | /orders/{id}/status | менеджер |
| PUT | /variants/{id}/stock | менеджер |
| PUT | /products/{id}/withdraw | менеджер |
| PUT | /products/{id}/restore | менеджер |

Статусы заказа — `New`, `Processing`, `Shipped`, `Delivered`, `Cancelled`.
