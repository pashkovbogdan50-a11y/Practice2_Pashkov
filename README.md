# Practice2_Pashkov — Кінотеатр «Зоряний»

Навчальна практика 1 (ОК32), практикум 2 «Розроблення веб-застосунків на платформі ASP.NET Core Razor Pages».

- **Автор:** Пашков Богдан, група 731
- **Варіант:** 14 — сайт кінотеатру (сутності Hall, Screening)

## День 1 — статична сторінка
Папка `static/`: `index.html`, `screenings.html` (таблиця сеансів і форма додавання), `halls.html`, `about.html`, `site.css`.
Відкрити `static/index.html` у браузері.

## День 2 — проєкт ASP.NET Core Razor Pages
Рішення `CinemaSite/CinemaSite.sln`, проєкт `CinemaSite/CinemaSite` (.NET 9).

```
cd CinemaSite/CinemaSite
dotnet run --launch-profile http
```

### Карта сайту (заплановані сторінки)
| URL | Сторінка | Призначення |
|---|---|---|
| `/` | Pages/Index | Головна |
| `/Screenings` | Pages/Screenings/Index | Розклад сеансів (список) |
| `/Screenings/Details/{id}` | Pages/Screenings/Details | Деталі сеансу (день 4) |
| `/Screenings/Create`, `/Edit/{id}`, `/Delete/{id}` | Pages/Screenings/* | Додавання, редагування, видалення (дні 4–7) |
| `/Halls`, `/Halls/Info/{hall?}` | Pages/Halls/* | Зали кінотеатру |
| `/Archive/Year/{year}` | Pages/Archive/Year | Архів сеансів за рік (2000–2030) |
| `/About` | Pages/About | Про нас (час сервера) |
| `/Contacts` | Pages/Contacts | Контакти |
| `/ping` | `app.MapGet` | Перевірка роботи сервера |
| `/MyTickets` | Pages/MyTickets | Мої квитки (день 10) |

## Дні 6–8 — база даних
- EF Core 9 + SQL Server LocalDB, база `CinemaSiteDb` (рядок підключення в `appsettings.json`).
- Міграції: `InitialCreate`, `AddCreatedAt`, `AddRowVersion` (папка `Migrations`). Створити базу: `dotnet ef database update`.
- CRUD для сеансів і зал (основа — `dotnet aspnet-codegenerator razorpage`), RowVersion для конфліктів редагування.
- Пошук, фільтри (зала, дата від–до), сортування, пагінація, сторінка `/Stats`.

## День 9 — структура проєкту
```
CinemaSite/
├─ Program.cs            реєстрація сервісів (DI) і конвеєр middleware
├─ appsettings*.json     рядок підключення, Paging, Cinema, рівні журналювання
├─ Data/                 AppDbContext (Fluent API, HasData), DbInitializer
├─ Migrations/           міграції EF Core
├─ Models/               Hall, Screening (атрибути перевірки)
├─ Validation/           NotInPastAttribute
├─ Options/              PagingOptions, CinemaOptions (IOptions<T>)
├─ Infrastructure/       PaginatedList<T>
├─ Services/             IScreeningService/ScreeningService, IHallService/HallService,
│                        ServiceResult, демонстрація часу життя сервісів
├─ Pages/                Razor Pages: Screenings/*, Halls/*, Stats, Lifetime, StatusCode, Error …
└─ wwwroot/              css, js, бібліотеки (Bootstrap, jQuery Validation)
```
Сторінки не звертаються до `AppDbContext` напряму — лише через інтерфейси сервісів (`AddScoped`).

**Параметр варіанта:** `Cinema:SalesCloseMinutes` (за замовчуванням 30) — за скільки хвилин до початку
сеансу закривається продаж квитків. Можна змінити без перекомпіляції, наприклад змінною середовища
`Cinema__SalesCloseMinutes=10`.

Сторінки помилок: `/StatusCode/{code}` (404 тощо, `UseStatusCodePagesWithReExecute`), `/Error` (500 у Production).

## День 10 — Identity, ролі, бронювання
- ASP.NET Core Identity (`IdentityDbContext`), ролі **Admin** і **User**, політика `AdminOnly`.
- Додавати/змінювати/видаляти сеанси й зали може лише адміністратор (конвенції `AuthorizePage` у `Program.cs`).
- Зареєстрований користувач бронює місця на сеанс і бачить їх на сторінці **«Мої квитки»** (`/MyTickets`).
- Сторінка `/Admin/Users` — список користувачів і ролей (лише Admin).
- Пароль: від 8 символів, велика й мала літери, цифра; після 5 невдалих входів — блокування на 5 хв.

**Обліковий запис адміністратора** не зберігається в Git. Його задають секретами користувача:
```
cd CinemaSite/CinemaSite
dotnet user-secrets set "AdminUser:Email" "admin@zoryanyi.test"
dotnet user-secrets set "AdminUser:Password" "<ваш пароль>"
```
Під час запуску застосунок створить ролі та адміністратора (див. `DbInitializer.SeedIdentityAsync`).

## День 11 — тестування та публікація
- Тест-кейси: [`docs/ТестКейси.md`](docs/ТестКейси.md) — 20 із 20 пройдено на опублікованій версії.
- Публікація (потрібен .NET 9 Runtime на сервері):
  ```
  cd CinemaSite/CinemaSite
  dotnet publish -c Release -o ../../publish
  ```
- Запуск опублікованої версії на порту 5050 у Production (PowerShell):
  ```
  cd publish
  $env:ASPNETCORE_ENVIRONMENT="Production"; $env:ASPNETCORE_URLS="http://localhost:5050"
  .\CinemaSite.exe
  ```
- Автономна публікація (runtime усередині, .NET на сервері не потрібен):
  `dotnet publish -c Release -r win-x64 --self-contained true -o ../../publish-sc`

| Варіант | Файлів | Розмір |
|---|---|---|
| framework-dependent (`publish`) | 439 | 44,0 МБ |
| self-contained (`publish-sc`) | 738 | 141,3 МБ |

Версія **v1.0** позначена тегом Git.
